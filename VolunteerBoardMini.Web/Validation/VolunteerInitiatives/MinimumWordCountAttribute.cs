
using System.ComponentModel.DataAnnotations;

namespace VolunteerBoardMini.Web.Validation.VolunteerInitiatives
{
    public class MinimumWordCountAttribute : ValidationAttribute
    {
        private readonly int _minimumWordCount;

        public MinimumWordCountAttribute(int minimumWordCount)
        {
            _minimumWordCount = minimumWordCount;
        }

        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is not string text || string.IsNullOrWhiteSpace(text))
            {
                return ValidationResult.Success;
            }

            var words = text.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            if (words.Length < _minimumWordCount)
            {
                return new ValidationResult(
                    ErrorMessage ?? $"Трябва да въведете поне {_minimumWordCount} думи.");
            }

            return ValidationResult.Success;
        }
    }
}
