
namespace DesafioSprint03_Web.Models
{
    public class PedidoComboItem
    {
        public int Id { get; set; }

        public int PedidoComboId { get; set; }
        public PedidoCombo? PedidoCombo { get; set; }

        public int LancheId { get; set; }
        public Lanche? Lanche { get; set; }

     
        public int Quantidade { get; set; }

        public decimal PrecoUnitario { get; set; }
    }
}
