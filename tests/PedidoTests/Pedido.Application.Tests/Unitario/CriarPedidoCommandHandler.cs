using PedidoEntity = Pedidos.Domain.Models.Pedido;
using Moq;
using Order.Core.Data;
using Pedidos.Application.Commands.CriarPedido;
using Pedidos.Domain.Repository;
using FluentAssertions;

namespace Pedido.Application.Tests.Unitario
{
    public class CriarPedidoCommandHandlerTests
    {
        private readonly Mock<IPedidoRepository> _repositoryMock;
        private readonly Mock<IUnityOfWork> _unityOfWorkMock;
        private readonly CriarPedidoCommandHandler _handler;

        public CriarPedidoCommandHandlerTests()
        {
            _repositoryMock = new Mock<IPedidoRepository>();
            _unityOfWorkMock = new Mock<IUnityOfWork>();

            _repositoryMock.SetupGet(r => r.UnityOfWork).
                Returns(_unityOfWorkMock.Object);

            _handler = new CriarPedidoCommandHandler(_repositoryMock.Object);
        }
        [Fact]
        public async Task HandleAsync_DeveCriarPedidoComSucesso()
        {
            // Arrange
            var command = new CriarPedidoCommand(
                Guid.NewGuid(),
                Guid.NewGuid(),
                5,
                200
                );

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
                    e.CompradorId == command.compradorId &&
                    e.ValorTotal == 1000

                )),
                Times.Once
            );

            _unityOfWorkMock.Verify(
                u => u.Commit(),
                Times.Once
            );
        }
    }
}
