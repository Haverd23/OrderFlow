using Estoque.Application.Commands.RemoverDeEstoque;
using Estoque.Data;
using Estoque.Data.Repository;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using Order.Core.Data;
using EstoqueEntity = Estoque.Domain.Models.Estoque;
namespace Estoque.Application.Tests.Integracao.SQLite
{
    public class RemoverDeEstoqueCommandHandlerTests
    {
        private readonly SqliteConnection _connection;
        private readonly EstoqueDbContext _context;
        private readonly EstoqueRepository _repository;
        private readonly RemoverDeEstoqueCommandHandler _handler;

        public RemoverDeEstoqueCommandHandlerTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<EstoqueDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new EstoqueDbContext(options);
            _context.Database.EnsureCreated();

            _repository = new EstoqueRepository(_context);
            _handler = new RemoverDeEstoqueCommandHandler(_repository);
        }

        [Fact]
        public async Task RemoverDeEstoque_DeveRemoverDoEstoque()
        {
            // Arrange
            var produtoId = Guid.NewGuid();
            var estoque = new EstoqueEntity(produtoId, 5);

            await _repository.CriarEstoque(estoque);
            await _repository.UnityOfWork.Commit();

            var command = new RemoverDeEstoqueCommand(produtoId, 4);

            // Act
            var resultado = await _handler.HandleAsync(command);

            // Assert
            var estoqueAtualizado = await _context.Estoque
                .FirstOrDefaultAsync(x => x.ProdutoId == produtoId);

            estoqueAtualizado.Should().NotBeNull();
            estoqueAtualizado!.Quantidade.Should().Be(1);
            resultado.Should().Be(produtoId);

        }
    }
}
