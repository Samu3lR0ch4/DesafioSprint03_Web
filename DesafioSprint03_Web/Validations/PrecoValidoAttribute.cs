using System.ComponentModel.DataAnnotations;

namespace DesafioSprint03_Web.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class PrecoValidoAttribute : ValidationAttribute
    {
        public PrecoValidoAttribute()
        {
            ErrorMessage = "O preço deve ser maior que zero.";
        }

        public override bool IsValid(object? value)
        {
            if (value == null)
                return true;

            if (value is decimal preco)
                return preco > 0;

            return false;
        }
    }
}
