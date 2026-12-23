using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    public class LoginModel
    {
        // Email validation
        [Required(ErrorMessage = "Email is required.")]
        [MaxLength(30, ErrorMessage = "Email must be a maximum of 30 characters long.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format.")]
        public string LoginEmail { get; set; } = string.Empty;

        // Name validation
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(20, ErrorMessage = "Name must be a maximum of 20 characters long.")]
        public string LoginName { get; set; } = string.Empty;

        // Password validation
        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        [MaxLength(18, ErrorMessage = "Password must be a maximum of 18 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$", ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.")]
        public string LoginPassword { get; set; } = string.Empty;

        public LoginModel(string loginEmail, string loginName, string loginPassword)
        {
            LoginEmail = loginEmail;
            LoginName = loginName;
            LoginPassword = loginPassword;
        }
        public LoginModel()
        {
        }
    }
}
