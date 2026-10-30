using ProdutoEntity =  Produtos.Domain.Models.Produto;
using System;
using System.Collections.Generic;
using System.Text;
using FluentAssertions;

namespace Produto.Domain.Tests
{
    public class ProdutosTest
    {
        private ProdutoEntity CriarProduto()
        {
            return new ProdutoEntity(
                "Computador",
                "Processador I7 Última Gereção",
                2500,
                10
                );
        }


        [Fact]
        public void AlterarNome_NomeValido_DeveAtualizarNome()
        {
            // Arrange
            var produto = CriarProduto();
            var novoNome = "Celular";

            // Act
            produto.AlterarNome(novoNome);

            // Assert
            produto.Nome.Should().Be(novoNome);
        }

        [Theory]
        [InlineData("")]
        [InlineData("         ")]
        [InlineData("Car")]

        public void AlterarNome_NomeInvalido_DeveLancarException(string nome)
        {
            // Arrange
            var produto = CriarProduto();

            // Act
            var act = () => produto.AlterarNome(nome);

            // Assert
            act.Should().Throw<Exception>();
        }

        [Fact]
        public void AlterarDescricao_DescricaoValida_DeveAtualizarDescricao()
        {
            // Arrange
            var produto = CriarProduto();
            var novaDescricao = "Cadeira de Escritório Giratória";

            // Act
            produto.AlterarDescricao(novaDescricao);

            // Assert
            produto.Descricao.Should().Be(novaDescricao);
        }

        [Theory]
        [InlineData("")]
        [InlineData("abcde")]
        public void AlterarDescricao_DescricaoInvalida_DeveLancarException(string descricao)
        {
            // Arrange
            var produto = CriarProduto();

            // Act
            var act = () => produto.AlterarDescricao(descricao);

            // Assert
            act.Should().Throw<Exception>();
        }

        [Fact]
        public void AlterarDescricaoComMaisde500Caracteres_DescricaoInvalida_DeveLancarException()
        {
            // Arrange
            var produto = CriarProduto();
            var maxLength = new string('A', 501);

            // Act
            var act = () => produto.AlterarDescricao(maxLength);

            // Assert
            act.Should().Throw<Exception>();
        }
        [Fact]
        public void AlterarValor_ValorValido_DeveAlterarValor()
        {
            // Arrange
            var produto = CriarProduto();
            var novoValor = 3599;

            // Act
            produto.AlterarValor(novoValor);

            // Assert
            produto.Valor.Should().Be(novoValor);
        }
        [Fact]
        public void AlterarValor_ValorInvalido_DeveLancarException()
        {
            // Arrange
            var produto = CriarProduto();
            var novoValor = 0;

            // Act
            var act = () => produto.AlterarValor(novoValor);

            // Assert
            act.Should().Throw<Exception>();
        }
        [Fact]
        public void CriarProduto_QuantidadeInvalida_DeveLancarException()
        {
            // Act 
            var produto = () => new ProdutoEntity(
                "Computador",
                "Processador I7 Última Gereção",
                2500,
                0
                );

            // Assert
            produto.Should().Throw<Exception>();

        }
    }

}
