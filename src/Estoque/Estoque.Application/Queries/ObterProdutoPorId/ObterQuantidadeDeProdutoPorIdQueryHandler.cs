using Estoque.Domain.Repository;
using Order.Core.DomainObjects;
using Order.Core.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Estoque.Application.Queries.ObterProdutoPorId
{
    public class ObterQuantidadeDeProdutoPorIdQueryHandler : IRequestHandler<ObterQuantidadeDeProdutoPorIdQuery, int>
    {
        private readonly IEstoqueRepository _repository;

        public ObterQuantidadeDeProdutoPorIdQueryHandler(IEstoqueRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> HandleAsync(ObterQuantidadeDeProdutoPorIdQuery request)
        {
            var produto = await _repository.ObterProdutoPorId(request.ProdutoId);

            if(produto == null)
            {
                throw new DomainException("Esse produto não está cadastrado no estoque");
            }
            return produto.Quantidade;
        }
    }
}
