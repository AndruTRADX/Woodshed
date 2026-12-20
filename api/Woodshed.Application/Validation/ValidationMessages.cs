using System.Globalization;
using FluentValidation.Resources;

namespace Woodshed.Application.Validation;

public class ValidationMessages : LanguageManager
{
    public ValidationMessages()
    {
        Culture = new CultureInfo("en");

        AddTranslation("en", "NotNullValidator", "{PropertyName} is required.");
        AddTranslation("en", "NotEmptyValidator", "{PropertyName} is required.");
        AddTranslation("en", "MinimumLengthValidator", "{PropertyName} must be at least {MinLength} characters.");
        AddTranslation("en", "MaximumLengthValidator", "{PropertyName} must not exceed {MaxLength} characters.");
        AddTranslation("en", "ExactLengthValidator", "{PropertyName} must be {MaxLength} characters.");
        AddTranslation("en", "LengthValidator", "{PropertyName} must be between {MinLength} and {MaxLength} characters.");
    }
}
