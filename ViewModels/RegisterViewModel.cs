using System.ComponentModel.DataAnnotations;

namespace PersonalHealthTracker.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Họ và tên là bắt buộc")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email là bắt buộc")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
    [DataType(DataType.Password)]
    [StringLength(100, ErrorMessage = "Mật khẩu phải dài ít nhất {2} ký tự.", MinimumLength = 6)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Xác nhận mật khẩu")]
    [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string ConfirmPassword { get; set; } = string.Empty;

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
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-20);
}
