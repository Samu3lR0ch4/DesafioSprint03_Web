
namespace DesafioSprint03_Web.Models
{
    public class Combo
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

      
        public decimal? PrecoFixo { get; set; }

        
        public decimal Desconto { get; set; }
        public string? ImagemUrl { get; set; }
        public bool Disponivel { get; set; } = true;

        public ICollection<ComboItem> Itens { get; set; }
            = new List<ComboItem>();
    }
}
