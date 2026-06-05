# BÁO CÁO LẬP TRÌNH CHỨC NĂNG - MỐC 3 (PERSONAL HEALTH TRACKER)

## I. Tổng quan Mốc 3
Mục tiêu trọng tâm của Mốc 3 là lập trình kết nối Backend - Frontend, hoàn thiện toàn bộ các logic chức năng cốt lõi của hệ thống và xây dựng các API bổ trợ cho phiên bản di động.

- **Thời gian hoàn thành:** 13/07
- **Thành viên thực hiện:**
  - **Đặng Phúc Tuấn Anh:** Lập trình Backend (EF Core, ASP.NET Identity, JWT Authentication, Xuất PDF với QuestPDF).
  - **Lê Thị Phương Anh:** Lập trình Frontend (Razor View, Dynamic Bind, Chart.js, Validation và thuật toán Grid Calendar).

---

## II. Lập trình Backend (Backend Implementation)

Backend được phát triển trên nền tảng **ASP.NET Core MVC (.NET 8.0)** kết hợp **Entity Framework Core** và **SQL Server**.

### 1. Cấu hình Cơ sở dữ liệu & Entity Framework Core
- Thực hiện cấu hình `ApplicationDbContext` kế thừa từ `IdentityDbContext<ApplicationUser>` để tích hợp sẵn các bảng quản lý người dùng và bảo mật của ASP.NET Identity.
- Thiết lập cơ chế tự động đồng bộ hóa cân nặng hiện tại từ nhật ký mới nhất vào thông tin hồ sơ người dùng (`ApplicationUser`).
- Sử dụng EF Core Migration để ánh xạ các thực thể thành cấu trúc bảng SQL Server tương ứng.

### 2. Xác thực và Phân quyền (Authentication & Authorization)
- **Web App (MVC):** Sử dụng Cookie Authentication mặc định của ASP.NET Core Identity. Ràng buộc quyền truy cập bằng thuộc tính `[Authorize]` trên các Controller chính nhằm bảo vệ dữ liệu cá nhân.
- **Mobile Client (Web API):** Tích hợp thư viện JWT (JSON Web Token) thông qua `AuthApiController`. Cấp mã Token chứa các thông tin Claim cơ bản (Id, Họ tên, Email, Chiều cao, Cân nặng) có thời hạn 7 ngày để hỗ trợ ứng dụng Mobile truy xuất.

### 3. Hệ thống Web API dành cho Thiết bị di động
Xây dựng các điểm cuối dữ liệu (Endpoints) dưới định dạng JSON được bảo mật qua cấu hình Bearer Token:
- **`POST /api/auth/register` & `/api/auth/login`:** Đăng ký và đăng nhập nhận JWT Token.
- **`GET /api/health/logs`:** Lấy danh sách lịch sử nhật ký sức khỏe của người dùng hiện tại.
- **`POST /api/health/logs`:** Thêm mới nhật ký sức khỏe từ thiết bị di động.
- **`GET /api/health/stats`:** Lấy các chỉ số tổng quan (BMI, cân nặng) và dữ liệu biểu đồ 7 ngày gần nhất.

---

## III. Lập trình Frontend (Frontend Implementation)

Giao diện động của web được phát triển bằng cú pháp **Razor Syntax (.cshtml)** kết hợp **Bootstrap 5** và các thư viện JavaScript.

### 1. Ràng buộc dữ liệu & Kiểm chuẩn (Form Validation)
Hệ thống sử dụng cơ chế kiểm chuẩn 2 lớp nhằm tối ưu trải nghiệm và bảo đảm tính toàn vẹn dữ liệu:
- **Client-side Validation:** Sử dụng các thư viện jQuery Validation tích hợp sẵn trong Razor nhằm thông báo lỗi tức thì (ví dụ: các trường bắt buộc, nhập sai kiểu dữ liệu số, ngày tháng không hợp lệ) mà không cần tải lại trang.
- **Server-side Validation:** Sử dụng các Data Annotations trong ViewModel (như `[Required]`, `[Range]`). Controller kiểm tra thông qua thuộc tính `ModelState.IsValid`. Nếu vi phạm, trả về form kèm thông báo lỗi cụ thể để ngăn chặn dữ liệu bẩn ghi vào CSDL.

### 2. Biểu diễn Dữ liệu trực quan với Chart.js
Tích hợp thư viện **Chart.js** trên Dashboard để vẽ các biểu đồ theo dõi sức khỏe:
- **Biểu đồ đường (Line Chart):** Theo dõi xu hướng cân nặng của người dùng qua 7 ngày gần nhất.
- **Biểu đồ cột (Bar Chart):** Theo dõi lượng calo nạp vào so với mục tiêu đề ra nhằm đánh giá hiệu quả chế độ dinh dưỡng.

---

## IV. Thuật toán & Logic xử lý cốt lõi (Core Algorithms)

### 1. Thuật toán tính Streak (Chuỗi ngày ghi nhận liên tục)
Thuật toán được cài đặt trong `DashboardController.CalculateStreak` để đếm số ngày liên tục người dùng ghi nhật ký nhằm khuyến khích duy trì thói quen lành mạnh:

```csharp
private int CalculateStreak(List<HealthLog> logs)
{
    if (!logs.Any()) return 0;

    var loggedDates = logs
        .Select(l => l.LogDate.Date)
        .Distinct()
        .OrderByDescending(d => d)
        .ToList();

    var today = DateTime.Today;
    
    // Nếu ngày ghi nhận gần nhất trước cả hôm qua -> Chuỗi streak bị đứt
    if (loggedDates[0] < today.AddDays(-1)) return 0;

    int streak = 0;
    DateTime expectedDate = loggedDates[0];

    foreach (var date in loggedDates)
    {
        if (date == expectedDate)
        {
            streak++;
            expectedDate = expectedDate.AddDays(-1); // Lùi 1 ngày để kiểm tra tiếp
        }
        else
        {
            break; // Đứt chuỗi
        }
    }
    return streak;
}
```

### 2. Logic trao tặng Danh hiệu (Badge Engine)
Hệ thống tự động đánh giá lịch sử nhật ký của người dùng để trao các danh hiệu (Badges) nhằm tạo động lực (Gamification):
- **Vận Động Viên (Athlete):** Đạt trên `10,000 bước chân` trong ngày bất kỳ.
- **Người Cá (Fish):** Uống trên `2,500 ml nước` trong ngày bất kỳ.
- **Gấu Ngủ Ngon (Sleepy Bear):** Ngủ đủ trên `7.5 giờ` trong ngày bất kỳ.
- **Bảo Trì Kỷ Lục (Streak Master):** Duy trì ghi nhật ký liên tục từ `5 ngày trở lên`.
- **Trái Tim Vàng (Heart of Gold):** Có nhịp tim lúc nghỉ ngơi tối ưu nằm trong khoảng `60 - 80 bpm`.

### 3. Logic phân tích Chỉ số BMI & Gợi ý tự động (Insights Engine)
Dựa trên chiều cao và cân nặng trong hồ sơ, hệ thống tính toán chỉ số BMI và đưa ra lời khuyên cá nhân hóa:
- **BMI < 18.5 (Thiếu cân):** Gợi ý bổ sung dinh dưỡng giàu protein và tập luyện thể chất.
- **18.5 <= BMI < 25.0 (Bình thường):** Khuyến khích duy trì thói quen sống hiện tại.
- **25.0 <= BMI < 30.0 (Tiền béo phì):** Khuyến khích giảm tinh bột, đồ ngọt và tập luyện cardio tối thiểu 30 phút/ngày.
- **BMI >= 30.0 (Béo phì):** Cảnh báo nguy cơ sức khỏe, khuyến nghị giảm calo và tham khảo ý kiến bác sĩ chuyên môn.

### 4. Thuật toán vẽ Lịch (Grid Calendar Algorithm)
Trong giao diện quản lý nhật ký (`HealthLog/Index`), hệ thống xây dựng bảng lịch dạng lưới 35 hoặc 42 ô đại diện cho các ngày trong tháng.
- Xác định ngày đầu tuần của tháng được chọn.
- Ánh xạ từ điển `LoggedDatesDict` chứa các ngày đã ghi nhật ký của người dùng.
- Tô màu xanh lá đối với những ngày đã có bản ghi để người dùng biết ngày nào mình chưa cập nhật chỉ số sức khỏe.

### 5. Xuất báo cáo PDF bằng QuestPDF
Tính năng xuất file báo cáo tổng hợp chất lượng cao được thiết lập tại `HealthLogController.ExportPdf`:
- Sử dụng giấy chuẩn khổ **A4**, lề **1cm**.
- Kích hoạt bản quyền Community (`LicenseType.Community`).
- Vẽ Header chứa thông tin hồ sơ (Họ tên, Email, Ngày xuất báo cáo).
- Dựng bảng (Table) thống kê chi tiết các cột: Ngày ghi, Cân nặng, Calo nạp, Bước chân, Giờ ngủ, Nước uống, Nhịp tim.
- Trả về tệp tin dưới dạng **File Stream** giúp trình duyệt tự động bắt đầu tiến trình tải xuống mà không lưu trữ tạm thời trên ổ cứng máy chủ.

---

## V. Kết quả Kiểm thử & Đánh giá (Testing & Verification)

### 1. Các kịch bản kiểm thử đã thực hiện
- **Test chức năng chống ghi trùng:** Kiểm tra khi người dùng cố tình thêm nhật ký mới vào một ngày đã có dữ liệu. Hệ thống chặn lại và báo lỗi: *"Bạn đã ghi nhật ký cho ngày này rồi"*.
- **Test kiểm chuẩn biên dữ liệu:** Kiểm tra nhập số bước chân âm hoặc lượng nước uống quá lớn. Hệ thống trả về lỗi validation tương ứng và không lưu vào DB.
- **Test liên kết dữ liệu:** Khi cập nhật nhật ký của ngày mới nhất, thông tin cân nặng trong Profile tự động đồng bộ theo.

### 2. Đánh giá Mốc 3
- Hệ thống đã kết nối hoàn chỉnh giữa cơ sở dữ liệu, logic nghiệp vụ C# ở Controller và hiển thị trực quan ngoài View.
- Các thuật toán tính toán (Streak, BMI, Badge, Calendar, PDF) chạy ổn định, phản hồi nhanh và chính xác.
- API bảo mật JWT hoạt động đúng thiết kế, sẵn sàng tích hợp với ứng dụng Mobile.
