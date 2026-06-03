using System.ComponentModel.DataAnnotations;

namespace PartyTicketManager.ViewModels;

/// <summary>
/// ViewModel cho trang đăng nhập.
/// </summary>
public class LoginViewModel
{
    /// <summary>
    /// Email của người dùng.
    /// </summary>
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Mật khẩu.
    /// </summary>
    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Có ghi nhớ đăng nhập không.
    /// </summary>
    public bool RememberMe { get; set; }

    /// <summary>
    /// URL để chuyển hướng sau đăng nhập.
    /// </summary>
    public string? ReturnUrl { get; set; }
}

/// <summary>
/// ViewModel cho trang đăng ký.
/// </summary>
public class RegisterViewModel
{
    /// <summary>
    /// Email của người dùng mới.
    /// </summary>
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Mật khẩu.
    /// </summary>
    [Required, DataType(DataType.Password), MinLength(8)]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Vai trò của người dùng.
    /// </summary>
    [Required]
    public string Role { get; set; } = "SaleStaff";
}
