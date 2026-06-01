# KẾ HOẠCH BÁO CÁO TIẾN ĐỘ DỰ ÁN MÔN HỌC
**Tên dự án:** Ứng dụng theo dõi sức khỏe cá nhân (Personal Health Tracker)
**Công nghệ:** ASP.NET Core MVC, Entity Framework, SQL Server, Bootstrap, JWT
**Quy mô nhóm:** 2 thành viên (Lê Thị Phương Anh & Đặng Phúc Tuấn Anh)

---

## 📌 Mốc 1: Báo cáo khởi tạo dự án (Ngày 01/06)
**Mục tiêu:** Chốt ý tưởng, phân tích yêu cầu và thiết lập môi trường phát triển.

**Nội dung đã thực hiện:**
- **Lên kế hoạch dự án:** Thống nhất chủ đề ứng dụng theo dõi sức khỏe, phân chia công việc.
- **Phân tích yêu cầu:** Lấy yêu cầu chức năng (Đăng nhập, quản lý hồ sơ, ghi nhật ký, xem biểu đồ, xuất báo cáo) và phi chức năng (bảo mật JWT, giao diện responsive).
- **Xây dựng Usecase:** Vẽ sơ đồ Usecase tổng quát và đặc tả các Usecase chính (Quản lý tài khoản, Ghi nhận chỉ số sức khỏe, Báo cáo thống kê).
- **Cấu hình hệ thống:** Cài đặt Visual Studio, SQL Server, thiết lập Git/GitHub và khởi tạo project ASP.NET Core trống.

**Phân công:**
- *Lê Thị Phương Anh:* Viết tài liệu đặc tả yêu cầu, vẽ sơ đồ Usecase.
- *Đặng Phúc Tuấn Anh:* Khởi tạo repo Git, cài đặt môi trường, lên timeline chi tiết.

---

## 📌 Mốc 2: Báo cáo thiết kế hệ thống (Ngày 15/06)
**Mục tiêu:** Hoàn thiện bản vẽ thiết kế (UML, Database) và ra mắt giao diện mẫu.

**Nội dung đã thực hiện:**
- **Thiết kế Database & Entity:** Lên sơ đồ ERD, thiết kế các bảng (Users, HealthLogs, Profiles). Viết các class Model (Entity) trong code.
- **Thiết kế UML:** 
  - *Sơ đồ Lớp (Class Diagram):* Cấu trúc các model, controller và service.
  - *Sơ đồ Tuần tự (Sequence Diagram):* Luồng đăng nhập, luồng lưu nhật ký sức khỏe.
  - *Sơ đồ Hoạt động (Activity Diagram):* Quy trình nhập liệu và xuất báo cáo PDF.
- **Thiết kế giao diện & Prototype:** Vẽ wireframe cho Dashboard, trang Đăng nhập/Đăng ký.

**Phân công:**
- *Đặng Phúc Tuấn Anh:* Thiết kế DB, vẽ Class & Sequence Diagram.
- *Lê Thị Phương Anh:* Vẽ Activity Diagram, thiết kế Prototype UI (Figma -> HTML/CSS).

---

## 📌 Mốc 3: Báo cáo lập trình chức năng (Ngày 13/07)
**Mục tiêu:** Ráp nối Frontend - Backend và hoàn thiện các chức năng cốt lõi.

**Nội dung đã thực hiện:**
- **Lập trình Backend:** 
  - Cấu hình ASP.NET Identity, Entity Framework (Migration/Update-Database).
  - Viết API và Controller xử lý logic (DashboardController, HealthLogController, ProfileController).
  - Tích hợp bảo mật JWT cho nhánh API mobile.
- **Lập trình Frontend (Razor MVC):**
  - Đổ dữ liệu từ Database lên View (Razor syntax).
  - Xử lý Form Validation (Ràng buộc Nullable, Required).
  - Tích hợp Chart.js vẽ biểu đồ sức khỏe trên Dashboard.
- **Thử nghiệm tính năng:** Tính toán BMI, thuật toán tạo lịch (Grid Calendar), chức năng xuất file PDF (QuestPDF).

**Phân công:**
- *Đặng Phúc Tuấn Anh:* Code Backend (EF Core, JWT, Xuất PDF, Xử lý Controller).
- *Lê Thị Phương Anh:* Code Frontend (Razor Pages, Chart.js, Validation, thuật toán Calendar).

---

## 📌 Mốc 4: Báo cáo tổng kết & Bảo vệ (Ngày 27/07)
**Mục tiêu:** Kiểm thử, sửa lỗi cuối cùng và chuẩn bị tài liệu nộp cho giảng viên.

**Nội dung đã thực hiện:**
- **Hoàn thiện bổ sung (Refactoring):** 
  - Fix các lỗi UI/UX (CSS thẻ Kỷ lục, logic click vào 1 dòng của bảng để chỉnh sửa).
  - Đảm bảo ứng dụng hiển thị tốt trên cả điện thoại và máy tính.
- **Kiểm thử hệ thống (Testing):** Test các trường hợp nhập sai số liệu, test luồng người dùng (Manual testing).
- **Viết báo cáo môn học:** Tổng hợp toàn bộ tài liệu từ mốc 1-3 vào file Word báo cáo cuối kỳ chuẩn format nhà trường.
- **Làm Slide thuyết trình:** Xây dựng slide cô đọng, chụp ảnh màn hình ứng dụng, chuẩn bị kịch bản demo (Role-play).
- **Triển khai (Tùy chọn):** Deploy ứng dụng lên hosting miễn phí (SmarterASP / Azure) để demo trực tiếp.

**Phân công:**
- *Đặng Phúc Tuấn Anh:* Rà soát lỗi (Bug hunting), viết báo cáo Word (chương Kiến trúc & Code).
- *Lê Thị Phương Anh:* Tối ưu CSS cuối cùng, làm Slide PowerPoint, chuẩn bị kịch bản Demo.
