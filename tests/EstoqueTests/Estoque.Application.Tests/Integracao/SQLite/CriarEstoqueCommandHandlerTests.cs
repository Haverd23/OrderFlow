using Estoque.Application.Commands.CriarEstoque;
using Estoque.Data;
using Estoque.Data.Repository;
using EstoqueApplication.Commands.CriarEstoque;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Application.Tests.Integracao.SQLite
{
    public class CriarEstoqueCommandHandlerTests
    {
        private readonly SqliteConnection _connection;
        private readonly EstoqueDbContext _context;
        private readonly EstoqueRepository _repository;
        private readonly CriarEstoqueCommandHandler _handler;

        public CriarEstoqueCommandHandlerTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<EstoqueDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new EstoqueDbContext(options);
            _context.Database.EnsureCreated();

            _repository = new EstoqueRepository(_context);
            _handler = new CriarEstoqueCommandHandler(_repository);
        }

        [Fact]
        public async Task CriarEstoque_DevePersistirEstoqueNoBanco()
        {
            // Arrange
            var command = new CriarEstoqueCommand(
                Guid.NewGuid(),
                5
            );

            // Act
            var estoqueId = await _handler.HandleAsync(command);

            // Assert
            var estoque = await _context.Estoque.FindAsync(estoqueId);

            estoque.Should().NotBeNull();
            estoque!.Quantidade.Should().Be(5);
            estoque.Id.Should().Be(estoqueId);
        }
    }
}
