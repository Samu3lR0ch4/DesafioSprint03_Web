
using DesafioSprint03_Web.Models;

namespace DesafioSprint03_Web.Repositories
{
    public interface IComboRepository
    {
        Task<IEnumerable<Combo>> ListarTodos();
        Task<Combo?> BuscarPorId(int id);
        Task Adicionar(Combo combo);
        Task Atualizar(Combo combo);
        Task Excluir(Combo combo);
    }
}
