using MediatR;
using BarberSaaS.Application.Produtos.DTOs;

namespace BarberSaaS.Application.Produtos.Queries;

public record GetProdutoByIdQuery(int Id) : IRequest<ProdutoResponse>;
