# HỆ THỐNG THEO DÕI SỨC KHỎE CÁ NHÂN (PERSONAL HEALTH TRACKER)

## I. Danh sách yêu cầu (Requirements)

Dựa trên quá trình phân tích dự án, dưới đây là danh sách các yêu cầu chức năng và phi chức năng của hệ thống.

### 1. Yêu cầu chức năng (Functional Requirements)
- **Quản lý tài khoản:** Người dùng có thể đăng ký, đăng nhập và đăng xuất khỏi hệ thống.
- **Quản lý hồ sơ cá nhân:** Người dùng có thể cập nhật thông tin cơ bản (chiều cao, cân nặng hiện tại) và thiết lập các mục tiêu sức khỏe hằng ngày (mục tiêu calo, số bước chân, thời gian ngủ).
- **Quản lý nhật ký sức khỏe:** Cho phép người dùng ghi nhận (thêm mới), xem lịch sử, chỉnh sửa và xóa các chỉ số sức khỏe theo từng ngày.
- **Theo dõi & Thống kê (Dashboard):** Hệ thống cung cấp bảng điều khiển với các biểu đồ trực quan để người dùng dễ dàng theo dõi tiến độ sức khỏe theo thời gian.
- **Xuất báo cáo:** Hệ thống hỗ trợ người dùng trích xuất dữ liệu lịch sử sức khỏe ra file định dạng PDF để lưu trữ hoặc chia sẻ.

### 2. Yêu cầu phi chức năng (Non-functional Requirements)
- **Giao diện & Trải nghiệm (UI/UX):** Thiết kế giao diện trực quan, responsive (tương thích trên cả máy tính và điện thoại thông minh) để mang lại trải nghiệm tốt nhất.
- **Bảo mật:** Tích hợp ASP.NET Identity cho việc mã hóa mật khẩu, quản lý xác thực và phiên làm việc. Sử dụng JWT để bảo mật các điểm cuối API.
- **Hiệu suất (Performance):** Ứng dụng phản hồi nhanh chóng, thao tác mượt mà và tối ưu hóa truy vấn cơ sở dữ liệu. Việc xuất báo cáo PDF xử lý nhanh chóng mà không gây gián đoạn.
- **Nền tảng công nghệ:** Xây dựng bằng ASP.NET Core MVC, Entity Framework Core và quản trị cơ sở dữ liệu qua SQL Server.

---

## II. Sơ đồ Usecase (Usecase Diagram)

Dưới đây là sơ đồ thể hiện các tương tác chính của Người dùng (Actor) với Hệ thống (System).

```mermaid
flowchart LR
    %% Khai báo Actor
    User([Người dùng])

    %% Đường viền Hệ thống (System Boundary)
    subgraph System [Hệ thống Personal Health Tracker]
        direction TB
        
        UC1(Đăng ký tài khoản)
        UC2(Đăng nhập)
        UC3(Đăng xuất)
        
        UC4(Quản lý hồ sơ cơ bản)
        UC5(Thiết lập mục tiêu hằng ngày)
        UC6(Cập nhật tiền sử bệnh)
        
        UC7(Ghi nhật ký hằng ngày)
        UC8(Xem lịch sử nhật ký)
        UC9(Chỉnh sửa nhật ký)
        UC10(Xóa nhật ký)
        
        UC11(Xem Bảng điều khiển/Dashboard)
        UC12(Xuất báo cáo PDF)
    end

    %% Nối Actor với các Usecase chính
    User --> UC1
    User --> UC2
    User --> UC3
    User --> UC4
    User --> UC7
    User --> UC8
    User --> UC11

    %% Các mối quan hệ Include (Bắt buộc phải có)
    UC4 -.->|"«include»"| UC2
    UC7 -.->|"«include»"| UC2
    UC8 -.->|"«include»"| UC2
    UC11 -.->|"«include»"| UC2
    UC3 -.->|"«include»"| UC2

    %% Các mối quan hệ Extend (Mở rộng, tùy chọn)
    UC5 -.->|"«extend»"| UC4
    UC6 -.->|"«extend»"| UC4
    
    UC9 -.->|"«extend»"| UC8
    UC10 -.->|"«extend»"| UC8
    
    UC12 -.->|"«extend»"| UC11
    UC7 -.->|"«extend»\n(Tự lấy cân nặng)"| UC4
```

---

## III. Đặc tả các Usecase (Usecase Specifications)

Đây là tài liệu đặc tả chi tiết cho 4 Usecase quan trọng nhất của hệ thống để bạn đưa vào báo cáo Word ở Mốc 1.

### 1. Usecase: Đăng nhập (UC2)
- **Tác nhân (Actor):** Người dùng.
- **Mô tả:** Cho phép người dùng truy cập vào hệ thống bằng tài khoản đã đăng ký để sử dụng các tính năng cá nhân hóa.
- **Tiền điều kiện:** Người dùng đã có tài khoản trên hệ thống.
- **Chuỗi sự kiện chính (Basic Flow):**
  1. Người dùng chọn chức năng "Đăng nhập".
  2. Hệ thống hiển thị form đăng nhập.
  3. Người dùng nhập Email và Mật khẩu, sau đó bấm "Đăng nhập".
  4. Hệ thống kiểm tra thông tin đối chiếu với cơ sở dữ liệu.
  5. Thông tin hợp lệ, hệ thống cấp phiên làm việc (Session/Cookie) và chuyển hướng người dùng vào trang Dashboard.
- **Luồng ngoại lệ (Alternative Flow):**
  - *Sai thông tin:* Ở bước 4, nếu Email hoặc Mật khẩu không khớp, hệ thống hiển thị thông báo lỗi "Email hoặc mật khẩu không chính xác" và yêu cầu nhập lại.

### 2. Usecase: Thiết lập Hồ sơ & Mục tiêu (UC4, UC5)
- **Tác nhân (Actor):** Người dùng (đã đăng nhập).
- **Mô tả:** Người dùng nhập các thông tin cơ thể (chiều cao, cân nặng) và đặt ra các mục tiêu sức khỏe cần đạt mỗi ngày (calo, bước chân, giấc ngủ).
- **Tiền điều kiện:** Người dùng phải đăng nhập thành công.
- **Chuỗi sự kiện chính (Basic Flow):**
  1. Người dùng truy cập vào menu "Hồ sơ cá nhân".
  2. Hệ thống hiển thị form thông tin với các trường dữ liệu hiện tại (nếu có).
  3. Người dùng chỉnh sửa các chỉ số như Chiều cao, Cân nặng, Mục tiêu Calo, v.v.
  4. Người dùng bấm "Lưu thay đổi".
  5. Hệ thống kiểm tra tính hợp lệ của dữ liệu (Validation).
  6. Hệ thống cập nhật vào CSDL và thông báo "Cập nhật hồ sơ thành công".

### 3. Usecase: Ghi nhận nhật ký sức khỏe (UC7)
- **Tác nhân (Actor):** Người dùng (đã đăng nhập).
- **Mô tả:** Người dùng nhập các chỉ số sức khỏe của một ngày cụ thể (Calo, số bước, giấc ngủ, nước uống, nhịp tim) để hệ thống lưu trữ.
- **Tiền điều kiện:** Người dùng đã đăng nhập.
- **Chuỗi sự kiện chính (Basic Flow):**
  1. Người dùng vào trang "Lịch sử nhật ký" và chọn "Ghi nhận ngày mới" hoặc click vào một ngày trống trên Lịch.
  2. Hệ thống hiển thị form nhập liệu.
  3. Người dùng điền các chỉ số (nếu bỏ trống trường "Cân nặng", hệ thống sẽ tự động lấy cân nặng từ Profile).
  4. Người dùng bấm "Ghi nhận".
  5. Hệ thống kiểm tra dữ liệu, lưu bản ghi mới vào Database.
  6. Hệ thống chuyển hướng về trang danh sách và thông báo thành công.

### 4. Usecase: Xuất báo cáo PDF (UC12)
- **Tác nhân (Actor):** Người dùng (đã đăng nhập).
- **Mô tả:** Người dùng muốn tải về một file báo cáo định dạng PDF chứa toàn bộ lịch sử sức khỏe của mình để lưu trữ hoặc gửi bác sĩ.
- **Tiền điều kiện:** Người dùng đã đăng nhập và có ít nhất 1 bản ghi nhật ký.
- **Chuỗi sự kiện chính (Basic Flow):**
  1. Người dùng truy cập trang "Bảng điều khiển (Dashboard)".
  2. Người dùng bấm nút "Xuất báo cáo (PDF)".
  3. Hệ thống (Backend) truy vấn toàn bộ dữ liệu nhật ký của người dùng đó.
  4. Hệ thống sử dụng thư viện QuestPDF để vẽ giao diện trang A4, chèn dữ liệu vào bảng.
  5. Hệ thống trả về file `BaoCao_SucKhoe_YYYYMMDD.pdf` cho trình duyệt.
  6. Trình duyệt tự động tải file xuống máy tính của người dùng.
