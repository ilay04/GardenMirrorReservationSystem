using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GardenMirrorReservationSystem.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public string CelebrantName { get; set; }

        [Required]
        public int CelebrantAge { get; set; }

        [Required]
        public string HallName { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }


        [Required]
        public string TimeSlot { get; set; } // e.g. "10am - 2pm"

        [Required]
        public string Package { get; set; }

        public string AddOns { get; set; }

        [Required]
        public string CustomerName { get; set; }

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; }

        [Required]
        public string CustomerPhone { get; set; }


        public string Status { get; set; } = "Pending";

        public string? PaymentProofPath { get; set; }

    }
}
