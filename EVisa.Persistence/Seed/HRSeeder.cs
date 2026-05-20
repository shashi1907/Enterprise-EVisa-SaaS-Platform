using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace EVisa.Persistence.Seed
{
    public static class HRSeeder
    {
        public static async Task SeedHRAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string hrEmail = "hr@evisa.com";
            string hrPassword = "Hr@123456";

            var hrUser = await userManager.FindByEmailAsync(hrEmail);

            if (hrUser == null)
            {
                var user = new IdentityUser
                {
                    UserName = hrEmail,
                    Email = hrEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, hrPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "HR");
                }
                else
                {
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}