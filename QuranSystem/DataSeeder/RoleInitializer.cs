using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace QuranSystem.DataSeeder
{
    public static class RoleInitializer
    {
        private static readonly string[] Roles = new string[] { "Admin", "Teacher" };
        private const string AdminEmail = "admin@quransystem.com";
        private const string AdminPassword = "AdminPassword123!"; // <--- يجب تغييره في بيئة الإنتاج!

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

                // 1. إنشاء الأدوار إذا لم تكن موجودة
                foreach (var role in Roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        await roleManager.CreateAsync(new IdentityRole(role));
                    }
                }

                // 2. إنشاء حساب المدير الأولي وتعيين دور Admin له
                var adminUser = await userManager.FindByEmailAsync(AdminEmail);

                if (adminUser == null)
                {
                    var user = new IdentityUser { UserName = AdminEmail, Email = AdminEmail, EmailConfirmed = true };
                    var result = await userManager.CreateAsync(user, AdminPassword);

                    if (result.Succeeded)
                    {
                        // تعيين دور Admin للمستخدم الجديد
                        await userManager.AddToRoleAsync(user, "Admin");
                    }
                }
            }
        }
    }
}