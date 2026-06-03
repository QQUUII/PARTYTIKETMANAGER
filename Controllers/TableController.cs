using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartyTicketManager.Data;
using PartyTicketManager.Models;

namespace PartyTicketManager.Controllers;

/// <summary>
/// Controller quản lý bàn tiệc, bao gồm xem, tạo, chỉnh sửa và xóa bàn.
/// </summary>
[Authorize]
public class TableController : Controller
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Khởi tạo controller với context cơ sở dữ liệu.
    /// </summary>
    /// <param name="db">Context cơ sở dữ liệu.</param>
    public TableController(ApplicationDbContext db) => _db = db;

    /// <summary>
    /// Hiển thị danh sách bàn đang hoạt động.
    /// </summary>
    /// <returns>View danh sách bàn.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager,FBManager,FBStaff")]
    public async Task<IActionResult> Index()
    {
        var tables = await _db.Tables
            .Include(t => t.Tickets)
            .Where(t => t.Status == "active")
            .OrderBy(t => t.TableNumber)
            .ToListAsync();
        return View(tables);
    }

    /// <summary>
    /// Hiển thị form tạo bàn mới.
    /// </summary>
    /// <returns>View form tạo bàn.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager")]
    public IActionResult Create() => View(new PartyTable());

    /// <summary>
    /// Xử lý tạo bàn mới từ form.
    /// </summary>
    /// <param name="model">Dữ liệu bàn từ form.</param>
    /// <returns>Chuyển hướng đến danh sách nếu thành công.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PartyTable model)
    {
        if (await _db.Tables.AnyAsync(t => t.TableNumber == model.TableNumber && t.Status == "active"))
        {
            ModelState.AddModelError(nameof(model.TableNumber), "Số bàn đã tồn tại.");
        }

        if (!ModelState.IsValid) return View(model);

        model.CreatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);
        model.CreatedAt = DateTime.UtcNow;
        model.Status = "active";
        _db.Tables.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Hiển thị form chỉnh sửa bàn.
    /// </summary>
    /// <param name="id">ID của bàn.</param>
    /// <returns>View form chỉnh sửa.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager")]
    public async Task<IActionResult> Edit(int id)
    {
        var table = await _db.Tables.FindAsync(id);
        return table is null ? NotFound() : View(table);
    }

    /// <summary>
    /// Xử lý chỉnh sửa bàn từ form.
    /// </summary>
    /// <param name="id">ID của bàn.</param>
    /// <param name="model">Dữ liệu bàn từ form.</param>
    /// <returns>Chuyển hướng đến danh sách nếu thành công.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PartyTable model)
    {
        if (id != model.Id) return BadRequest();
        if (await _db.Tables.AnyAsync(t => t.Id != id && t.TableNumber == model.TableNumber && t.Status == "active"))
        {
            ModelState.AddModelError(nameof(model.TableNumber), "Số bàn đã tồn tại.");
        }

        if (!ModelState.IsValid) return View(model);

        var table = await _db.Tables.FindAsync(id);
        if (table is null) return NotFound();
        table.TableNumber = model.TableNumber;
        table.Capacity = model.Capacity;
        table.Location = model.Location;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Xóa bàn (đặt trạng thái inactive).
    /// </summary>
    /// <param name="id">ID của bàn.</param>
    /// <returns>Chuyển hướng đến danh sách.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager,IT")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var table = await _db.Tables.FindAsync(id);
        if (table is not null)
        {
            table.Status = "inactive";
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
