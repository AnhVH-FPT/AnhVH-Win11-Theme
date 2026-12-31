//! The window Windows shows its notifications in ("banner"). It comes up in the lower right corner, on top of the
//! bar. It can stand at the top in the middle instead, or out of sight while the bar tells the news itself.
//! Windows puts it back into its corner whenever it closes, so nothing has to be undone.
use crate::util::process_path;
use crate::Post;
use std::cell::{Cell, RefCell};
use std::sync::atomic::{AtomicU8, Ordering::Relaxed};
use windows::core::*;
use windows::Win32::Foundation::*;
use windows::Win32::Graphics::Gdi::*;
use windows::Win32::UI::Accessibility::*;
use windows::Win32::UI::WindowsAndMessaging::*;

/// Where Windows has it.
pub const CORNER: u8 = 0;
pub const TOP: u8 = 1;
pub const AWAY: u8 = 2;
static PLACE: AtomicU8 = AtomicU8::new(CORNER);

thread_local! {
    static POST: RefCell<Option<Post<bool>>> = const { RefCell::new(None) };
    static WINDOW: Cell<HWND> = const { Cell::new(HWND(std::ptr::null_mut())) };
    static HOOK: Cell<Option<HWINEVENTHOOK>> = const { Cell::new(None) };
}
static KNOWN: std::sync::atomic::AtomicIsize = std::sync::atomic::AtomicIsize::new(0);

/// Takes effect at once, also for one that is up.
pub fn place(p: u8) {
    if PLACE.swap(p, Relaxed) != p {
        let h = KNOWN.load(Relaxed);
        if h != 0 {
            put(crate::util::hwnd(h));
        }
    }
}

fn size(h: HWND) -> Option<RECT> {
    let mut r = RECT::default();
    unsafe { GetWindowRect(h, &mut r) }.is_ok().then_some(r)
}
/// Where a window of that size belongs, for the main screen and the rectangle around all screens.
fn spot(p: u8, (w, h): (i32, i32), main: RECT, (left, top): (i32, i32)) -> Option<(i32, i32)> {
    match p {
        TOP => Some((main.left + (main.right - main.left - w) / 2, main.top)),
        AWAY => Some((left - w - 400, top - h - 400)),
        _ => None,
    }
}
fn put(h: HWND) {
    let Some(r) = size(h) else { return };
    unsafe {
        let mut m = MONITORINFO { cbSize: size_of::<MONITORINFO>() as u32, ..Default::default() };
        if !GetMonitorInfoW(MonitorFromPoint(POINT { x: 0, y: 0 }, MONITOR_DEFAULTTOPRIMARY), &mut m).as_bool() {
            return;
        }
        let all = (GetSystemMetrics(SM_XVIRTUALSCREEN), GetSystemMetrics(SM_YVIRTUALSCREEN));
        let Some((x, y)) = spot(PLACE.load(Relaxed), (r.right - r.left, r.bottom - r.top), m.rcMonitor, all) else { return };
        if (r.left, r.top) != (x, y) {
            let _ = SetWindowPos(h, None, x, y, 0, 0, SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_ASYNCWINDOWPOS);
        }
    }
}

unsafe extern "system" fn heard(_: HWINEVENTHOOK, ev: u32, h: HWND, obj: i32, child: i32, _: u32, _: u32) {
    if obj != OBJID_WINDOW.0 || child != 0 || h != WINDOW.get() {
        return;
    }
    match ev {
        EVENT_OBJECT_UNCLOAKED => tell(true),
        // It goes back to its corner by itself, unseen.
        EVENT_OBJECT_CLOAKED => return tell(false),
        EVENT_OBJECT_LOCATIONCHANGE => {}
        _ => return,
    }
    put(h);
}
fn tell(up: bool) {
    let p = POST.with_borrow(|p| p.clone());
    if let Some(p) = p {
        p(up);
    }
}

/// One of the windows of ShellExperienceHost. Its title depends on the language, its width does not.
fn find() -> Option<(HWND, u32)> {
    let mut after = None;
    while let Ok(h) = unsafe { FindWindowExW(None, after, w!("Windows.UI.Core.CoreWindow"), None) } {
        after = Some(h);
        let pid = crate::wins::pid(h);
        let wide = size(h).is_some_and(|r| (201..1200).contains(&(r.right - r.left)));
        if wide && process_path(pid).is_some_and(|p| p.to_ascii_lowercase().ends_with("\\shellexperiencehost.exe")) {
            return Some((h, pid));
        }
    }
    None
}
/// Its host starts late, and may start anew.
fn look() {
    unsafe {
        if !WINDOW.get().is_invalid() && IsWindow(Some(WINDOW.get())).as_bool() {
            return;
        }
        if let Some(k) = HOOK.take() {
            let _ = UnhookWinEvent(k);
        }
        WINDOW.set(HWND::default());
        KNOWN.store(0, Relaxed);
        let Some((h, pid)) = find() else { return };
        WINDOW.set(h);
        KNOWN.store(h.0 as isize, Relaxed);
        HOOK.set(Some(SetWinEventHook(EVENT_OBJECT_LOCATIONCHANGE, EVENT_OBJECT_UNCLOAKED, None, Some(heard), pid, 0, WINEVENT_OUTOFCONTEXT)));
    }
}

/// Says when it comes and when it is gone.
pub fn watch(post: Post<bool>) {
    crate::util::thread("banner", move || unsafe {
        POST.set(Some(post));
        look();
        SetTimer(None, 0, 2000, None);
        let mut m = MSG::default();
        while GetMessageW(&mut m, None, 0, 0).as_bool() {
            if m.message == WM_TIMER {
                look();
            }
            DispatchMessageW(&m);
        }
    });
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn it_stands_in_the_middle_or_beside_all_screens() {
        let main = RECT { left: 0, top: 0, right: 2560, bottom: 1440 };
        assert_eq!(spot(TOP, (495, 190), main, (0, 0)), Some((1032, 0)));
        assert_eq!(spot(AWAY, (495, 190), main, (-1920, -300)), Some((-2815, -890)));
        assert_eq!(spot(CORNER, (495, 190), main, (0, 0)), None);
    }
}
