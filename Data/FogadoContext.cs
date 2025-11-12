using Fogado.Models;
using Microsoft.EntityFrameworkCore;

namespace Fogado.Data;

public class FogadoContext : DbContext {
    public FogadoContext(DbContextOptions<FogadoContext> options)
        : base(options) { }

    public DbSet<Szobak> Szobak { get; set; }
    public DbSet<Vendeg> Vendeg { get; set; }
    public DbSet<Foglalasok> Foglalasok { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Szobak>().ToTable("szobak");
        modelBuilder.Entity<Vendeg>().ToTable("vendeg");
        modelBuilder.Entity<Foglalasok>().ToTable("foglalasok");

        // Relationships
        modelBuilder.Entity<Foglalasok>()
            .HasOne(f => f.Vendeg)
            .WithMany(v => v.Foglalasok)
            .HasForeignKey(f => f.VendegId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Foglalasok>()
            .HasOne(f => f.Szoba)
            .WithMany(s => s.Foglalasok)
            .HasForeignKey(f => f.SzobaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}