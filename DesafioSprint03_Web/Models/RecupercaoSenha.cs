
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DesafioSprint03_Web.Models
{
    public class RecuperacaoSenha
    {
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [Required]
        [MaxLength(64)]
        public string TokenHash { get; set; } = string.Empty;

        public DateTime ExpiraEm { get; set; }

        public bool Usado { get; set; } = false;

        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(UsuarioId))]
        public Usuario? Usuario { get; set; }
    }
}
