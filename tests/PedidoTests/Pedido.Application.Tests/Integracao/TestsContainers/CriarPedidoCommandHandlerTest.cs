using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Pedidos.Application.Commands.CriarPedido;
using Pedidos.Application.DTOs;
using Pedidos.Application.Services.Interfaces;
using Pedidos.Application.Services.Request;
using Pedidos.Application.Services.Response;
using Pedidos.Data;
using Pedidos.Data.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pedido.Application.Tests.Integracao.TestsContainers
{
    public class CriarPedidoCommandHandlerTest : IClassFixture<SqlServerFixture>, IAsyncLifetime
    {
        private readonly SqlServerFixture _fixture;
        private PedidoDbContext _context = null!;
        private PedidoRepository _repository = null!;
        private CriarPedidoCommandHandler _handler = null!;
        private Mock<IProdutoService> _produtoServiceMock = null!;
        private Mock<IEstoqueService> _estoqueServiceMock = null!;

        public CriarPedidoCommandHandlerTest(SqlServerFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            var options = new DbContextOptionsBuilder<PedidoDbContext>()
                .UseSqlServer(_fixture.ConnectionString)
                .Options;

            _context = new PedidoDbContext(options);

            await _context.Database.EnsureCreatedAsync();

            _repository = new PedidoRepository(_context);

            _produtoServiceMock = new Mock<IProdutoService>();
            _estoqueServiceMock = new Mock<IEstoqueService>();

            _handler = new CriarPedidoCommandHandler(
                _repository,
                _produtoServiceMock.Object,
                _estoqueServiceMock.Object
            );
        }
        [Fact]
        public async Task CriarPedido_DevePersistirPedidoNoBanco()
        {
            // Arrange
            var produtoId = Guid.NewGuid();

            _produtoServiceMock
                .Setup(x => x.ObterProdutoPorId(produtoId))
                .ReturnsAsync(new ProdutoResponse(
                    produtoId,
                    "Notebook",
                    "Notebook Dell",
                    200
                ));
            _estoqueServiceMock
                .Setup(s => s.ObterEstoquePorId(produtoId))
                .ReturnsAsync(10);

            _estoqueServiceMock
                .Setup(s => s.RemoverProdutoDeEstoque(
                    It.IsAny<RemoverDeEstoqueRequest>()))
                .Returns(Task.CompletedTask);

            var command = new CriarPedidoCommand(
                Guid.NewGuid(),
                new List<CriarPedidoItemRequest>
                {
            new(produtoId, 5)
                }
            );

            // Act
            var pedidoId = await _handler.HandleAsync(command);

            // Assert
            var pedido = await _context.Pedidos.FindAsync(pedidoId);

            pedido.Should().NotBeNull();
            pedido!.ValorTotal.Should().Be(1000);
            pedido.Id.Should().Be(pedidoId);
        }

        public async Task DisposeAsync()
        {
            await _context.DisposeAsync();
        }


    }
}
