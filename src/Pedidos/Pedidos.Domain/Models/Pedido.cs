using Pedidos.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pedidos.Domain.Models
{
    public class Pedido
    {
        private readonly List<PedidoItem> _itens = new();

        public Guid Id { get; private set; }

        public Guid CompradorId { get; private set; }

        public IReadOnlyCollection<PedidoItem> Itens => _itens.AsReadOnly();

        public decimal ValorTotal { get; private set; }

        public DateTime DataCriacao { get; private set; }

        protected Pedido() { }

        public Pedido(Guid compradorId)
        {
            if (compradorId == Guid.Empty)
                throw new ArgumentException("Comprador inválido.");

            Id = Guid.NewGuid();
            CompradorId = compradorId;
            DataCriacao = DateTime.UtcNow;
        }

        public void AdicionarProduto(Guid produtoId, int quantidade, decimal valorUnitario)
        {
            if (produtoId == Guid.Empty)
                throw new ArgumentException("Produto inválido.");

            if (quantidade <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero.");

            if (valorUnitario < 0)
                throw new ArgumentException("Valor unitário inválido.");

            var itemExistente = _itens.FirstOrDefault(x => x.ProdutoId == produtoId);

            if (itemExistente != null)
            {
                if (itemExistente.ValorUnitario != valorUnitario)
                    throw new InvalidOperationException(
                        "O produto já foi adicionado ao pedido com outro valor unitário.");
                itemExistente.AtualizarQuantidade(itemExistente.Quantidade + quantidade);
            }
            else
            {
                _itens.Add(new PedidoItem(produtoId, quantidade, valorUnitario));
            }

            CalcularValorTotal();
        }

        public void RemoverProduto(Guid produtoId)
        {
            var item = _itens.FirstOrDefault(x => x.ProdutoId == produtoId);

            if (item == null)
                throw new InvalidOperationException("Produto não encontrado no pedido.");

            _itens.Remove(item);

            CalcularValorTotal();
        }

        private void CalcularValorTotal()
        {
            ValorTotal = _itens.Sum(x => x.ValorTotal);
        }
    }
}