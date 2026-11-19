using Order.Core.Mediator;
namespace Pedidos.Application.Commands.CriarPedido
{
    public record CriarPedidoCommand(Guid compradorId,Guid produtoId, int quantidade, decimal valorUnitario) : IRequest<Guid>{}
}
