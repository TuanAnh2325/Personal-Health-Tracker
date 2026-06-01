using System.ComponentModel.DataAnnotations;

namespace PersonalHealthTracker.ViewModels;

public class ProfileViewModel
{
    [Required(ErrorMessage = "Họ và tên là bắt buộc")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Chiều cao là bắt buộc")]
    [Range(50, 250, ErrorMessage = "Chiều cao phải từ 50cm đến 250cm")]
    [Display(Name = "Chiều cao (cm)")]
    public double HeightCm { get; set; }

    [Required(ErrorMessage = "Cân nặng là bắt buộc")]
    [Range(20, 300, ErrorMessage = "Cân nặng phải từ 20kg đến 300kg")]
    [Display(Name = "Cân nặng (kg)")]
    public double WeightKg { get; set; }

    [Required(ErrorMessage = "Ngày sinh là bắt buộc")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime DateOfBirth { get; set; }

    // Target Goals
    [Required(ErrorMessage = "Mục tiêu Calo là bắt buộc")]
    [Range(500, 10000, ErrorMessage = "Mục tiêu Calo phải từ 500 kcal đến 10,000 kcal")]
    [Display(Name = "Mục tiêu Calo (kcal)")]
    public int TargetCalories { get; set; }

    [Required(ErrorMessage = "Mục tiêu Bước chân là bắt buộc")]
    [Range(100, 100000, ErrorMessage = "Mục tiêu Bước chân phải từ 100 đến 100,000 bước")]
    [Display(Name = "Mục tiêu Bước chân")]
    public int TargetSteps { get; set; }

    [Required(ErrorMessage = "Mục tiêu thời gian ngủ là bắt buộc")]
    [Range(2, 24, ErrorMessage = "Mục tiêu ngủ phải từ 2 giờ đến 24 giờ")]
    [Display(Name = "Mục tiêu Giấc ngủ (giờ)")]
    public double TargetSleepHours { get; set; }

    [Required(ErrorMessage = "Mục tiêu nước uống là bắt buộc")]
    [Range(100, 10000, ErrorMessage = "Mục tiêu nước uống phải từ 100 ml đến 10,000 ml")]
    [Display(Name = "Mục tiêu Nước uống (ml)")]
    public int TargetWaterIntakeMl { get; set; }

    [Required(ErrorMessage = "Mục tiêu cân nặng là bắt buộc")]
    [Range(20, 300, ErrorMessage = "Mục tiêu cân nặng phải từ 20 kg đến 300 kg")]
    [Display(Name = "Cân nặng mục tiêu (kg)")]
    public double TargetWeightKg { get; set; }

    // Medical Conditions & Medications Schedule
    [Display(Name = "Bệnh nền / Dị ứng")]
    public string MedicalConditions { get; set; } = string.Empty;

    [Display(Name = "Lịch trình uống thuốc")]
    public string MedicationsSchedule { get; set; } = string.Empty;
}
