
namespace DesafioSprint03_Web.Models
{
    public class Combo
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        // Preenchido quando o combo tem preço fixo.
        public decimal? PrecoFixo { get; set; }

        // Desconto aplicado quando o preço é dinâmico.
        public decimal Desconto { get; set; }

        public bool Disponivel { get; set; } = true;

        public ICollection<ComboItem> Itens { get; set; }
            = new List<ComboItem>();
    }
}
