using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    public class Client
    {
        // Unique identifier for the client.
        public int Id { get; set; }

        // Email address with validation: required, max 30 characters, and proper email format.
        [Required(ErrorMessage = "Your Email is required")]
        [MaxLength(30, ErrorMessage = "email must be: maximum 30 characters long")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format")]
        public string? Email { get; set; }

        // Password with validation: required, 8-18 characters, must include uppercase, lowercase, digit, and special character.
        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long")]
        [MaxLength(18, ErrorMessage = "Password must be: maximum 18 characters long")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$", ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.")]
        public string? Password { get; set; }

        /// <summary>
        /// Category information for the client.
        /// </summary>
        public Category? Category { get; set; } = new Category();

        // The company name associated with the client.
        public string Name { get; set; }

        // The company's URL.
        public string Url { get; set; }

        // Default constructor.
        public Client() { }

        // Constructor initializing all client properties.
        public Client(int id, string? email, string? password, string companyName, string companyUrl, Category? category)
        {
            Id = id;
            Email = email;
            Password = password;
            Name = companyName;
            Url = companyUrl;
            Category = category;
        }

        // Returns the client's company name.
        public override string ToString() => Name;
    }
}
