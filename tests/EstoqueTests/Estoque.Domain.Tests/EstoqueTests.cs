using FluentAssertions;
using EstoqueEntity = Estoque.Domain.Models.Estoque;

namespace Estoque.Domain.Tests
{
    public class EstoqueTests
    {
        private EstoqueEntity CriarEstoque()
        {
            return new EstoqueEntity(Guid.NewGuid(), 10);
        }

        [Fact]
        public void RegistrarEntrada_EntradaValida_DeveRegistrarComSucesso()
        {
            // Arrange
            var estoque = CriarEstoque();
            var acrescentarQuantidade = 5;

            // Act
            estoque.RegistrarEntrada(acrescentarQuantidade);

            // Assert
            estoque.Quantidade.Should().Be(15);

        }

        [Fact]
        public void RegistrarEntrada_EntradaInvalida_DeveLancarException()
        {
            // Arrange
            var estoque = CriarEstoque();
            var acrescentarQuantidade = 0;

            // Act
            var act = () => estoque.RegistrarEntrada(acrescentarQuantidade);

            // Assert
            act.Should().Throw<Exception>();
        }
        [Fact]
        public void RegistrarSaida_SaidaValida_DeveRegistrarValidaComSucesso()
        {
            // Arrange
            var estoque = CriarEstoque();
            var registrarsaida = 10;

            // Act
            estoque.RegistrarSaida(registrarsaida);

            // Assert
            estoque.Quantidade.Should().Be(0);
        }
        [Fact]
        public void RegistrarSaida_SaidaInValida_DeveLancarException()
        {
            // Arrange
            var estoque = CriarEstoque();
            var registrarsaida = 11;

            // Act
            var act = () => estoque.RegistrarSaida(registrarsaida);

            // Assert
            act.Should().Throw<Exception>();
        }
    }
}
