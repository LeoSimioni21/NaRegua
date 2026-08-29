using MediatR;
using BarberSaaS.Application.Produtos.DTOs;

namespace BarberSaaS.Application.Produtos.Commands;

public record UpdateProdutoCommand(int Id, int FilialId, ProdutoRequest Request) : IRequest<ProdutoResponse>;
