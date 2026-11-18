using Produtos.Application.Services.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produtos.Application.Services.Interfaces
{
    public interface IEstoqueService
    {
        Task CriarEstoque(CriarEstoqueRequest request);
    }
}
