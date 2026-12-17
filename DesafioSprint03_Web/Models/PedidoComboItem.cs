
namespace DesafioSprint03_Web.Models
{
    public class PedidoComboItem
    {
        public int Id { get; set; }

        public int PedidoComboId { get; set; }
        public PedidoCombo? PedidoCombo { get; set; }

        public int LancheId { get; set; }
        public Lanche? Lanche { get; set; }

        // Quantidade do produto escolhido.
        public int Quantidade { get; set; }

        // Preço unitário registrado no momento da compra.
        public decimal PrecoUnitario { get; set; }
    }
}
