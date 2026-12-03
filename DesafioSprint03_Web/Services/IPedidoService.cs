using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.DTOs;
namespace DesafioSprint03_Web.Services
{
    public interface IPedidoService
    {

        Task<IEnumerable<Pedido>> ListarTodos();

        Task<IEnumerable<Pedido>> ListarPorUsuario(int usuarioId);

        Task Criar(PedidoDTO pedidoDTO, int usuarioId);

        Task AtualizarStatus(int id, string status);

        Task Excluir(int id);
    }
}
