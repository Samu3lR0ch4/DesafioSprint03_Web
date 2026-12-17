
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
        private readonly EntregaService _entregaService;

        public PedidoController(
            IPedidoService pedidoService,
            EntregaService entregaService)
        {
            _pedidoService = pedidoService;
            _entregaService = entregaService;
        }

        // LISTAR PEDIDOS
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

        // CALCULAR TAXA DE ENTREGA
        [Authorize(Roles = "Cliente,Admin")]
        [HttpPost("calcular-entrega")]
        public async Task<IActionResult> CalcularEntrega(
            [FromBody] EntregaDTO entrega)
        {
            try
            {
                var enderecoCompleto =
                    $"{entrega.Logradouro}, {entrega.Numero}, " +
                    $"{entrega.Bairro}, {entrega.CEP}, " +
                    $"{entrega.Cidade}, {entrega.Estado}, Brasil";

                if (!string.IsNullOrWhiteSpace(entrega.Complemento))
                {
                    enderecoCompleto +=
                        $", {entrega.Complemento}";
                }

                var resultado =
                    await _entregaService.CalcularEntrega(
                        enderecoCompleto
                    );

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensagem = ex.Message
                });
            }
        }

        // CRIAR PEDIDO
        [Authorize(Roles = "Cliente,Admin")]
        [HttpPost]
        public async Task<IActionResult> Post(
            [FromBody] PedidoDTO pedido)
        {
            try
            {
                var usuarioIdClaim =
                    User.FindFirst(ClaimTypes.NameIdentifier);

                if (usuarioIdClaim == null)
                    return Unauthorized();

                if (!int.TryParse(
                    usuarioIdClaim.Value,
                    out int usuarioId))
                {
                    return Unauthorized();
                }

                await _pedidoService.Criar(pedido, usuarioId);

                return Ok("Pedido cadastrado com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ATUALIZAR STATUS DO PEDIDO
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> AtualizarStatus(
            int id,
            [FromBody] string status)
        {
            try
            {
                await _pedidoService.AtualizarStatus(id, status);

                return Ok(new
                {
                    mensagem = "Status do pedido atualizado com sucesso!"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // EXCLUIR PEDIDO
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                await _pedidoService.Excluir(id);

                return Ok(new
                {
                    mensagem = "Pedido excluído com sucesso!"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
