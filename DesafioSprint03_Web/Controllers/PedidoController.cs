
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using DesafioSprint03_Web.DTOs;
using DesafioSprint03_Web.Services;

namespace DesafioSprint03_Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidoController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [Authorize(Roles = "Cliente,Admin")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            if (User.IsInRole("Admin"))
            {
                return Ok(await _pedidoService.ListarTodos());
            }

            var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (usuarioIdClaim == null ||
                !int.TryParse(usuarioIdClaim.Value, out int usuarioId))
            {
                return Unauthorized();
            }

            return Ok(await _pedidoService.ListarPorUsuario(usuarioId));
        }

        [Authorize(Roles = "Cliente,Admin")]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PedidoDTO pedido)
        {
            try
            {
                var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

                if (usuarioIdClaim == null)
                    return Unauthorized();

                if (!int.TryParse(usuarioIdClaim.Value, out int usuarioId))
                    return Unauthorized();

                await _pedidoService.Criar(pedido, usuarioId);

                return Ok("Pedido cadastrado com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
