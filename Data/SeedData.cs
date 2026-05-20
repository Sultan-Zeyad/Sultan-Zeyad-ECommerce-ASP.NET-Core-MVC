using Microsoft.AspNetCore.Identity;

namespace Shopping.Data
{
      public static class SeedData
        {
            public static async Task SeedAdminAsync(IServiceProvider service)
            {
                var userManager =
                    service.GetRequiredService<UserManager<IdentityUser>>();

                var roleManager =
                    service.GetRequiredService<RoleManager<IdentityRole>>();

                // CREATE ROLE
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole("Admin"));
                }

                // CREATE ADMIN USER
                string email = "admin@gmail.com";
                string password = "Admin123!";

                var user = await userManager.FindByEmailAsync(email);

                if (user == null)
                {
                    user = new IdentityUser
                    {
                        UserName = email,
                        Email = email
                    };

                    await userManager.CreateAsync(user, password);

                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }
        }
}
