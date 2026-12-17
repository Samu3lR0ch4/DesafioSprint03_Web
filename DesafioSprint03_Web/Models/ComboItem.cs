
namespace DesafioSprint03_Web.Models
{
    public class ComboItem
    {
        public int Id { get; set; }

        public int ComboId { get; set; }

        public Combo? Combo { get; set; }

        // Categoria de produto exigida pelo combo.
        public string Categoria { get; set; } = string.Empty;

        // Quantidade de produtos dessa categoria.
        public int Quantidade { get; set; }
    }
}
