using MediatR;

namespace BarberSaaS.Application.Produtos.Commands;

public record DeleteProdutoCommand(int Id, int FilialId) : IRequest;
