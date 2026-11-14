using Estoque.Application.Commands.CriarEstoque;
using EstoqueEntity = Estoque.Domain.Models.Estoque;
using Estoque.Domain.Repository;
using Order.Core.Mediator;
using Order.Core.DomainObjects;

namespace EstoqueApplication.Commands.CriarEstoque
{
    public class CriarEstoqueCommandHandler : IRequestHandler<CriarEstoqueCommand, Guid>
    {
        private readonly IEstoqueRepository _repository;

        public CriarEstoqueCommandHandler(IEstoqueRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> HandleAsync(CriarEstoqueCommand request)
        {
            var estoque = new EstoqueEntity(request.ProdutoId, request.Quantidade);

            await _repository.CriarEstoque(estoque);

            var sucesso = await _repository.UnityOfWork.Commit();

            if (!sucesso)
            {
                throw new DomainException("Erro ao Criar Estoque");
            }
            return estoque.Id;
        }
    }
}
