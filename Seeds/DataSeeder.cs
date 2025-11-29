// DataSeeder.cs
using IndieNexusAPI.Model;
using Microsoft.AspNetCore.Identity;

public static class DataSeeder
{
    public static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        string adminRole = "Admin";
        string adminUsername = "admin";
        string adminEmail = "admin@example.com";
        string adminPassword = "Admin@123"; // phải đáp ứng yêu cầu Identity

        // Tạo Role nếu chưa có
        if (!await roleManager.RoleExistsAsync(adminRole))
        {
            await roleManager.CreateAsync(new IdentityRole(adminRole));
        }

        if (!await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
        }

        if (!await roleManager.RoleExistsAsync("Staff"))
        {
            await roleManager.CreateAsync(new IdentityRole("Staff"));
        }

        // Kiểm tra nếu người dùng đã tồn tại
        var existingUser = await userManager.FindByNameAsync(adminUsername);
        if (existingUser == null)
        {
            var user = new User
            {
                UserName = adminUsername,
                Email = adminEmail,
                DisplayName = "Administrator",
                AvatarUrl = "/images/default.png",
                FacebookUrl = "",
                GithubUrl = "",
                DateOfBirth = new DateOnly(1990, 1, 1),
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, adminRole);
            }
        }
    }
}
