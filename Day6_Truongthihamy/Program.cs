using Microsoft.AspNetCore.Identity; // <-- 1. Đã thêm thư viện Identity
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Day6_Truongthihamy.Data;

namespace Day6_Truongthihamy
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<Day6_TruongthihamyContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("Day6_TruongthihamyContext") ?? throw new InvalidOperationException("Connection string 'Day6_TruongthihamyContext' not found.")));

            // <-- 2. Đã thêm đăng ký Identity (có Role)
            builder.Services.AddIdentity<IdentityUser, IdentityRole>()
                .AddEntityFrameworkStores<Day6_TruongthihamyContext>()
                .AddDefaultTokenProviders();

            // <-- 3. Đã thêm cấu hình đường dẫn khi chưa đăng nhập / không đủ quyền
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication(); // <-- 4. Đã thêm xác thực (bắt buộc nằm trước UseAuthorization)
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            // --- DÁN ĐOẠN CODE BƯỚC 5 VÀO ĐÂY ---
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

                foreach (var roleName in new[] { "Admin", "User" })
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                        await roleManager.CreateAsync(new IdentityRole(roleName));
                }

                var adminUser = await userManager.FindByEmailAsync("admin@example.com");
                if (adminUser == null)
                {
                    adminUser = new IdentityUser { UserName = "admin@example.com", Email = "admin@example.com" };
                    await userManager.CreateAsync(adminUser, "Admin@123");
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
            // ------------------------------------

            
            app.Run();
        }
    }
}