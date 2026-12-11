using Order.Core.DomainObjects;
using Order.Core.Mediator;
using Pedidos.Application.Services.Interfaces;
using Pedidos.Application.Services.Request;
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
        private readonly IEstoqueService _estoqueService;

        public CriarPedidoCommandHandler(IPedidoRepository pedidoRepository, IProdutoService produtoService,
            IEstoqueService estoqueService)
        {
            _pedidoRepository = pedidoRepository;
            _produtoService = produtoService;
            _estoqueService = estoqueService;
        }

        public async Task<Guid> HandleAsync(CriarPedidoCommand request)
        {
            var pedido = new Pedido(request.CompradorId);

            foreach (var item in request.Itens)
            {
                var produto = await _produtoService.ObterProdutoPorId(item.ProdutoId);

                if (produto == null)
                    throw new DomainException("Produto não encontrado.");

                var estoque = await _estoqueService.ObterEstoquePorId(produto.Id);

                if (estoque == null)
                    throw new DomainException("Não foi possível consultar o estoque.");

                if (estoque.Value < item.Quantidade)
                {
                    throw new DomainException(
                        $"Existem apenas {estoque.Value} unidades do produto {produto.Nome} no estoque.");
                }
                pedido.AdicionarProduto(
                    produto.Id,
                    item.Quantidade,
                    produto.Valor
                );
            }
            foreach (var item in pedido.Itens)
            {
                await _estoqueService.RemoverProdutoDeEstoque(
                    new RemoverDeEstoqueRequest
                    {
                        ProdutoId = item.ProdutoId,
                        Quantidade = item.Quantidade
                    }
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
