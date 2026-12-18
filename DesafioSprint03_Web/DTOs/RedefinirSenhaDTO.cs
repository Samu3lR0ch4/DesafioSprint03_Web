
using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    public class RedefinirSenhaDTO
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string NovaSenha { get; set; } = string.Empty;
    }
}
