using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace ClinicWPF.Validation
{
    public class RegexValidationRule : ValidationRule
    {
        public string? Pattern { get; set; }
        public string? ErrorMessage { get; set; }
        public bool AllowEmpty { get; set; } = true;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var text = (value as string ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                return AllowEmpty ? ValidationResult.ValidResult : new ValidationResult(false, ErrorMessage ?? "Value is required.");
            }

            if (!string.IsNullOrWhiteSpace(Pattern))
            {
                if (Regex.IsMatch(text, Pattern, RegexOptions.CultureInvariant))
                {
                    return ValidationResult.ValidResult;
                }
                // Be tolerant for time inputs so binding doesn't block source updates
                if (TimeSpan.TryParseExact(text, new[] { "h\\:mm", "hh\\:mm" }, CultureInfo.InvariantCulture, out _))
                {
                    return ValidationResult.ValidResult;
                }
                return new ValidationResult(false, ErrorMessage ?? "Invalid format.");
            }

            return ValidationResult.ValidResult;
        }
    }
}


