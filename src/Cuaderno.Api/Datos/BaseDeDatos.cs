using Microsoft.EntityFrameworkCore;

namespace Cuaderno;

public class BaseDeDatos(DbContextOptions<BaseDeDatos> opciones) : DbContext(opciones)
{
    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<Requisito> Requisitos => Set<Requisito>();
    public DbSet<Ensayo> Ensayos => Set<Ensayo>();
    public DbSet<Hallazgo> Hallazgos => Set<Hallazgo>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Proyecto>().HasIndex(p => p.Codigo).IsUnique();

        modelo.Entity<Requisito>(requisito =>
        {
            requisito.HasIndex(r => new { r.ProyectoId, r.Numero }).IsUnique();
            requisito.Ignore(r => r.Resultado);
            requisito.Property(r => r.Cobertura).HasConversion<string>();
        });

        modelo.Entity<Ensayo>().Property(e => e.Resultado).HasConversion<string>();

        modelo.Entity<Hallazgo>(hallazgo =>
        {
            hallazgo.HasIndex(h => new { h.ProyectoId, h.Numero }).IsUnique();
            hallazgo.Property(h => h.Tipo).HasConversion<string>();
            hallazgo.Property(h => h.Gravedad).HasConversion<string>();
        });
    }
}
