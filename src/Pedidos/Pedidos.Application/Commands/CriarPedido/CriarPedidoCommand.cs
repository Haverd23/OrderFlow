using Order.Core.Mediator;
using Pedidos.Application.DTOs;
namespace Pedidos.Application.Commands.CriarPedido
{
    public record CriarPedidoCommand(Guid CompradorId,List<CriarPedidoItemRequest> Itens) : IRequest<Guid>{}
}
