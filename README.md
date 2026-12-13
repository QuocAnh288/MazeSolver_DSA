# Giải mê cung bằng BFS và DFS

Tiểu luận môn Cấu trúc dữ liệu và giải thuật

**Nhóm thực hiện: Nhóm G** 
- **Võ Quốc Anh – 31251021285**
- **Lê Hoàng Phúc – 31231026618**
- **Nguyễn Quang Huy – 31251022333**
- **Trần Thanh Trúc - 31251021088**


## Giới thiệu
Chương trình console giải mê cung trên lưới 2D (di chuyển 4 hướng: lên, xuống, trái, phải) bằng ba cách cài đặt, đồng thời sinh mê cung, vẽ trực quan, kiểm thử và đo hiệu năng để so sánh các thuật toán.

## Yêu cầu môi trường
- .NET SDK 8.0 trở lên: https://dotnet.microsoft.com/download
- Terminal hỗ trợ màu và Unicode (Windows Terminal, hoặc terminal của Visual Studio / VS Code).

## Cách chạy
```
git clone https://github.com/QuocAnh288/MazeSolver_DSA.git
cd MazeSolver_DSA/ConsoleApp1
dotnet run
```
Hoặc mở file `MazeSolver.slnx` bằng Visual Studio và nhấn **Ctrl + F5**.

## Tính năng

### 1. Ba thuật toán giải mê cung
| Thuật toán | Cấu trúc dữ liệu | Đặc điểm |
|---|---|---|
| **BFS** | Queue | Luôn cho đường đi ngắn nhất. Đánh dấu ô đã thăm ngay khi đưa vào hàng đợi. |
| **DFS-Stack** | Stack (lặp) | Không đảm bảo ngắn nhất. Đánh dấu ngay khi đẩy vào Stack để không đưa một ô vào nhiều lần. |
| **DFS-Rec** | Đệ quy | Chạy trong thread có stack 64 MB để giảm nguy cơ tràn stack; chỉ nên dùng cho mê cung cỡ vừa. |

Cả ba dùng mảng `parent` để truy vết đường đi từ đích về điểm xuất phát. Mỗi lần giải trả về:
- **Tìm thấy**: có đường đi hay không.
- **Số bước**: độ dài đường đi (`-` nếu không có).
- **Ô đã duyệt**: số ô đã được xử lý.
- **Frontier tối đa**: kích thước lớn nhất của Queue/Stack (với DFS đệ quy là độ sâu lớn nhất).
- **Thời gian chạy** (ms), đường đi và tập các ô đã thăm (dùng để tô màu).

### 2. Sinh mê cung
- **Mê cung hoàn hảo**: chỉ có đúng một đường đi giữa hai ô bất kỳ, sinh bằng DFS backtracker. Kích thước hàng và cột phải là số lẻ, tối thiểu 3.
- **Mê cung ngẫu nhiên**: mỗi ô là tường với xác suất `p` (0 đến 1), có nhiều đường đi. Ô góc đầu và góc cuối luôn là đường đi.
- **Lưới trống**: toàn bộ là đường đi.
- Mọi bộ sinh đều nhận `seed` nên kết quả có thể tái lập; các demo trực quan dùng seed mới mỗi lần chạy.

### 3. Trực quan hóa trên console
- Vẽ **hai mê cung cạnh nhau**: BFS (bên trái) và DFS dùng Stack (bên phải).
- Chú thích màu: tường (xám), đường đi (xanh lá), ô đã duyệt (xanh lơ nhạt), `S` xuất phát (nền vàng), `E` đích (nền đỏ).
- Bảng thống kê so sánh hai thuật toán và nhận xét tự động (ví dụ DFS dài hơn BFS bao nhiêu bước, gấp mấy lần).

### 4. Kiểm thử tích hợp
12 test case chạy ngay trong chương trình, in `PASS` / `FAIL` từng test và tổng kết `x/12`. Xem chi tiết ở mục Kiểm thử bên dưới.

### 5. Đo so sánh hiệu năng (benchmark)
- Kích thước: 101×101, 301×301, 501×501.
- Ba loại mê cung cho mỗi kích thước: mê cung hoàn hảo, ngẫu nhiên 25% tường (đảm bảo có đường đi), lưới trống.
- Phương pháp: chạy khởi động (warm-up) 10 lần, tự điều chỉnh số lần lặp để mỗi batch kéo dài khoảng 25 ms, đo 20 batch, dọn rác (GC) trước mỗi batch, luân phiên thứ tự thuật toán giữa các batch để giảm sai lệch.
- Thống kê báo cáo: **Median, Average, SD** (độ lệch chuẩn), cùng **IQR, Min, Max** ở dòng chú thích bên dưới.
- Có bước kiểm tra tính nhất quán kết quả, nếu lệch sẽ in cảnh báo màu đỏ.
- DFS đệ quy chỉ được đo với n ≤ 301, và thời gian của nó bao gồm chi phí tạo thread.

### 6. Giải mê cung từ tệp văn bản
- Đọc mê cung từ tệp `.txt`, chấp nhận đường dẫn có dấu ngoặc kép (dán từ "Copy as path" của Windows).
- Các dòng có độ dài khác nhau được tự bù bằng tường.
- Chạy BFS và DFS-Stack, vẽ cạnh nhau nếu mê cung không quá lớn (tối đa 40 hàng × 48 cột), nếu lớn hơn chỉ hiển thị số liệu.
- Báo lỗi rõ ràng khi: không tìm thấy tệp, hoặc tệp thiếu ô `S` hoặc `E`.

Định dạng tệp: `#` tường, `.` đường đi, `S` bắt đầu, `E` đích, `X` bắt đầu trùng đích.

Ví dụ `samples/maze1.txt`:
```
##########
#S...#...#
#.##.#.#.#
#.#..#.#.#
#.#.##.#.#
#......#E#
##########
```
Kết quả mong đợi: BFS tìm được đường đi **19 bước**. Tệp `samples/maze2.txt` là mê cung không có đường đi, chương trình báo "Không có đường đi từ S đến E".

## Menu chương trình
| Phím | Chức năng |
|---|---|
| 1 | Chạy kiểm thử (12 test case) |
| 2 | Demo: mê cung nhiều đường đi (13×25, tự tìm mê cung mà DFS dài hơn BFS ít nhất 8 bước) |
| 3 | Demo: mê cung hoàn hảo 13×25 (chỉ một đường đi) |
| 4 | Đo so sánh BFS / DFS trên mê cung lớn (chạy lâu, có thể vài phút) |
| 5 | Giải mê cung từ tệp văn bản |
| 6 | Chạy tất cả (1 → 4) |
| 0 | Thoát |

Nếu chạy trên môi trường không có bàn phím (ví dụ trình biên dịch online), chương trình tự chạy tất cả các chức năng 1 → 4 rồi dừng.

## Kiểm thử
Chọn phím `1`. Mỗi test chạy cả BFS, DFS lặp và DFS đệ quy, kiểm tra: kết quả tìm thấy, số bước (của BFS), đường đi hợp lệ (đúng đầu cuối, đi từng ô kề, không xuyên tường) và độ dài DFS không ngắn hơn BFS.

| # | Test case | Kết quả mong đợi |
|---|---|---|
| 1 | Hành lang thẳng `S.E` | Có đường, 2 bước |
| 2 | Hai ô sát nhau `SE` | Có đường, 1 bước |
| 3 | Bắt đầu trùng đích | Có đường, 0 bước |
| 4 | Tường chặn giữa `S#E` | Không có đường |
| 5 | Đích bị tường bao kín | Không có đường |
| 6 | Lưới nhỏ nhiều đường | Có đường, 4 bước |
| 7 | Lưới trống 5x5 | Có đường, 8 bước |
| 8 | Hành lang rắn (một đường) | Có đường, 16 bước |
| 9 | Đi vòng qua vật cản | Có đường, 6 bước |
| 10 | Có nhánh cụt | Có đường, 7 bước |
| 11 | Mê cung hoàn hảo 151x151 | BFS và DFS cùng độ dài, đường hợp lệ |
| 12 | Ngẫu nhiên 200x200, tường 30% | BFS ≤ DFS, đường hợp lệ |

## Cấu trúc mã nguồn
Thư mục `ConsoleApp1/`:

| Tệp | Vai trò |
|---|---|
| `Program.cs` | Menu chính và các demo |
| `Solver.cs` | BFS, DFS lặp, DFS đệ quy |
| `SolveResult.cs` | Kết quả giải (đường đi, số bước, số ô duyệt...) |
| `MazeIO.cs` | Đọc mê cung từ văn bản |
| `Generator.cs` | Sinh mê cung hoàn hảo, ngẫu nhiên, lưới trống |
| `UI.cs` | Hiển thị màu sắc, bảng số liệu |
| `Test.cs` | 12 test case |
| `Bench.cs` | Đo so sánh hiệu năng |
| `samples/` | Mê cung mẫu để thử chức năng 5 |