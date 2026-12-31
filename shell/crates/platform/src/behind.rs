//! What colour the desktop has at a place: the wallpaper, or the program that lies there.
use crate::image;
use windows::Win32::Graphics::Gdi::*;

/// The colour most of a rectangle of the desktop has, as `0xrrggbb`. Takes a few milliseconds.
pub fn colour((l, t, r, b): (i32, i32, i32, i32)) -> Option<u32> {
    // Every few pixels one is enough.
    let (w, h) = (((r - l) / 8).clamp(1, 400), ((b - t) / 3).clamp(1, 40));
    if r <= l || b <= t {
        return None;
    }
    unsafe {
        let screen = GetDC(None);
        let dc = CreateCompatibleDC(Some(screen));
        let bmp = CreateCompatibleBitmap(screen, w, h);
        let old = SelectObject(dc, bmp.into());
        SetStretchBltMode(dc, COLORONCOLOR);
        let ok = StretchBlt(dc, 0, 0, w, h, Some(screen), l, t, r - l, b - t, SRCCOPY).as_bool();
        SelectObject(dc, old);
        let px = ok.then(|| image::from_hbitmap(bmp)).flatten();
        let _ = DeleteObject(bmp.into());
        let _ = DeleteDC(dc);
        ReleaseDC(None, screen);
        most(&px?.bgra)
    }
}

/// The mean of the largest group of like colours. The mean of everything would be mud: of a white page with black
/// letters it is grey.
fn most(bgra: &[u8]) -> Option<u32> {
    let bin = |q: &[u8]| (q[2] >> 5) as usize * 64 + (q[1] >> 5) as usize * 8 + (q[0] >> 5) as usize;
    let mut sums = vec![[0u32; 4]; 512];
    for q in bgra.chunks_exact(4) {
        let s = &mut sums[bin(q)];
        for (s, v) in s.iter_mut().zip([q[2], q[1], q[0], 1]) {
            *s += v as u32;
        }
    }
    let s = sums.iter().max_by_key(|s| s[3]).filter(|s| s[3] > 0)?;
    Some((s[0] / s[3]) << 16 | (s[1] / s[3]) << 8 | s[2] / s[3])
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn letters_do_not_change_the_colour_of_a_page() {
        let page = [250u8, 251, 252, 255].repeat(70);
        let ink = [10u8, 10, 10, 255].repeat(30);
        assert_eq!(most(&[page, ink].concat()), Some(0xfcfbfa));
        assert_eq!(most(&[]), None);
    }
}
