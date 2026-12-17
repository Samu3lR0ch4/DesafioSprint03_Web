
using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    public class PedidoDTO
    {
        [Required]
        public string FormaPagamento { get; set; } = string.Empty;

        [Required]
        public string CEP { get; set; } = string.Empty;

        [Required]
        public string Logradouro { get; set; } = string.Empty;

        [Required]
        public string Numero { get; set; } = string.Empty;

        [Required]
        public string Bairro { get; set; } = string.Empty;

        [Required]
        public string Cidade { get; set; } = string.Empty;

        [Required]
        public string Estado { get; set; } = string.Empty;

        public string? Complemento { get; set; }

        public string? Referencia { get; set; }

        public List<ItemPedidoDTO> Itens { get; set; } = new();

        public List<PedidoComboDTO> Combos { get; set; } = new();
    }
}
