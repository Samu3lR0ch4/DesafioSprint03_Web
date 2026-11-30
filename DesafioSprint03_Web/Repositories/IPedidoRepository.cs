using DesafioSprint03_Web.Models;
namespace DesafioSprint03_Web.Repositories
{
    public interface IPedidoRepository
    {
        Task<IEnumerable<Pedido>> ListarTodos();

        Task<IEnumerable<Pedido>> ListarPorUsuario(int usuarioId);

        Task Adicionar(Pedido pedido);
    }
}
