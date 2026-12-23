using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    public class Category
    {
        // Unique identifier for the category.
        public int Id { get; set; }

        // Name of the category (e.g., food, shoes, clothes).
        public string Name { get; set; }

        // Constructor to initialize the category with an ID and a name.
        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // Default constructor.
        public Category()
        {
        }

        // Returns the category name.
        public override string ToString() { return Name; }
    }

}
