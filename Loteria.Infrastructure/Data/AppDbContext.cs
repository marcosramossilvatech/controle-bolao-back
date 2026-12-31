using Loteria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Loteria.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Concurso> Concursos { get; set; }
    public DbSet<Aposta> Apostas { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Concurso>()
            .HasKey(c => c.Id);

        modelBuilder.Entity<Aposta>()
            .HasKey(a => a.Id);

        modelBuilder.Entity<Aposta>()
            .HasOne(a => a.Concurso)
            .WithMany()
            .HasForeignKey(a => a.ConcursoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Concurso>()
            .Property(c => c.PremioEstimado)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Login)
            .IsUnique();

        // O datetime do MySQL não guarda fuso: grava em UTC e devolve marcado como UTC.
        var utcConverter = new ValueConverter<DateTime, DateTime>(
            v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : v,
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties()
                         .Where(p => p.ClrType == typeof(DateTime)))
            {
                property.SetValueConverter(utcConverter);
            }
        }
    }
}
