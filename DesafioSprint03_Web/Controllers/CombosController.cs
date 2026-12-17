
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DesafioSprint03_Web.Services;
using DesafioSprint03_Web.DTOs;

namespace DesafioSprint03_Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CombosController : ControllerBase
    {
        private readonly IComboService _service;

        public CombosController(IComboService service)
        {
            _service = service;
        }

        // LISTAR TODOS OS COMBOS - ACESSO PÚBLICO
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.ListarTodos());
        }

        // BUSCAR COMBO POR ID - ACESSO PÚBLICO
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                return Ok(await _service.BuscarPorId(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // CADASTRAR COMBO - SOMENTE ADMIN
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Post(ComboDTO comboDTO)
        {
            try
            {
                await _service.Criar(comboDTO);
                return Ok("Combo cadastrado com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ATUALIZAR COMBO - SOMENTE ADMIN
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, ComboDTO comboDTO)
        {
            try
            {
                await _service.Atualizar(comboDTO, id);
                return Ok("Combo atualizado com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // REMOVER COMBO - SOMENTE ADMIN
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Remover(id);
                return Ok("Combo removido com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
