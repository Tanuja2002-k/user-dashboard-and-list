using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using ZymrDashboardMvc.Models;
using ZymrDashboardMvc.Services;

namespace ZymrDashboardMvc.Controllers;

public class DashboardController : Controller
{
    private readonly IUserService _userService;

    public DashboardController(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var users = await _userService.GetUsersAsync(ct);
        var vm = BuildDashboard(users);
        return View(vm);
    }

    private static DashboardViewModel BuildDashboard(List<UserDto> users)
    {
        var vm = new DashboardViewModel
        {
            TotalUsers = users.Count
        };

        var now = DateTimeOffset.UtcNow;
        var start = now.Date.AddDays(-29);
        var dayBuckets = Enumerable.Range(0, 30).Select(i => start.AddDays(i)).ToArray();
        var createdPerDay = dayBuckets.ToDictionary(d => d.Date, d => 0);

        foreach (var u in users)
        {
            if (DateTimeOffset.TryParse(u.createdAt, out var ts))
            {
                var day = ts.UtcDateTime.Date;
                if (createdPerDay.ContainsKey(day)) createdPerDay[day]++;
            }
        }

        var labels = createdPerDay.Keys.OrderBy(d => d)
            .Select(d => d.ToString("MM-dd")).ToList();
        var counts = createdPerDay.OrderBy(kv => kv.Key)
            .Select(kv => kv.Value).ToList();

        int withAvatar = users.Count(u => !string.IsNullOrWhiteSpace(u.avatar));
        int withoutAvatar = users.Count - withAvatar;

        var hours = new int[24];
        foreach (var u in users)
        {
            if (DateTimeOffset.TryParse(u.createdAt, out var ts))
            {
                hours[ts.UtcDateTime.Hour]++;
            }
        }

        var recent = users.Where(u => DateTimeOffset.TryParse(u.createdAt, out _))
                          .OrderByDescending(u => DateTimeOffset.Parse(u.createdAt!))
                          .Take(5).ToList();

        vm.CreatedPerDayLabelsJson = JsonSerializer.Serialize(labels);
        vm.CreatedPerDayCountsJson = JsonSerializer.Serialize(counts);
        vm.AvatarCountsJson = JsonSerializer.Serialize(new[] { withAvatar, withoutAvatar });
        vm.SignupHoursCountsJson = JsonSerializer.Serialize(hours);
        vm.RecentUsers = recent;
        return vm;
    }
}


