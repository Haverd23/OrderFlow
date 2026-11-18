using Order.Core.DomainObjects;
using Order.Core.Mediator;
using Produtos.Application.Services.Interfaces;
using Produtos.Application.Services.Requests;
using Produtos.Domain.Models;
using Produtos.Domain.Repository;
namespace Produtos.Application.Commands.CriarProduto
{
    public class CriarProdutoCommandHandler : IRequestHandler<CriarProdutoCommand, Guid>
    {
        private readonly IProdutoRepository _repository;
        private readonly IEstoqueService _estoqueService;

        public CriarProdutoCommandHandler(IProdutoRepository repository, IEstoqueService estoqueService)
        {
            _repository = repository;
            _estoqueService = estoqueService;
        }

        public async Task<Guid> HandleAsync(CriarProdutoCommand request)
        {
            var produto = new Produto(request.Nome, request.Descricao, request.Valor, request.Quantidade);

            await _repository.CriarProduto(produto);

            var sucesso = await _repository.UnityOfWork.Commit();

            if (!sucesso)
            {
                throw new DomainException("Erro ao criar Produto");
            }

            var estoqueRequest = new CriarEstoqueRequest
            {
                ProdutoId = produto.Id,
                Quantidade = produto.Quantidade
            };

            await _estoqueService.CriarEstoque(estoqueRequest);
            return produto.Id;
            
        }
    }
}
