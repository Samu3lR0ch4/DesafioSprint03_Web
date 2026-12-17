
using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    public class PedidoComboDTO
    {
        [Required]
        public int ComboId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantidade { get; set; } = 1;

        [Required]
        public List<PedidoComboItemDTO> Itens { get; set; }
            = new List<PedidoComboItemDTO>();
    }
}
