using Pedidos.Application.Services.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pedidos.Application.Services.Interfaces
{
    public interface IProdutoService
    {
        Task<ProdutoResponse> ObterProdutoPorId(Guid produtoId);
    }
}
