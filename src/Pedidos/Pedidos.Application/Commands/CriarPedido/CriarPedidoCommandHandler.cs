using Order.Core.DomainObjects;
using Order.Core.Mediator;
using Pedidos.Domain.Models;
using Pedidos.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pedidos.Application.Commands.CriarPedido
{
    public class CriarPedidoCommandHandler : IRequestHandler<CriarPedidoCommand, Guid>
    {
        private readonly IPedidoRepository _pedidoRepository;

        public CriarPedidoCommandHandler(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }

        public async Task<Guid> HandleAsync(CriarPedidoCommand request)
        {
            var pedido = new Pedido(request.compradorId);
            pedido.AdicionarProduto(request.produtoId, request.quantidade, request.valorUnitario);

            await _pedidoRepository.CriarPedido(pedido);

            var sucesso = await _pedidoRepository.UnityOfWork.Commit();

            if (!sucesso)
            {
                throw new DomainException("Não foi possível concluir pedido");
            }

            return pedido.Id;
        }
    }
}
