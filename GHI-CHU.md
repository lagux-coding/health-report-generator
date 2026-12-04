# Ghi chú bài làm — CTMEDTECH

## 1. Các tình huống dữ liệu khó mình gặp và cách xử lý

Khi đọc kỹ `lab_batch.csv` và nghĩ thêm các ca có thể xuất hiện trong tệp chấm ẩn, mình giữ đúng một nguyên tắc: tuyệt đối không tự đoán hay sửa số liệu gốc. Hồ sơ nào còn lấn cấn sẽ giữ nguyên giá trị thô trong DB và đẩy về `NeedsReview` kèm lý do rõ ràng.

- **Trùng mã khách cùng ngày (`BGT-002`):** Dòng 2 và dòng 8 đều là `BGT-002` ngày `2026-11-21`, giống nhau hết chỉ lệch mỗi `glucose` (`112` và `118 mg/dL`). Mình lưu đủ cả 2 dòng gốc vào bảng `LabRecords`, gắn lỗi `DuplicateConflict`, chuyển sang `NeedsReview` và không tính tuổi sinh học. Nếu trong tệp ẩn gặp 2 dòng cùng mã, cùng ngày mà giống hệt 100%, mình cũng chọn đưa về `NeedsReview` luôn — hơi cẩn trọng một chút nhưng thà hỏi lại còn hơn tự ý gộp hay chọn bừa 1 dòng. Trên màn hình danh sách mình gom thành 1 dòng cho gọn và ghi rõ các số dòng bị trùng.
- **Cùng mã khách nhưng khác ngày lấy mẫu:** Đề ghi mỗi dòng là một lần xét nghiệm, nên khác ngày thì mình xử lý độc lập từng lần (URL xem báo cáo truyền kèm `?sampleDate=`). Tuy nhiên nếu cùng mã khách ở hai ngày khác nhau mà lại lệch `full_name`, `dob` hoặc `sex`, hệ thống vẫn đưa về `NeedsReview` để tránh trường hợp gán nhầm mã giữa hai người.
- **Giá trị không phải số (`BGT-005` có `crp = "<0.2"`):** Mình giữ nguyên chuỗi `"<0.2"`, xếp vào `NeedsReview` chứ không tự cắt dấu `<` hay thay bằng `0.2`, vì làm vậy vừa sai nguyên tắc không sửa dữ liệu vừa làm lệch phép tính `ln(crp / 10)`.
- **Thiếu dữ liệu bắt buộc (`BGT-006` trống `rdw_pct`):** Chỉ những trường bị bỏ trống (như `rdw_pct`, `client_code`, `dob`, `sample_date`, hoặc cột đơn vị `*_unit` khi giá trị số đã có) mới xếp vào `MissingData` và liệt kê đúng tên trường thiếu. Riêng trường hợp thiếu `client_code`, mình cho phép `ClientId` trong DB nhận `null` để vẫn lưu được dòng lỗi thay vì crash hay gán đại vào khách khác.
- **Đơn vị lạ và giá trị ngoài miền (`BGT-007`):** Nếu có đơn vị nhưng không nằm trong bảng quy đổi của đề (hoặc bị đổi đơn vị rồi nằm ngoài miền hợp lý, như `BGT-007` có `glucose = 52 mmol/L`), mình đưa về `NeedsReview` và không tính tuổi sinh học. Kiểm tra miền hợp lý trước khi tính rất quan trọng, vì nếu để `glucose = 52` chạy thẳng vào công thức thì `M` tiệm cận `1`, `ln(1 - M)` bị tràn ra `Infinity`.
- **Một dòng dính nhiều lỗi cùng lúc:** Nếu một dòng vừa thiếu trường vừa có chỉ số sai miền hoặc sai đơn vị, mình ưu tiên xếp vào `NeedsReview` (vì dù điền bù trường thiếu cũng chưa in được) và vẫn lưu đủ cả hai lý do.
- **Chuẩn hóa đơn vị & làm tròn hiển thị:** Khi đọc đơn vị, mình trim khoảng trắng, không phân biệt hoa/thường và quy đổi cả `\u00B5` lẫn `\u03BC` về `umol/L`. Ngoài ra, mình giữ nguyên số thực trong suốt lúc tính rồi mới làm tròn khi hiển thị. Vì vậy ở `BGT-004`, tuổi sinh học là `86,4` (`86,36...`), tuổi theo năm sinh là `71,43` (`71,4305...`), còn mức chênh lệch hiện `+14,9 năm` là trừ trực tiếp từ 2 số gốc trước khi làm tròn.

---

## 2. Cách mình kiểm tra lại các con số

Đầu tiên mình viết nhanh một đoạn script Node.js nhỏ chạy độc lập với code C# để tính tay trên `lab_batch.csv`, xem từng biến `age`, `xb`, `M` và `tuoi_sinh_hoc` có khớp với 2 ca mẫu trong đề không.

Sau đó mình viết bộ 34 unit test trong `CTMEDTECH.Tests` để khóa chặt kết quả mỗi lần sửa code:
- Khớp các giá trị đối chiếu trong đề: `BGT-001` (tuổi `58,61`, tuổi sinh học `48,4`) và `BGT-002` dòng `112 mg/dL` (tuổi `67,14`, tuổi sinh học `70,4`), cùng `BGT-003` (`54,88` / `41,0`) và `BGT-004` (`71,43` / `86,4`, 3 cờ).
- Kiểm tra quy đổi đơn vị, các ca biên của 4 ngưỡng cờ (`< 35`, `>= 7,0`, `> 5`, `>= 14,5`), phân loại đủ `BGT-001`..`BGT-007`, các case giả lập cho tệp ẩn (file rỗng, thiếu cột, thiếu đơn vị, trùng y hệt, lệch nhân khẩu khác ngày) và cấu hình AutoMapper. Các phép so sánh số thực được đối chiếu theo sai số cho phép (`precision: 4–6` chữ số thập phân).

---

## 3. Quá trình dùng AI

Mình dùng **Antigravity / Gemini** trong lúc đọc đề, chốt kiến trúc 3 tầng, viết code BE/FE và unit test; còn phần viết và rà soát lại `README.md`, `GHI-CHU.md` cùng các tài liệu hướng dẫn thì dùng thêm **Codex**.

Ba yêu cầu mình thấy hiệu quả nhất khi làm việc với AI là:
1. Nhờ trích xuất hết công thức, hệ số quy đổi, miền hợp lý, ngưỡng cờ và lọc sẵn các ca nghi ngờ trong `lab_batch.csv` trước khi đụng vào code.
2. Yêu cầu tách phần xử lý và tính toán thuần ra khỏi HTTP/DB để test riêng được bằng xUnit, đồng thời không hardcode theo dữ liệu mẫu.
3. Yêu cầu thiết kế trang báo cáo A4 chữ từ `12pt`, xưng “Anh/Chị”, tránh các từ bị cấm, in rõ trên máy in trắng đen và đồng bộ màn hình xem trước giống bản in.

**Hai chỗ AI làm chưa ổn mà mình tự bắt được khi test thực tế:**
- Lúc đầu xuất thử PDF cho `BGT-004`, trang báo cáo bị tràn sang trang 2. Kiểm tra lại mới thấy AI đặt không xuống dòng (`nowrap`) ở cột tên chỉ số làm cột giải thích bị ép hẹp thành nhiều dòng. Mình rút câu giải thích ngắn lại còn 1 dòng, chia lại độ rộng cột bảng và chỉnh thanh so sánh sang SVG cho máy in trắng đen để báo cáo nằm gọn trên 1 trang A4 (riêng phần header/footer của trình duyệt vẫn phụ thuộc mục *Headers and footers* lúc bấm in).
- Lần đầu mở trang chủ khi chưa nhập tệp CSV, trang web tự gọi lấy danh sách gần nhất nhưng gặp lỗi JSON rỗng và lại đẩy thông báo lỗi kỹ thuật lên ngay khung Upload CSV. Khi mở trình duyệt test thấy vô lý nên mình tách lỗi tải danh sách về đúng khung Danh sách khách và đổi thành câu thông báo dễ hiểu, không lộ chi tiết kỹ thuật ra màn hình.

Về dữ liệu đưa vào AI: mình chỉ dùng đề bài PDF, tệp dữ liệu giả lập `lab_batch.csv` và mã nguồn; tuyệt đối không đưa mật khẩu Postgres (`.env`), token Docker/VPS hay dữ liệu thật nào.

---

## 4. Nếu có thêm một ngày

Nếu có thêm một ngày, mình ưu tiên làm từ phần đảm bảo độ ổn định trước rồi mới mở rộng thêm tính năng:
1. Viết thêm integration test (`WebApplicationFactory`) cho luồng API import → bác sĩ duyệt → chặn/mở in báo cáo, và dùng Playwright chạy thử với nhiều tệp CSV giả lập để chắc chắn mọi trường hợp đều in vừa 1 trang A4.
2. Làm thêm bản báo cáo song ngữ Việt – Anh để khách hoặc bác sĩ chọn ngôn ngữ ngay trên giao diện trước khi in.
3. Mở rộng màn hình xem lại các lần import cũ để theo dõi sự thay đổi chỉ số của khách qua nhiều đợt xét nghiệm, và thử thêm phần diễn giải ngắn bằng mô hình AI chạy cục bộ (Ollama) kèm bước kiểm tra mọi con số trong văn bản phải khớp dữ liệu nguồn.
