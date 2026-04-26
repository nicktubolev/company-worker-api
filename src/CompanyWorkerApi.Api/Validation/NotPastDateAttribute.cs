using System.ComponentModel.DataAnnotations;

namespace CompanyWorkerApi.Api.Validation;

public class NotPastDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not DateTime date) return ValidationResult.Success;
        if (date.Date < DateTime.UtcNow.Date)
        {
            return new ValidationResult("Date cannot be in the past.");
        }

        return ValidationResult.Success;
    }
}
