using System;
using System.ComponentModel.DataAnnotations;

namespace ToursAndTravels.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public string TourName { get; set; }

        [Required, StringLength(100)]
        public string CustomerName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, Phone]
        public string Phone { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TravelDate { get; set; }

        [Required]
        [Range(1, 20)]
        public int NoOfPersons { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
