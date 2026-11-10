using Order.Core.Data;
using Produtos.Domain.Models;
using Produtos.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Text;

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
    }
}
