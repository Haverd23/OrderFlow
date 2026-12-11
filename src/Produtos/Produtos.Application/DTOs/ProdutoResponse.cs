using System;
using System.Collections.Generic;
using System.Text;

namespace Produtos.Application.DTOs
{
    public record ProdutoResponse(Guid Id,string Nome,string Descricao,double Valor)
    {
    }
}
