
using Microsoft.AspNetCore.Mvc;
using DesafioSprint03_Web.Services;
using DesafioSprint03_Web.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace DesafioSprint03_Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanchesController : ControllerBase
    {
        private readonly ILancheService _service;

        public LanchesController(ILancheService service)
        {
            _service = service;
        }

      
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.ListarTodos());
        }

       
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] LancheDTO lancheDTO)
        {
            try
            {
                await _service.Criar(lancheDTO);

                return Ok("Produto cadastrado com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

      
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(
            int id,
            [FromForm] LancheDTO lancheDTO)
        {
            try
            {
                await _service.Atualizar(lancheDTO, id);

                return Ok("Produto atualizado com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

     
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Remover(id);

                return Ok("Produto removido com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
