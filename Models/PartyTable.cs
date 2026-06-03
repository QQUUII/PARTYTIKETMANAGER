using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PartyTicketManager.Models;

public class PartyTable
{
    /// <summary>
    /// ID duy nhất của bàn.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Số hiệu của bàn.
    /// </summary>
    [Required, StringLength(50)]
    [Display(Name = "Số bàn")]
    public string TableNumber { get; set; } = string.Empty;

    /// <summary>
    /// Sức chứa tối đa của bàn.
    /// </summary>
    [Range(1, 1000)]
    [Display(Name = "Sức chứa")]
    public int Capacity { get; set; }

    /// <summary>
    /// Vị trí của bàn.
    /// </summary>
    [StringLength(200)]
    [Display(Name = "Vị trí")]
    public string? Location { get; set; }

    /// <summary>
    /// ID của người tạo bàn.
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Đối tượng người dùng tạo bàn.
    /// </summary>
    public IdentityUser? CreatedByUser { get; set; }

    /// <summary>
    /// Thời gian tạo bàn.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Trạng thái của bàn (active, inactive).
    /// </summary>
    [StringLength(20)]
    public string Status { get; set; } = "active";

    /// <summary>
    /// Danh sách vé liên quan đến bàn.
    /// </summary>
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    /// <summary>
    /// Danh sách nhật ký tình trạng bàn.
    /// </summary>
    public ICollection<TableOccupancyLog> OccupancyLogs { get; set; } = new List<TableOccupancyLog>();
}
