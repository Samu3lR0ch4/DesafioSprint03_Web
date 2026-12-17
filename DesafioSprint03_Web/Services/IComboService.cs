
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.DTOs;

namespace DesafioSprint03_Web.Services
{
    public interface IComboService
    {
        Task<IEnumerable<Combo>> ListarTodos();

        Task<Combo?> BuscarPorId(int id);

        Task Criar(ComboDTO comboDTO);

        Task Atualizar(ComboDTO comboDTO, int id);

        Task Remover(int id);
    }
}
