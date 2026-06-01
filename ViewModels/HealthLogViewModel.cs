using System.ComponentModel.DataAnnotations;

namespace PersonalHealthTracker.ViewModels;

public class HealthLogViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ngày ghi nhật ký là bắt buộc")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày ghi")]
    public DateTime LogDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Vui lòng nhập lượng Calo")]
    [Range(0, 10000, ErrorMessage = "Lượng Calo tiêu thụ phải từ 0 đến 10,000 kcal")]
    [Display(Name = "Calo hấp thụ (kcal)")]
    public int? Calories { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số bước chân")]
    [Range(0, 100000, ErrorMessage = "Số bước chân phải từ 0 đến 100,000 bước")]
    [Display(Name = "Số bước chân")]
    public int? Steps { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập thời gian ngủ")]
    [Range(0, 24, ErrorMessage = "Thời gian ngủ phải từ 0 đến 24 giờ")]
    [Display(Name = "Thời gian ngủ (giờ)")]
    public double? SleepHours { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lượng nước uống")]
    [Range(0, 10000, ErrorMessage = "Lượng nước uống phải từ 0 đến 10,000 ml")]
    [Display(Name = "Nước uống (ml)")]
    public int? WaterIntakeMl { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nhịp tim")]
    [Range(0, 300, ErrorMessage = "Nhịp tim phải từ 0 đến 300 bpm")]
    [Display(Name = "Nhịp tim (bpm)")]
    public int? HeartRateBpm { get; set; }

    [Range(20, 300, ErrorMessage = "Cân nặng phải từ 20kg đến 300kg")]
    [Display(Name = "Cân nặng hiện tại (kg)")]
    public double? WeightKg { get; set; }
}
