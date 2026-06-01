using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PersonalHealthTracker.Models;
using PersonalHealthTracker.ViewModels;

namespace PersonalHealthTracker.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("Không tìm thấy người dùng.");
        }

        var model = new ProfileViewModel
        {
            FullName = user.FullName,
            HeightCm = user.HeightCm,
            WeightKg = user.WeightKg,
            DateOfBirth = user.DateOfBirth,
            TargetCalories = user.TargetCalories > 0 ? user.TargetCalories : 2000,
            TargetSteps = user.TargetSteps > 0 ? user.TargetSteps : 8000,
            TargetSleepHours = user.TargetSleepHours > 0 ? user.TargetSleepHours : 7.5,
            TargetWaterIntakeMl = user.TargetWaterIntakeMl > 0 ? user.TargetWaterIntakeMl : 2000,
            TargetWeightKg = user.TargetWeightKg > 0 ? user.TargetWeightKg : 70.0,
            MedicalConditions = user.MedicalConditions ?? string.Empty,
            MedicationsSchedule = user.MedicationsSchedule ?? string.Empty
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("Không tìm thấy người dùng.");
        }

        user.FullName = model.FullName;
        user.HeightCm = model.HeightCm;
        user.WeightKg = model.WeightKg;
        user.DateOfBirth = model.DateOfBirth;
        
        // Save goals & medical details
        user.TargetCalories = model.TargetCalories;
        user.TargetSteps = model.TargetSteps;
        user.TargetSleepHours = model.TargetSleepHours;
        user.TargetWaterIntakeMl = model.TargetWaterIntakeMl;
        user.TargetWeightKg = model.TargetWeightKg;
        user.MedicalConditions = model.MedicalConditions ?? string.Empty;
        user.MedicationsSchedule = model.MedicationsSchedule ?? string.Empty;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }
}
