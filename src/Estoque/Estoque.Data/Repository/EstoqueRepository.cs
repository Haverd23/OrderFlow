using Estoque.Domain.Repository;
using Microsoft.EntityFrameworkCore;
using Order.Core.Data;
using EstoqueModel = Estoque.Domain.Models.Estoque;

namespace Estoque.Data.Repository
{
    public class EstoqueRepository : IEstoqueRepository
    {
        private readonly EstoqueDbContext _context;

        public EstoqueRepository(EstoqueDbContext context)
        {
            _context = context;
        }

        public IUnityOfWork UnityOfWork => _context;

        public async Task CriarEstoque(EstoqueModel estoque)
        {
            await _context.AddAsync(estoque);
        }

        public async Task<EstoqueModel> ObterProdutoPorId(Guid produtoId)
        {
            var produto = await _context.Estoque.FirstOrDefaultAsync(id => id.ProdutoId == produtoId);
            return produto;
        }
    }
}
