using Estoque.Application.Commands.CriarEstoque;
using Estoque.Data;
using Estoque.Data.Repository;
using EstoqueApplication.Commands.CriarEstoque;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Estoque.Application.Tests.Integracao.TestContainers
{
    public class CriarEstoqueCommandHandlerTests : IClassFixture<SqlServerFixture>, IAsyncLifetime
    {
        private readonly SqlServerFixture _fixture;
        private EstoqueDbContext _context = null!;
        private EstoqueRepository _repository = null!;
        private CriarEstoqueCommandHandler _handler = null!;

        public CriarEstoqueCommandHandlerTests(SqlServerFixture fixture)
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

        public async Task DisposeAsync()
        {
            await _context.DisposeAsync();
        }

       
    }
}
