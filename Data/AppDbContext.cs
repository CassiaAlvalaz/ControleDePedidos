using ControleDePedidos.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleDePedidos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<PedidoModel> Pedidos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PedidoModel>().Property(p =>
            p.ItemSanduiche).HasConversion<string>();
    }
}
