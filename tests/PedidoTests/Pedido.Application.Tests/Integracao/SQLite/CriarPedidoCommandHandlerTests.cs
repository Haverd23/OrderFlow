using FluentAssertions;
using Microsoft.Data.Sqlite;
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

namespace Pedido.Application.Tests.Integracao.SQLite
{
    public class CriarEstoqueCommandHandlerTests
    {
        private readonly SqliteConnection _connection;
        private readonly PedidoDbContext _context;
        private readonly PedidoRepository _repository;
        private readonly CriarPedidoCommandHandler _handler;
        private readonly Mock<IProdutoService> _produtoServiceMock;
        private readonly Mock<IEstoqueService> _estoqueServiceMock;

        public CriarEstoqueCommandHandlerTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<PedidoDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new PedidoDbContext(options);
            _context.Database.EnsureCreated();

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
    }
}