
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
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

        // BUSCAR O PRÓPRIO PERFIL
        [Authorize]
        [HttpGet("meu-perfil")]
        public async Task<IActionResult> BuscarMeuPerfil()
        {
            try
            {
                var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

                if (usuarioIdClaim == null ||
                    !int.TryParse(usuarioIdClaim.Value, out int usuarioId))
                    return Unauthorized();

                var perfil = await _usuarioService.BuscarMeuPerfil(usuarioId);

                return Ok(perfil);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // EDITAR O PRÓPRIO PERFIL
        [Authorize]
        [HttpPut("meu-perfil")]
        public async Task<IActionResult> AtualizarMeuPerfil(
            UsuarioMeuPerfilDTO dto)
        {
            try
            {
                var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

                if (usuarioIdClaim == null ||
                    !int.TryParse(usuarioIdClaim.Value, out int usuarioId))
                    return Unauthorized();

                await _usuarioService.AtualizarMeuPerfil(usuarioId, dto);

                return Ok("Perfil atualizado com sucesso!");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ALTERAR FOTO DE PERFIL
        [Authorize]
        [HttpPut("minha-foto")]
        public async Task<IActionResult> AtualizarMinhaFoto(
            UsuarioFotoPerfilDTO dto)
        {
            try
            {
                var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

                if (usuarioIdClaim == null ||
                    !int.TryParse(usuarioIdClaim.Value, out int usuarioId))
                    return Unauthorized();

                await _usuarioService.AtualizarFotoPerfil(usuarioId, dto);

                return Ok("Foto de perfil atualizada com sucesso!");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // LISTAR USUÁRIOS - SOMENTE ADMIN
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _usuarioService.ListarTodos());
        }

        // CADASTRAR CLIENTE - SOMENTE ADMIN
        [Authorize(Roles = "Admin")]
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

        // CADASTRAR ADMINISTRADOR - SOMENTE ADMIN
        [Authorize(Roles = "Admin")]
        [HttpPost("cadastrar-admin")]
        public async Task<IActionResult> CadastrarAdministrador(
            UsuarioDTO usuario)
        {
            try
            {
                await _usuarioService.CriarAdministrador(usuario);

                return StatusCode(201,
                    "Administrador cadastrado com sucesso!");
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Erro interno ao cadastrar administrador.");
            }
        }

        // ATUALIZAR USUÁRIO - SOMENTE ADMIN
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(
            int id,
            UsuarioAtualizarDTO usuario)
        {
            try
            {
                var administradorIdClaim =
                    User.FindFirst(ClaimTypes.NameIdentifier);

                if (administradorIdClaim == null ||
                    !int.TryParse(administradorIdClaim.Value, out int administradorId))
                {
                    return Unauthorized();
                }

                await _usuarioService.Atualizar(
                    id,
                    usuario,
                    administradorId);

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

        // EXCLUIR USUÁRIO - SOMENTE ADMIN
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var administradorIdClaim =
                    User.FindFirst(ClaimTypes.NameIdentifier);

                if (administradorIdClaim == null ||
                    !int.TryParse(administradorIdClaim.Value, out int administradorId))
                {
                    return Unauthorized();
                }

                await _usuarioService.Remover(
                    id,
                    administradorId);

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
