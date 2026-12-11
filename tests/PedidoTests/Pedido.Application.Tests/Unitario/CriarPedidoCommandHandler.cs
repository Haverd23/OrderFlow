using FluentAssertions;
using Moq;
using Order.Core.Data;
using Pedidos.Application.Commands.CriarPedido;
using Pedidos.Application.DTOs;
using Pedidos.Application.Services.Interfaces;
using Pedidos.Application.Services.Request;
using Pedidos.Application.Services.Response;
using Pedidos.Domain.Repository;
using PedidoEntity = Pedidos.Domain.Models.Pedido;

namespace Pedido.Application.Tests.Unitario
{
    public class CriarPedidoCommandHandlerTests
    {
        private readonly Mock<IPedidoRepository> _repositoryMock;
        private readonly Mock<IUnityOfWork> _unityOfWorkMock;
        private readonly Mock<IProdutoService> _produtoServiceMock;
        private readonly Mock<IEstoqueService> _estoqueServiceMock;
        private readonly CriarPedidoCommandHandler _handler;

        public CriarPedidoCommandHandlerTests()
        {
            _repositoryMock = new Mock<IPedidoRepository>();
            _unityOfWorkMock = new Mock<IUnityOfWork>();
            _produtoServiceMock = new Mock<IProdutoService>();
            _estoqueServiceMock = new Mock<IEstoqueService>();

            _repositoryMock.SetupGet(r => r.UnityOfWork)
                .Returns(_unityOfWorkMock.Object);

            _handler = new CriarPedidoCommandHandler(
                _repositoryMock.Object,
                _produtoServiceMock.Object,
                _estoqueServiceMock.Object
            );
        }

        [Fact]
        public async Task HandleAsync_DeveCriarPedidoComSucesso()
        {
            // Arrange
            var compradorId = Guid.NewGuid();
            var produtoId = Guid.NewGuid();

            var command = new CriarPedidoCommand(
                compradorId,
                new List<CriarPedidoItemRequest>
                {
                new(produtoId, 5)
                }
            );

            _produtoServiceMock
                .Setup(s => s.ObterProdutoPorId(produtoId))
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

            _repositoryMock
                .Setup(r => r.CriarPedido(It.IsAny<PedidoEntity>()))
                .Returns(Task.CompletedTask);

            _unityOfWorkMock
                .Setup(u => u.Commit())
                .ReturnsAsync(true);

            // Act
            var resultado = await _handler.HandleAsync(command);

            // Assert
            resultado.Should().NotBeEmpty();

            _repositoryMock.Verify(
                r => r.CriarPedido(It.Is<PedidoEntity>(e =>
                    e.CompradorId == compradorId &&
                    e.ValorTotal == 1000
                )),
                Times.Once
            );

            _produtoServiceMock.Verify(
                s => s.ObterProdutoPorId(produtoId),
                Times.Once
            );
            _estoqueServiceMock.Verify(
                s => s.RemoverProdutoDeEstoque(
                It.Is<RemoverDeEstoqueRequest>(r =>
                    r.ProdutoId == produtoId &&
                    r.Quantidade == 5)),
                Times.Once
);

            _unityOfWorkMock.Verify(
                u => u.Commit(),
                Times.Once
            );
        }
    }
}