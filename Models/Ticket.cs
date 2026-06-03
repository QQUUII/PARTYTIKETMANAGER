using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PartyTicketManager.Models;

/// <summary>
/// Mô hình đại diện cho một vé tiệc.
/// </summary>
public class Ticket
{
    /// <summary>
    /// ID duy nhất của vé.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Mã QR duy nhất của vé.
    /// </summary>
    [Required, StringLength(500)]
    public string QrCode { get; set; } = string.Empty;

    /// <summary>
    /// Tên của khách hàng.
    /// </summary>
    [Required, StringLength(100)]
    [Display(Name = "Tên khách")]
    public string GuestName { get; set; } = string.Empty;

    /// <summary>
    /// Số điện thoại của khách hàng.
    /// </summary>
    [Required, StringLength(20)]
    [Display(Name = "SĐT")]
    public string GuestPhone { get; set; } = string.Empty;

    /// <summary>
    /// Email của khách hàng.
    /// </summary>
    [Required, EmailAddress, StringLength(100)]
    [Display(Name = "Email")]
    public string GuestEmail { get; set; } = string.Empty;

    /// <summary>
    /// ID của bàn được chỉ định.
    /// </summary>
    [Display(Name = "Bàn")]
    public int TableId { get; set; }

    /// <summary>
    /// Đối tượng bàn liên quan.
    /// </summary>
    public PartyTable? Table { get; set; }

    /// <summary>
    /// ID của người tạo vé.
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Đối tượng người dùng tạo vé.
    /// </summary>
    public IdentityUser? CreatedByUser { get; set; }

    /// <summary>
    /// Thời gian tạo vé.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Trạng thái check-in của vé (pending, checked-in, cancelled).
    /// </summary>
    [StringLength(20)]
    public string CheckInStatus { get; set; } = "pending";

    /// <summary>
    /// Thời gian check-in.
    /// </summary>
    public DateTime? CheckedInAt { get; set; }

    /// <summary>
    /// ID của người check-in.
    /// </summary>
    public string? CheckedInBy { get; set; }

    /// <summary>
    /// Đối tượng người dùng check-in.
    /// </summary>
    public IdentityUser? CheckedInByUser { get; set; }

    /// <summary>
    /// Ghi chú thêm.
    /// </summary>
    [StringLength(500)]
    public string? Note { get; set; }
}
