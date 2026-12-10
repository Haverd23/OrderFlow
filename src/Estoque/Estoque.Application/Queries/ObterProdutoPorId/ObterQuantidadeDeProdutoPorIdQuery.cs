using Order.Core.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Estoque.Application.Queries.ObterProdutoPorId
{
    public record ObterQuantidadeDeProdutoPorIdQuery(Guid ProdutoId) : IRequest<int>
    {
    }
}
