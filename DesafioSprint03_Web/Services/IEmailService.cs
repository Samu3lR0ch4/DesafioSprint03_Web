namespace DesafioSprint03_Web.Services
{
    public interface IEmailService
    {
        Task EnviarEmailRecuperacao(
            string emailDestino,
            string nomeUsuario,
            string linkRecuperacao);
    }
}