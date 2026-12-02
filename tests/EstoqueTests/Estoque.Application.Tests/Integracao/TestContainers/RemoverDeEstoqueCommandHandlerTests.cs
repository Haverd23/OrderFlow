using Estoque.Application.Commands.RemoverDeEstoque;
using Estoque.Data;
using Estoque.Data.Repository;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using EstoqueEntity = Estoque.Domain.Models.Estoque;

namespace Estoque.Application.Tests.Integracao.TestContainers
{
    public class RemoverDeEstoqueCommandHandlerTests : IClassFixture<SqlServerFixture>, IAsyncLifetime
    {
        private readonly SqlServerFixture _fixture;
        private EstoqueDbContext _context = null!;
        private EstoqueRepository _repository = null!;
        private RemoverDeEstoqueCommandHandler _handler = null!;

        public RemoverDeEstoqueCommandHandlerTests(SqlServerFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            var options = new DbContextOptionsBuilder<EstoqueDbContext>()
                            .UseSqlServer(_fixture.ConnectionString)
                            .Options;

            _context = new EstoqueDbContext(options);

            await _context.Database.EnsureCreatedAsync();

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

        public async Task DisposeAsync()
        {
            await _context.DisposeAsync();
        }


    }
}
