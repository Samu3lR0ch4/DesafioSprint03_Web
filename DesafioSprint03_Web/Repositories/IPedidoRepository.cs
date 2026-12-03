using DesafioSprint03_Web.Models;
namespace DesafioSprint03_Web.Repositories
{
    public interface IPedidoRepository
    {
        Task<IEnumerable<Pedido>> ListarTodos();

        Task<IEnumerable<Pedido>> ListarPorUsuario(int usuarioId);

        Task<Pedido?> BuscarPorId(int id);

        Task Adicionar(Pedido pedido);

        Task Atualizar(Pedido pedido);

        Task Excluir(Pedido pedido);


    }
}
