using Order.Core.Data;
using Produtos.Domain.Models;
namespace Produtos.Domain.Repository
{
    public interface IProdutoRepository : IRepository
    {
        Task CriarProduto(Produto produto);
        Task<Produto> ObterProdutoPorId(Guid ProdutoId);
    }
}
