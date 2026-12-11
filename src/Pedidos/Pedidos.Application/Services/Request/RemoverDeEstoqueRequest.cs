using System;
using System.Collections.Generic;
using System.Text;

namespace Pedidos.Application.Services.Request
{
    public class RemoverDeEstoqueRequest
    {
        public Guid ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}
