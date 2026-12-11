using Order.Core.Web.ApiResponse;
using Pedidos.Application.Services.Interfaces;
using Pedidos.Application.Services.Request;
using Pedidos.Application.Services.Response;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace Pedidos.Application.Services
{
    public class EstoqueService : IEstoqueService
    {
        private readonly HttpClient _httpClient;

        public EstoqueService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<int?> ObterEstoquePorId(Guid produtoId)
        {
            var response = await _httpClient.GetAsync($"/Estoque/{produtoId}");

            if (!response.IsSuccessStatusCode)
                return null;

            var resultado = await response.Content
                .ReadFromJsonAsync<ApiResponse<int>>();

            return resultado?.Dados;
        }

        public async Task RemoverProdutoDeEstoque(RemoverDeEstoqueRequest request)
        {
            var httpRequest = new HttpRequestMessage(
                HttpMethod.Delete,
                "Estoque"
            )
            {
                Content = JsonContent.Create(request)
            };

            var response = await _httpClient.SendAsync(httpRequest);

            response.EnsureSuccessStatusCode();
        }
    }
}
