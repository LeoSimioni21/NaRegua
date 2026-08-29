using System.Collections.Generic;
using MediatR;
using BarberSaaS.Application.Produtos.DTOs;

namespace BarberSaaS.Application.Produtos.Queries;

public record GetProdutosQuery(int FilialId) : IRequest<List<ProdutoResponse>>;
