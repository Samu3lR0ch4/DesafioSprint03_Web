
using System.ComponentModel.DataAnnotations;
using DesafioSprint03_Web.Validations;
using Microsoft.AspNetCore.Http;

namespace DesafioSprint03_Web.DTOs
{
    public class LancheDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(80)]
        public string nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [MaxLength(500)]
        public string descricao { get; set; } = string.Empty;

        [PrecoValido]
        public decimal preco { get; set; }

        public bool disponivel { get; set; } = true;

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        [RegularExpression(
            "^(Tradicional|Gourmet|Bebida)$",
            ErrorMessage = "Categoria inválida. Utilize Tradicional, Gourmet ou Bebida."
        )]
        public string categoria { get; set; } = string.Empty;
        public IFormFile? Imagem { get; set; }
    }
}
