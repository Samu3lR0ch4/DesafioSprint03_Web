
using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    // CADASTRO DE USUÁRIO
    public class UsuarioDTO
    {
        [Required, MaxLength(255)]
        public string Nome { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Senha { get; set; } = string.Empty;

        [Required]
        public string Telefone { get; set; } = string.Empty;
    }

    // RESPOSTA COM DADOS DO USUÁRIO
    public class UsuarioResponseDTO
    {
        public int Id { get; set; }
        public DateTime DataCadastro { get; set; }
        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Telefone { get; set; }

        public string perfil { get; set; } = string.Empty;

        public string FotoPerfil { get; set; } = "cone1";

    }

    // ATUALIZAÇÃO ADMINISTRATIVA
    public class UsuarioAtualizarDTO
    {
        [Required, MaxLength(255)]
        public string Nome { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [MinLength(6)]
        public string? Senha { get; set; }

        public string? Telefone { get; set; }

        [Required]
        [RegularExpression("^(Cliente|Admin)$")]
        public string perfil { get; set; } = "Cliente";
    }
}
