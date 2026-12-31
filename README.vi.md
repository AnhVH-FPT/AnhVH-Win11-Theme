# AnhVH-Win11-Theme

[English](README.md) | **Tiếng Việt**

Bộ giao diện Windows 11 cho người viết code và nghiên cứu AI: thanh trên, dock và các bảng trên desktop theo phong cách "kính xanh đêm", kèm **15 bộ hình nền động** về AI và khoa học máy tính. Mỗi bộ có bản **tối và sáng**, **động và tĩnh 4K**.

Đây là một theme độc lập: dock của theme thay cho taskbar, không cần thêm chương trình dock nào khác. [Lively Wallpaper](https://github.com/rocksdanister/lively) làm hình nền chuyển động.

![Desktop khi dùng theme: thanh trên và các bảng ở bên phải, dock ở dưới](docs/images/desktop-dark.jpg)

## Mục lục

- [Xem qua các tính năng](#xem-qua-các-tính-năng)
- [Có gì trong bộ này](#có-gì-trong-bộ-này)
- [Chuẩn bị](#chuẩn-bị)
- [Cài từng bước](#cài-từng-bước)
- [Cài bằng Claude Code](#cài-bằng-claude-code)
- [Các tùy chọn khi cài](#các-tùy-chọn-khi-cài)
- [Sử dụng](#sử-dụng)
- [Tùy chỉnh](#tùy-chỉnh)
- [Cập nhật, chuyển chỗ, gỡ](#cập-nhật-chuyển-chỗ-gỡ)
- [Xử lý sự cố](#xử-lý-sự-cố)
- [Bộ cài thay đổi gì trên máy](#bộ-cài-thay-đổi-gì-trên-máy)
- [Quyền riêng tư](#quyền-riêng-tư)
- [Cấu trúc thư mục](#cấu-trúc-thư-mục)
- [Ghi công và giấy phép](#ghi-công-và-giấy-phép)

## Xem qua các tính năng

Mọi ảnh dưới đây dùng dữ liệu mẫu.

### Desktop, bản tối và bản sáng

![Theme ở bản sáng](docs/images/desktop-light.jpg)

Bấm một nút là hình nền, dock, thanh trên và các bảng cùng đổi.

### Dock

![Dock trên hình nền tối, hình nền sáng, cửa sổ trắng và với hai màu tự chọn](docs/images/dock.jpg)

Mặc định dock trong suốt. Chữ tự đổi đậm hoặc sáng theo nền phía sau: hình nền tối, hình nền sáng hay cửa sổ trắng (ba hàng đầu). Bạn cũng có thể chọn màu và độ đậm cho dock (hai hàng cuối). Dock thay cho taskbar và tự nhường chỗ cho cửa sổ: đưa chuột xuống mép dưới để hiện dock. Icon ghim không đủ chỗ sẽ nằm sau nút **⋯**.

![Icon có viền mảnh và icon không viền](docs/images/icon-edge.jpg)

Viền mảnh giúp icon sáng không chìm vào nền sáng, icon tối không chìm vào nền tối. Hàng trên có viền, hàng dưới không: bật tắt bằng một nút.

### Thông báo, lịch, cài đặt nhanh

![Một thông báo, lịch tháng và cài đặt nhanh](docs/images/islands.jpg)

Thông báo mở ra như một đảo nhỏ ở mép trên. Bấm đồng hồ để xem lịch cả tháng, bấm biểu tượng mạng hoặc âm thanh để mở cài đặt nhanh.

### Thanh trên

![5 chương trình dùng nhiều bộ nhớ đồ họa nhất](docs/images/top5.jpg)

Các nút mở nhanh và thông số máy. Bấm GPU, VRAM, CPU hoặc RAM để xem 5 chương trình dùng nhiều nhất.

### Các bảng trên desktop

![Thanh trên và các bảng, bản tối và bản sáng](docs/images/panels.jpg)

Thời tiết, dự án nghiên cứu, các phiên Claude Code mới nhất và Sticky Notes. Bảng nào không có gì để hiện thì tự ẩn.

### Bảng nghiên cứu

![Chi tiết một dự án nghiên cứu mở bên cạnh bảng](docs/images/research.jpg)

Khi dự án có code đang chạy, bảng cho biết đã chạy bao lâu, được bao nhiêu phần trăm, chạy để làm gì và sẽ thu được gì. Bấm vào dự án để xem các việc, kết quả và điều chờ bạn quyết định.

### Cửa sổ "Chỉnh sửa giao diện"

![Cửa sổ Chỉnh sửa giao diện](docs/images/chooser.jpg)

Hình nền, bản tối hoặc sáng, động hoặc tĩnh, font chữ, màu dock, viền icon và đường về Windows mặc định, tất cả ở một chỗ.

### Hình nền

![15 bộ hình nền: nửa trái bản tối, nửa phải bản sáng](docs/images/wallpapers.jpg)

## Có gì trong bộ này

| Phần | Nội dung |
|---|---|
| **Thanh trên** | Ở góc trên bên phải: một hàng nút nhanh (chụp màn hình, terminal, thư mục Tải xuống, Task Manager, máy tính, mạng, âm thanh, nguồn) và một hàng số liệu GPU, VRAM, CPU, RAM, tốc độ mạng và ổ đĩa. Thanh nằm trên hình nền như các bảng, cửa sổ mở lên sẽ che nó |
| **5 chương trình tốn nhất** | Bấm vào số GPU, VRAM, CPU hoặc RAM để xem 5 chương trình dùng nhiều nhất |
| **Dock** | Hiện desktop, các ứng dụng, nút "Chỉnh sửa giao diện", trình phát nhạc (ảnh bìa, tên bài, nút lùi, phát/dừng, tiến; khi chỉnh âm lượng cũng hiện ở đó), thời tiết, mạng, âm thanh, pin, ngày và giờ. Dock trong suốt hoặc có màu bạn chọn: nhìn thấy hình nền phía sau, còn cửa sổ phía sau được làm mờ nhẹ, chữ tự đổi đen hoặc trắng cho dễ đọc. Viền mảnh quanh từng icon giúp icon nổi rõ trên mọi nền. Bấm đồng hồ để mở lịch cả tháng. Dock thay cho taskbar và tự nhường chỗ cho cửa sổ |
| **Thông báo** | Đảo thông báo ở giữa mép trên: một giọt nhỏ nở ra thành thông báo rồi tự thu lại sau vài giây. Bấm vào để mở ứng dụng, bấm X để bỏ. Đảo thay khung thông báo của Windows nên không có ô trả lời nhanh; báo thức, lời nhắc và cuộc gọi vẫn dùng khung của Windows để có đủ nút |
| **Thời tiết** | 24 giờ tới và các ngày tiếp theo ở nơi bạn chọn |
| **Bảng nghiên cứu** | Với từng dự án: giai đoạn, kết quả mới nhất, bước tiếp theo và việc chờ bạn quyết định. Khi dự án có code đang chạy (Python, R, Julia, MATLAB và một số khác), bảng hiện tên script, đã chạy bao lâu, được bao nhiêu phần trăm, chạy để làm gì và sẽ thu được gì. Nghiên cứu đã hoàn thành nằm bên dưới. Xem [docs/research-panel.md](docs/research-panel.md) (tiếng Anh) |
| **Bảng Claude Code** | 5 phiên gần nhất của Claude Desktop (tab Code) kèm tiến độ. Bấm để mở phiên |
| **Ghi chú** | 3 ghi chú mới nhất trong Sticky Notes của Windows |
| **Hình nền** | 15 bộ, chọn trong một cửa sổ mở từ dock. Cửa sổ này cũng đổi qua lại giữa theme và Windows mặc định |

Bảng nào không có gì để hiện thì tự ẩn. Khi bạn cắm thêm màn hình, màn hình đó cũng có đủ thanh, các bảng và hình nền.

<details>
<summary><b>Danh sách 15 bộ hình nền</b></summary>

| Tên dùng trong lệnh | Tên trên màn hình | Nội dung |
|---|---|---|
| `Attention` | Mạng chú ý | Mô hình ngôn ngữ đoán từ tiếp theo |
| `Bits` | Dòng bit | Sóng ánh sáng chạy qua các bit |
| `Boundary` | Phân lớp | Mô hình học dần ranh giới giữa hai nhóm điểm |
| `Circuit` | Mạch điện tử | Vi xử lý và dữ liệu chạy trên mạch |
| `Code` | Dòng code | Trình soạn thảo tự viết thuật toán |
| `Commits` | Nhánh Git | Các nhánh tách ra rồi nhập lại |
| `Convolution` | Mạng CNN | Mạng CNN đọc chữ số viết tay qua từng lớp |
| `Descent` | Gradient descent | Các viên bi lăn xuống điểm thấp nhất |
| `Diffusion` | Khuếch tán | Từ nhiễu thành hình |
| `Embedding` | Không gian từ | Các cụm từ gần nghĩa trong không gian 3D |
| `Fourier` | Vòng Fourier | Các vòng tròn quay vẽ ra ký hiệu toán |
| `Network` | Mạng toàn cầu | Quả cầu lưới truyền dữ liệu |
| `Neural` | Mạng nơ-ron | Tín hiệu truyền qua từng lớp |
| `Pathfinder` | Tìm đường | Thuật toán A* trong mê cung |
| `Sorting` | Sắp xếp | Các thuật toán sắp xếp trên vòng tròn |

</details>

## Chuẩn bị

| Cần có | Ghi chú |
|---|---|
| Windows 11 64-bit | Làm và dùng trên bản Insider (build 26300) |
| Mạng, khoảng 145 MB, một lần | Dock được dựng ngay trên máy bạn bằng [Rust](https://www.rust-lang.org). Bộ cài có thể tải Rust vào thư mục của theme, không cài gì vào Windows. Đã có `cargo` thì không cần tải |
| [Lively Wallpaper](https://github.com/rocksdanister/lively) **2.2.1** | Từ winget hoặc GitHub, **không dùng bản Microsoft Store**. Lively cũng có sẵn các file WebView2 mà các bảng cần |
| Windows PowerShell 5.1 và .NET Framework 4.8 | Có sẵn trong Windows 11 |
| Không bắt buộc: Git, Claude Desktop, Microsoft Sticky Notes, Microsoft Edge | Git để tải và cập nhật; Claude và Sticky Notes cho hai bảng tương ứng; Edge để vẽ ảnh tĩnh khớp từng màn hình |

- Không cần quyền quản trị, trừ khi bộ cài của Lively hỏi.
- Repo không kèm file `.exe`. Dock được dựng trên máy bạn từ `shell/` (Rust), bốn chương trình nhỏ từ `widgets/` và `programs/` bằng trình biên dịch C# có sẵn của Windows.
- Chương trình khác đang thay taskbar (Seelen UI, Smooth…) phải được đóng trước, và không khởi động cùng Windows.
- Hình nền động dùng thêm bộ nhớ: trên máy làm theme, với hai màn hình là khoảng 575 MB VRAM và 280 MB RAM. Hình tĩnh không tốn thêm.

## Cài từng bước

### Bước 1. Đặt theme vào một chỗ cố định

Theme chạy thẳng từ thư mục của nó, nên đừng để trong thư mục Tải xuống. Mở **PowerShell** (menu Start, gõ `powershell`) rồi chạy lần lượt từng dòng. Bạn có thể dùng thư mục khác thay cho `C:\Themes`.

```powershell
mkdir C:\Themes
```

```powershell
cd C:\Themes
```

```powershell
git clone https://github.com/AnhVH-FPT/AnhVH-Win11-Theme.git
```

```powershell
cd AnhVH-Win11-Theme
```

Không có Git? Trên trang GitHub, chọn **Code → Download ZIP**, giải nén vào `C:\Themes\AnhVH-Win11-Theme`, rồi chạy dòng cuối từ `C:\Themes`.

### Bước 2. Cài Lively Wallpaper

Đã có thì bỏ qua.

```powershell
winget install --id rocksdanister.LivelyWallpaper -e
```

### Bước 3. Mở Lively một lần

Mở **Lively Wallpaper** từ menu Start, làm xong các bước chào mừng và để bật tùy chọn khởi động cùng Windows. Sau đó bộ cài để theme mở Lively, nhờ vậy hình nền động được vẽ bằng card đồ họa tích hợp trong CPU, nếu máy có. Trên một laptop có card NVIDIA, hình nền chỉ còn dùng khoảng 50 MB VRAM thay vì 260 MB. Nếu bạn tự mở Lively từ menu Start, nó dùng card do Windows chọn.

### Bước 4. Kiểm tra máy

Lệnh này không thay đổi gì. Nó liệt kê những gì đã có (`[ok]`) và còn thiếu (`[missing]`, kèm cách xử lý).

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -Check
```

Trước lần cài đầu, các dòng sau thường là `[missing]`: *Rust, to build the dock*, *small programs built*, *dock installed*, *starts after signing in*. Bộ cài sẽ lo các phần này.

### Bước 5. Cài

Ghi nơi bạn ở. Tên này được tra một lần để lấy thời tiết.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -GetRust -City "Đà Nẵng"
```

`-GetRust` tải Rust (khoảng 145 MB) nếu máy chưa có. Lần đầu mất vài phút, chủ yếu để dựng dock; sau đó dock thay chỗ taskbar và hình nền đổi. Cuối cùng bạn thấy lại danh sách như ở bước 4, lúc này đều là `[ok]`.

Khi đã có Rust, bạn cũng có thể bấm đúp `install.cmd` để cài với lựa chọn mặc định (thời tiết Hà Nội, hình nền Descent, bản tối).

### Bước 6. Phần thêm, không bắt buộc

Xếp icon desktop lên cao để không bị dock che (lệnh này tắt "Auto arrange icons"):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -Icons
```

Đặt hình Descent cho màn hình khóa:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -LockScreen
```

Bạn có thể chạy `install.ps1` bao nhiêu lần cũng được. Hình nền, nơi xem thời tiết và bản lưu đầu tiên vẫn được giữ.

## Cài bằng Claude Code

Làm bước 1 ở trên, rồi mở Claude Code trong thư mục đó:

```powershell
claude
```

Nói với Claude điều bạn muốn, ví dụ:

> Cài theme này cho tôi, thời tiết ở Đà Nẵng, hình nền CNN bản động, nền tối.

Claude đọc [CLAUDE.md](CLAUDE.md) để biết cách kiểm tra máy, hỏi bạn trước khi cài thêm phần mềm, cài theme và kiểm tra lại. Sau này bạn có thể nhờ những việc như:

- "Đổi sang hình nền Fourier, bản tĩnh"
- "Một màn hình không có hình nền, sửa giúp tôi"
- "Làm hình nền CNN chạy chậm hơn"
- "Gỡ theme và trả lại như cũ"

> **Ứng dụng Claude trên máy tính (tab Code):** hãy chạy lệnh cài trong **bảng Terminal** của ứng dụng hoặc trong cửa sổ PowerShell của bạn. Lệnh Claude chạy ngầm trong ứng dụng có thể ghi vào một bản sao riêng của registry, nên Windows không thấy thay đổi.

## Các tùy chọn khi cài

| Tùy chọn | Tác dụng |
|---|---|
| `-Check` | Chỉ báo máy đang có gì, thiếu gì |
| `-InstallApps` | Cài Lively bằng winget nếu thiếu. Dùng tùy chọn này là chấp nhận điều khoản giấy phép của Lively |
| `-GetRust` | Tải Rust vào `state\rust` nếu thiếu, để dựng dock |
| `-City "Huế"` | Nơi xem thời tiết. Mặc định: Hà Nội |
| `-Wallpaper Neural` | Hình nền ban đầu. Mặc định: `Descent` |
| `-Kind still` | Hình tĩnh. Mặc định: `moving` (động) |
| `-Mode light` | Bản sáng. Mặc định: `dark` |
| `-Icons` | Xếp icon desktop lên phía trên dock và hiện tên icon cùng danh sách trong File Explorer bằng font của theme |
| `-LockScreen` | Đặt hình Descent cho màn hình khóa |
| `-NoAutostart` | Không tạo tác vụ chạy sau khi đăng nhập |

Dùng nhiều tùy chọn cùng lúc:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -InstallApps -GetRust -City "Cần Thơ" -Wallpaper Convolution -Icons
```

## Sử dụng

### Dùng cửa sổ "Chỉnh sửa giao diện"

Bấm **nút bảng màu** trên dock để mở. Bấm vào một hình nền để dùng. Các hàng phía trên hình nền ([xem ảnh](docs/images/chooser.jpg)):

| Nút | Tác dụng |
|---|---|
| **Icon**: Bật / Tắt | Hiện hoặc ẩn icon trên desktop, dock giữ nguyên. Khi hiện lại, icon về đúng chỗ cũ |
| **Hiệu ứng**: Bật / Tắt | Tắt thì đóng thanh trên, các bảng, hình nền động và nút bảng màu để nhường máy cho game. Dock vẫn còn |
| **Động / Tĩnh** | Hình nền động hoặc tĩnh. Nên chọn Tĩnh khi card đồ họa đang chạy việc nặng |
| **Tối / Sáng** | Bản tối hoặc sáng |
| **Theme**: Theme / Windows | Dùng theme, hoặc về Windows mặc định: taskbar gốc, nền sáng, không có bảng nào. Chọn Theme để quay lại, mọi thứ trở về như trước |
| **Font**, **Cỡ chữ** | Font của icon desktop, File Explorer, các bảng và dock; cỡ chữ riêng cho icon và cho File Explorer |
| **Màu dock** | "Trong suốt", một trong bảy màu có sẵn, hoặc "Màu khác…" |
| **Độ đậm** | Màu dock đậm bao nhiêu, từ 10 đến 100% |
| **Viền icon**: Bật / Tắt | Bật hoặc tắt viền mảnh quanh icon trên dock |

Đóng bằng nút **✕**, phím **Esc** hoặc bấm ra ngoài.

Khi tắt hiệu ứng hoặc đang dùng Windows mặc định, nút bảng màu không còn trên dock. Hãy mở `programs\chooser\theme-chooser.exe` (có thể ghim vào Start), hoặc chạy một trong hai lệnh:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\effects.ps1 -On
```

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\look.ps1 theme
```

### Hằng ngày

| Muốn | Làm |
|---|---|
| Hiện dock khi đang mở cửa sổ toàn màn hình | Rê chuột xuống mép dưới |
| Chỉnh riêng dock | Bấm chuột phải vào chỗ trống trên dock rồi mở cài đặt |
| Mở lịch | Bấm đồng hồ trên dock |
| Xem cái gì làm máy chậm | Bấm vào số GPU, VRAM, CPU hoặc RAM |
| Viết ghi chú | Bấm **+** trong bảng ghi chú. Bấm vào ghi chú để mở trong Sticky Notes |
| Xem chi tiết một nghiên cứu | Bấm vào nghiên cứu đó, một bảng mở ra bên cạnh |

### Dùng lệnh

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\switch.ps1 -Set Fourier -Kind still
```

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\switch.ps1 -Mode light
```

## Tùy chỉnh

| Muốn đổi | Sửa ở đâu | Sau đó chạy |
|---|---|---|
| Nơi xem thời tiết | `install.ps1 -City "..."`, hoặc `town` trong `config.json` | `install.ps1` |
| Tự đổi tối/sáng theo giờ | `"byClock": true`, `dayStarts`, `nightStarts` trong `config.json` | `install.ps1` |
| Màu sắc | `widgets/colours/dark.css`, `light.css` cho thanh và các bảng; dock: chọn ở hàng "Màu dock" trong "Chỉnh sửa giao diện", đổi ngay, không cần cài lại | `install.ps1` |
| Nút và hình dáng thanh trên | `widgets/bar/bar.js`, `bar.css` | `install.ps1` |
| Các mục trên dock, cỡ dock | Cài đặt của dock | không cần |
| Chương trình của dock | `shell/` (Rust) | `install.ps1` |
| Cỡ và khoảng cách icon desktop | `tools\icons.ps1 -Size 32 -Space 74 -Rows 80` (khoảng cách ngang và dọc cho mỗi icon) | |
| Font chữ | Trong "Chỉnh sửa giao diện": hàng "Font" (7 font) đổi cùng lúc icon desktop, File Explorer, các bảng và dock. Hàng "Cỡ chữ" chỉnh cỡ cho icon và File Explorer; các bảng và dock giữ cỡ cố định. Hoặc `tools\icon-font.ps1 -Font "Cascadia Code" -Size 9 -Files 11`; `-Undo` để trả lại | |
| Dự án trong bảng nghiên cứu | [docs/research-panel.md](docs/research-panel.md) | không cần, bảng tự đọc file |

**Sửa hoặc thêm hình nền** (cần [Node.js](https://nodejs.org)): mọi cảnh nằm trong `wallpapers/src/scenes.js`. Sửa xong, chạy `node wallpapers/src/build.js` rồi chọn lại hình nền. Ở cảnh `convolution` và `descent`, tăng số `SLOW` thì hình chạy chậm hơn. Bộ mới cần hai thư mục `wallpapers/moving/<Tên> dark` và `<Tên> light`, mỗi thư mục có `thumbnail.jpg`, cùng hai ảnh `.jpg` trùng tên trong `wallpapers/still`.

## Cập nhật, chuyển chỗ, gỡ

**Cập nhật.** Trong thư mục của theme:

```powershell
git pull
```

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1
```

**Gỡ.** Lệnh này trả lại cài đặt như trước lần cài đầu tiên:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File uninstall.ps1
```

Gỡ xong mới xóa thư mục. Lưu ý:

- Lively không bị gỡ, và lại tự khởi động cùng Windows nếu trước đó đã như vậy.
- Cài đặt của dock và những file bạn để trên kệ của dock vẫn nằm trong `%LOCALAPPDATA%\AnhVH Theme`. Không cần nữa thì bạn tự xóa thư mục đó.
- Hình nền cũ chỉ trở lại nếu file ảnh còn ở chỗ cũ.

**Chuyển thư mục.** Gỡ theme, chuyển thư mục, rồi cài lại.

## Xử lý sự cố

Bắt đầu bằng `install.ps1 -Check`, sau đó xem các file log trong `state\`. Các script trong `tools\` chạy theo dạng: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\<tên>.ps1`.

| Hiện tượng | Cách xử lý |
|---|---|
| "running scripts is disabled" | Dùng đủ lệnh có `-ExecutionPolicy Bypass`, hoặc bấm đúp `install.cmd` |
| "Rust is needed to build the dock" | Chạy lại lệnh, thêm `-GetRust` |
| "the dock could not be built" | Xem cuối file `state\dock-build.log`. Thường do mạng bị ngắt: chạy lại |
| "Another dock is running" | Đóng Seelen UI hoặc Smooth và tắt việc khởi động cùng Windows của nó |
| Đổi hình nền không được | Xem `state\switch.log`. Mở Lively rồi thử lại |
| Một màn hình không có hình nền | Sau khi cắm, chờ khoảng 15 giây, rồi chạy `tools\switch.ps1 -Mode check` |
| Mất thanh trên hoặc các bảng | Chạy `tools\switch.ps1`. Log nằm ở `state\widgets.log` |
| Nút "Chỉnh sửa giao diện" không mở gì | Thư mục đã bị chuyển chỗ, hoặc phần mềm diệt virus chặn `theme-chooser.exe`. Chạy lại `install.ps1` |
| Dock biến mất, taskbar gốc của Windows hiện ra | Đang chọn Windows mặc định, hoặc dock đã bị đóng. Chạy `tools\look.ps1 theme` |
| Không thấy nút bảng màu trên dock | Có thể bạn đã chọn "Tắt nút này". Chạy lại `install.ps1` |
| Icon desktop nằm sau dock | Chạy `tools\icons.ps1`. Hoàn tác bằng `tools\icons.ps1 -Undo` |
| Thời tiết không hiện | Máy cần kết nối được tới `api.open-meteo.com` |
| Thiếu một bảng | Bảng đó không có gì để hiện: không có phiên Claude Desktop, không có ghi chú, hoặc không có dự án nào có lộ trình |

## Bộ cài thay đổi gì trên máy

| Nơi | Thay đổi |
|---|---|
| `%LOCALAPPDATA%\Programs\AnhVH Theme` | Chương trình của dock, kèm lối tắt trong menu Start |
| `%LOCALAPPDATA%\AnhVH Theme` | Cài đặt và danh sách của dock |
| Thư viện của Lively | Bản sao của những hình nền bạn chọn, tên `cs-*` |
| Registry của người dùng | Taskbar tối/sáng (`SystemUsesLightTheme`) và hình nền Windows |
| Task Scheduler | Tác vụ `AnhVH-Win11-Theme`, chạy sau khi đăng nhập và mở khóa |
| Chỉ khi dùng `-Icons` hoặc `-LockScreen` | Cách xếp icon desktop, hình màn hình khóa |

## Quyền riêng tư

- Theme không gửi gì về bạn đi đâu, trừ phần thời tiết: tọa độ nơi bạn chọn được gửi tới [Open-Meteo](https://open-meteo.com), và `-City` gửi tên nơi đó một lần để tra tọa độ.
- Bảng Claude Code đọc danh sách và nhật ký phiên trên máy này. Tên phiên, thư mục, trạng thái và các bước được ghi vào một file trong `state\figures`.
- Bảng ghi chú chỉ đọc dữ liệu của Sticky Notes. Phần đầu của 3 ghi chú mới nhất được ghi vào cùng thư mục đó.
- Bảng nghiên cứu chỉ đọc file trong dự án của bạn. Để biết code nào đang chạy, bảng xem danh sách chương trình của Windows: tên, dòng lệnh, thư mục và giờ bắt đầu. Mục đích của việc đang chạy lấy từ file của dự án, hoặc từ lời mô tả khi Claude Code khởi chạy nó, trong nhật ký phiên. Không gửi gì đi đâu.
- Cài đặt của Claude Code không bị thay đổi.

Những nội dung này hiện ngay trên desktop. Hãy lưu ý khi bạn chia sẻ màn hình.

## Cấu trúc thư mục

```
install.ps1, uninstall.ps1    cài và gỡ (file .cmd để bấm đúp)
config.json                   nơi xem thời tiết, đổi tối/sáng theo giờ
CLAUDE.md                     hướng dẫn cho Claude Code
docs/research-panel.md        các file mà bảng nghiên cứu đọc
shell/                        dock (Rust, GPL-3; xem shell/CHANGES.md)
widgets/bar, desktop          thanh trên, các bảng
widgets/colours               màu của chúng, tối và sáng
wallpapers/moving, still      hình động (HTML) và hình tĩnh 4K
wallpapers/src                mã nguồn hình nền
tools/switch.ps1              đổi hình nền, tối/sáng
tools/effects.ps1             tắt và bật hiệu ứng
tools/look.ps1                dùng theme hoặc về Windows mặc định
tools/dock.ps1                dựng dock và ghi cài đặt của dock
programs/                     mã nguồn các chương trình nhỏ: chooser, button, panel, lively
state/                        tạo trên máy bạn: bản lưu, lựa chọn, log (không đưa lên Git)
```

## Ghi công và giấy phép

Dock được làm từ [Smooth](https://github.com/SmoothShell/Smooth) 0.6.0 của nhóm Smooth; những chỗ đã sửa được ghi trong [shell/CHANGES.md](shell/CHANGES.md). Hình nền động chạy bằng [Lively Wallpaper](https://github.com/rocksdanister/lively), thời tiết lấy từ [Open-Meteo](https://open-meteo.com). Đây là dự án cá nhân, không thuộc về các dự án trên, Microsoft hay Anthropic: gặp lỗi thì báo ở đây, đừng báo cho họ.

**Hai giấy phép:** toàn bộ thư mục `shell/` theo [GNU General Public License 3.0](shell/LICENSE), giống Smooth. Phần còn lại theo [giấy phép MIT](LICENSE). Lively Wallpaper có giấy phép riêng và không nằm trong repo này.
