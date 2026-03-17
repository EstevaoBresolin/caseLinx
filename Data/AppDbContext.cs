using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Arquivo> Arquivos => Set<Arquivo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Arquivo>(entity =>
        {
            entity.ToTable("Arquivos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TipoDeRegistro).IsRequired();
            entity.Property(e => e.Estabelecimento).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Sequência).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Empresa).HasMaxLength(100).IsRequired();
            entity.Property(e => e.DataProcessamento).IsRequired();
            entity.Property(e => e.PeriodoInicial).HasColumnType("datetime2");
            entity.Property(e => e.PeriodoFinal).HasColumnType("datetime2");
        });
    }
}
