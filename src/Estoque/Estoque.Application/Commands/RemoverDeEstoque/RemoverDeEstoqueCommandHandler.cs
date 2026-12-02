using Estoque.Domain.Repository;
using Order.Core.DomainObjects;
using Order.Core.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Estoque.Application.Commands.RemoverDeEstoque
{
    public class RemoverDeEstoqueCommandHandler : IRequestHandler<RemoverDeEstoqueCommand, Guid>
    {
        private readonly IEstoqueRepository _repository;

        public RemoverDeEstoqueCommandHandler(IEstoqueRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> HandleAsync(RemoverDeEstoqueCommand request)
        {
            var produto = await _repository.ObterProdutoPorId(request.produtoId);
            if(produto == null)
            {
                throw new DomainException("Esse produto não existe no estoque");
            }
            produto.RegistrarSaida(request.quantidade);

            var sucesso = await _repository.UnityOfWork.Commit();

            if(!sucesso)
            {
                throw new DomainException("Erro ao retirar produto do estoque");
            }
            return produto.ProdutoId;
        }
    }
}
