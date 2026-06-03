using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartyTicketManager.Data;
using PartyTicketManager.ViewModels;

namespace PartyTicketManager.Controllers;

/// <summary>
/// Controller quản trị người dùng, bao gồm xem và chỉnh sửa vai trò.
/// </summary>
[Authorize(Roles = "IT")]
public class UserAdminController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    /// <summary>
    /// Khởi tạo controller với user manager.
    /// </summary>
    /// <param name="userManager">Quản lý người dùng.</param>
    public UserAdminController(UserManager<IdentityUser> userManager) => _userManager = userManager;

    /// <summary>
    /// Hiển thị danh sách người dùng với vai trò.
    /// </summary>
    /// <returns>View danh sách người dùng.</returns>
    public async Task<IActionResult> Index()
    {
        var rows = new List<UserAdminRowViewModel>();
        foreach (var user in await _userManager.Users.OrderBy(u => u.Email).ToListAsync())
        {
            var roles = await _userManager.GetRolesAsync(user);
            rows.Add(new UserAdminRowViewModel
            {
                Id = user.Id,
                Email = user.Email ?? user.UserName ?? user.Id,
                IsLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow,
                Roles = string.Join(", ", roles)
            });
        }
        return View(rows);
    }

    /// <summary>
    /// Hiển thị form chỉnh sửa vai trò và khóa người dùng.
    /// </summary>
    /// <param name="id">ID của người dùng.</param>
    /// <returns>View form chỉnh sửa.</returns>
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();
        return View(new UserRoleEditViewModel
        {
            UserId = user.Id,
            Email = user.Email ?? user.UserName ?? user.Id,
            LockUser = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow,
            SelectedRoles = (await _userManager.GetRolesAsync(user)).ToList(),
            AllRoles = SeedData.Roles.ToList()
        });
    }

    /// <summary>
    /// Xử lý chỉnh sửa vai trò và trạng thái khóa từ form.
    /// </summary>
    /// <param name="model">Dữ liệu từ form.</param>
    /// <returns>Chuyển hướng đến danh sách.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UserRoleEditViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user is null) return NotFound();

        var current = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, current);
        await _userManager.AddToRolesAsync(user, model.SelectedRoles.Where(SeedData.Roles.Contains));
        await _userManager.SetLockoutEnabledAsync(user, true);
        await _userManager.SetLockoutEndDateAsync(user, model.LockUser ? DateTimeOffset.UtcNow.AddYears(100) : null);
        return RedirectToAction(nameof(Index));
    }
}
