using saas_starter_dotnet.Infrastructure.Data;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Infrastructure;

public static class Seed
{
    public static async Task RunAsync(AppDbContext db)
    {
        if (!db.Users.Any())
        {
            var admin = new User
            {
                Email = "admin@example.com",
                Name = "Admin",
                Permissions = Permission.All,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123")
            };
            
            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }
    }
}