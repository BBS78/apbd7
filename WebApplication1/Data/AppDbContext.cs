using WebApplication1.Models;

namespace WebApplication1.Data;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Pc> Pcs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<PcComponent> PcComponents { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PcComponent>()
            .HasKey(pc => new { pc.PcId, pc.ComponentCode });

        modelBuilder.Entity<PcComponent>()
            .HasOne(pc => pc.Pc)
            .WithMany(p => p.PcComponents)
            .HasForeignKey(pc => pc.PcId);

        modelBuilder.Entity<PcComponent>()
            .HasOne(pc => pc.Component)
            .WithMany(c => c.PcComponents)
            .HasForeignKey(pc => pc.ComponentCode);

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
                { Id = 1, Abbreviation = "INT", FullName = "Intel", FoundationDate = new DateTime(1968, 7, 18) },
            new ComponentManufacturer
            {
                Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices",
                FoundationDate = new DateTime(1969, 5, 1)
            },
            new ComponentManufacturer
                { Id = 3, Abbreviation = "NVD", FullName = "Nvidia", FoundationDate = new DateTime(1993, 4, 5) }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "CPU01", Name = "i7 13700K", ComponentTypeId = 1, ComponentManufacturerId = 1 },
            new Component { Code = "GPU01", Name = "RTX 4080", ComponentTypeId = 2, ComponentManufacturerId = 3 },
            new Component { Code = "RAM01", Name = "32GB DDR5", ComponentTypeId = 3, ComponentManufacturerId = 2 }
        );

        modelBuilder.Entity<Pc>().HasData(
            new Pc
            {
                Id = 1, Name = "Gaming Beast X", Weight = 12.5, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8),
                Stock = 5
            },
            new Pc
            {
                Id = 2, Name = "Office Mini Pro", Weight = 4.2, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15),
                Stock = 12
            },
            new Pc
            {
                Id = 3, Name = "Budget Home PC", Weight = 6.3, Warranty = 12, CreatedAt = new DateTime(2026, 3, 10),
                Stock = 8
            }
        );

        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent { PcId = 1, ComponentCode = "CPU01", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "GPU01", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "RAM01", Amount = 2 }
        );
    }
}