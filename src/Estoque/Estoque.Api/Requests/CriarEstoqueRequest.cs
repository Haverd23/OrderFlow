namespace Estoque.Api.Requests
{
    public class CriarEstoqueRequest
    {
        public Guid ProdutoId { get;  set; }
        public int Quantidade { get;  set; }
    }
}
