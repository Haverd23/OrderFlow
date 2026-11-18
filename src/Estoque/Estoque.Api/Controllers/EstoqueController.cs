using Estoque.Api.Requests;
using Estoque.Application.Commands.CriarEstoque;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Order.Core.Mediator;
using Order.Core.Web.ApiResponse;

namespace Estoque.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class EstoqueController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EstoqueController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CriarEstoque(CriarEstoqueRequest request)
        {
            var command = new CriarEstoqueCommand(request.ProdutoId, request.Quantidade);
            var result = await _mediator.SendAsync<CriarEstoqueCommand, Guid>(command);
            return Created("", ApiResponse<Guid>.Ok(result));

        }
    }
}
