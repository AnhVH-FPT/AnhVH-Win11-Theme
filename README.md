# AnhVH-Win11-Theme

Bộ giao diện Windows 11 cho người làm AI và lập trình: thanh trên, dock và widget theo phong cách "kính xanh đêm", kèm **15 bộ hình nền** về AI và khoa học máy tính. Mỗi bộ có bản **tối và sáng**, **động và tĩnh 4K**.

Chạy trên [Seelen UI](https://github.com/eythaann/Seelen-UI) (thanh, dock, widget) và [Lively Wallpaper](https://github.com/rocksdanister/lively) (hình nền động).

![15 bộ hình nền, nửa trái bản tối, nửa phải bản sáng](docs/wallpapers.jpg)

> **English:** a Windows 11 theme for Seelen UI + Lively Wallpaper with 15 animated computer-science wallpapers (dark/light, moving/still). The interface is in Vietnamese. Quick start: clone, then run `powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -InstallApps -City "Your town"`. Undo with `uninstall.ps1`. Or open the folder in Claude Code and say "install this theme": [CLAUDE.md](CLAUDE.md) tells it how.

## Mục lục

- [Có gì trong bộ này](#có-gì-trong-bộ-này)
- [Yêu cầu](#yêu-cầu)
- [Cài bằng Claude Code](#cài-bằng-claude-code)
- [Cài thủ công](#cài-thủ-công)
- [Sử dụng](#sử-dụng)
- [Tùy chỉnh](#tùy-chỉnh)
- [Cập nhật và gỡ](#cập-nhật-và-gỡ)
- [Xử lý sự cố](#xử-lý-sự-cố)
- [Bộ cài thay đổi gì trên máy](#bộ-cài-thay-đổi-gì-trên-máy)
- [Cấu trúc thư mục](#cấu-trúc-thư-mục)
- [Giấy phép](#giấy-phép)

## Có gì trong bộ này

| Phần | Nội dung |
|---|---|
| **Thanh trên** | Dấu nhắc lệnh, cửa sổ đang dùng, lịch, đường tải GPU, GPU, VRAM, CPU, RAM. Tự nhường chỗ khi có cửa sổ che |
| **Dock** | Viền chuyển màu, trình phát nhạc co giãn, nút mở thêm hàng khi nhiều ứng dụng, nút đổi hình nền, đồng hồ và ngày tháng |
| **Widget trên desktop** | Biểu tượng khay hệ thống, thời tiết 24 giờ và các ngày tới, 5 phiên Claude Code gần nhất kèm tiến độ |
| **Hình nền** | 15 bộ, chọn trong một bảng mở từ dock |
| **Nút sáng/tối** | Mặt trăng hoặc mặt trời trong khay, đổi cả hình nền lẫn theme bằng một lần bấm |

![Bảng chọn hình nền](docs/chooser.jpg)

<details>
<summary><b>Danh sách 15 bộ hình nền</b></summary>

| Tên dùng trong lệnh | Tên trong bảng | Nội dung |
|---|---|---|
| `Attention` | Mạng chú ý | Mô hình ngôn ngữ đoán từ tiếp theo |
| `Bits` | Dòng bit | Sóng ánh sáng chạy qua các bit |
| `Boundary` | Phân lớp | Mô hình học dần ranh giới giữa hai nhóm điểm |
| `Circuit` | Mạch điện tử | Vi xử lý và dữ liệu chạy trên mạch |
| `Code` | Dòng code | Trình soạn thảo tự viết thuật toán |
| `Commits` | Nhánh Git | Các nhánh tách ra rồi nhập lại |
| `Convolution` | Mạng CNN | Đọc chữ số viết tay, thấy từng bước trích đặc trưng |
| `Descent` | Gradient descent | Các viên bi lăn xuống điểm thấp nhất |
| `Diffusion` | Khuếch tán | Từ nhiễu thành hình |
| `Embedding` | Không gian từ | Các cụm từ gần nghĩa trong không gian 3D |
| `Fourier` | Vòng Fourier | Các vòng tròn quay vẽ ra ký hiệu toán |
| `Network` | Mạng toàn cầu | Quả cầu lưới truyền dữ liệu |
| `Neural` | Mạng nơ-ron | Tín hiệu truyền qua từng lớp |
| `Pathfinder` | Tìm đường | Thuật toán A* trong mê cung |
| `Sorting` | Sắp xếp | Các thuật toán sắp xếp trên vòng tròn |

</details>

## Yêu cầu

| Cần có | Ghi chú |
|---|---|
| Windows 11 64-bit | Làm và dùng thử trên bản Insider, build 26300 |
| [Seelen UI](https://github.com/eythaann/Seelen-UI) | Bản **2.9.0** từ Microsoft Store hoặc winget. Bản khác có thể lệch giao diện |
| [Lively Wallpaper](https://github.com/rocksdanister/lively) | Bản **2.2.1** từ winget hoặc GitHub, **không dùng bản Microsoft Store**. Không có Lively thì chỉ dùng được hình tĩnh |
| Windows PowerShell 5.1 và .NET Framework 4.8 | Có sẵn trong Windows 11 |

Hình nền động dùng thêm VRAM và RAM: trên máy làm theme, với hai màn hình là khoảng 575 MB VRAM và 280 MB RAM. Hình tĩnh không tốn thêm.

Repo không kèm file `.exe`. Ba chương trình nhỏ được biên dịch từ mã nguồn trong `tools/` ngay trên máy bạn, bằng trình biên dịch C# có sẵn của Windows. Không cần quyền quản trị, trừ khi bộ cài của Lively hỏi.

## Cài bằng Claude Code

1. Tải repo về một chỗ **cố định**, vì theme chạy thẳng từ thư mục này:

   ```powershell
   git clone https://github.com/<tài-khoản>/AnhVH-Win11-Theme.git
   cd AnhVH-Win11-Theme
   claude
   ```

2. Nói với Claude, ví dụ:

   > Cài theme này cho tôi, thời tiết ở Đà Nẵng, hình nền CNN bản động, nền tối.

Claude đọc [CLAUDE.md](CLAUDE.md) để biết cách kiểm tra máy, hỏi bạn trước khi cài thêm phần mềm, cài và kiểm tra lại. Sau này bạn cũng có thể nhờ những việc như:

- "Đổi sang hình nền Fourier, bản tĩnh"
- "Dock bị mất trên màn hình thứ hai, sửa giúp tôi"
- "Làm hình nền CNN chạy chậm hơn"
- "Gỡ theme và trả lại như cũ"

> **Dùng Claude Code trong ứng dụng Claude trên máy tính (tab Code):** lệnh cài nên chạy trong **bảng Terminal** của ứng dụng hoặc một cửa sổ PowerShell riêng. Lệnh do Claude tự chạy ngầm trong ứng dụng có thể ghi vào bản sao registry riêng của ứng dụng, nên Windows không thấy thay đổi.

## Cài thủ công

**Bước 1.** Tải repo (`git clone` như trên, hoặc **Code → Download ZIP** rồi giải nén) vào một chỗ cố định, ví dụ `D:\Themes\AnhVH-Win11-Theme`.

**Bước 2.** Cài hai ứng dụng nền, nếu chưa có:

```powershell
winget install --id Seelen.SeelenUI -e
winget install --id rocksdanister.LivelyWallpaper -e
```

**Bước 3.** Mở **Seelen UI** và **Lively** mỗi ứng dụng một lần, làm xong các bước chào mừng, và để cả hai khởi động cùng Windows.

**Bước 4.** Mở PowerShell trong thư mục repo và chạy:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -City "Đà Nẵng"
```

Cũng có thể bấm đúp `install.cmd` để cài với lựa chọn mặc định. Seelen UI sẽ đóng rồi mở lại, màn hình đổi trong khoảng một phút.

**Bước 5.** Lần đầu, Seelen có thể hỏi có cho widget **Descent** mở thư mục và chạy chương trình không. Đồng ý thì bấm vào phiên Claude Code trên widget mới mở được.

### Các tùy chọn khi cài

| Tùy chọn | Tác dụng |
|---|---|
| `-Check` | Chỉ báo máy đang có gì, thiếu gì. Không thay đổi gì |
| `-InstallApps` | Tự cài Seelen UI và Lively bằng winget nếu thiếu |
| `-City "Huế"` | Nơi xem thời tiết. Mặc định là Hà Nội |
| `-Wallpaper Neural` | Hình nền ban đầu. Mặc định là `Descent` |
| `-Kind still` | Hình tĩnh. Mặc định là `moving` (động) |
| `-Mode light` | Bản sáng. Mặc định là `dark` |
| `-Icons` | Xếp lại icon desktop để không bị dock che (tắt "Auto arrange icons") |
| `-LockScreen` | Đặt hình Descent cho màn hình khóa |
| `-NoAutostart` | Không tạo tác vụ chạy sau khi đăng nhập |

Ví dụ, cài tất cả trong một lệnh:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -InstallApps -City "Cần Thơ" -Wallpaper Convolution -Icons
```

Nếu Seelen vừa được cài lần đầu, lệnh sẽ dừng lại để bạn làm xong bước chào mừng của Seelen, sau đó chạy lại đúng lệnh đó.

## Sử dụng

### Đổi hình nền

Bấm **nút có hình trăng và mặt trời** trên dock. Trong bảng hiện ra, chọn một bộ, rồi chọn **Động/Tĩnh** và **Tối/Sáng**. Đóng bảng bằng nút **✕**, phím **Esc** hoặc bấm ra ngoài. Nên chọn **Tĩnh** khi chạy code nặng trên GPU.

Dùng lệnh cũng được:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\switch.ps1 -Set Fourier -Kind still
```

### Đổi sáng/tối

Bấm mặt trăng hoặc mặt trời ở đầu khối khay trên desktop. Nút này đổi hình nền, màu taskbar của Windows và theme. Màu của các ứng dụng giữ nguyên.

### Dock và thanh trên

| Muốn | Làm |
|---|---|
| Hiện dock khi đang mở ứng dụng toàn màn hình | Rê chuột xuống mép dưới |
| Xem các ứng dụng không đủ chỗ | Rê vào nút **⌃** trên dock, nút này chỉ hiện khi cần |
| Mở lịch | Bấm đồng hồ trên dock |
| Đổi chỗ nút trên dock | Kéo thả |

### Khối Claude Code

Khối này hiện 5 phiên gần nhất của **Claude Desktop** (tab Code) với trạng thái và số bước đã xong. Bấm một dòng để mở phiên đó, bấm biểu tượng thư mục để mở thư mục dự án. Máy không có phiên nào thì khối tự ẩn.

## Tùy chỉnh

| Muốn đổi | Sửa ở đâu | Sau đó chạy |
|---|---|---|
| Nơi xem thời tiết | `install.ps1 -City "..."`, hoặc `town` trong `config.json` | `install.ps1` |
| Tự đổi sáng/tối theo giờ | `"byClock": true`, `dayStarts`, `nightStarts` trong `config.json` | `install.ps1` |
| Màu theme | `seelen/theme/shared/dark.css`, `light.css` | `tools\theme.ps1` |
| Hình dáng dock, thanh | `seelen/theme/styles/` | `tools\theme.ps1` |
| Cỡ dock, khoảng cách icon | Cài đặt của Seelen UI, hoặc cuối file `tools/theme.ps1` | `install.ps1` |
| Mục trên thanh | `seelen/toolbar.yml` | `install.ps1` |
| Cỡ icon desktop | `tools\icons.ps1 -Size 32 -Space 76` | |

**Sửa hoặc thêm hình nền** (cần [Node.js](https://nodejs.org)): mọi cảnh nằm trong `wallpapers/src/scenes.js`. Sửa xong, chạy `node wallpapers/src/build.js`, rồi chọn lại hình trong bảng. Ở cảnh `convolution` và `descent`, tăng số `SLOW` thì hình chạy chậm hơn. Bộ mới cần đủ hai thư mục `wallpapers/moving/<Tên> dark` và `<Tên> light` (kèm `thumbnail.jpg`), cùng hai ảnh `.jpg` trùng tên trong `wallpapers/still`.

## Cập nhật và gỡ

Cập nhật:

```powershell
git pull
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1
```

Gỡ và trả lại như trước khi cài:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File uninstall.ps1
```

Gỡ xong mới xóa thư mục. Lưu ý:

- Cài đặt Seelen bạn tự đổi **sau khi** cài theme cũng quay về bản cũ. Danh sách ứng dụng trên dock được giữ.
- Seelen UI và Lively không bị gỡ.
- Hình nền cũ chỉ trả lại được nếu file ảnh còn ở chỗ cũ.

**Muốn chuyển thư mục đi chỗ khác:** chạy `uninstall.ps1`, chuyển thư mục, rồi cài lại.

## Xử lý sự cố

Bắt đầu bằng `install.ps1 -Check`, sau đó xem các file log trong `state\`.

| Hiện tượng | Cách xử lý |
|---|---|
| "running scripts is disabled" | Dùng đúng lệnh có `-ExecutionPolicy Bypass`, hoặc bấm đúp `install.cmd` |
| Đổi hình không được | Xem `state\switch.log`. Mở Lively rồi thử lại |
| Một màn hình không có hình nền | Chạy `tools\switch.ps1 -Mode check` |
| Mất dock hoặc thanh sau khi máy ngủ | Theme tự mở lại Seelen sau khoảng 20 giây. Muốn làm ngay: `tools\reopen-seelen.ps1` |
| Nút hình nền trên dock không mở gì | Thư mục đã bị chuyển chỗ hoặc phần mềm diệt virus chặn `theme-chooser.exe`. Chạy lại `install.ps1` |
| Không thấy nút trăng/mặt trời | Có thể bạn đã chọn "Tắt nút này". Chạy lại `install.ps1` |
| Icon desktop nằm sau dock | Chạy `tools\icons.ps1`. Hoàn tác bằng `tools\icons.ps1 -Undo` |
| Thời tiết không hiện | Cần mạng tới `api.open-meteo.com` |

Các lệnh `tools\*.ps1` ở trên chạy theo dạng `powershell -NoProfile -ExecutionPolicy Bypass -File tools\<tên>.ps1`.

## Bộ cài thay đổi gì trên máy

| Nơi | Thay đổi |
|---|---|
| `%APPDATA%\com.seelen.seelen-ui` | Thêm theme, plugin và widget `descent-*`; đổi `settings.json`, bố cục thanh; thêm 3 nút vào dock. Bản cũ được lưu trong `state\backup` |
| Thư viện của Lively | Thêm bản sao của những hình bạn đã chọn, tên `cs-*` |
| Registry của người dùng | Màu taskbar sáng/tối (`SystemUsesLightTheme`) và hình nền Windows |
| Task Scheduler | Tác vụ `AnhVH-Win11-Theme`, chạy sau khi đăng nhập và mở khóa |
| Chỉ khi chọn `-Icons`, `-LockScreen` | Cách xếp icon desktop, hình màn hình khóa |

**Quyền riêng tư:** thời tiết gửi tọa độ của nơi bạn chọn tới [Open-Meteo](https://open-meteo.com), và `-City` gửi tên nơi đó để tra tọa độ. Khối Claude Code đọc danh sách phiên và nhật ký phiên trên máy, rồi ghi tên phiên, thư mục, trạng thái, bước đang làm và số bước vào một file trong thư mục của Seelen. Theme không gửi các dữ liệu này đi đâu và không sửa cài đặt Claude Code.

## Cấu trúc thư mục

```
install.ps1, uninstall.ps1    cài và gỡ (file .cmd để bấm đúp)
config.json                   nơi xem thời tiết, đổi sáng/tối theo giờ
CLAUDE.md                     hướng dẫn cho Claude Code
seelen/                       theme, plugin, widget và bố cục thanh cho Seelen UI
wallpapers/moving, still      hình động (HTML) và hình tĩnh 4K
wallpapers/src                mã nguồn hình nền
tools/switch.ps1              đổi hình nền, sáng/tối
tools/theme.ps1               đưa theme vào Seelen UI
tools/chooser, button, panel  mã nguồn bảng chọn, nút sáng/tối, khối Claude Code
state/                        tạo khi cài: bản lưu, lựa chọn, log (không đưa lên git)
```

## Ghi công

Theme dựa trên [Seelen UI](https://github.com/eythaann/Seelen-UI), [Lively Wallpaper](https://github.com/rocksdanister/lively) và dữ liệu thời tiết của [Open-Meteo](https://open-meteo.com). Đây là dự án cá nhân, không thuộc về các dự án trên, Microsoft hay Anthropic.

## Giấy phép

Phát hành theo giấy phép [MIT](LICENSE). Seelen UI và Lively Wallpaper có giấy phép riêng và không nằm trong repo này.
