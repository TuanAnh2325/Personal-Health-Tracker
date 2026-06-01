using Microsoft.AspNetCore.Identity;
using PersonalHealthTracker.Models;

namespace PersonalHealthTracker.Data;

public static class DbInitializer
{
    public static async Task SeedData(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Ensure database is created (just in case)
        context.Database.EnsureCreated();

        // Check if demo user already exists
        var demoEmail = "demo@healthtracker.com";
        var demoUser = await userManager.FindByEmailAsync(demoEmail);

        if (demoUser == null)
        {
            demoUser = new ApplicationUser
            {
                UserName = demoEmail,
                Email = demoEmail,
                FullName = "Người Dùng Demo",
                HeightCm = 175,
                WeightKg = 72.5,
                DateOfBirth = DateTime.Today.AddYears(-25),
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(demoUser, "Password123!");

            if (result.Succeeded)
            {
                // Seed 7 days of logs
                var random = new Random();
                var baseDate = DateTime.Today.AddDays(-6);

                var weightTrend = new double[] { 73.1, 72.9, 72.8, 72.7, 72.6, 72.5, 72.5 };
                var caloriesTrend = new int[] { 2100, 1950, 2200, 2050, 1800, 2300, 2000 };
                var stepsTrend = new int[] { 6500, 8200, 5400, 10200, 7800, 9100, 8500 };
                var sleepTrend = new double[] { 6.5, 7.0, 6.0, 8.0, 7.5, 6.8, 7.2 };
                var waterTrend = new int[] { 1800, 2000, 1500, 2200, 2500, 1900, 2100 };
                var heartRateTrend = new int[] { 76, 72, 75, 70, 73, 78, 72 };

                for (int i = 0; i < 7; i++)
                {
                    var logDate = baseDate.AddDays(i);
                    var log = new HealthLog
                    {
                        UserId = demoUser.Id,
                        LogDate = logDate,
                        WeightKg = weightTrend[i],
                        Calories = caloriesTrend[i],
                        Steps = stepsTrend[i],
                        SleepHours = sleepTrend[i],
                        WaterIntakeMl = waterTrend[i],
                        HeartRateBpm = heartRateTrend[i]
                    };
                    context.HealthLogs.Add(log);
                }

                await context.SaveChangesAsync();
            }
        }
    }
}
