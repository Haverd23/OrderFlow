using Order.Core.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pedidos.Domain.ValueObjects
{
    public class PedidoItem
    {

        public Guid ProdutoId { get; private set; }

        public int Quantidade { get; private set; }

        public decimal ValorUnitario { get; private set; }

        public decimal ValorTotal => Quantidade * ValorUnitario;

        protected PedidoItem() { }

        public PedidoItem(Guid produtoId, int quantidade, decimal valorUnitario)
        {
            if (produtoId == Guid.Empty)
                throw new DomainException("Produto inválido.");

            if (quantidade <= 0)
                throw new DomainException("Quantidade inválida.");

            if (valorUnitario < 0)
                throw new DomainException("Valor unitário inválido.");

            ProdutoId = produtoId;
            Quantidade = quantidade;
            ValorUnitario = valorUnitario;
        }

        public void AtualizarQuantidade(int quantidade)
        {
            if (quantidade <= 0)
                throw new DomainException("Quantidade inválida.");

            Quantidade = quantidade;
        }
    }
}