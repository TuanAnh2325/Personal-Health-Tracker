using PersonalHealthTracker.Models;

namespace PersonalHealthTracker.ViewModels;

public class BadgeModel
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string ColorClass { get; set; } = string.Empty;
}

public class DashboardViewModel
{
    // Profile & BMI info
    public double CurrentWeight { get; set; }
    public double Height { get; set; }
    public double Bmi => Height > 0 ? Math.Round(CurrentWeight / Math.Pow(Height / 100, 2), 1) : 0;
    public string BmiCategory
    {
        get
        {
            if (Bmi < 18.5) return "Thiếu cân";
            if (Bmi < 24.9) return "Bình thường";
            if (Bmi < 29.9) return "Tiền béo phì";
            return "Béo phì";
        }
    }

    // Today's metrics
    public int TodayCalories { get; set; }
    public int TodaySteps { get; set; }
    public double TodaySleep { get; set; }
    public int TodayWater { get; set; }
    public int TodayHeartRate { get; set; }

    // Target Goals
    public int TargetCalories { get; set; }
    public int TargetSteps { get; set; }
    public double TargetSleepHours { get; set; }
    public int TargetWaterIntakeMl { get; set; }
    public double TargetWeightKg { get; set; }

    // Gamification
    public int StreakDays { get; set; }
    public List<BadgeModel> Badges { get; set; } = new();

    // Health Insights & Alerts
    public List<string> HealthInsights { get; set; } = new();

    // Medical Conditions & Medications Schedule
    public string MedicalConditions { get; set; } = string.Empty;
    public string MedicationsSchedule { get; set; } = string.Empty;

    // Recent records
    public List<HealthLog> RecentLogs { get; set; } = new();
    
    // For Chart.js representation (past 7 days)
    public List<string> ChartLabels { get; set; } = new();
    public List<int> ChartCalories { get; set; } = new();
    public List<int> ChartSteps { get; set; } = new();
    public List<double> ChartSleep { get; set; } = new();
    public List<int> ChartWater { get; set; } = new();
    public List<int> ChartHeartRate { get; set; } = new();
}
