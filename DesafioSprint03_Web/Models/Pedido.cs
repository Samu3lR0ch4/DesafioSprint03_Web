
using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        public int usuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        public DateTime DataPedido { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Pendente";

        [Required]
        public string FormaPagamento { get; set; } = string.Empty;

        public decimal ValorTotal { get; set; }

        // Endereço de entrega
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

        // Dados calculados da entrega
        public decimal DistanciaKm { get; set; }

        public decimal TaxaEntrega { get; set; }

        public ICollection<ItemPedido> ItensPedido { get; set; }
            = new List<ItemPedido>();

        public ICollection<PedidoCombo> Combos { get; set; }
            = new List<PedidoCombo>();
    }
}
