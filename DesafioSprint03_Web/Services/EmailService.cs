
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace DesafioSprint03_Web.Services
{
    public class EmailService : IEmailService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public EmailService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task EnviarEmailRecuperacao(
            string emailDestino,
            string nomeUsuario,
            string linkRecuperacao)
        {
            var apiKey = _configuration["BREVO_API_KEY"];

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("A chave da API do Brevo não foi configurada.");

            var mensagem = new
            {
                sender = new
                {
                    name = "Cone Nobre",
                    email = "conenobre7@gmail.com"
                },
                to = new[]
                {
                    new
                    {
                        email = emailDestino,
                        name = nomeUsuario
                    }
                },
                subject = "Recuperação de senha - Cone Nobre",
                htmlContent = $@"
                    <div style='font-family: Arial, sans-serif; color: #492719;'>
                        <h2>Olá, {System.Net.WebUtility.HtmlEncode(nomeUsuario)}!</h2>
                        <p>Recebemos uma solicitação para redefinir a senha da sua conta Cone Nobre.</p>
                        <p>Clique no botão abaixo para cadastrar uma nova senha:</p>
                        <a href='{System.Net.WebUtility.HtmlEncode(linkRecuperacao)}'
                           style='display:inline-block; background:#713D27; color:white;
                           padding:12px 20px; text-decoration:none; border-radius:6px;'>
                           Redefinir minha senha
                        </a>
                        <p>Este link expira em 30 minutos e só pode ser utilizado uma vez.</p>
                        <p>Se você não solicitou a recuperação, ignore este e-mail.</p>
                        <p>Equipe Cone Nobre.</p>
                    </div>"
            };

            var json = JsonSerializer.Serialize(mensagem);

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.brevo.com/v3/smtp/email");

            request.Headers.Add("api-key", apiKey);
            request.Headers.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            request.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var erro = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erro ao enviar e-mail pelo Brevo: {erro}");
            }
        }
    }
}
