using Order.Core.Mediator;

namespace Estoque.Application.Commands.AdicionarAoEstoque
{
    public record AdicionarAoEstoqueCommand(Guid ProdutoId,int Quantidade) : IRequest<Guid>
    {
    }
}
