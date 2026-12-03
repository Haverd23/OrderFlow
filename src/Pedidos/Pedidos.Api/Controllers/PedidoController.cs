using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Order.Core.Mediator;
using Order.Core.Web.ApiResponse;
using Pedidos.Api.DTOs;
using Pedidos.Application.Commands.CriarPedido;
using Pedidos.Application.DTOs;

namespace Pedidos.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PedidoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CriarPedido(
        [FromBody] CriarPedidoRequest request)
        {
            var command = new CriarPedidoCommand(
                request.CompradorId,
                request.Itens
            );

            var resultado = await _mediator
                .SendAsync<CriarPedidoCommand, Guid>(command);

            return Created("", ApiResponse<Guid>.Ok(resultado));
        }
    }
}