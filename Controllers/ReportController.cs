using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartyTicketManager.Data;
using PartyTicketManager.ViewModels;

namespace PartyTicketManager.Controllers;

/// <summary>
/// Controller báo cáo, bao gồm báo cáo bán hàng và báo cáo bàn.
/// </summary>
[Authorize]
public class ReportController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    /// <summary>
    /// Khởi tạo controller với context và user manager.
    /// </summary>
    /// <param name="db">Context cơ sở dữ liệu.</param>
    /// <param name="userManager">Quản lý người dùng.</param>
    public ReportController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    /// <summary>
    /// Hiển thị báo cáo bán hàng (số vé bán và check-in theo nhân viên).
    /// </summary>
    /// <returns>View báo cáo bán hàng.</returns>
    [Authorize(Roles = "SalesManager,IT")]
    public async Task<IActionResult> SalesReport()
    {
        var users = await _userManager.Users.ToDictionaryAsync(u => u.Id, u => u.Email ?? u.UserName ?? u.Id);
        var rows = await _db.Tickets
            .Where(t => t.CheckInStatus != "cancelled")
            .GroupBy(t => t.CreatedBy)
            .Select(g => new { UserId = g.Key, Sold = g.Count(), CheckedIn = g.Count(t => t.CheckInStatus == "checked-in") })
            .ToListAsync();

        var model = rows.Select(r => new SalesReportRowViewModel
        {
            SaleStaff = r.UserId != null && users.TryGetValue(r.UserId, out var name) ? name : "N/A",
            Sold = r.Sold,
            CheckedIn = r.CheckedIn
        }).OrderByDescending(r => r.Sold).ToList();

        return View(model);
    }

    /// <summary>
    /// Hiển thị báo cáo bàn (sức chứa, vé bán, check-in, số người thực tế).
    /// </summary>
    /// <returns>View báo cáo bàn.</returns>
    [Authorize(Roles = "FBManager,IT")]
    public async Task<IActionResult> TableReport()
    {
        var model = await _db.Tables
            .Where(t => t.Status == "active")
            .Select(t => new TableReportRowViewModel
            {
                TableNumber = t.TableNumber,
                Location = t.Location,
                Capacity = t.Capacity,
                Sold = t.Tickets.Count(x => x.CheckInStatus != "cancelled"),
                CheckedIn = t.Tickets.Count(x => x.CheckInStatus == "checked-in"),
                Actual = t.OccupancyLogs.OrderByDescending(l => l.UpdatedAt).Select(l => l.ActualPeopleCount).FirstOrDefault()
            })
            .OrderBy(t => t.TableNumber)
            .ToListAsync();
        return View(model);
    }
}
