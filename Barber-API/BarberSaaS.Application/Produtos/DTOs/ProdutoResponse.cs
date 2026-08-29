namespace BarberSaaS.Application.Produtos.DTOs;

public record ProdutoResponse(int Id, string Name, string? Description, decimal Price, string? ImageUrl, bool IsActive, int FilialId);
