
using DesafioSprint03_Web.Models;

namespace DesafioSprint03_Web.Repositories
{
    public interface ILancheRepository
    {
        Task<IEnumerable<Lanche>> ListarTodos();

        Task Adicionar(Lanche lanche);

        Task<Lanche?> BuscarPorId(int id);

        Task<Lanche?> BuscarPorDados(string nome, string categoria, string descricao);

        Task Atulizar(Lanche lanche);

        Task Remover(Lanche lanche);
    }
}
