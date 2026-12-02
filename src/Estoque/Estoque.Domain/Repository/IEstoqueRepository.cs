using EstoqueModel = Estoque.Domain.Models.Estoque;
using Order.Core.Data;


namespace Estoque.Domain.Repository
{
    public interface IEstoqueRepository : IRepository
    {
        Task CriarEstoque(EstoqueModel estoque);
        Task<EstoqueModel> ObterProdutoPorId(Guid produtoId);
    }
}
