
using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    public class EntregaDTO
    {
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
    }
}
