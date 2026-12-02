using Estoque.Application.Commands.AdicionarAoEstoque;
using Estoque.Data;
using Estoque.Data.Repository;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using EstoqueEntity = Estoque.Domain.Models.Estoque;

namespace Estoque.Application.Tests.Integracao.SQLite
{
    public class AdicionarAoEstoqueCommandHandlerTests
    {
        private readonly SqliteConnection _connection;
        private readonly EstoqueDbContext _context;
        private readonly EstoqueRepository _repository;
        private readonly AdicionarAoEstoqueCommandHandler _handler;

        public AdicionarAoEstoqueCommandHandlerTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<EstoqueDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new EstoqueDbContext(options);
            _context.Database.EnsureCreated();

            _repository = new EstoqueRepository(_context);
            _handler = new AdicionarAoEstoqueCommandHandler(_repository);
        }
        [Fact]
        public async Task HandleAsync_DeveIncrementarEstoque()
        {
            // Arrange
            var produtoId = Guid.NewGuid();
            var estoque = new EstoqueEntity(produtoId, 5);

            await _repository.CriarEstoque(estoque);
            await _repository.UnityOfWork.Commit();
            var command = new AdicionarAoEstoqueCommand(
                produtoId,
                5
            );

            // Act
            var resultId = await _handler.HandleAsync(command);

            // Assert
            var result = await _context.Estoque
                .FirstOrDefaultAsync(x => x.ProdutoId == produtoId);
            result.Should().NotBeNull();
            result!.Quantidade.Should().Be(10);
            result.Id.Should().Be(estoque.Id);
            result.ProdutoId.Should().Be(resultId);
        }
    }
}
