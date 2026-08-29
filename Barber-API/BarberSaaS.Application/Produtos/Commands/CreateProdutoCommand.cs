using MediatR;
using BarberSaaS.Application.Produtos.DTOs;

namespace BarberSaaS.Application.Produtos.Commands;

public record CreateProdutoCommand(int FilialId, ProdutoRequest Request) : IRequest<ProdutoResponse>;
