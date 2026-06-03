using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace PartyTicketManager.Data;

public static class SeedData
{
    /// <summary>
    /// Danh sách các vai trò trong hệ thống.
    /// </summary>
    public static readonly string[] Roles =
    {
        "IT", "SalesManager", "SaleStaff", "FBManager", "FBStaff", "Checker", "Guest"
    };

    /// <summary>
    /// Khởi tạo dữ liệu ban đầu bao gồm vai trò và tài khoản admin.
    /// </summary>
    /// <param name="services">Service provider để lấy các dịch vụ cần thiết.</param>
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        const string email = "admin@party.com";
        const string password = "Admin@123";
        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, password);
        }

        foreach (var role in Roles)
        {
            if (!await userManager.IsInRoleAsync(admin, role))
            {
                await userManager.AddToRoleAsync(admin, role);
            }
        }
    }
}
