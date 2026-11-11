
using Order.Core.DomainObjects;

namespace Estoque.Domain.Models
{
    public class Estoque : Entity
    {
        public Guid ProdutoId { get; private set; }
        public int Quantidade { get; private set; }
        public Estoque(Guid produtoId, int quantidade)
        {
            ProdutoId = produtoId;
            Quantidade = quantidade;
        }

        public void RegistrarEntrada(int quantidade)
        {
            if(quantidade <= 0)
            {
                throw new DomainException("Quantidade de Estoque inválida");
            }
            Quantidade += quantidade;
        }
        public void RegistrarSaida(int quantidade)
        {
            if(quantidade > Quantidade)
            {
                throw new DomainException($"Existem apenas {quantidade} unidades desse produto");
            }

            Quantidade -= quantidade;
        }
    }
}
