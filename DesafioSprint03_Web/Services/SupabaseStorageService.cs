
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;

namespace DesafioSprint03_Web.Services
{
    public class SupabaseStorageService : ISupabaseStorageService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        private const string Bucket = "cone-nobre-imagens";
        private const long LimiteImagem = 5 * 1024 * 1024;

        public SupabaseStorageService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<string> EnviarImagemAsync(
            IFormFile imagem,
            string pasta)
        {
            if (imagem == null || imagem.Length == 0)
                throw new Exception("Selecione uma imagem válida.");

            if (imagem.Length > LimiteImagem)
                throw new Exception("A imagem deve ter no máximo 5 MB.");

            var extensao = imagem.ContentType.ToLower() switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/webp" => ".webp",
                _ => throw new Exception("Formato de imagem não permitido.")
            };

            var supabaseUrl = _configuration["SUPABASE_URL"];
            var secretKey = _configuration["SUPABASE_SECRET_KEY"];

            if (string.IsNullOrWhiteSpace(supabaseUrl) ||
                string.IsNullOrWhiteSpace(secretKey))
            {
                throw new Exception("Configuração do Supabase não encontrada.");
            }

            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
            var caminho = $"{pasta}/{nomeArquivo}";

            var url = $"{supabaseUrl.TrimEnd('/')}/storage/v1/object/{Bucket}/{caminho}";

            using var conteudo = new StreamContent(imagem.OpenReadStream());

            conteudo.Headers.ContentType =
                new MediaTypeHeaderValue(imagem.ContentType);

            using var requisicao = new HttpRequestMessage(HttpMethod.Post, url);

            requisicao.Headers.Add("apikey", secretKey);
            requisicao.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", secretKey);

            requisicao.Headers.Add("x-upsert", "false");
            requisicao.Content = conteudo;

            var httpClient = _httpClientFactory.CreateClient();

            using var resposta = await httpClient.SendAsync(requisicao);

            if (!resposta.IsSuccessStatusCode)
            {
                var erro = await resposta.Content.ReadAsStringAsync();
                throw new Exception($"Erro ao enviar imagem: {erro}");
            }

            return $"{supabaseUrl.TrimEnd('/')}/storage/v1/object/public/{Bucket}/{caminho}";
        }
    }
}
