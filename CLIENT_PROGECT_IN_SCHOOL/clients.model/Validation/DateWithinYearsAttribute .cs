using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model.Validation
{
    public class DateWithinYearsAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;
        private readonly int _maxYears;

        public DateWithinYearsAttribute(string comparisonProperty, int maxYears)
        {
            // Store reference property name and maximum allowed year difference
            _comparisonProperty = comparisonProperty;
            _maxYears = maxYears;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Convert value to nullable DateTime (the date we're validating)
            var currentDate = value as DateTime?;

            // Get property info for the comparison date using reflection
            var comparisonProperty = validationContext.ObjectType.GetProperty(_comparisonProperty);

            // Validate that the comparison property exists on the model
            if (comparisonProperty == null)
                return new ValidationResult($"Unknown property: {_comparisonProperty}");

            // Get the value of the comparison property from the model instance
            var comparisonValue = comparisonProperty.GetValue(validationContext.ObjectInstance) as DateTime?;

            // Only perform validation if both dates have values
            if (currentDate != null && comparisonValue != null)
            {
                // Calculate total days between dates (always positive due to subtraction order)
                var dayDifference = (currentDate - comparisonValue).Value.TotalDays;

                // Convert years to days (approximate calculation - 365 days/year)
                var maxAllowedDays = _maxYears * 365;

                // Check if difference exceeds maximum allowed years
                if (dayDifference > maxAllowedDays)
                {
                    // Use custom message if provided, otherwise generate default
                    var errorMessage = ErrorMessage ??
                        $"Date cannot be more than {_maxYears} years from {_comparisonProperty}";

                    return new ValidationResult(errorMessage);
                }
            }

            // Validation successful if:
            // 1. Either date is null (considered valid by convention)
            // 2. The date difference is within allowed range
            return ValidationResult.Success;
        }
    }
}
