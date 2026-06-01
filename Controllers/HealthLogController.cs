using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalHealthTracker.Data;
using PersonalHealthTracker.Models;
using PersonalHealthTracker.ViewModels;
using System.Text;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PersonalHealthTracker.Controllers;

[Authorize]
public class HealthLogController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public HealthLogController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int? month = null, int? year = null)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var targetMonth = month ?? DateTime.Today.Month;
        var targetYear = year ?? DateTime.Today.Year;

        int pageSize = 10;
        var query = _context.HealthLogs
            .Where(l => l.UserId == user.Id && l.LogDate.Month == targetMonth && l.LogDate.Year == targetYear)
            .OrderByDescending(l => l.LogDate);

        int totalItems = await query.CountAsync();
        var logs = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        
        var logsInMonth = await query.Select(l => new { l.LogDate.Date, l.Id }).ToListAsync();
        ViewBag.LoggedDatesDict = logsInMonth.ToDictionary(l => l.Date, l => l.Id);
        
        ViewBag.TargetMonth = targetMonth;
        ViewBag.TargetYear = targetYear;

        return View(logs);
    }

    [HttpGet]
    public IActionResult Create([FromQuery] string? date)
    {
        var targetDate = DateTime.Today;
        if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out var parsedDate))
        {
            targetDate = parsedDate;
        }
        return View(new HealthLogViewModel { LogDate = targetDate });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HealthLogViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // Check if log already exists for this date
        var existingLog = await _context.HealthLogs
            .FirstOrDefaultAsync(l => l.UserId == user.Id && l.LogDate.Date == model.LogDate.Date);

        if (existingLog != null)
        {
            ModelState.AddModelError("LogDate", "Bạn đã ghi nhật ký cho ngày này rồi. Vui lòng chỉnh sửa bản ghi cũ.");
            return View(model);
        }

        var log = new HealthLog
        {
            UserId = user.Id,
            LogDate = model.LogDate,
            Calories = model.Calories ?? 0,
            Steps = model.Steps ?? 0,
            SleepHours = model.SleepHours ?? 0,
            WaterIntakeMl = model.WaterIntakeMl ?? 0,
            HeartRateBpm = model.HeartRateBpm ?? 0,
            WeightKg = model.WeightKg ?? user.WeightKg
        };

        // Also update the current weight in user profile to match the latest log if it's the newest log
        var newestLogDate = await _context.HealthLogs
            .Where(l => l.UserId == user.Id)
            .MaxAsync(l => (DateTime?)l.LogDate);

        if (newestLogDate == null || model.LogDate >= newestLogDate)
        {
            user.WeightKg = log.WeightKg;
            await _userManager.UpdateAsync(user);
        }

        _context.HealthLogs.Add(log);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ghi nhật ký thành công!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var log = await _context.HealthLogs
            .FirstOrDefaultAsync(l => l.Id == id && l.UserId == user.Id);

        if (log == null) return NotFound();

        var model = new HealthLogViewModel
        {
            Id = log.Id,
            LogDate = log.LogDate,
            Calories = log.Calories,
            Steps = log.Steps,
            SleepHours = log.SleepHours,
            WaterIntakeMl = log.WaterIntakeMl,
            HeartRateBpm = log.HeartRateBpm,
            WeightKg = log.WeightKg
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HealthLogViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var log = await _context.HealthLogs
            .FirstOrDefaultAsync(l => l.Id == id && l.UserId == user.Id);

        if (log == null) return NotFound();

        // Check if log date changed and conflicts with another log
        if (log.LogDate.Date != model.LogDate.Date)
        {
            var conflictingLog = await _context.HealthLogs
                .FirstOrDefaultAsync(l => l.UserId == user.Id && l.LogDate.Date == model.LogDate.Date && l.Id != id);

            if (conflictingLog != null)
            {
                ModelState.AddModelError("LogDate", "Đã có bản ghi nhật ký khác cho ngày được chọn.");
                return View(model);
            }
        }

        log.LogDate = model.LogDate;
        log.Calories = model.Calories ?? 0;
        log.Steps = model.Steps ?? 0;
        log.SleepHours = model.SleepHours ?? 0;
        log.WaterIntakeMl = model.WaterIntakeMl ?? 0;
        log.HeartRateBpm = model.HeartRateBpm ?? 0;
        log.WeightKg = model.WeightKg ?? user.WeightKg;

        _context.Update(log);
        await _context.SaveChangesAsync();

        // Keep profile weight in sync if this is the latest log
        var latestLog = await _context.HealthLogs
            .Where(l => l.UserId == user.Id)
            .OrderByDescending(l => l.LogDate)
            .FirstOrDefaultAsync();

        if (latestLog != null && latestLog.Id == log.Id)
        {
            user.WeightKg = log.WeightKg;
            await _userManager.UpdateAsync(user);
        }

        TempData["SuccessMessage"] = "Cập nhật nhật ký thành công!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var log = await _context.HealthLogs
            .FirstOrDefaultAsync(l => l.Id == id && l.UserId == user.Id);

        if (log == null) return NotFound();

        _context.HealthLogs.Remove(log);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Xóa nhật ký thành công!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ExportPdf()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var logs = await _context.HealthLogs
            .Where(l => l.UserId == user.Id)
            .OrderByDescending(l => l.LogDate)
            .ToListAsync();

        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.Arial));

                page.Header().Element(compose => 
                {
                    compose.Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("BÁO CÁO NHẬT KÝ SỨC KHỎE").FontSize(20).SemiBold().FontColor(Colors.Blue.Darken2);
                            col.Item().Text($"Họ và tên: {user.FullName}");
                            col.Item().Text($"Email: {user.Email}");
                            col.Item().Text($"Ngày xuất báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm}");
                        });
                    });
                });

                page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                {
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().BorderBottom(1).Padding(5).Text("Ngày ghi").SemiBold();
                            header.Cell().BorderBottom(1).Padding(5).Text("Cân nặng").SemiBold();
                            header.Cell().BorderBottom(1).Padding(5).Text("Calo").SemiBold();
                            header.Cell().BorderBottom(1).Padding(5).Text("Bước chân").SemiBold();
                            header.Cell().BorderBottom(1).Padding(5).Text("Giấc ngủ").SemiBold();
                            header.Cell().BorderBottom(1).Padding(5).Text("Nước uống").SemiBold();
                            header.Cell().BorderBottom(1).Padding(5).Text("Nhịp tim").SemiBold();
                        });

                        foreach (var log in logs)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(log.LogDate.ToString("dd/MM/yyyy"));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{log.WeightKg} kg");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{log.Calories} kcal");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{log.Steps}");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{log.SleepHours} h");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{log.WaterIntakeMl} ml");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{log.HeartRateBpm} bpm");
                        }
                    });
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Trang ");
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        });

        var pdfBytes = document.GeneratePdf();
        return File(pdfBytes, "application/pdf", $"BaoCao_SucKhoe_{DateTime.Today:yyyyMMdd}.pdf");
    }
}
