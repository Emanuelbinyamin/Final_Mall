using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clients.Model.Validation;
using static System.Formats.Asn1.AsnWriter;

namespace Clients.Model
{
    public class Order
    {
        // Unique identifier for the order.
        public int Id { get; set; }

        // The client who placed the order.
        public Client? Client { get; set; }

        // Optional note regarding the order.
        public string? Note { get; set; }

        // Date when the order was created.
        public DateTime Date { get; set; }

        // The store involved in the order.
        public Store? Store { get; set; }

        // Rental price for the order.
        public double Price { get; set; }

        // Rental start date (cannot be in the past).
        [Required(ErrorMessage = "Rental start date is required")]
        [DateNotInPast(ErrorMessage = "Rental start date cannot be in the past")]
        public DateTime RentalStartDate { get; set; } = DateTime.Now;

        // Rental end date (must be after start date and within 5 years).
        [Required(ErrorMessage = "Rental end date is required")]
        [DateAfter(nameof(RentalStartDate), ErrorMessage = "Rental end date must be after the start date")]
        [DateWithinYears(nameof(RentalStartDate), 5, ErrorMessage = "Rental period cannot exceed 5 years")]
        public DateTime RentalEndDate { get; set; } = DateTime.Now.AddMonths(6);

        public bool? Confirmed { get; set; }  // Indicates if the order is confirmed.

        // Full constructor for initializing all properties.
        public Order(int id, Client? client, string? note, DateTime date, Store? store, double price, DateTime rentalStartDate, DateTime rentalEndDate, bool? confiemed)
        {
            Id = id;
            Client = client;
            Note = note;
            Date = date;
            Store = store;
            Price = price;
            RentalStartDate = rentalStartDate;
            RentalEndDate = rentalEndDate;
            Confirmed = confiemed;
        }

        // Default constructor.
        public Order() { }

    }
}
