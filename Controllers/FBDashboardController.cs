using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartyTicketManager.Data;
using PartyTicketManager.Models;
using PartyTicketManager.ViewModels;

namespace PartyTicketManager.Controllers;

/// <summary>
/// Controller bảng điều khiển F&B, quản lý tình trạng bàn và số người thực tế.
/// </summary>
[Authorize(Roles = "FBStaff,FBManager")]
public class FBDashboardController : Controller
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Khởi tạo controller với context cơ sở dữ liệu.
    /// </summary>
    /// <param name="db">Context cơ sở dữ liệu.</param>
    public FBDashboardController(ApplicationDbContext db) => _db = db;

    /// <summary>
    /// Hiển thị danh sách bàn với tình trạng hiện tại.
    /// </summary>
    /// <returns>View danh sách bàn.</returns>
    public async Task<IActionResult> Index()
    {
        var tables = await _db.Tables
            .Where(t => t.Status == "active")
            .Select(t => new TableOccupancyViewModel
            {
                TableId = t.Id,
                TableNumber = t.TableNumber,
                Location = t.Location,
                Capacity = t.Capacity,
                SoldTickets = t.Tickets.Count(x => x.CheckInStatus != "cancelled"),
                LatestActualPeopleCount = t.OccupancyLogs.OrderByDescending(l => l.UpdatedAt).Select(l => l.ActualPeopleCount).FirstOrDefault()
            })
            .OrderBy(t => t.TableNumber)
            .ToListAsync();

        return View(tables);
    }

    /// <summary>
    /// Hiển thị form chỉnh sửa số người thực tế cho bàn.
    /// </summary>
    /// <param name="tableId">ID của bàn.</param>
    /// <returns>View form chỉnh sửa.</returns>
    [Authorize(Roles = "FBStaff")]
    public async Task<IActionResult> Edit(int tableId)
    {
        var table = await _db.Tables
            .Where(t => t.Id == tableId && t.Status == "active")
            .Select(t => new TableOccupancyViewModel
            {
                TableId = t.Id,
                TableNumber = t.TableNumber,
                Location = t.Location,
                Capacity = t.Capacity,
                SoldTickets = t.Tickets.Count(x => x.CheckInStatus != "cancelled"),
                LatestActualPeopleCount = t.OccupancyLogs.OrderByDescending(l => l.UpdatedAt).Select(l => l.ActualPeopleCount).FirstOrDefault()
            })
            .FirstOrDefaultAsync();

        return table is null ? NotFound() : View(table);
    }

    /// <summary>
    /// Xử lý cập nhật số người thực tế từ form.
    /// </summary>
    /// <param name="tableId">ID của bàn.</param>
    /// <param name="actualPeopleCount">Số người thực tế.</param>
    /// <returns>Chuyển hướng đến danh sách.</returns>
    [Authorize(Roles = "FBStaff")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int tableId, int actualPeopleCount)
    {
        if (actualPeopleCount < 0)
        {
            ModelState.AddModelError(nameof(actualPeopleCount), "Số người không hợp lệ.");
        }

        var table = await _db.Tables.FirstOrDefaultAsync(t => t.Id == tableId && t.Status == "active");
        if (table is null) return NotFound();

        if (!ModelState.IsValid)
        {
            return View(new TableOccupancyViewModel
            {
                TableId = table.Id,
                TableNumber = table.TableNumber,
                Location = table.Location,
                Capacity = table.Capacity,
                SoldTickets = await _db.Tickets.CountAsync(x => x.TableId == tableId && x.CheckInStatus != "cancelled"),
                LatestActualPeopleCount = actualPeopleCount
            });
        }

        await SaveOccupancyAsync(tableId, actualPeopleCount);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Cập nhật nhanh số người thực tế.
    /// </summary>
    /// <param name="tableId">ID của bàn.</param>
    /// <param name="actualPeopleCount">Số người thực tế.</param>
    /// <returns>Chuyển hướng đến danh sách.</returns>
    [Authorize(Roles = "FBStaff")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOccupancy(int tableId, int actualPeopleCount)
    {
        if (actualPeopleCount < 0)
        {
            TempData["Error"] = "Số người không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }

        await SaveOccupancyAsync(tableId, actualPeopleCount);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Lưu nhật ký tình trạng bàn.
    /// </summary>
    /// <param name="tableId">ID của bàn.</param>
    /// <param name="actualPeopleCount">Số người thực tế.</param>
    private async Task SaveOccupancyAsync(int tableId, int actualPeopleCount)
    {
        _db.TableOccupancyLogs.Add(new TableOccupancyLog
        {
            TableId = tableId,
            ActualPeopleCount = actualPeopleCount,
            UpdatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier),
            UpdatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
    }
}
