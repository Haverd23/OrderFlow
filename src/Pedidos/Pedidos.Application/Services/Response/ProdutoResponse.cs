using System;
using System.Collections.Generic;
using System.Text;

namespace Pedidos.Application.Services.Response
{
    public record ProdutoResponse(
    Guid Id,
    string Nome,
    string Descricao,
    decimal Valor
);
}
