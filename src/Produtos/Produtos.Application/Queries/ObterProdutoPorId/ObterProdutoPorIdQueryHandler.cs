using Order.Core.DomainObjects;
using Order.Core.Mediator;
using Produtos.Application.DTOs;
using Produtos.Domain.Repository;

namespace Produtos.Application.Queries.ObterProdutoPorId
{
    public class ObterProdutoPorIdQueryHandler : IRequestHandler<ObterProdutoPorIdQuery, ProdutoResponse>
    {
        private readonly IProdutoRepository _repository;

        public ObterProdutoPorIdQueryHandler(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProdutoResponse> HandleAsync(ObterProdutoPorIdQuery request)
        {
            var produto = await _repository.ObterProdutoPorId(request.produtoId);
            if(produto == null)
            {
                throw new DomainException("Produto não encontrado");
            }
            return new ProdutoResponse(produto.Id,produto.Nome, produto.Descricao, produto.Valor);
        }
    }
}
