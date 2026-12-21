
using Microsoft.AspNetCore.Http;

namespace DesafioSprint03_Web.Services
{
    public interface ISupabaseStorageService
    {
        Task<string> EnviarImagemAsync(IFormFile imagem, string pasta);
    }
}
