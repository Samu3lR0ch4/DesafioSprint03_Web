
using DesafioSprint03_Web.DTOs;

namespace DesafioSprint03_Web.Services
{
    public interface IAuthService
    {
        Task Registrar(RegistroDTO dto);

        Task<string> Login(LoginDTO dto);

        Task RegistrarAdmin(RegistroDTO dto);

        Task SolicitarRecuperacaoSenha(
            SolicitarRecuperacaoSenhaDTO dto);

        Task RedefinirSenha(RedefinirSenhaDTO dto);
    }
}
