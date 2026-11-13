namespace Produtos.Api.Request
{
    public class CriarProdutoRequest
    {
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public double Valor { get; set; }
        public int Quantidade { get; set; }
    }
}
