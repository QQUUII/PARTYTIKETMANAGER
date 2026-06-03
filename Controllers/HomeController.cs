using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PartyTicketManager.Controllers;

/// <summary>
/// Controller trang chủ.
/// </summary>
[Authorize]
public class HomeController : Controller
{
    /// <summary>
    /// Hiển thị trang chủ.
    /// </summary>
    /// <returns>View trang chủ.</returns>
    public IActionResult Index() => View();
}
