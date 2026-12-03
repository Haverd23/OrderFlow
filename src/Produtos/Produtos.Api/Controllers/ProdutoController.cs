using Microsoft.AspNetCore.Mvc;
using Order.Core.Mediator;
using Order.Core.Web.ApiResponse;
using Produtos.Api.Request;
using Produtos.Application.Commands.CriarProduto;
using Produtos.Application.DTOs;
using Produtos.Application.Queries.ObterProdutoPorId;

namespace Produtos.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProdutoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CriarProduto(CriarProdutoRequest request)
        {
            var command = new CriarProdutoCommand(request.Nome, request.Descricao, request.Valor, request.Quantidade);
            var result = await _mediator.SendAsync<CriarProdutoCommand, Guid>(command);

            return Created("", ApiResponse<Guid>.Ok(result));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterProdutoPorId([FromRoute] Guid id)
        {
            var query = new ObterProdutoPorIdQuery(id);
            var result = await _mediator.SendAsync<ObterProdutoPorIdQuery, ProdutoResponse>(query);

            return Ok(ApiResponse<ProdutoResponse>.Ok(result)); 

        }
    }
}
