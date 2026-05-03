using Microsoft.EntityFrameworkCore;
using BancoDados.Models;

namespace BancoDados.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; }
    
    public DbSet<Produto> Produtos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("usuarios");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.HasIndex(e => e.Email).IsUnique();
        });
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.ToTable("produtos");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Preco)
                .HasColumnType("decimal(10,2)");

            entity.Property(e => e.Quantidade)
                .HasDefaultValue(0)
                .IsRequired();
        });
    }
}
