using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Pedidos.Application.Commands.CriarPedido;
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

        public async Task DisposeAsync()
        {
            await _context.DisposeAsync();
        }


    }
}
