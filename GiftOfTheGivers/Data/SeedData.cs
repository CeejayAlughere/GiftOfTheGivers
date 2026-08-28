using Microsoft.AspNetCore.Identity;

namespace GiftOfTheGivers.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Create roles
            string[] roles =
            {
                "Employee",
                "Donor"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create default Employee account
            string employeeEmail = "employee@giftgivers.com";
            string employeePassword = "Employee123!";

            var employee = await userManager.FindByEmailAsync(employeeEmail);

            if (employee == null)
            {
                employee = new IdentityUser
                {
                    UserName = employeeEmail,
                    Email = employeeEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    employee,
                    employeePassword
                );

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(
                        employee,
                        "Employee"
                    );
                }
            }
        }
    }
}