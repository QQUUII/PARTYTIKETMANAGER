using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using PartyTicketManager.Data;
using PartyTicketManager.Services;

// Thiết lập builder cho ứng dụng web
var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Cấu hình cơ sở dữ liệu dựa trên provider
var provider = builder.Configuration["ConnectionProvider"];
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (string.Equals(provider, "MySql", StringComparison.OrdinalIgnoreCase))
    {
        var connection = builder.Configuration.GetConnectionString("MySqlConnection");
        options.UseMySql(connection, ServerVersion.AutoDetect(connection));
    }
    else
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    }
});

// Cấu hình Identity
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredLength = 8;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Cấu hình cookie cho authentication
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Thêm các dịch vụ MVC và QR code
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IQrCodeService, QrCodeService>();
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, ".data-protection-keys")));

// Cấu hình Kestrel server
builder.WebHost.UseUrls("http://0.0.0.0:5000", "https://0.0.0.0:5443");
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5000);
    options.ListenAnyIP(5443, listenOptions =>
    {
        var certPath = Path.Combine(builder.Environment.ContentRootPath, "https", "aspnetapp.pfx");
        if (File.Exists(certPath))
        {
            listenOptions.UseHttps(certPath, "PartyTicketManager123");
        }
    });
});

// Xây dựng ứng dụng
var app = builder.Build();

// Khởi tạo dữ liệu ban đầu
using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

// Cấu hình middleware cho production
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Cấu hình pipeline middleware
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Định tuyến mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Chạy ứng dụng
app.Run();
