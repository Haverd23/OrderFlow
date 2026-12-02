namespace Estoque.Api.Requests
{
    public class RemoverDeEstoqueRequest
    {
        public Guid ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}
