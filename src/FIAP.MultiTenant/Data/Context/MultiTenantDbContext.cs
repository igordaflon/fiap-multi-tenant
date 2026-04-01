using FIAP.MultiTenant.API.Extensions;
using FIAP.MultiTenant.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace FIAP.MultiTenant.Data.Context;

public class MultiTenantDbContext : DbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public MultiTenantDbContext(
        DbContextOptions<MultiTenantDbContext> options,
        IHttpContextAccessor httpContextAccessor) : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private int ClienteId =>
        _httpContextAccessor.HttpContext?.User.ClienteId() ?? 0;

    public DbSet<Produto> Produtos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var property in modelBuilder.Model.GetEntityTypes()
            .SelectMany(e => e.GetProperties()
                .Where(p => p.ClrType == typeof(string))))
            property.SetColumnType("varchar(100)");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MultiTenantDbContext).Assembly);

        //Global Query
        modelBuilder.Entity<Produto>()
            .HasQueryFilter(x => EF.Property<int>(x, "ClienteId") == ClienteId);

        base.OnModelCreating(modelBuilder);
    }
}
