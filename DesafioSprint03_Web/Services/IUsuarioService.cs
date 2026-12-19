
using DesafioSprint03_Web.DTOs;

namespace DesafioSprint03_Web.Services
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioResponseDTO>> ListarTodos();

        Task Criar(UsuarioDTO dto);

        Task CriarAdministrador(UsuarioDTO dto);

        Task Atualizar(
            int id,
            UsuarioAtualizarDTO dto,
            int administradorId);

        Task Remover(
            int id,
            int administradorId);

        Task AtualizarFotoPerfil(int usuarioId, UsuarioFotoPerfilDTO dto);

        Task AtualizarMeuPerfil(int usuarioId, UsuarioMeuPerfilDTO dto);

        Task<UsuarioResponseDTO> BuscarMeuPerfil(int usuarioId);
    }
}
