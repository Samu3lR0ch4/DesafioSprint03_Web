
namespace DesafioSprint03_Web.Models
{
    public class ComboItem
    {
        public int Id { get; set; }

        public int ComboId { get; set; }

        public Combo? Combo { get; set; }

     
        public string Categoria { get; set; } = string.Empty;
       
       
        public int Quantidade { get; set; }
    }
}
