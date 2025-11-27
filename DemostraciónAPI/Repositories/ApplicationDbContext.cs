using DemostraciónAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemostraciónAPI.Repositories;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Producto> Productos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Categoria>()
            .HasMany(c => c.Productos)      // Categoria tiene muchos Productos
            .WithOne(p => p.Categoria)      // Cada Producto tiene una Categoria
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
