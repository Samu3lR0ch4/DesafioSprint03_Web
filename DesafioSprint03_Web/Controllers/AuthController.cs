
using DesafioSprint03_Web.DTOs;
using DesafioSprint03_Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace DesafioSprint03_Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;

        public AuthController(
            IAuthService authService,
            IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
        }

        // CADASTRO DE CLIENTES
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar(
            [FromBody] RegistroDTO dto)
        {
            try
            {
                await _authService.Registrar(dto);

                return Ok(new
                {
                    mensagem = "Usuário registrado com sucesso!"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // LOGIN DE CLIENTES E ADMINISTRADORES
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDTO dto)
        {
            try
            {
                var token = await _authService.Login(dto);

                return Ok(new
                {
                    token,
                    usuario = dto.Usuario
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // CADASTRO DE ADMINISTRADORES
        [HttpPost("registrar-admin")]
        public async Task<IActionResult> RegistrarAdmin(
            [FromBody] RegistroDTO dto,
            [FromHeader(Name = "X-Admin-Setup-Key")] string? chave)
        {
            var chaveCorreta = _configuration["AdminSetup:Key"];

            if (string.IsNullOrWhiteSpace(chaveCorreta) ||
                chave != chaveCorreta)
            {
                return Unauthorized("Chave de configuração inválida.");
            }

            try
            {
                await _authService.RegistrarAdmin(dto);

                return Ok(new
                {
                    mensagem = "Administrador criado com sucesso!"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
