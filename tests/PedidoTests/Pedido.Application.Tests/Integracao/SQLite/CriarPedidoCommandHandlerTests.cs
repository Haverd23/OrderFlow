using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Pedidos.Application.Commands.CriarPedido;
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
            _handler = new CriarPedidoCommandHandler(_repository);
        }

        [Fact]
        public async Task CriarEstoque_DevePersistirEstoqueNoBanco()
        {
            // Arrange
            var command = new CriarPedidoCommand(
                Guid.NewGuid(),
                Guid.NewGuid(),
                5,
                200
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
