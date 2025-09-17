using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace UniVolunteer.Web.Data
{
    // Seeds roles and a default Super Admin account on startup
    public static class SeedData
    {
        public static async Task InitializeAsync(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            string[] roles = new[] { "SuperAdmin", "NgoAdmin", "Volunteer" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create default Super Admin
            var adminEmail = "admin@univolunteer.local";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                await userManager.CreateAsync(adminUser, "Admin@12345");
                await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
            }
        }
    }
}


