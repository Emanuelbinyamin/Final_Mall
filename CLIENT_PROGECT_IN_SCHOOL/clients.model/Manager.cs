using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    public class Manager
    {
        #region Manager:

        // Unique identifier for the manager.
        public int Id { get; set; }

        // Manager's name with validations: required, max 20 characters, and only English letters.
        [Required(ErrorMessage = "Manager is required")]
        [MaxLength(20, ErrorMessage = "Manager name must be: maximum 20 characters long")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Manager name must contain only English letters")]
        public string Name { get; set; }

        // Manager's email with validations: required, max 30 characters, and proper email format.
        [Required(ErrorMessage = "Your Email is required")]
        [MaxLength(30, ErrorMessage = "email must be: maximum 30 characters long")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        // Manager's password with validations: required, 8-18 characters, and must include uppercase, lowercase, digit, and special character.
        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long")]
        [MaxLength(18, ErrorMessage = "Password must be: maximum 18 characters long")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$", ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.")]
        public string Password { get; set; }

        // Constructor for initializing a Manager with all properties.
        public Manager(int id, string name, string email, string password)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
        }

        // Default constructor.
        public Manager()
        {
        }   
        #endregion
    }
}
