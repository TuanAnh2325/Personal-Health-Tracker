using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalHealthTracker.Data;
using PersonalHealthTracker.Models;
using PersonalHealthTracker.ViewModels;

namespace PersonalHealthTracker.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var today = DateTime.Today;

        // Get today's log if it exists
        var todayLog = await _context.HealthLogs
            .FirstOrDefaultAsync(l => l.UserId == user.Id && l.LogDate.Date == today);

        // Get all logs of the user to calculate streaks and badges
        var allLogs = await _context.HealthLogs
            .Where(l => l.UserId == user.Id)
            .OrderByDescending(l => l.LogDate)
            .ToListAsync();

        // Get past 7 logs to draw chart
        var recentLogs = allLogs.Take(7).ToList();

        // Order ascending so the chart goes from past to present
        var chartLogs = recentLogs.OrderBy(l => l.LogDate).ToList();

        // 1. Calculate Streak
        int streak = CalculateStreak(allLogs);

        // 2. Generate Badges
        var badges = GetBadges(allLogs, streak);

        // 3. Generate Insights & Alerts
        var insights = GetInsights(user, todayLog, allLogs);

        var model = new DashboardViewModel
        {
            CurrentWeight = user.WeightKg,
            Height = user.HeightCm,
            TodayCalories = todayLog?.Calories ?? 0,
            TodaySteps = todayLog?.Steps ?? 0,
            TodaySleep = todayLog?.SleepHours ?? 0,
            TodayWater = todayLog?.WaterIntakeMl ?? 0,
            TodayHeartRate = todayLog?.HeartRateBpm ?? 0,

            // Goals
            TargetCalories = user.TargetCalories > 0 ? user.TargetCalories : 2000,
            TargetSteps = user.TargetSteps > 0 ? user.TargetSteps : 8000,
            TargetSleepHours = user.TargetSleepHours > 0 ? user.TargetSleepHours : 7.5,
            TargetWaterIntakeMl = user.TargetWaterIntakeMl > 0 ? user.TargetWaterIntakeMl : 2000,
            TargetWeightKg = user.TargetWeightKg > 0 ? user.TargetWeightKg : 70.0,

            // Gamification
            StreakDays = streak,
            Badges = badges,

            // Insights & Medical
            HealthInsights = insights,
            MedicalConditions = user.MedicalConditions ?? string.Empty,
            MedicationsSchedule = user.MedicationsSchedule ?? string.Empty,

            RecentLogs = recentLogs
        };

        // Populate Chart Data
        foreach (var log in chartLogs)
        {
            model.ChartLabels.Add(log.LogDate.ToString("dd/MM"));
            model.ChartCalories.Add(log.Calories);
            model.ChartSteps.Add(log.Steps);
            model.ChartSleep.Add(log.SleepHours);
            model.ChartWater.Add(log.WaterIntakeMl);
            model.ChartHeartRate.Add(log.HeartRateBpm);
        }

        return View(model);
    }

    private int CalculateStreak(List<HealthLog> logs)
    {
        if (!logs.Any()) return 0;

        var loggedDates = logs
            .Select(l => l.LogDate.Date)
            .Distinct()
            .OrderByDescending(d => d)
            .ToList();

        var today = DateTime.Today;
        
        // If there's no log today and no log yesterday, the streak is broken (0)
        if (loggedDates[0] < today.AddDays(-1))
        {
            return 0;
        }

        int streak = 0;
        DateTime expectedDate = loggedDates[0];

        foreach (var date in loggedDates)
        {
            if (date == expectedDate)
            {
                streak++;
                expectedDate = expectedDate.AddDays(-1);
            }
            else
            {
                break; // Streak broken
            }
        }

        return streak;
    }

    private List<BadgeModel> GetBadges(List<HealthLog> logs, int streak)
    {
        var list = new List<BadgeModel>();

        if (logs.Any(l => l.Steps >= 10000))
        {
            list.Add(new BadgeModel
            {
                Name = "Vận Động Viên",
                Description = "Đạt trên 10,000 bước chân trong một ngày.",
                Icon = "fa-solid fa-person-running",
                ColorClass = "bg-success"
            });
        }

        if (logs.Any(l => l.WaterIntakeMl >= 2500))
        {
            list.Add(new BadgeModel
            {
                Name = "Người Cá",
                Description = "Uống trên 2,500 ml nước trong một ngày.",
                Icon = "fa-solid fa-droplet",
                ColorClass = "bg-primary"
            });
        }

        if (logs.Any(l => l.SleepHours >= 7.5))
        {
            list.Add(new BadgeModel
            {
                Name = "Gấu Ngủ Ngon",
                Description = "Ngủ đủ trên 7.5 giờ trong một ngày.",
                Icon = "fa-solid fa-moon",
                ColorClass = "bg-info"
            });
        }

        if (streak >= 5)
        {
            list.Add(new BadgeModel
            {
                Name = "Bảo Trì Kỷ Lục",
                Description = "Duy trì ghi nhật ký liên tục từ 5 ngày trở lên.",
                Icon = "fa-solid fa-fire",
                ColorClass = "bg-danger"
            });
        }

        if (logs.Any(l => l.HeartRateBpm >= 60 && l.HeartRateBpm <= 80))
        {
            list.Add(new BadgeModel
            {
                Name = "Trái Tim Vàng",
                Description = "Ghi nhận nhịp tim lúc nghỉ ngơi cực kỳ lý tưởng (60 - 80 bpm).",
                Icon = "fa-solid fa-heart",
                ColorClass = "bg-warning text-dark"
            });
        }

        return list;
    }

    private List<string> GetInsights(ApplicationUser user, HealthLog? todayLog, List<HealthLog> allLogs)
    {
        var list = new List<string>();

        // 1. BMI-based Advice
        double bmi = 0;
        if (user.HeightCm > 0)
        {
            bmi = Math.Round(user.WeightKg / Math.Pow(user.HeightCm / 100, 2), 1);
        }

        if (bmi < 18.5)
        {
            list.Add($"Chỉ số BMI của bạn thấp ({bmi} - Thiếu cân). Nên tăng cường khẩu phần ăn giàu protein, bổ sung calo sạch và kết hợp các bài tập rèn luyện thể lực.");
        }
        else if (bmi < 24.9)
        {
            list.Add($"Chúc mừng! Chỉ số BMI đang ở mức lý tưởng ({bmi} - Bình thường). Hãy duy trì thói quen ăn uống lành mạnh và rèn luyện thể chất hiện tại.");
        }
        else if (bmi < 29.9)
        {
            list.Add($"Chỉ số BMI ở mức ({bmi} - Tiền béo phì). Bạn nên hạn chế tinh bột tinh chế, đồ ăn nhanh ngọt và dành ít nhất 30 phút tập luyện cardio mỗi ngày.");
        }
        else
        {
            list.Add($"Chảnh báo: Chỉ số BMI của bạn là ({bmi} - Béo phì). Nên chủ động thiết lập chế độ giảm calo nạp vào, tham khảo bác sĩ chuyên môn và tăng dần hoạt động thể chất.");
        }

        // 2. Sleep analysis of last 3 days
        var recentSleep = allLogs.Take(3).ToList();
        if (recentSleep.Count >= 2 && recentSleep.Average(l => l.SleepHours) < 5.5)
        {
            list.Add("Cảnh báo giấc ngủ: Bạn đang ngủ trung bình dưới 5.5 giờ trong 3 ngày qua. Thiếu ngủ làm suy giảm miễn dịch, tăng stress và dễ gây tích tụ mỡ thừa.");
        }

        // 3. Today's goal achievements
        if (todayLog != null)
        {
            if (todayLog.Steps >= user.TargetSteps)
            {
                list.Add("Tuyệt vời! Bạn đã hoàn thành xuất sắc mục tiêu số bước chân hằng ngày. Hãy tiếp tục duy trì thói quen đi bộ năng động này nhé!");
            }
            else if (todayLog.Steps < user.TargetSteps * 0.5)
            {
                list.Add("Nhắc nhở vận động: Hôm nay bạn di chuyển khá ít (dưới 50% mục tiêu). Hãy đứng dậy đi lại nhẹ nhàng 5-10 phút sau mỗi giờ làm việc.");
            }

            if (todayLog.WaterIntakeMl < user.TargetWaterIntakeMl)
            {
                list.Add($"Nhắc nhở uống nước: Bạn mới nạp {todayLog.WaterIntakeMl} ml nước hôm nay. Hãy uống thêm nước để đạt mục tiêu {user.TargetWaterIntakeMl} ml giúp cơ thể thanh lọc.");
            }
            else
            {
                list.Add("Chúc mừng! Bạn đã cung cấp đủ nước cho cơ thể hôm nay. Làn da và các cơ quan nội tạng của bạn đang rất biết ơn bạn.");
            }

            if (todayLog.HeartRateBpm > 100)
            {
                list.Add("Cảnh báo nhịp tim: Nhịp tim ghi nhận hôm nay tăng cao (> 100 bpm). Hãy nghỉ ngơi, thở sâu, và hạn chế dùng trà, cà phê hay thuốc lá.");
            }
        }
        else
        {
            list.Add("Nhật ký hôm nay: Bạn chưa ghi nhận nhật ký sức khỏe cho ngày hôm nay. Hãy dành 1 phút để ghi nhận các chỉ số cơ thể nhé!");
        }

        return list;
    }
}
