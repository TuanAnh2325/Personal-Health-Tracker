# BÁO CÁO THIẾT KẾ HỆ THỐNG - MỐC 2 (PERSONAL HEALTH TRACKER)

## I. Tổng quan Mốc 2
Mục tiêu chính của Mốc 2 là hoàn thiện thiết kế kiến trúc hệ thống, cơ sở dữ liệu, các sơ đồ UML mô tả luồng hoạt động và xây dựng giao diện mẫu (UI Prototype) cho ứng dụng.

- **Thời gian hoàn thành:** 15/06
- **Thành viên thực hiện:**
  - **Đặng Phúc Tuấn Anh:** Thiết kế Database, Class Diagram, Sequence Diagram.
  - **Lê Thị Phương Anh:** Thiết kế Activity Diagram, xây dựng UI Prototype (HTML/CSS/Bootstrap).

---

## II. Thiết kế Cơ sở dữ liệu & Entity (Database Design)

Hệ thống sử dụng cơ sở dữ liệu quan hệ SQL Server được quản lý thông qua Entity Framework Core Code-First. 

### 1. Sơ đồ quan hệ thực thể (ERD - Entity Relationship Diagram)

Dưới đây là sơ đồ mối quan hệ giữa người dùng (`ApplicationUser` kế thừa từ `IdentityUser`) và nhật ký sức khỏe (`HealthLog`).

```mermaid
erDiagram
    AspNetUsers ||--o{ HealthLogs : "has"
    AspNetUsers {
        string Id PK
        string UserName
        string Email
        string PasswordHash
        string FullName
        double HeightCm
        double WeightKg
        DateTime DateOfBirth
        int TargetCalories
        int TargetSteps
        double TargetSleepHours
        int TargetWaterIntakeMl
        double TargetWeightKg
        string MedicalConditions
        string MedicationsSchedule
    }
    HealthLogs {
        int Id PK
        string UserId FK
        DateTime LogDate
        int Calories
        int Steps
        double SleepHours
        int WaterIntakeMl
        int HeartRateBpm
        double WeightKg
    }
```

### 2. Đặc tả chi tiết các bảng cơ sở dữ liệu

#### Bảng `AspNetUsers` (Hồ sơ người dùng & Mục tiêu sức khỏe)
| Tên cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `Id` | `nvarchar(450)` | PK | Khóa chính (UUID tự sinh bởi ASP.NET Identity) |
| `FullName` | `nvarchar(max)` | Not Null | Họ và tên người dùng |
| `HeightCm` | `float` | Not Null | Chiều cao hiện tại (cm) |
| `WeightKg` | `float` | Not Null | Cân nặng hiện tại (kg) |
| `DateOfBirth` | `datetime2` | Not Null | Ngày sinh |
| `TargetCalories` | `int` | Not Null (Default: 2000) | Mục tiêu tiêu thụ Calo hàng ngày |
| `TargetSteps` | `int` | Not Null (Default: 8000) | Mục tiêu số bước chân hàng ngày |
| `TargetSleepHours` | `float` | Not Null (Default: 7.5) | Mục tiêu số giờ ngủ hàng ngày |
| `TargetWaterIntakeMl` | `int` | Not Null (Default: 2000) | Mục tiêu lượng nước uống hàng ngày (ml) |
| `TargetWeightKg` | `float` | Not Null (Default: 70.0) | Mục tiêu cân nặng mong muốn |
| `MedicalConditions`| `nvarchar(max)` | Nullable | Tiền sử bệnh lý |
| `MedicationsSchedule`| `nvarchar(max)`| Nullable | Lịch trình uống thuốc |

#### Bảng `HealthLogs` (Nhật ký sức khỏe hàng ngày)
| Tên cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `Id` | `int` | PK, Identity | Khóa chính tự tăng |
| `UserId` | `nvarchar(450)` | FK | Khóa ngoại tham chiếu đến `AspNetUsers(Id)` |
| `LogDate` | `datetime2` | Not Null | Ngày ghi nhận nhật ký |
| `Calories` | `int` | Not Null | Calo tiêu thụ (kcal) |
| `Steps` | `int` | Not Null | Số bước chân đi được |
| `SleepHours` | `float` | Not Null | Số giờ ngủ |
| `WaterIntakeMl` | `int` | Not Null | Lượng nước đã uống (ml) |
| `HeartRateBpm` | `int` | Not Null | Nhịp tim trung bình (bpm) |
| `WeightKg` | `float` | Not Null | Cân nặng của ngày đó (kg) |

---

## III. Thiết kế UML (UML Diagrams)

### 1. Sơ đồ Lớp (Class Diagram)

Sơ đồ mô tả cấu trúc các lớp chính trong kiến trúc ASP.NET Core MVC của dự án, bao gồm Models, Controllers và Data Context.

```mermaid
classDiagram
    class ApplicationUser {
        +string FullName
        +double HeightCm
        +double WeightKg
        +DateTime DateOfBirth
        +int TargetCalories
        +int TargetSteps
        +double TargetSleepHours
        +int TargetWaterIntakeMl
        +double TargetWeightKg
        +string MedicalConditions
        +string MedicationsSchedule
        +ICollection~HealthLog~ HealthLogs
    }

    class HealthLog {
        +int Id
        +string UserId
        +ApplicationUser User
        +DateTime LogDate
        +int Calories
        +int Steps
        +double SleepHours
        +int WaterIntakeMl
        +int HeartRateBpm
        +double WeightKg
    }

    class ApplicationDbContext {
        +DbSet~HealthLog~ HealthLogs
        +OnModelCreating(ModelBuilder builder)
    }

    class HomeController {
        +Index() : IActionResult
        +Privacy() : IActionResult
    }

    class AccountController {
        -UserManager~ApplicationUser~ _userManager
        -SignInManager~ApplicationUser~ _signInManager
        +Login() : IActionResult
        +Register() : IActionResult
        +Logout() : Task~IActionResult~
    }

    class DashboardController {
        -ApplicationDbContext _context
        -UserManager~ApplicationUser~ _userManager
        +Index() : Task~IActionResult~
    }

    class HealthLogController {
        -ApplicationDbContext _context
        -UserManager~ApplicationUser~ _userManager
        +Index() : Task~IActionResult~
        +Create() : IActionResult
        +Edit(int id) : Task~IActionResult~
        +Delete(int id) : Task~IActionResult~
        +ExportPdf() : Task~IActionResult~
    }

    class ProfileController {
        -UserManager~ApplicationUser~ _userManager
        +Index() : Task~IActionResult~
        +UpdateGoals() : Task~IActionResult~
    }

    ApplicationDbContext --> HealthLog : "manages"
    ApplicationUser "1" *-- "many" HealthLog : "owns"
    AccountController --> ApplicationUser : "authenticates"
    DashboardController --> ApplicationDbContext : "queries"
    HealthLogController --> ApplicationDbContext : "performs CRUD"
    ProfileController --> ApplicationUser : "updates"
```

### 2. Sơ đồ Tuần tự (Sequence Diagram)

#### A. Luồng Đăng nhập (Login Flow)
Sơ đồ minh họa quá trình xác thực tài khoản người dùng và chuyển hướng vào Dashboard.

```mermaid
sequenceDiagram
    autonumber
    actor User as Người dùng
    participant View as Account/Login View
    participant Ctrl as AccountController
    participant Mgr as SignInManager / UserManager
    participant DB as SQL Server

    User->>View: Nhập Email & Mật khẩu, nhấn "Đăng nhập"
    View->>Ctrl: Post Login (ViewModel)
    Note over Ctrl: Kiểm tra tính hợp lệ của Model (ModelState.IsValid)
    Ctrl->>Mgr: PasswordSignInAsync(email, password, isPersistent, lockoutOnFailure)
    Mgr->>DB: Truy vấn thông tin người dùng theo Email
    DB-->>Mgr: Trả về thông tin người dùng & Hash Mật khẩu
    Note over Mgr: Kiểm tra và băm so khớp mật khẩu
    Mgr-->>Ctrl: Kết quả xác thực (Thành công / Thất bại)
    alt Xác thực thành công
        Ctrl-->>View: Chuyển hướng đến Dashboard/Index
        View-->>User: Hiển thị giao diện Dashboard
    else Xác thực thất bại
        Ctrl-->>View: Thêm lỗi vào ModelState và trả về View cũ
        View-->>User: Hiển thị thông báo "Email hoặc mật khẩu không chính xác"
    end
```

#### B. Luồng Lưu Nhật ký Sức khỏe (Save Health Log Flow)
Sơ đồ mô tả quy trình gửi và ghi nhận các chỉ số sức khỏe hàng ngày vào Cơ sở dữ liệu.

```mermaid
sequenceDiagram
    autonumber
    actor User as Người dùng
    participant View as HealthLog/Create View
    participant Ctrl as HealthLogController
    participant DB as SQL Server (ApplicationDbContext)

    User->>View: Điền các thông số sức khỏe, nhấn "Lưu"
    View->>Ctrl: POST Create (HealthLog Model)
    Note over Ctrl: Kiểm tra ModelState.IsValid và gắn UserId hiện tại
    alt Dữ liệu hợp lệ
        Ctrl->>DB: Add(healthLog) & SaveChangesAsync()
        DB-->>Ctrl: Xác nhận lưu trữ thành công
        Ctrl-->>View: RedirectToAction("Index")
        View-->>User: Hiển thị danh sách nhật ký cùng thông báo thành công
    else Dữ liệu không hợp lệ
        Ctrl-->>View: Trả về View cùng dữ liệu đã nhập và thông báo lỗi
        View-->>User: Hiển thị các lỗi kiểm chuẩn dữ liệu (ví dụ: Số bước không được âm)
    end
```

### 3. Sơ đồ Hoạt động (Activity Diagram)

#### A. Quy trình Nhập liệu Chỉ số Sức khỏe hàng ngày
Sơ đồ mô tả quy trình các bước người dùng nhập số liệu và hệ thống kiểm tra.

```mermaid
flowchart TD
    Start([Bắt đầu]) --> LoginCheck{Đã đăng nhập?}
    LoginCheck -- No --> ShowLogin[Hiển thị trang đăng nhập] --> LoginCheck
    LoginCheck -- Yes --> ClickAdd[Chọn 'Ghi nhận ngày mới']
    ClickAdd --> DisplayForm[Hiển thị form nhập chỉ số]
    DisplayForm --> InputData[Nhập Calo, Bước chân, Nước uống, Cân nặng, Nhịp tim, Giờ ngủ]
    InputData --> ClickSave[Nhấn 'Ghi nhận']
    ClickSave --> ValidateData{Dữ liệu hợp lệ?}
    ValidateData -- No --> ShowError[Hiển thị thông báo lỗi trên Form] --> InputData
    ValidateData -- Yes --> SaveDB[Lưu vào Database]
    SaveDB --> ShowSuccess[Hiển thị thông báo thành công]
    ShowSuccess --> Redirect[Chuyển hướng về trang Nhật ký]
    Redirect --> End([Kết thúc])
```

#### B. Quy trình Xuất báo cáo PDF
Quy trình trích xuất dữ liệu thành tệp tài liệu PDF chất lượng cao.

```mermaid
flowchart TD
    Start([Bắt đầu]) --> ViewDashboard[Xem Bảng điều khiển / Nhật ký]
    ViewDashboard --> ClickExport[Nhấn nút 'Xuất báo cáo PDF']
    ClickExport --> GetUserId[Lấy thông tin UserId hiện tại]
    GetUserId --> QueryData[Truy vấn danh sách HealthLogs của User]
    QueryData --> DataCheck{Có dữ liệu không?}
    DataCheck -- No --> ShowEmptyMsg[Thông báo 'Không có dữ liệu để xuất'] --> ViewDashboard
    DataCheck -- Yes --> GeneratePDF[Gọi thư viện QuestPDF tạo file]
    GeneratePDF --> BuildLayout[Vẽ tiêu đề, bảng số liệu, biểu đồ tổng quan]
    BuildLayout --> StreamDownload[Trả về File Stream PDF]
    StreamDownload --> BrowserDownload[Trình duyệt tải file xuống máy]
    BrowserDownload --> End([Kết thúc])
```

---

## IV. Thiết kế Giao diện & Prototype

Giao diện ứng dụng được thiết kế theo phong cách hiện đại, trực quan bằng HTML/CSS kết hợp hệ thống lưới Bootstrap 5. 

### Các màn hình chính đã được thiết kế prototype:
1. **Trang Đăng nhập / Đăng ký (`Account/Login`, `Account/Register`):**
   - Thiết kế tinh gọn, biểu mẫu căn giữa tiện dụng.
   - Hỗ trợ thông báo validation trực tiếp khi người dùng nhập thiếu hoặc sai định dạng.
2. **Bảng điều khiển (`Dashboard/Index`):**
   - Các thẻ KPI hiển thị nhanh tiến độ của ngày hôm nay (Calo, Bước chân, Nước uống, Giờ ngủ) kèm thanh tiến trình trực quan.
   - Biểu đồ đường (Line Chart) và cột (Bar Chart) tích hợp từ `Chart.js` để hiển thị xu hướng cân nặng và calo trong 7 ngày gần nhất.
   - Thẻ Kỷ lục (Milestones/Records) hiển thị thành tích cao nhất.
3. **Quản lý Nhật ký (`HealthLog/Index`, `HealthLog/Create`):**
   - Bảng danh sách các ngày ghi nhận chi tiết, hỗ trợ sắp xếp và có các nút hành động (Sửa, Xóa).
   - Nút "Xuất báo cáo PDF" được bố trí nổi bật giúp người dùng dễ dàng tải xuống báo cáo tổng quan.
4. **Hồ sơ cá nhân & Mục tiêu (`Profile/Index`):**
   - Cho phép điều chỉnh thông tin sinh trắc học cá nhân.
   - Nơi cập nhật các chỉ số mục tiêu hàng ngày và ghi chú tiền sử bệnh lý.

---

## V. Đánh giá tiến độ & Kế hoạch tiếp theo
- **Đánh giá chung:** Đã hoàn thành 100% mục tiêu thiết kế chi tiết cơ sở dữ liệu, các sơ đồ UML và giao diện Prototype ở Mốc 2.
- **Kế hoạch Mốc 3:** Bắt đầu lập trình backend, kết nối cơ sở dữ liệu EF Core, xử lý logic tính toán BMI, cấu hình xác thực Identity, cấu hình bảo mật JWT và tích hợp xuất báo cáo PDF tự động.
