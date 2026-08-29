namespace BarberSaaS.Application.Produtos.DTOs;

public record ProdutoRequest(string Name, string? Description, decimal Price, string? ImageUrl, bool IsActive);
