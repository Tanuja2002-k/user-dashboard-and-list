using Microsoft.AspNetCore.Mvc;
using ZymrDashboardMvc.Models;
using ZymrDashboardMvc.Services;

namespace ZymrDashboardMvc.Controllers;

public class UsersController(IUserService userService) : Controller
{
    private const string CreateEditView = "~/Views/Users/CreateEdit.cshtml";
    public async Task<IActionResult> Index(string? q, string? sort = "name", int page = 1, int pageSize = 10, CancellationToken ct = default)
    {
        var users = await userService.GetUsersAsync(ct);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var query = q.Trim().ToLowerInvariant();
            users = users.Where(u =>
                (u.name ?? string.Empty).ToLowerInvariant().Contains(query) ||
                (u.location ?? string.Empty).ToLowerInvariant().Contains(query)
            ).ToList();
        }

        users = sort?.ToLowerInvariant() switch
        {
            "date" => users.OrderByDescending(u => u.createdAt).ToList(),
            _ => users.OrderBy(u => u.name).ToList()
        };

        var total = users.Count;
        var items = users.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        ViewBag.Query = q;
        ViewBag.Sort = sort;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.Total = total;

        return View(items);
    }
    // --- CRUD Operations ---
    public IActionResult Create()
    {
        return View(CreateEditView, new UserDto()); // Empty form for create
    }

    // GET: /Users/Edit/5
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var user = await userService.GetUserByIdAsync(id, ct);
        if (user == null)
            return NotFound();

        return View("CreateEdit", user); // Pass user to same view
    }

    // POST: Save (handles both Create & Edit)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(UserDto user, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View("CreateEdit", user);

        if (user.id == 0) // Create
        {
            user.createdAt = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            await userService.AddUserAsync(user, ct);
        }
        else // Edit
        {
            await userService.UpdateUserAsync(user.id, user, ct);
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Users/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        await userService.DeleteUserAsync(id, ct);
        return RedirectToAction(nameof(Index));
    }
}






