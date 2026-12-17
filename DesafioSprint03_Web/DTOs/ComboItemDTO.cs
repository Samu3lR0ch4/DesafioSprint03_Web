
using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    public class ComboItemDTO
    {
        [Required]
        public string Categoria { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantidade { get; set; }
    }
}
