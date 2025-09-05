using Microsoft.EntityFrameworkCore;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<UserOrganization> UserOrganizations => Set<UserOrganization>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasPostgresExtension("uuid-ossp");

        b.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id)
                .HasDefaultValueSql("uuid_generate_v4()");

            // e.Property(u => u.ActiveOrganizationId)
            //     .IsRequired(false);

            e.HasOne(x => x.ActiveOrganization)
                .WithMany()
                .HasForeignKey(x => x.ActiveOrganizationId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);
                
            e.HasIndex(x => x.Email).IsUnique();
        });

        b.Entity<Organization>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasDefaultValueSql("uuid_generate_v4()");
            e.HasIndex(x => x.Name);
        });

        b.Entity<UserOrganization>(e =>
        {
            e.HasKey(x => new { x.UserId, x.OrganizationId });

            e.HasOne(x => x.User)
                .WithMany(x => x.UserOrganizations)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Organization)
                .WithMany(x => x.UserOrganizations)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            e.Property(x => x.Role).HasConversion<string>();
        });
    }
}