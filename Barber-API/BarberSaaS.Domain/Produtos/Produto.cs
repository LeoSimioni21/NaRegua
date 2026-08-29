namespace BarberSaaS.Domain.Produtos;

public class Produto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public int? FilialId { get; set; }
    public virtual BarberSaaS.Domain.Filiais.Filial? Filial { get; set; }
}
