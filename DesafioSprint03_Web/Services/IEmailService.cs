
namespace DesafioSprint03_Web.Services
{
    public interface IEmailService
    {
        Task EnviarEmailAsync(
            string destinatario,
            string assunto,
            string mensagem);
    }
}
