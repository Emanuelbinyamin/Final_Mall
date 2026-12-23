using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    using System.ComponentModel.DataAnnotations;

    public class Mall
    {
        // Unique identifier for the mall.
        public int Id { get; set; }

        // Number of floors in the mall (must be between 1 and 4).
        [Required(ErrorMessage = "Number of Floors is required.")]
        [Range(1, 4, ErrorMessage = "Number of Floors must be a positive integer - till 4.")]
        public int NumberOfFloors { get; set; }

        // Number of parking floors (must be between 1 and 5).
        [Required(ErrorMessage = "Number of Parking Floors is required.")]
        [Range(1, 5, ErrorMessage = "Number of Parking Floors must be a positive integer - till 5.")]
        public int NumberOfParkingFloors { get; set; }

        // Name of the mall (maximum 20 characters).
        [Required(ErrorMessage = "Mall Name is required.")]
        [StringLength(20, ErrorMessage = "Mall Name can't be longer than 20 characters.")]
        public string MallName { get; set; }

        // Manager assigned to the mall.
        public Manager? Manager { get; set; }

        // City/location of the mall.
        [Required(ErrorMessage = "City is required")]
        public string MallLocation { get; set; }

        // Indicates whether the mall has a gym.
        public bool HasGym { get; set; }

        // Price of the mall, calculated automatically.
        public double MallPrice { get; set; }

        // Constructor that initializes mall details and calculates the mall price.
        public Mall(int id, int numberOfFloors, int numberOfParkingFloors, string mallName, Manager? manager, string mallLocation, bool hasGym = false)
        {
            Id = id;
            NumberOfFloors = numberOfFloors;
            NumberOfParkingFloors = numberOfParkingFloors;
            MallName = mallName;
            HasGym = hasGym;
            Manager = manager;
            MallLocation = mallLocation;
            MallPrice = CalculateMallPrice(); // Calculate price when creating the mall.
        }

        // Default constructor.
        public Mall() { }

        // Calculates the mall price based on the number of floors, parking floors, and gym availability.
        public double CalculateMallPrice()
        {
            double basePricePerFloor = 1000000; // Base price per floor.
            double parkingFloorPrice = 500000;  // Price per parking floor.
            double gymPrice = HasGym ? 2000000 : 0; // Additional price if a gym is available.

            double mallPrice = (NumberOfFloors * basePricePerFloor) + (NumberOfParkingFloors * parkingFloorPrice) + gymPrice;
            return mallPrice;
        }
    }

}
