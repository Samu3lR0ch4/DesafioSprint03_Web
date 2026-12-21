
namespace DesafioSprint03_Web.Models
{
    public class PedidoCombo
    {
        public int Id { get; set; }

        public int PedidoId { get; set; }
        public Pedido? Pedido { get; set; }

        public int ComboId { get; set; }
        public Combo? Combo { get; set; }

        public int Quantidade { get; set; }

        public decimal PrecoUnitario { get; set; }

     
        public ICollection<PedidoComboItem> Itens { get; set; }
            = new List<PedidoComboItem>();
    }
}
