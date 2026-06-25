using IDTR.Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace IDTR.Demo.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Material> Materials => Set<Material>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var material = modelBuilder.Entity<Material>();
        material.HasIndex(item => item.Code).IsUnique();
        material.Property(item => item.Stock).HasPrecision(18, 3);

        material.HasData(
            new Material { Id = 1, Code = "AL-001", Name = "Алюмінієвий профіль", Group = "Метал", Unit = "кг", Stock = 1250.5m, Supplier = "Demo Metal", CreatedAtUtc = SeedDate },
            new Material { Id = 2, Code = "PVC-010", Name = "ПВХ гранулят", Group = "Полімер", Unit = "кг", Stock = 480m, Supplier = "Demo Polymer", CreatedAtUtc = SeedDate },
            new Material { Id = 3, Code = "GL-200", Name = "Склопакет 24 мм", Group = "Скло", Unit = "шт", Stock = 75m, Supplier = "Demo Glass", CreatedAtUtc = SeedDate });
    }

    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
}
