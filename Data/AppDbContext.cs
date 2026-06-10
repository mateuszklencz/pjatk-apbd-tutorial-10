using Microsoft.EntityFrameworkCore;
using Task10.Models;

namespace Task10.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<AppUser> AppUsers { get; set; } = null!;
    public DbSet<UserNote> UserNotes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasData(
            new AppUser 
            { 
                Id = 1, 
                Email = "admin@test.com", 
                PasswordHash = "$2a$11$sR/LqV1V.7D.sYd0c.8pDO/hN7i8L58M5uGfFp72R5x.j7dFv/z4C", // Hardcoded "admin123"
                Role = "Admin",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
