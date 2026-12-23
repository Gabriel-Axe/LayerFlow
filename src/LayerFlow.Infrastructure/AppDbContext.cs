using LayerFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
  // NOTE: Ta tudo certo Infrastructure referenciar Domain,
  // o errado eh o contrario
  public AppDbContext(DbContextOptions options) : base(options) {}
  public DbSet<Cliente> Clientes => Set<Cliente>();
  public DbSet<Impressora> Impressoras => Set<Impressora>();
  public DbSet<Material> Materiais => Set<Material>();
}
