using Order.Core.Mediator;

namespace Estoque.Application.Commands.CriarEstoque
{
    public record CriarEstoqueCommand(Guid ProdutoId,int Quantidade) : IRequest<Guid>
    {
       
    }
}
