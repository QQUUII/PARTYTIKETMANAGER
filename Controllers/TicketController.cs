using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartyTicketManager.Data;
using PartyTicketManager.Models;
using PartyTicketManager.Services;
using PartyTicketManager.ViewModels;

namespace PartyTicketManager.Controllers;

/// <summary>
/// Controller quản lý vé tiệc, bao gồm tạo, chỉnh sửa, hủy và xem chi tiết vé.
/// </summary>
public class TicketController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IQrCodeService _qrCodeService;

    /// <summary>
    /// Khởi tạo controller với các dịch vụ cần thiết.
    /// </summary>
    /// <param name="db">Context cơ sở dữ liệu.</param>
    /// <param name="qrCodeService">Dịch vụ tạo mã QR.</param>
    public TicketController(ApplicationDbContext db, IQrCodeService qrCodeService)
    {
        _db = db;
        _qrCodeService = qrCodeService;
    }

    /// <summary>
    /// Hiển thị danh sách vé. Nhân viên bán hàng chỉ thấy vé của mình, quản lý bán hàng thấy tất cả.
    /// </summary>
    /// <returns>View danh sách vé.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager")]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var query = _db.Tickets.Include(t => t.Table).OrderByDescending(t => t.CreatedAt).AsQueryable();
        if (User.IsInRole("SaleStaff"))
        {
            query = query.Where(t => t.CreatedBy == userId);
        }
        return View(await query.ToListAsync());
    }

    /// <summary>
    /// Hiển thị form tạo vé mới.
    /// </summary>
    /// <returns>View form tạo vé.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager")]
    public async Task<IActionResult> Create()
    {
        return View(new TicketCreateViewModel { AvailableTables = await GetAvailableTableItemsAsync() });
    }

    /// <summary>
    /// Xử lý tạo vé mới từ form.
    /// </summary>
    /// <param name="model">Dữ liệu từ form.</param>
    /// <returns>Chuyển hướng đến chi tiết vé nếu thành công, ngược lại quay lại form.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketCreateViewModel model)
    {
        if (!await HasSeatAsync(model.TableId))
        {
            ModelState.AddModelError(nameof(model.TableId), "Bàn này đã hết chỗ.");
        }

        if (!ModelState.IsValid)
        {
            model.AvailableTables = await GetAvailableTableItemsAsync();
            return View(model);
        }

        var token = Guid.NewGuid().ToString("N");
        var ticket = new Ticket
        {
            QrCode = token,
            GuestName = model.GuestName,
            GuestPhone = model.GuestPhone,
            GuestEmail = model.GuestEmail,
            TableId = model.TableId,
            Note = model.Note,
            CreatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier),
            CreatedAt = DateTime.UtcNow,
            CheckInStatus = "pending"
        };

        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { token });
    }

    /// <summary>
    /// Hiển thị form chỉnh sửa vé.
    /// </summary>
    /// <param name="id">ID của vé.</param>
    /// <returns>View form chỉnh sửa hoặc NotFound nếu không tìm thấy.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager")]
    public async Task<IActionResult> Edit(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();
        if (!CanManageTicket(ticket)) return Forbid();
        if (ticket.CheckInStatus == "checked-in")
        {
            TempData["Error"] = "Vé đã check-in nên không thể sửa.";
            return RedirectToAction(nameof(Index));
        }

        return View(new TicketCreateViewModel
        {
            GuestName = ticket.GuestName,
            GuestPhone = ticket.GuestPhone,
            GuestEmail = ticket.GuestEmail,
            TableId = ticket.TableId,
            Note = ticket.Note,
            AvailableTables = await GetAvailableTableItemsAsync(ticket.TableId)
        });
    }

    /// <summary>
    /// Xử lý chỉnh sửa vé từ form.
    /// </summary>
    /// <param name="id">ID của vé.</param>
    /// <param name="model">Dữ liệu từ form.</param>
    /// <returns>Chuyển hướng đến danh sách nếu thành công.</returns>
    [Authorize(Roles = "SaleStaff,SalesManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TicketCreateViewModel model)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();
        if (!CanManageTicket(ticket)) return Forbid();
        if (ticket.CheckInStatus == "checked-in")
        {
            TempData["Error"] = "Vé đã check-in nên không thể sửa.";
            return RedirectToAction(nameof(Index));
        }

        if (ticket.TableId != model.TableId && !await HasSeatAsync(model.TableId))
        {
            ModelState.AddModelError(nameof(model.TableId), "Bàn này đã hết chỗ.");
        }

        if (!ModelState.IsValid)
        {
            model.AvailableTables = await GetAvailableTableItemsAsync(ticket.TableId);
            return View(model);
        }

        ticket.GuestName = model.GuestName;
        ticket.GuestPhone = model.GuestPhone;
        ticket.GuestEmail = model.GuestEmail;
        ticket.TableId = model.TableId;
        ticket.Note = model.Note;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Hiển thị chi tiết vé dựa trên mã QR.
    /// </summary>
    /// <param name="token">Mã QR của vé.</param>
    /// <returns>View chi tiết vé.</returns>
    [AllowAnonymous]
    public async Task<IActionResult> Details(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return NotFound();
        var ticket = await _db.Tickets.Include(t => t.Table).FirstOrDefaultAsync(t => t.QrCode == token);
        if (ticket is null) return NotFound();

        if (User.Identity?.IsAuthenticated == true && !User.IsInRole("SaleStaff") && !User.IsInRole("SalesManager") && !User.IsInRole("Guest") && !User.IsInRole("IT"))
        {
            return Forbid();
        }

        var link = Url.Action(nameof(Details), "Ticket", new { token = ticket.QrCode }, Request.Scheme) ?? string.Empty;
        return View(new TicketDetailsViewModel
        {
            Ticket = ticket,
            QrImageDataUri = _qrCodeService.GenerateDataUri(ticket.QrCode),
            GuestLink = link
        });
    }

    /// <summary>
    /// Hủy vé (chỉ nhân viên bán hàng có thể hủy vé của mình).
    /// </summary>
    /// <param name="id">ID của vé.</param>
    /// <returns>Chuyển hướng đến danh sách vé.</returns>
    [Authorize(Roles = "SaleStaff")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();
        if (ticket.CreatedBy != userId) return Forbid();
        if (ticket.CheckInStatus == "checked-in")
        {
            TempData["Error"] = "Vé đã check-in nên không thể hủy.";
            return RedirectToAction(nameof(Index));
        }

        ticket.CheckInStatus = "cancelled";
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Hiển thị xác nhận xóa vé (chỉ IT và SalesManager).
    /// </summary>
    /// <param name="id">ID của vé.</param>
    /// <returns>View xác nhận xóa.</returns>
    [Authorize(Roles = "IT,SalesManager")]
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _db.Tickets.Include(t => t.Table).FirstOrDefaultAsync(t => t.Id == id);
        if (ticket is null) return NotFound();
        return View(ticket);
    }

    /// <summary>
    /// Xác nhận xóa vé.
    /// </summary>
    /// <param name="id">ID của vé.</param>
    /// <returns>Chuyển hướng đến danh sách với thông báo thành công.</returns>
    [Authorize(Roles = "IT,SalesManager")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();
        
        _db.Tickets.Remove(ticket);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa vé thành công.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Kiểm tra xem bàn còn chỗ trống không.
    /// </summary>
    /// <param name="tableId">ID của bàn.</param>
    /// <returns>True nếu còn chỗ, ngược lại false.</returns>
    private async Task<bool> HasSeatAsync(int tableId)
    {
        var table = await _db.Tables.FirstOrDefaultAsync(t => t.Id == tableId && t.Status == "active");
        if (table is null) return false;
        var sold = await _db.Tickets.CountAsync(t => t.TableId == tableId && t.CheckInStatus != "cancelled");
        return sold < table.Capacity;
    }

    /// <summary>
    /// Kiểm tra xem người dùng có quyền quản lý vé này không.
    /// </summary>
    /// <param name="ticket">Đối tượng vé.</param>
    /// <returns>True nếu có quyền, ngược lại false.</returns>
    private bool CanManageTicket(Ticket ticket)
    {
        if (User.IsInRole("SalesManager")) return true;
        return ticket.CreatedBy == User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    /// <summary>
    /// Lấy danh sách bàn còn chỗ trống để chọn.
    /// </summary>
    /// <param name="includeTableId">ID bàn hiện tại (nếu có).</param>
    /// <returns>Danh sách SelectListItem cho dropdown.</returns>
    private async Task<List<SelectListItem>> GetAvailableTableItemsAsync(int? includeTableId = null)
    {
        var tables = await _db.Tables
            .Where(t => t.Status == "active")
            .Select(t => new
            {
                t.Id,
                t.TableNumber,
                t.Location,
                t.Capacity,
                Sold = t.Tickets.Count(x => x.CheckInStatus != "cancelled")
            })
            .Where(t => t.Sold < t.Capacity || t.Id == includeTableId)
            .OrderBy(t => t.TableNumber)
            .ToListAsync();

        return tables.Select(t => new SelectListItem
        {
            Value = t.Id.ToString(),
            Text = $"{t.TableNumber} - {t.Location} ({t.Capacity - t.Sold} chỗ còn lại)"
        }).ToList();
    }
}
