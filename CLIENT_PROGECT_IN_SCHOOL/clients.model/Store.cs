using Clients.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    public class Store
    {
        public enum Status
        {
            Available,
            Rented
        }

        public int Id { get; set; }

        // Price validation
        [Required(ErrorMessage = "Price is required")]
        [Range(0, 99999999, ErrorMessage = "Price must be a number with up to 8 digits.")] // Cannot exceed 100 million.
        public double Price { get; set; } // Based on the rental period specified by the client and the area.

        [Required(ErrorMessage = "Picture is required")]
        public string Picture { get; set; } // Picture of the location to be rented in the mall.

        [Required(ErrorMessage = "Floor Number is required")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Floor Number must contain only numbers")]
        public int FloorNumber { get; set; } // Indicates the number of floors in the mall; the number is selected from options rather than typed. Validation is done on the page.

        public int StoreIn_AFloor_num { get; set; } // Automatically updated.

        [Required(ErrorMessage = "squareMeter is required")]
        public double SquareMeter { get; set; } // Area in square meters.

        /// <summary>
        /// Validation on the Razor page.
        /// </summary>
        public Category? Category1 { get; set; }  // No default value.
        public Category? Category2 { get; set; }  // Starts as null.
        public Category? Category3 { get; set; }  // Starts as null.

        public Status status { get; set; }
        public string? Description { get; set; }

        public Store(int id, double price, string picture, int floorNumber, int storeIn_AFloor_num, double squareMeter, Category? category1, string? description = "_", Category? category2 = null, Category? category3 = null, Status status = Status.Available)
        {
            Id = id;
            Price = price;
            Picture = picture;
            FloorNumber = floorNumber;
            StoreIn_AFloor_num = storeIn_AFloor_num;
            SquareMeter = squareMeter;
            Category1 = category1;
            Category2 = category2;
            Category3 = category3;
            Description = description;
            this.status = status;
        }
        public Store()
        {
        }


    }
}
