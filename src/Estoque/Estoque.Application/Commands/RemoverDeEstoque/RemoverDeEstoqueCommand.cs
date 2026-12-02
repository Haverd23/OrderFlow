using Order.Core.Mediator;
namespace Estoque.Application.Commands.RemoverDeEstoque
{
    public record RemoverDeEstoqueCommand (Guid produtoId,int quantidade): IRequest<Guid>
    {
    }
}
