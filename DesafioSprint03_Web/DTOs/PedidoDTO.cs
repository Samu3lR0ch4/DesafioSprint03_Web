using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    public class PedidoDTO
    {

        [Required]
        public string FormaPagamento { get; set; }

        [Required]
        public List<ItemPedidoDTO> Itens { get; set; } = new List<ItemPedidoDTO>();

    }
}
