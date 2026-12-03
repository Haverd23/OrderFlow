using Order.Core.Web.ApiResponse;
using Pedidos.Application.Services.Interfaces;
using Pedidos.Application.Services.Response;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace Pedidos.Application.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly HttpClient _httpClient;

        public ProdutoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProdutoResponse?> ObterProdutoPorId(Guid produtoId)
        {
            var response = await _httpClient.GetAsync($"/Produto/{produtoId}");

            if (!response.IsSuccessStatusCode)
                return null;

            var resultado = await response.Content
           .ReadFromJsonAsync<ApiResponse<ProdutoResponse>>();

            return resultado?.Dados;
        }
    }
}