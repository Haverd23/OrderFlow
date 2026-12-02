using Estoque.Domain.Repository;
using Order.Core.DomainObjects;
using Order.Core.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Estoque.Application.Commands.AdicionarAoEstoque
{
    public class AdicionarAoEstoqueCommandHandler : IRequestHandler<AdicionarAoEstoqueCommand, Guid>
    {
        private readonly IEstoqueRepository _repository;

        public AdicionarAoEstoqueCommandHandler(IEstoqueRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> HandleAsync(AdicionarAoEstoqueCommand request)
        {
            var produto = await _repository.ObterProdutoPorId(request.ProdutoId);
            if (produto == null)
            {
                throw new DomainException("Esse produto não existe no estoque");
            }
            produto.RegistrarEntrada(request.Quantidade);
            var sucesso = await _repository.UnityOfWork.Commit();

            if (!sucesso)
            {
                throw new DomainException("Erro ao alterar estoque");
            }
            return produto.ProdutoId;
        }
    }
}
