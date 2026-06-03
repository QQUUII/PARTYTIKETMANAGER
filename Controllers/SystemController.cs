using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartyTicketManager.Data;
using PartyTicketManager.ViewModels;

namespace PartyTicketManager.Controllers;

/// <summary>
/// Controller hệ thống, bao gồm nhật ký và sao lưu dữ liệu.
/// </summary>
[Authorize(Roles = "IT")]
public class SystemController : Controller
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Khởi tạo controller với context cơ sở dữ liệu.
    /// </summary>
    /// <param name="db">Context cơ sở dữ liệu.</param>
    public SystemController(ApplicationDbContext db) => _db = db;

    /// <summary>
    /// Hiển thị nhật ký hệ thống (tạo vé, check-in, cập nhật hiện trường).
    /// </summary>
    /// <returns>View nhật ký.</returns>
    public async Task<IActionResult> Logs()
    {
        var ticketEvents = await _db.Tickets
            .Include(t => t.Table)
            .Select(t => new
            {
                Time = t.CheckedInAt ?? t.CreatedAt,
                Type = t.CheckedInAt == null ? "Tạo vé" : "Check-in",
                t.GuestName,
                TableNumber = t.Table!.TableNumber,
                t.CheckInStatus
            })
            .ToListAsync();

        var occupancyEvents = await _db.TableOccupancyLogs
            .Include(l => l.Table)
            .Select(l => new
            {
                Time = l.UpdatedAt,
                Type = "Cập nhật hiện trường",
                TableNumber = l.Table!.TableNumber,
                l.ActualPeopleCount
            })
            .ToListAsync();

        var ticketLogs = ticketEvents.Select(t => new SystemLogRowViewModel
        {
            Time = t.Time,
            Type = t.Type,
            Message = $"{t.GuestName} - bàn {t.TableNumber} - {t.CheckInStatus}"
        });
        var occupancyLogs = occupancyEvents.Select(l => new SystemLogRowViewModel
        {
            Time = l.Time,
            Type = l.Type,
            Message = $"Bàn {l.TableNumber}: {l.ActualPeopleCount} người"
        });
        var model = ticketLogs.Concat(occupancyLogs).OrderByDescending(x => x.Time).Take(200).ToList();
        return View(model);
    }

    /// <summary>
    /// Sao lưu dữ liệu hệ thống dưới dạng JSON.
    /// </summary>
    /// <returns>JSON với dữ liệu sao lưu.</returns>
    public async Task<IActionResult> Backup()
    {
        var payload = new
        {
            ExportedAt = DateTime.UtcNow,
            Tables = await _db.Tables.AsNoTracking().ToListAsync(),
            Tickets = await _db.Tickets.AsNoTracking().ToListAsync(),
            TableOccupancyLogs = await _db.TableOccupancyLogs.AsNoTracking().ToListAsync()
        };
        return Json(payload);
    }
}
