using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model.Validation
{
    public class DateAfterAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;//It stores the name of another property in the model that you want to compare against (e.g., "StartDate").
                                                    // It lets you specify which property to compare against when you apply the attribute, making it reusable across different models and properties.

        public DateAfterAttribute(string comparisonProperty)
        {
            // Store the name of the property to compare against
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Cast the input value to nullable DateTime (the date being validated)
            var currentDate = value as DateTime?;

            // Use reflection to get information about the comparison property
            var comparisonProperty = validationContext.ObjectType.GetProperty(_comparisonProperty);

            // Check if the comparison property actually exists on the model
            if (comparisonProperty == null)
                return new ValidationResult($"Unknown property: {_comparisonProperty}");

            // Get the value of the comparison property from the model instance
            var comparisonValue = comparisonProperty.GetValue(validationContext.ObjectInstance) as DateTime?;

            // Only validate if both dates have values
            if (currentDate != null && comparisonValue != null)
            {
                // Check if current date is not strictly after comparison date
                // (Using <= ensures even equality is considered invalid)
                if (currentDate <= comparisonValue)
                {
                    // Use custom error message if provided, otherwise generate default
                    var errorMessage = ErrorMessage ??
                        $"{validationContext.DisplayName} must be after {_comparisonProperty}";

                    return new ValidationResult(errorMessage);
                }
            }

            // Return success if either:
            // 1. Either date is null (considered valid by convention)
            // 2. Current date is properly after comparison date
            return ValidationResult.Success;
        }
    }
}
