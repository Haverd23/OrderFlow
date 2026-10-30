using FluentAssertions;
using PedidoEntity = Pedidos.Domain.Models.Pedido;
namespace Pedido.Domain.Tests
{
    public class PedidosTests
    {
        private PedidoEntity CriarPeiddo()
        {
           return new PedidoEntity(Guid.NewGuid());
          
        }

        [Fact]
        public void AdicionarProduto_EntradaValida_DeveAdicionarProduto()
        {
            // Arrange
            var pedido = CriarPeiddo();

            // Act
            pedido.AdicionarProduto(Guid.NewGuid(), 2, 5);

            // Assert
            pedido.ValorTotal.Should().Be(10);

        }
        [Fact]
        public void AdicionarMaisDeUmProduto_EntradaValida_DeveAdicionarProdutos()
        {
            // Arrange
            var pedido = CriarPeiddo();

            // Act
            pedido.AdicionarProduto(Guid.NewGuid(), 2, 5);
            pedido.AdicionarProduto(Guid.NewGuid(), 1, 10);


            // Assert
            pedido.ValorTotal.Should().Be(20);

        }
        [Fact]
        public void AdicionarOMesmoProduto_EntradaValida_DeveIncrementarQuantidade()
        {
            // Arrange
            var pedido = CriarPeiddo();
            var produto = Guid.NewGuid();


            // Act
            pedido.AdicionarProduto(produto,2, 5);
            pedido.AdicionarProduto(produto,1, 5);


            // Assert
            pedido.Itens.Should().ContainSingle();

            var item = pedido.Itens.First();

            item.Quantidade.Should().Be(3);
            item.ValorUnitario.Should().Be(5);
            pedido.ValorTotal.Should().Be(15);

        }
        [Fact]
        public void AdicionarOMesmoProdutoPrecoUnitarioDiferente_EntradaInvalida_DeveLancarException()
        {
            // Arrange
            var pedido = CriarPeiddo();
            var produto = Guid.NewGuid();


            // Act
            pedido.AdicionarProduto(produto, 2, 5);
            var act = () => pedido.AdicionarProduto(produto, 1, 10);


            // Assert
            act.Should().Throw<Exception>();
            
        }
        [Fact]
        public void RemoverProduto_EntradaValida_DeveRemoverProduto()
        {
            // Arrange
            var pedido = CriarPeiddo();
            var produto = Guid.NewGuid();
            pedido.AdicionarProduto(produto, 2, 5);



            // Act
            pedido.RemoverProduto(produto);


            // Assert
            pedido.Itens.Should().BeEmpty();

        }

    }
}
