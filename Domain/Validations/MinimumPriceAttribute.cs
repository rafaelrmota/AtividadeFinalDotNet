using System.ComponentModel.DataAnnotations;

namespace GameStore.Domain.Validations
{
    /// <summary>
    /// Validação personalizada para preço mínimo de jogos
    /// Garante que o preço seja no mínimo igual ao valor configurado
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class MinimumPriceAttribute : ValidationAttribute
    {
        private readonly decimal _minimumPrice;

        public MinimumPriceAttribute(double minimumPrice = 9.99)
        {
            _minimumPrice = (decimal)minimumPrice;
            ErrorMessage = $"O preço deve ser no mínimo R$ {_minimumPrice:F2}";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is decimal price)
            {
                if (price < _minimumPrice)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }

            return ValidationResult.Success;
        }
    }
}
