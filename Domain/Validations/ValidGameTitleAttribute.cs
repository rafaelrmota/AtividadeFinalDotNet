using System.ComponentModel.DataAnnotations;

namespace GameStore.Domain.Validations
{
    /// <summary>
    /// Validação personalizada para título do jogo
    /// Garante que o título não contenha apenas números ou caracteres especiais
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class ValidGameTitleAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string title)
            {
                // Validar se contém pelo menos uma letra
                if (!title.Any(c => char.IsLetter(c)))
                {
                    return new ValidationResult("O título do jogo deve conter pelo menos uma letra");
                }

                // Validar caracteres especiais excessivos
                var specialCharsCount = title.Count(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));
                if (specialCharsCount > 5)
                {
                    return new ValidationResult("O título contém muitos caracteres especiais");
                }
            }

            return ValidationResult.Success;
        }
    }
}
