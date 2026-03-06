using Microsoft.EntityFrameworkCore;
using ServicioProducto.Domain.Entities;

namespace ServicioProducto.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Producto> Producto { get; set; }
}