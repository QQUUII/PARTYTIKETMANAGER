using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PartyTicketManager.Data;
using PartyTicketManager.ViewModels;

namespace PartyTicketManager.Controllers;

/// <summary>
/// Controller quản lý tài khoản, bao gồm đăng nhập, đăng ký và đăng xuất.
/// </summary>
public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;

    /// <summary>
    /// Khởi tạo controller với các dịch vụ quản lý người dùng.
    /// </summary>
    /// <param name="signInManager">Quản lý đăng nhập.</param>
    /// <param name="userManager">Quản lý người dùng.</param>
    public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    /// <summary>
    /// Hiển thị trang đăng nhập.
    /// </summary>
    /// <param name="returnUrl">URL để chuyển hướng sau đăng nhập.</param>
    /// <returns>View đăng nhập.</returns>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    /// <summary>
    /// Xử lý đăng nhập từ form.
    /// </summary>
    /// <param name="model">Dữ liệu đăng nhập.</param>
    /// <returns>Chuyển hướng nếu thành công, ngược lại quay lại form.</returns>
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            return LocalRedirect(model.ReturnUrl ?? Url.Action("Index", "Home")!);
        }

        ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
        return View(model);
    }

    /// <summary>
    /// Hiển thị trang đăng ký (chỉ IT).
    /// </summary>
    /// <returns>View đăng ký.</returns>
    [Authorize(Roles = "IT")]
    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    /// <summary>
    /// Xử lý đăng ký từ form.
    /// </summary>
    /// <param name="model">Dữ liệu đăng ký.</param>
    /// <returns>Chuyển hướng nếu thành công, ngược lại quay lại form.</returns>
    [Authorize(Roles = "IT")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!SeedData.Roles.Contains(model.Role))
        {
            ModelState.AddModelError(nameof(model.Role), "Role không hợp lệ.");
        }

        if (!ModelState.IsValid) return View(model);

        var user = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, model.Role);
            TempData["Success"] = "Đã tạo tài khoản.";
            return RedirectToAction(nameof(Register));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        return View(model);
    }

    /// <summary>
    /// Đăng xuất người dùng.
    /// </summary>
    /// <returns>Chuyển hướng đến trang đăng nhập.</returns>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    /// <summary>
    /// Hiển thị trang truy cập bị từ chối.
    /// </summary>
    /// <returns>View truy cập bị từ chối.</returns>
    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
