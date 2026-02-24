using SupportTicketAPI.Models;

namespace SupportTicketAPI.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext context)
    {
       
        await context.Database.EnsureCreatedAsync();

       
        if (!context.Roles.Any())
        {
            var roles = new[]
            {
                new Role { Name = "MANAGER" },
                new Role { Name = "SUPPORT" },
                new Role { Name = "USER" }
            };

            context.Roles.AddRange(roles);
            await context.SaveChangesAsync();
        }

        if (!context.Users.Any())
        {
            var managerRole = context.Roles.First(r => r.Name == "MANAGER");
            var supportRole = context.Roles.First(r => r.Name == "SUPPORT");
            var userRole = context.Roles.First(r => r.Name == "USER");

            var users = new[]
            {
                new User
                {
                    Name = "Admin Manager",
                    Email = "manager@example.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Manager@123"),
                    RoleId = managerRole.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Name = "Support Agent",
                    Email = "support@example.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Support@123"),
                    RoleId = supportRole.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Name = "Regular User",
                    Email = "user@example.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    RoleId = userRole.Id,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Users.AddRange(users);
            await context.SaveChangesAsync();

            Console.WriteLine("✓ Seed data created successfully!");
            Console.WriteLine("\nTest credentials:");
            Console.WriteLine("  Manager:  manager@example.com / Manager@123");
            Console.WriteLine("  Support:  support@example.com / Support@123");
            Console.WriteLine("  User:     user@example.com / User@123");
        }
    }
}
