
using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.DTOs
{
    public class UsuarioFotoPerfilDTO
    {
        [Required]
        [RegularExpression(
            "^(cone1|cone2|cone3|cone4|admin1|admin2|admin4)$",
            ErrorMessage = "Foto de perfil inválida."
        )]
        public string FotoPerfil { get; set; } = "cone1";
    }
}
