using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartyTicketManager.Data;

namespace PartyTicketManager.Controllers;

/// <summary>
/// Controller quét mã QR để check-in vé.
/// </summary>
[Authorize(Roles = "Checker")]
public class ScanController : Controller
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Khởi tạo controller với context cơ sở dữ liệu.
    /// </summary>
    /// <param name="db">Context cơ sở dữ liệu.</param>
    public ScanController(ApplicationDbContext db) => _db = db;

    /// <summary>
    /// Hiển thị trang quét mã QR.
    /// </summary>
    /// <returns>View trang quét.</returns>
    public IActionResult Index() => View();

    /// <summary>
    /// Kiểm tra thông tin vé từ mã QR.
    /// </summary>
    /// <param name="qrCode">Mã QR của vé.</param>
    /// <returns>JSON với thông tin vé hoặc lỗi.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckTicket([FromForm] string qrCode)
    {
        var ticket = await _db.Tickets.Include(t => t.Table).FirstOrDefaultAsync(t => t.QrCode == qrCode);
        if (ticket is null)
        {
            return Json(new { success = false, message = "Không tìm thấy vé." });
        }

        return Json(new
        {
            success = true,
            guestName = ticket.GuestName,
            tableNumber = ticket.Table?.TableNumber,
            location = ticket.Table?.Location,
            status = ticket.CheckInStatus,
            token = ticket.QrCode
        });
    }

    /// <summary>
    /// Xác nhận check-in vé.
    /// </summary>
    /// <param name="qrCode">Mã QR của vé.</param>
    /// <returns>JSON với kết quả check-in.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmCheckIn([FromForm] string qrCode)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.QrCode == qrCode);
        if (ticket is null)
        {
            return Json(new { success = false, message = "Không tìm thấy vé." });
        }

        if (ticket.CheckInStatus == "checked-in")
        {
            return Json(new { success = false, message = "Vé đã check-in trước đó." });
        }

        if (ticket.CheckInStatus == "cancelled")
        {
            return Json(new { success = false, message = "Vé đã hủy." });
        }

        ticket.CheckInStatus = "checked-in";
        ticket.CheckedInAt = DateTime.UtcNow;
        ticket.CheckedInBy = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Check-in thành công." });
    }
}
