using Order.Core.Data;
using Pedidos.Domain.Models;
using Pedidos.Domain.Repository;

namespace Pedidos.Data.Repository
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly PedidoDbContext _context;

        public PedidoRepository(PedidoDbContext context)
        {
            _context = context;
        }

        public IUnityOfWork UnityOfWork => _context;

        public async Task CriarPedido(Pedido pedido)
        {
            await _context.AddAsync(pedido);
        }
    }
}
