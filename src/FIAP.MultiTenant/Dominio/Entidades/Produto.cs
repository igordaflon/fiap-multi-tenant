namespace FIAP.MultiTenant.Dominio.Entidades;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int ClienteId { get; set; }
}
