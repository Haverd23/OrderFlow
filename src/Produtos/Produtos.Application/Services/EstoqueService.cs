using Produtos.Application.Services.Interfaces;
using Produtos.Application.Services.Requests;
using System.Net.Http.Json;
using System.Text;

namespace Produtos.Application.Services
{
    public class EstoqueService : IEstoqueService
    {
        private readonly HttpClient _client;

        public EstoqueService(HttpClient client)
        {
            _client = client;
        }

        public async Task CriarEstoque(CriarEstoqueRequest request)
        {
            var response = await _client.PostAsJsonAsync(
                "/Estoque",
                request
            );

            response.EnsureSuccessStatusCode();


        }
    }
}
