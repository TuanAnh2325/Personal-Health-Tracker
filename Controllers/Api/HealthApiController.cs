using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalHealthTracker.Data;
using PersonalHealthTracker.Models;
using PersonalHealthTracker.ViewModels;
using System.Security.Claims;

namespace PersonalHealthTracker.Controllers.Api;

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/health")]
[ApiController]
public class HealthApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public HealthApiController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var logs = await _context.HealthLogs
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.LogDate)
            .ToListAsync();

        return Ok(logs);
    }

    [HttpPost("logs")]
    public async Task<IActionResult> CreateLog([FromBody] HealthLogViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound("Người dùng không tồn tại.");

        var existingLog = await _context.HealthLogs
            .FirstOrDefaultAsync(l => l.UserId == userId && l.LogDate.Date == model.LogDate.Date);

        if (existingLog != null)
        {
            return BadRequest(new { message = "Đã có bản ghi nhật ký cho ngày này." });
        }

        var log = new HealthLog
        {
            UserId = userId,
            LogDate = model.LogDate,
            Calories = model.Calories ?? 0,
            Steps = model.Steps ?? 0,
            SleepHours = model.SleepHours ?? 0,
            WaterIntakeMl = model.WaterIntakeMl ?? 0,
            HeartRateBpm = model.HeartRateBpm ?? 0,
            WeightKg = model.WeightKg ?? user.WeightKg
        };

        // Sync weight
        var newestLogDate = await _context.HealthLogs
            .Where(l => l.UserId == userId)
            .MaxAsync(l => (DateTime?)l.LogDate);

        if (newestLogDate == null || model.LogDate >= newestLogDate)
        {
            user.WeightKg = log.WeightKg;
            await _userManager.UpdateAsync(user);
        }

        _context.HealthLogs.Add(log);
        await _context.SaveChangesAsync();

        return Ok(log);
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound("Người dùng không tồn tại.");

        var recentLogs = await _context.HealthLogs
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.LogDate)
            .Take(7)
            .ToListAsync();

        var chartLogs = recentLogs.OrderBy(l => l.LogDate).ToList();

        var stats = new
        {
            currentWeight = user.WeightKg,
            height = user.HeightCm,
            bmi = user.HeightCm > 0 ? Math.Round(user.WeightKg / Math.Pow(user.HeightCm / 100, 2), 1) : 0,
            recentLogs = chartLogs.Select(l => new
            {
                date = l.LogDate.ToString("dd/MM"),
                calories = l.Calories,
                steps = l.Steps,
                sleepHours = l.SleepHours,
                waterIntakeMl = l.WaterIntakeMl,
                heartRateBpm = l.HeartRateBpm,
                weightKg = l.WeightKg
            })
        };

        return Ok(stats);
    }
}
