using FIAP.MultiTenant.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FIAP.MultiTenant.Data.Mapeamento;

public class ProdutoMap : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(c => c.Nome)
            .IsRequired()
            .HasColumnType("varchar(150)");

        builder.ToTable("Produtos");
    }
}
