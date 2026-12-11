using Pedidos.Application.Services.Request;
using Pedidos.Application.Services.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pedidos.Application.Services.Interfaces
{
    public interface IEstoqueService
    {
        Task<int?> ObterEstoquePorId(Guid produtoId);
        Task RemoverProdutoDeEstoque(RemoverDeEstoqueRequest request);

    }
}
