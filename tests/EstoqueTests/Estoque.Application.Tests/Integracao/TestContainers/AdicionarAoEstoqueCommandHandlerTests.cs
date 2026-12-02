using Estoque.Application.Commands.AdicionarAoEstoque;
using Estoque.Application.Commands.RemoverDeEstoque;
using Estoque.Data;
using Estoque.Data.Repository;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using EstoqueEntity = Estoque.Domain.Models.Estoque;

namespace Estoque.Application.Tests.Integracao.TestContainers
{
    public class AdicionarAoEstoqueCommandHandlerTests : IClassFixture<SqlServerFixture>, IAsyncLifetime
    {

        private readonly SqlServerFixture _fixture;
        private EstoqueDbContext _context = null!;
        private EstoqueRepository _repository = null!;
        private AdicionarAoEstoqueCommandHandler _handler = null!;

        public AdicionarAoEstoqueCommandHandlerTests(SqlServerFixture fixture)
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
        public async Task DisposeAsync()
        {
            await _context.DisposeAsync();
        }
    }
}
