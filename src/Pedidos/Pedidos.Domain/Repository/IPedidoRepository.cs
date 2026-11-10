using Order.Core.Data;
using Pedidos.Domain.Models;
namespace Pedidos.Domain.Repository
{
    public interface IPedidoRepository : IRepository
    {
        Task CriarPedido(Pedido pedido);
    }
}
