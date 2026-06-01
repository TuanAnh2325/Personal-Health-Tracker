using Microsoft.AspNetCore.Identity;

namespace PersonalHealthTracker.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public double HeightCm { get; set; }
    public double WeightKg { get; set; }
    public DateTime DateOfBirth { get; set; }

    // Goal values
    public int TargetCalories { get; set; } = 2000;
    public int TargetSteps { get; set; } = 8000;
    public double TargetSleepHours { get; set; } = 7.5;
    public int TargetWaterIntakeMl { get; set; } = 2000;
    public double TargetWeightKg { get; set; } = 70.0;

    // Medical & Medications Info
    public string MedicalConditions { get; set; } = string.Empty;
    public string MedicationsSchedule { get; set; } = string.Empty;

    public virtual ICollection<HealthLog>? HealthLogs { get; set; }
}
