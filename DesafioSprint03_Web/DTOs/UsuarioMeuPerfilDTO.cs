using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    public class UsuarioMeuPerfilDTO
    {
        [Required]
        [MaxLength(255)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        public string? Telefone { get; set; }

  
        public string? SenhaAtual { get; set; }

        [MinLength(6)]
        public string? NovaSenha { get; set; }
    }
}