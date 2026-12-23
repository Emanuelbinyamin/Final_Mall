using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model.Validation
{
    public class DateNotInPastAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Get the Order object being validated
            var order = validationContext.ObjectInstance as Order;

            // If the order already exists (Id > 0), skip the date check
            if (order != null && order.Id > 0)
            {
                return ValidationResult.Success; // No error for existing orders
            }

            // For new orders, check if the date is in the past
            if (value is DateTime date && date < DateTime.Now.Date)
            {
                return new ValidationResult("Date cannot be in the past");
            }

            return ValidationResult.Success;
        }
    }
}
