
using DesafioSprint03_Web.Models;

namespace DesafioSprint03_Web.Repositories
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<Usuario>> ListarTodos();

        Task<Usuario?> BuscarPorId(int id);

        Task<Usuario?> BuscarPorNome(string nome);

        Task<Usuario?> BuscarPorEmail(string email);

        Task<bool> PossuiPedidos(int id);

        Task<int> ContarAdministradores();

        Task Adicionar(Usuario usuario);

        Task Atualizar(Usuario usuario);

        Task Remover(Usuario usuario);

        Task<Usuario?> BuscarPorTokenRedefinicaoSenha(string tokenHash);
    }
}
