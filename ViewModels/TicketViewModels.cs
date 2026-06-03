using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartyTicketManager.Models;

namespace PartyTicketManager.ViewModels;

/// <summary>
/// ViewModel cho form tạo vé.
/// </summary>
public class TicketCreateViewModel
{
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
    /// ID của bàn được chọn.
    /// </summary>
    [Required]
    [Display(Name = "Bàn còn chỗ")]
    public int TableId { get; set; }

    /// <summary>
    /// Ghi chú thêm.
    /// </summary>
    [StringLength(500)]
    public string? Note { get; set; }

    /// <summary>
    /// Danh sách bàn còn chỗ để chọn.
    /// </summary>
    public List<SelectListItem> AvailableTables { get; set; } = new();
}

/// <summary>
/// ViewModel cho trang chi tiết vé.
/// </summary>
public class TicketDetailsViewModel
{
    /// <summary>
    /// Đối tượng vé.
    /// </summary>
    public Ticket Ticket { get; set; } = new();

    /// <summary>
    /// URI dữ liệu của hình ảnh QR.
    /// </summary>
    public string QrImageDataUri { get; set; } = string.Empty;

    /// <summary>
    /// Liên kết đến trang chi tiết vé.
    /// </summary>
    public string GuestLink { get; set; } = string.Empty;
}

/// <summary>
/// ViewModel cho tình trạng bàn.
/// </summary>
public class TableOccupancyViewModel
{
    /// <summary>
    /// ID của bàn.
    /// </summary>
    public int TableId { get; set; }

    /// <summary>
    /// Số hiệu của bàn.
    /// </summary>
    public string TableNumber { get; set; } = string.Empty;

    /// <summary>
    /// Vị trí của bàn.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Sức chứa của bàn.
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// Số vé đã bán.
    /// </summary>
    public int SoldTickets { get; set; }

    /// <summary>
    /// Số người thực tế gần nhất.
    /// </summary>
    public int LatestActualPeopleCount { get; set; }
}

/// <summary>
/// ViewModel cho hàng trong danh sách người dùng quản trị.
/// </summary>
public class UserAdminRowViewModel
{
    /// <summary>
    /// ID của người dùng.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Email của người dùng.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Có bị khóa không.
    /// </summary>
    public bool IsLocked { get; set; }

    /// <summary>
    /// Danh sách vai trò.
    /// </summary>
    public string Roles { get; set; } = string.Empty;
}

/// <summary>
/// ViewModel cho form chỉnh sửa vai trò người dùng.
/// </summary>
public class UserRoleEditViewModel
{
    /// <summary>
    /// ID của người dùng.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Email của người dùng.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Có khóa người dùng không.
    /// </summary>
    public bool LockUser { get; set; }

    /// <summary>
    /// Danh sách vai trò đã chọn.
    /// </summary>
    public List<string> SelectedRoles { get; set; } = new();

    /// <summary>
    /// Danh sách tất cả vai trò.
    /// </summary>
    public List<string> AllRoles { get; set; } = new();
}

/// <summary>
/// ViewModel cho hàng trong báo cáo bán hàng.
/// </summary>
public class SalesReportRowViewModel
{
    /// <summary>
    /// Tên nhân viên bán hàng.
    /// </summary>
    public string SaleStaff { get; set; } = string.Empty;

    /// <summary>
    /// Số vé đã bán.
    /// </summary>
    public int Sold { get; set; }

    /// <summary>
    /// Số vé đã check-in.
    /// </summary>
    public int CheckedIn { get; set; }
}

/// <summary>
/// ViewModel cho hàng trong báo cáo bàn.
/// </summary>
public class TableReportRowViewModel
{
    /// <summary>
    /// Số hiệu của bàn.
    /// </summary>
    public string TableNumber { get; set; } = string.Empty;

    /// <summary>
    /// Vị trí của bàn.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Sức chứa của bàn.
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// Số vé đã bán.
    /// </summary>
    public int Sold { get; set; }

    /// <summary>
    /// Số vé đã check-in.
    /// </summary>
    public int CheckedIn { get; set; }

    /// <summary>
    /// Số người thực tế.
    /// </summary>
    public int Actual { get; set; }
}

/// <summary>
/// ViewModel cho hàng trong nhật ký hệ thống.
/// </summary>
public class SystemLogRowViewModel
{
    /// <summary>
    /// Thời gian của sự kiện.
    /// </summary>
    public DateTime Time { get; set; }

    /// <summary>
    /// Loại sự kiện.
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Thông điệp mô tả sự kiện.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
