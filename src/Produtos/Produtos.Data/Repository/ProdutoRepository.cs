using Microsoft.EntityFrameworkCore;
using Order.Core.Data;
using Produtos.Domain.Models;
using Produtos.Domain.Repository;
namespace Produtos.Data.Repository
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly ProdutoDbContext _context;

        public ProdutoRepository(ProdutoDbContext context)
        {
            _context = context;
        }

        public IUnityOfWork UnityOfWork => _context;

        public async Task CriarProduto(Produto produto)
        {
            await _context.AddAsync(produto);
        }

        public async Task<Produto> ObterProdutoPorId(Guid ProdutoId)
        {
            return await _context.Produtos.FirstOrDefaultAsync(p => p.Id == ProdutoId);
        }
    }
}
