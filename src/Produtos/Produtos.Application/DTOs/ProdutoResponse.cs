using System;
using System.Collections.Generic;
using System.Text;

namespace Produtos.Application.DTOs
{
    public record ProdutoResponse(string Nome,string Descricao,double Valor)
    {
    }
}
