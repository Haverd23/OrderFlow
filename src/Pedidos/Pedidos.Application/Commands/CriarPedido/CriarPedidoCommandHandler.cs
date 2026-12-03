using Order.Core.DomainObjects;
using Order.Core.Mediator;
using Pedidos.Application.Services.Interfaces;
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
        private readonly IProdutoService _produtoService;

        public CriarPedidoCommandHandler(IPedidoRepository pedidoRepository, IProdutoService produtoService)
        {
            _pedidoRepository = pedidoRepository;
            _produtoService = produtoService;
        }

        public async Task<Guid> HandleAsync(CriarPedidoCommand request)
        {
            var pedido = new Pedido(request.CompradorId);

            foreach (var item in request.Itens)
            {
                var produto = await _produtoService.ObterProdutoPorId(item.ProdutoId);

                if (produto == null)
                    throw new DomainException("Produto não encontrado.");

                pedido.AdicionarProduto(
                    produto.Id,
                    item.Quantidade,
                    produto.Valor
                );
            }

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
