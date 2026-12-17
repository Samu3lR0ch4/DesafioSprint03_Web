
using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    public class PedidoComboItemDTO
    {
        [Required]
        public int LancheId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantidade { get; set; }
    }
}
