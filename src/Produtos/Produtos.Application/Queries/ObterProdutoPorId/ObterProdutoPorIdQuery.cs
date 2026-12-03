using Order.Core.Mediator;
using Produtos.Application.DTOs;
namespace Produtos.Application.Queries.ObterProdutoPorId
{
    public record ObterProdutoPorIdQuery(Guid produtoId) : IRequest<ProdutoResponse>
    {
    }
}
