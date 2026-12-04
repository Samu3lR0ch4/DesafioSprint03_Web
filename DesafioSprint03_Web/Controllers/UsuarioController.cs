
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DesafioSprint03_Web.DTOs;
using DesafioSprint03_Web.Services;

namespace DesafioSprint03_Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _usuarioService.ListarTodos());
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post(UsuarioDTO usuario)
        {
            try
            {
                await _usuarioService.Criar(usuario);

                return StatusCode(201,
                    "Usuário cadastrado com sucesso!");
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Erro interno ao cadastrar usuário.");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(
            int id, UsuarioAtualizarDTO usuario)
        {
            try
            {
                await _usuarioService.Atualizar(id, usuario);

                return Ok("Usuário atualizado com sucesso!");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Erro interno ao atualizar usuário.");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _usuarioService.Remover(id);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Erro interno ao excluir usuário.");
            }
        }
    }
}
