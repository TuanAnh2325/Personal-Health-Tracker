# BÁO CÁO TỔNG KẾT & BẢO VỆ - MỐC 4 (PERSONAL HEALTH TRACKER)

## I. Tổng quan Mốc 4
Mốc 4 là giai đoạn hoàn thiện dự án, rà soát lỗi bảo mật/hiệu năng, tối ưu hóa giao diện đa thiết bị, chuẩn bị tài liệu báo cáo tổng kết cuối kỳ và xây dựng kịch bản thuyết trình bảo vệ trước hội đồng giảng viên.

- **Thời gian hoàn thành:** 27/07
- **Thành viên thực hiện:**
  - **Đặng Phúc Tuấn Anh:** Tìm lỗi hệ thống, triển khai hosting, viết tài liệu Word (Kiến trúc & Code), xây dựng kịch bản demo.
  - **Lê Thị Phương Anh:** Tối ưu hóa UI/UX responsive, thiết kế Slide PowerPoint thuyết trình, chuẩn bị tài liệu phân công & tổng kết.

---

## II. Hoàn thiện tối ưu UI/UX & Refactoring

Trong quá trình nghiệm thu nội bộ, nhóm đã thực hiện tinh chỉnh và khắc phục một số vấn đề về trải nghiệm người dùng:

1. **Sửa lỗi hiển thị Thẻ Kỷ lục (Badges):**
   - Khắc phục lỗi CSS khiến các thẻ danh hiệu bị vỡ bố cục khi người dùng đạt quá nhiều badge cùng lúc. Sử dụng Flexbox layout kết hợp hiệu ứng Tooltip để hiển thị chi tiết mô tả của từng danh hiệu khi di chuột qua.
2. **Cải tiến tương tác Bảng dữ liệu:**
   - Thay vì chỉ có thể bấm vào các nút hành động nhỏ (Sửa/Xóa), nhóm đã cập nhật mã JavaScript cho phép click trực tiếp vào một hàng (row) bất kỳ trên bảng lịch sử để chuyển hướng nhanh tới trang chỉnh sửa (`Edit`).
3. **Đảm bảo tính Responsive:**
   - Kiểm thử và tinh chỉnh CSS Grid/Flexbox trên các kích thước màn hình phổ biến (Desktop 1920x1080, Laptop 1366x768, Tablet iPad, và các thiết bị di động phổ biến iPhone/Samsung). Đảm bảo thanh Sidebar tự động thu gọn thành Menu Hamburger trên giao diện Mobile để tối ưu không gian hiển thị biểu đồ.

---

## III. Kết quả Kiểm thử hệ thống (System Testing)

Nhóm đã tiến hành kiểm thử thủ công (Manual Testing) theo phương pháp Hộp đen (Black-box Testing) với các kịch bản kiểm thử chính:

| STT | Kịch bản kiểm thử (Test Case) | Dữ liệu đầu vào | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :---: |
| 1 | Đăng ký tài khoản mới | Email trùng lặp | Hệ thống báo lỗi "Email đã được sử dụng" | Đúng như mong đợi | **Pass** |
| 2 | Đăng ký tài khoản mới | Mật khẩu thiếu ký tự số/hoa | Báo lỗi yêu cầu mật khẩu bảo mật mạnh | Đúng như mong đợi | **Pass** |
| 3 | Kiểm thử ràng buộc nhập liệu | Chỉ số bước chân mang giá trị âm (`-500`) | Hệ thống ngăn chặn ghi và yêu cầu nhập số lớn hơn hoặc bằng 0 | Đúng như mong đợi | **Pass** |
| 4 | Chặn ghi trùng nhật ký | Chọn ngày đã tồn tại bản ghi nhật ký | Hiển thị thông báo yêu cầu chỉnh sửa bản ghi cũ | Đúng như mong đợi | **Pass** |
| 5 | Kiểm tra đồng bộ cân nặng | Thêm nhật ký mới có cân nặng `75kg` | Cân nặng hiển thị trong Profile cập nhật tự động lên `75kg` | Đúng như mong đợi | **Pass** |
| 6 | Kiểm thử Xuất PDF | Người dùng nhấn nút "Xuất PDF" | Tải xuống file PDF chứa đúng dữ liệu lịch sử không bị lỗi font chữ Việt | Đúng như mong đợi | **Pass** |

---

## IV. Triển khai ứng dụng (Deployment)

Ứng dụng được triển khai thực tế phục vụ cho buổi demo trực tiếp:
- **Nền tảng Cloud/Hosting:** Triển khai trên **SmarterASP.NET** (hoặc Microsoft Azure Web App).
- **Cơ sở dữ liệu:** Cấu hình SQL Server trực tuyến (Remote SQL Database), cập nhật chuỗi kết nối (`ConnectionStrings`) an toàn trong tệp `appsettings.json` bằng cách mã hóa các thông tin nhạy cảm.
- **Tối ưu hóa môi trường Production:** Cấu hình tắt chế độ hiển thị Developer Exception Page và bật trang lỗi thân thiện nhằm bảo mật mã nguồn trước người dùng cuối.

---

## V. Chuẩn bị Tài liệu báo cáo & Slide bảo vệ

### 1. Cấu trúc Báo cáo Word Cuối kỳ (Chuẩn Format Trường)
Bản báo cáo dài 50 trang được Tuấn Anh tổng hợp từ các tài liệu Mốc 1, 2, 3 với cấu trúc như sau:
* **Mở đầu:** Lý do chọn đề tài, mục tiêu và phạm vi ứng dụng.
* **Chương 1: Phân tích yêu cầu:** Mô tả chi tiết Usecase và các yêu cầu phi chức năng.
* **Chương 2: Thiết kế hệ thống:** Sơ đồ ERD dữ liệu và các sơ đồ UML (Class, Sequence, Activity).
* **Chương 3: Công nghệ & Kiến trúc:** Giải thích lý do chọn ASP.NET Core MVC, Identity, Entity Framework và QuestPDF.
* **Chương 4: Lập trình chức năng:** Trình bày chi tiết mã nguồn các thuật toán chính (Streak, Badge, PDF).
* **Chương 5: Kiểm thử & Triển khai:** Bảng test case chi tiết và đường dẫn truy cập website thực tế.
* **Kết luận & Hướng phát triển.**

### 2. Thiết kế Slide PowerPoint (10 Slides cô đọng)
Slide được Phương Anh thiết kế theo tone màu chủ đạo của ứng dụng (Xanh Teal & Xanh Dương Đậm) tạo cảm giác khỏe khoắn, hiện đại:
* **Slide 1:** Tiêu đề dự án & Thông tin nhóm thực hiện.
* **Slide 2:** Đặt vấn đề & Ý tưởng giải pháp.
* **Slide 3:** Danh sách yêu cầu & Sơ đồ Usecase tổng quát.
* **Slide 4:** Thiết kế Cơ sở dữ liệu (Sơ đồ ERD rút gọn).
* **Slide 5:** Kiến trúc phần mềm & Sơ đồ lớp (Class Diagram).
* **Slide 6:** Demo giao diện (Dashboard & Quản lý Nhật ký).
* **Slide 7:** Các tính năng đặc biệt (Thuật toán Streak, Đánh giá BMI, Tặng Badge danh hiệu).
* **Slide 8:** Demo tính năng Xuất báo cáo PDF.
* **Slide 9:** Kết quả kiểm thử & Link chạy thực tế.
* **Slide 10:** Lời cảm ơn và giải đáp câu hỏi (Q&A).

### 3. Kịch bản Demo Phân vai (Role-play Demo Scenario)
Để tăng tính hấp dẫn khi chấm điểm trực tiếp, nhóm phân vai demo như sau:
- **Vai người dùng mới (Phương Anh):** Bắt đầu đăng ký tài khoản, nhập thông số ban đầu, điền nhật ký ngày đầu tiên, thiết lập mục tiêu giảm cân trong trang hồ sơ cá nhân.
- **Vai người dùng lâu năm (Tuấn Anh):** Đăng nhập tài khoản có sẵn dữ liệu 10 ngày để trình bày biểu đồ xu hướng Chart.js, các Badge danh hiệu đạt được (để giảng viên thấy thuật toán Streak hoạt động), và cuối cùng thực hiện xuất file PDF báo cáo sức khỏe trực tiếp.

---

## VI. Tự đánh giá & Kết luận
- **Mức độ hoàn thiện:** 100% các tính năng đề ra ban đầu đều chạy tốt trên thực tế và đáp ứng kỳ vọng.
- **Đóng góp của các thành viên:**
  - Đặng Phúc Tuấn Anh: 50% (Hoàn thành tốt phần Core Backend, API JWT, CSDL, Host & Báo cáo kỹ thuật).
  - Lê Thị Phương Anh: 50% (Hoàn thành xuất sắc phần UI/UX Web, biểu đồ, thiết kế slide & kịch bản thuyết trình).
- **Định hướng phát triển tương lai:** Tích hợp trí tuệ nhân tạo (AI) phân tích thực đơn ăn uống hằng ngày từ ảnh chụp và đồng bộ dữ liệu tự động từ các thiết bị đồng hồ thông minh (Apple Watch/Mi Band).
