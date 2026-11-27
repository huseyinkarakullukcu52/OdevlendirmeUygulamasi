using Microsoft.AspNetCore.Identity;
using OdevlendirmeUygulamasi.Models;

namespace OdevlendirmeUygulamasi.Data
{
    public class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                services.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Rolleri oluştur
            string[] roles =
            {
                UserRoles.Admin,
                UserRoles.Teacher,
                UserRoles.Student
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new Exception(
                            "Rol oluşturulamadı: " +
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }

            // 2. Admin bilgilerini ayarlardan oku
            var configuration =
                services.GetRequiredService<IConfiguration>();

            string email = configuration["AdminUser:Email"]
                ?? throw new Exception("Admin e-posta adresi tanımlanmamış.");

            string password = configuration["AdminUser:Password"]
                ?? throw new Exception("Admin parolası tanımlanmamış.");

            // 3. Admin hesabını kontrol et
            var admin = await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = "Hüseyin",
                    LastName = "Karakullukcu",
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(
                    admin, password);

                if (!createResult.Succeeded)
                {
                    throw new Exception(
                        "Admin oluşturulamadı: " +
                        string.Join(", ", createResult.Errors.Select(e => e.Description)));
                }
            }

            // 4. Admin rolünü ata
            if (!await userManager.IsInRoleAsync(admin, UserRoles.Admin))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    admin, UserRoles.Admin);

                if (!roleResult.Succeeded)
                {
                    throw new Exception("Admin rolü atanamadı.");
                }
            }
        }
    }
}
