using Claims.Api.Enums;
using Claims.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ClaimsDbContext context)
        {
            // Skip initial seeding if users already exist.
            if (await context.Users.AnyAsync())
            {
                return;
            }

            var users = new List<User>
            {
                new User
                {
                    FullName = "Alice Tan",
                    Email = "alice@example.com",
                    Role = UserRole.Claimant
                },
                new User
                {
                    FullName = "Daniel Lee",
                    Email = "daniel@example.com",
                    Role = UserRole.Claimant
                },
                new User
                {
                    FullName = "Sarah Lim",
                    Email = "sarah@example.com",
                    Role = UserRole.ClaimsOfficer
                },
                new User
                {
                    FullName = "Michael Wong",
                    Email = "michael@example.com",
                    Role = UserRole.ClaimsOfficer
                }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }
    }
}