# AnhVH-Win11-Theme

[English](README.md) | **Tiếng Việt**

Bộ giao diện Windows 11 cho người viết code và nghiên cứu AI: thanh trên, dock và các bảng trên desktop theo phong cách "kính xanh đêm", kèm **15 bộ hình nền động** về AI và khoa học máy tính. Mỗi bộ có bản **tối và sáng**, **động và tĩnh 4K**.

Chạy trên [Seelen UI](https://github.com/eythaann/Seelen-UI) (thanh, dock, các bảng) và [Lively Wallpaper](https://github.com/rocksdanister/lively) (hình nền động).

![15 bộ hình nền: nửa trái bản tối, nửa phải bản sáng](docs/wallpapers.jpg)

## Mục lục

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

## Có gì trong bộ này

![Thanh trên và các bảng, dùng dữ liệu mẫu](docs/panels.jpg)

| Phần | Nội dung |
|---|---|
| **Thanh trên** | Cửa sổ đang dùng và lịch. Bên phải có một hàng nút nhanh (chụp màn hình, terminal, thư mục Tải xuống, Task Manager, máy tính, mạng, âm thanh, nguồn) và một hàng số liệu: GPU, VRAM, CPU, RAM, tốc độ mạng và ổ đĩa |
| **5 chương trình tốn nhất** | Bấm vào số GPU, VRAM, CPU hoặc RAM để xem 5 chương trình dùng nhiều nhất |
| **Dock** | Trình phát nhạc, nút mở các ứng dụng không đủ chỗ, nút "Chỉnh sửa giao diện", đồng hồ và ngày tháng |
| **Thời tiết** | 24 giờ tới và các ngày tiếp theo ở nơi bạn chọn |
| **Bảng nghiên cứu** | Với từng dự án: giai đoạn, kết quả mới nhất, bước tiếp theo và việc chờ bạn quyết định. Nghiên cứu đã hoàn thành nằm bên dưới. Xem [docs/research-panel.md](docs/research-panel.md) (tiếng Anh) |
| **Bảng Claude Code** | 5 phiên gần nhất của Claude Desktop (tab Code) kèm tiến độ. Bấm để mở phiên |
| **Ghi chú** | 3 ghi chú mới nhất trong Sticky Notes của Windows |
| **Hình nền** | 15 bộ, chọn trong một cửa sổ mở từ dock |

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
| [Seelen UI](https://github.com/eythaann/Seelen-UI) **2.9.0** | Từ Microsoft Store hoặc winget. Bản khác có thể lệch giao diện |
| [Lively Wallpaper](https://github.com/rocksdanister/lively) **2.2.1** | Từ winget hoặc GitHub, **không dùng bản Microsoft Store**. Không có Lively thì chỉ dùng được hình tĩnh |
| Windows PowerShell 5.1 và .NET Framework 4.8 | Có sẵn trong Windows 11 |
| Không bắt buộc: Git, Claude Desktop, Microsoft Sticky Notes, Microsoft Edge | Git để tải và cập nhật; Claude và Sticky Notes cho hai bảng tương ứng; Edge để vẽ ảnh tĩnh khớp từng màn hình |

- Không cần quyền quản trị, trừ khi bộ cài của Lively hỏi.
- Repo không kèm file `.exe`. Ba chương trình nhỏ được biên dịch ngay trên máy bạn từ mã nguồn trong `tools/`, bằng trình biên dịch C# có sẵn của Windows.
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

### Bước 2. Cài hai ứng dụng nền

Ứng dụng nào đã có thì bỏ qua.

```powershell
winget install --id Seelen.SeelenUI -e
```

```powershell
winget install --id rocksdanister.LivelyWallpaper -e
```

### Bước 3. Mở mỗi ứng dụng một lần

1. Mở **Seelen UI** từ menu Start và làm xong các bước chào mừng.
2. Mở **Lively Wallpaper** và làm xong các bước chào mừng.
3. Trong cài đặt của cả hai, để bật tùy chọn khởi động cùng Windows.

Bộ cài cần bước này, vì hai ứng dụng chỉ tạo file cài đặt sau lần mở đầu tiên.

### Bước 4. Kiểm tra máy

Lệnh này không thay đổi gì. Nó liệt kê những gì đã có (`[ok]`) và còn thiếu (`[missing]`, kèm cách xử lý).

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -Check
```

Trước lần cài đầu, các dòng sau thường là `[missing]`: *programs built*, *theme in Seelen UI*, *starts after signing in*. Bộ cài sẽ lo các phần này.

### Bước 5. Cài

Ghi nơi bạn ở. Tên này được tra một lần để lấy thời tiết.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -City "Đà Nẵng"
```

Seelen UI sẽ đóng rồi mở lại, màn hình đổi trong khoảng một phút. Cuối cùng bạn thấy lại danh sách như ở bước 4, lúc này đều là `[ok]`.

Bạn cũng có thể bấm đúp `install.cmd` để cài với lựa chọn mặc định (thời tiết Hà Nội, hình nền Descent, bản tối).

### Bước 6. Cho phép các bảng mở file

Lần đầu, Seelen UI có thể hỏi có cho widget **Descent** mở file hoặc chạy chương trình không. Hãy đồng ý: các bảng cần quyền này để mở phiên Claude, thư mục hoặc ghi chú.

### Bước 7. Phần thêm, không bắt buộc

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
- "Dock bị mất trên màn hình thứ hai, sửa giúp tôi"
- "Làm hình nền CNN chạy chậm hơn"
- "Gỡ theme và trả lại như cũ"

> **Ứng dụng Claude trên máy tính (tab Code):** hãy chạy lệnh cài trong **bảng Terminal** của ứng dụng hoặc trong cửa sổ PowerShell của bạn. Lệnh Claude chạy ngầm trong ứng dụng có thể ghi vào một bản sao riêng của registry, nên Windows không thấy thay đổi.

## Các tùy chọn khi cài

| Tùy chọn | Tác dụng |
|---|---|
| `-Check` | Chỉ báo máy đang có gì, thiếu gì |
| `-InstallApps` | Cài Seelen UI và Lively bằng winget nếu thiếu. Dùng tùy chọn này là chấp nhận điều khoản giấy phép của hai ứng dụng |
| `-City "Huế"` | Nơi xem thời tiết. Mặc định: Hà Nội |
| `-Wallpaper Neural` | Hình nền ban đầu. Mặc định: `Descent` |
| `-Kind still` | Hình tĩnh. Mặc định: `moving` (động) |
| `-Mode light` | Bản sáng. Mặc định: `dark` |
| `-Icons` | Xếp icon desktop lên phía trên dock |
| `-LockScreen` | Đặt hình Descent cho màn hình khóa |
| `-NoAutostart` | Không tạo tác vụ chạy sau khi đăng nhập |

Dùng nhiều tùy chọn cùng lúc:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -InstallApps -City "Cần Thơ" -Wallpaper Convolution -Icons
```

Nếu Seelen UI vừa được cài lần đầu, lệnh sẽ dừng để bạn làm xong các bước chào mừng. Sau đó chạy lại đúng lệnh này.

## Sử dụng

### Cửa sổ "Chỉnh sửa giao diện"

![Cửa sổ "Chỉnh sửa giao diện"](docs/chooser.jpg)

Bấm **nút có hình trăng và mặt trời** trên dock để mở. Bấm vào một hình nền để dùng. Các nút ở hàng đầu:

| Nút | Tác dụng |
|---|---|
| **icon**: Bật / Tắt | Hiện hoặc ẩn icon trên desktop, dock giữ nguyên. Khi hiện lại, icon về đúng chỗ cũ |
| **hiệu ứng**: Bật / Tắt | Tắt thì đóng Seelen UI, hình nền động và các chương trình nhỏ để nhường máy cho game |
| **Động / Tĩnh** | Hình nền động hoặc tĩnh. Nên chọn Tĩnh khi card đồ họa đang chạy việc nặng |
| **Tối / Sáng** | Bản tối hoặc sáng |

Đóng bằng nút **✕**, phím **Esc** hoặc bấm ra ngoài.

Khi tắt hiệu ứng, dock cũng không còn. Để bật lại, mở `tools\chooser\theme-chooser.exe` rồi chọn Bật, hoặc đăng nhập lại Windows, hoặc chạy:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\effects.ps1 -On
```

### Hằng ngày

| Muốn | Làm |
|---|---|
| Hiện dock khi đang mở cửa sổ toàn màn hình | Rê chuột xuống mép dưới |
| Xem các ứng dụng không đủ chỗ trên dock | Rê vào nút **⌃**, nút này chỉ hiện khi cần |
| Đổi chỗ nút trên dock | Kéo thả |
| Mở lịch | Bấm đồng hồ trên dock |
| Đổi nhanh tối/sáng | Bấm mặt trăng hoặc mặt trời trong khối biểu tượng khay trên desktop. Màu của các ứng dụng giữ nguyên |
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
| Màu sắc | `seelen/theme/shared/dark.css`, `light.css` | `tools\theme.ps1` |
| Hình dáng dock và thanh | `seelen/theme/styles/` | `tools\theme.ps1` |
| Mục trên thanh | `seelen/toolbar.yml` | `install.ps1` |
| Cỡ dock | Cài đặt của Seelen UI, hoặc cuối file `tools/theme.ps1` | `install.ps1` |
| Cỡ icon desktop | `tools\icons.ps1 -Size 32 -Space 76` | |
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

- Cài đặt bạn tự đổi trong Seelen UI **sau khi** cài theme cũng quay về bản cũ. Danh sách ứng dụng trên dock được giữ.
- Seelen UI và Lively không bị gỡ.
- Hình nền cũ chỉ trở lại nếu file ảnh còn ở chỗ cũ.

**Chuyển thư mục.** Gỡ theme, chuyển thư mục, rồi cài lại.

## Xử lý sự cố

Bắt đầu bằng `install.ps1 -Check`, sau đó xem các file log trong `state\`. Các script trong `tools\` chạy theo dạng: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\<tên>.ps1`.

| Hiện tượng | Cách xử lý |
|---|---|
| "running scripts is disabled" | Dùng đủ lệnh có `-ExecutionPolicy Bypass`, hoặc bấm đúp `install.cmd` |
| "Seelen UI has not been set up yet" | Làm xong các bước chào mừng của Seelen UI, rồi chạy lại lệnh |
| Đổi hình nền không được | Xem `state\switch.log`. Mở Lively rồi thử lại |
| Một màn hình không có hình nền | Sau khi cắm, chờ khoảng 15 giây, rồi chạy `tools\switch.ps1 -Mode check` |
| Mất dock hoặc thanh sau khi máy ngủ | Theme tự mở lại Seelen UI sau khoảng 20 giây. Muốn làm ngay: `tools\reopen-seelen.ps1` |
| Nút "Chỉnh sửa giao diện" không mở gì | Thư mục đã bị chuyển chỗ, hoặc phần mềm diệt virus chặn `theme-chooser.exe`. Chạy lại `install.ps1` |
| Dock biến mất, taskbar gốc của Windows hiện ra | Hiệu ứng đang tắt. Chạy `tools\effects.ps1 -On` |
| Không thấy mặt trăng/mặt trời trong khay | Có thể bạn đã chọn "Tắt nút này". Chạy lại `install.ps1` |
| Icon desktop nằm sau dock | Chạy `tools\icons.ps1`. Hoàn tác bằng `tools\icons.ps1 -Undo` |
| Thời tiết không hiện | Máy cần kết nối được tới `api.open-meteo.com` |
| Thiếu một bảng | Bảng đó không có gì để hiện: không có phiên Claude Desktop, không có ghi chú, hoặc không có dự án nào có lộ trình |

## Bộ cài thay đổi gì trên máy

| Nơi | Thay đổi |
|---|---|
| `%APPDATA%\com.seelen.seelen-ui` | Thêm theme, plugin và widget tên `descent-*`, đổi `settings.json` và bố cục thanh, thêm 3 nút vào dock. File cũ được lưu trong `state\backup` |
| Thư viện của Lively | Bản sao của những hình nền bạn chọn, tên `cs-*` |
| Registry của người dùng | Taskbar tối/sáng (`SystemUsesLightTheme`) và hình nền Windows |
| Task Scheduler | Tác vụ `AnhVH-Win11-Theme`, chạy sau khi đăng nhập và mở khóa |
| Chỉ khi dùng `-Icons` hoặc `-LockScreen` | Cách xếp icon desktop, hình màn hình khóa |

## Quyền riêng tư

- Theme không gửi gì về bạn đi đâu, trừ phần thời tiết: tọa độ nơi bạn chọn được gửi tới [Open-Meteo](https://open-meteo.com), và `-City` gửi tên nơi đó một lần để tra tọa độ.
- Bảng Claude Code đọc danh sách và nhật ký phiên trên máy này. Tên phiên, thư mục, trạng thái và các bước được ghi vào một file trong thư mục dữ liệu của Seelen UI.
- Bảng ghi chú chỉ đọc dữ liệu của Sticky Notes. Phần đầu của 3 ghi chú mới nhất được ghi vào cùng thư mục đó.
- Bảng nghiên cứu chỉ đọc file trong dự án của bạn.
- Cài đặt của Claude Code không bị thay đổi.

Những nội dung này hiện ngay trên desktop. Hãy lưu ý khi bạn chia sẻ màn hình.

## Cấu trúc thư mục

```
install.ps1, uninstall.ps1    cài và gỡ (file .cmd để bấm đúp)
config.json                   nơi xem thời tiết, đổi tối/sáng theo giờ
CLAUDE.md                     hướng dẫn cho Claude Code
docs/research-panel.md        các file mà bảng nghiên cứu đọc
seelen/                       theme, plugin, widget và bố cục thanh cho Seelen UI
wallpapers/moving, still      hình động (HTML) và hình tĩnh 4K
wallpapers/src                mã nguồn hình nền
tools/switch.ps1              đổi hình nền, tối/sáng
tools/effects.ps1             tắt và bật hiệu ứng
tools/theme.ps1               đưa theme vào Seelen UI
tools/chooser, button, panel  mã nguồn của ba chương trình nhỏ
state/                        tạo trên máy bạn: bản lưu, lựa chọn, log (không đưa lên Git)
```

## Ghi công và giấy phép

Theme dựa trên [Seelen UI](https://github.com/eythaann/Seelen-UI), [Lively Wallpaper](https://github.com/rocksdanister/lively) và dữ liệu thời tiết của [Open-Meteo](https://open-meteo.com). Đây là dự án cá nhân, không thuộc về các dự án trên, Microsoft hay Anthropic.

Phát hành theo [giấy phép MIT](LICENSE). Seelen UI và Lively Wallpaper có giấy phép riêng và không nằm trong repo này.
