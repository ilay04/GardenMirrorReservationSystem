using System.ComponentModel.DataAnnotations;

namespace GardenMirrorReservationSystem.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        public int ReservationId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string Method { get; set; } // GCash / Maya

        public string QRCodePath { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
