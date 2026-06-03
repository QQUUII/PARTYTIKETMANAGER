using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PartyTicketManager.Models;

public class TableOccupancyLog
{
    /// <summary>
    /// ID duy nhất của nhật ký.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID của bàn.
    /// </summary>
    public int TableId { get; set; }

    /// <summary>
    /// Đối tượng bàn liên quan.
    /// </summary>
    public PartyTable? Table { get; set; }

    /// <summary>
    /// Số người thực tế tại bàn.
    /// </summary>
    [Range(0, 1000)]
    [Display(Name = "Số người thực tế")]
    public int ActualPeopleCount { get; set; }

    /// <summary>
    /// ID của người cập nhật.
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Đối tượng người dùng cập nhật.
    /// </summary>
    public IdentityUser? UpdatedByUser { get; set; }

    /// <summary>
    /// Thời gian cập nhật.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
