
using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    public class ComboDTO
    {
        [Required]
        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public decimal? PrecoFixo { get; set; }

        public decimal Desconto { get; set; }
        public IFormFile? Imagem { get; set; }

        [Required]
        public List<ComboItemDTO> Itens { get; set; }
            = new List<ComboItemDTO>();
    }
}
