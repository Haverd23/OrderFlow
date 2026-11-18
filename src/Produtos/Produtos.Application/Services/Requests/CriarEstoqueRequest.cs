using System;
using System.Collections.Generic;
using System.Text;

namespace Produtos.Application.Services.Requests
{
    public class CriarEstoqueRequest
    {
        public Guid ProdutoId { get; set; }
        public int Quantidade { get; set; }

    }
}
