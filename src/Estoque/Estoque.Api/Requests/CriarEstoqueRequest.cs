namespace Estoque.Api.Requests
{
    public class CriarEstoqueRequest
    {
        public Guid ProdutoId { get; private set; }
        public int Quantidade { get; private set; }
    }
}
