using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OdevlendirmeUygulamasi.Data;
using OdevlendirmeUygulamasi.Models;

namespace OdevlendirmeUygulamasi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // MVC servislerini ekliyoruz
            builder.Services.AddControllersWithViews();

            // Veritabanı bağlantısı
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            // Identity yapılandırması
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                // Parola kuralları
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;

                // E-posta ayarları
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            // Cookie ayarları
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });


            var app = builder.Build();

            // Veritabanı başlangıç işlemleri
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                var context = services.GetRequiredService<AppDbContext>();

                await context.Database.MigrateAsync();

                await DbInitializer.SeedAsync(services);
            }

            // Hata yönetimi
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            // HTTPS yönlendirmesi
            app.UseHttpsRedirection();

            // Statik dosyalar
            app.UseStaticFiles();

            // Routing
            app.UseRouting();

            // Kimlik doğrulama
            app.UseAuthentication();

            // Yetkilendirme
            app.UseAuthorization();

            // MVC route yapılandırması
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
