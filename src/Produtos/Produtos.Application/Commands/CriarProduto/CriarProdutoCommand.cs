using Order.Core.Mediator;
namespace Produtos.Application.Commands.CriarProduto
{
    public record CriarProdutoCommand(
      string Nome,
      string Descricao,
      double Valor,
      int Quantidade) : IRequest<Guid>;
}