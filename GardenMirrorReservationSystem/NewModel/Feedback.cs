using System.ComponentModel.DataAnnotations;

namespace GardenMirrorReservationSystem.Models
{
    public class Feedback
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; }

        [Required]
        public string Message { get; set; }

        public int Rating { get; set; } // 1 to 5 stars

        public DateTime DateSubmitted { get; set; } = DateTime.Now;
    }
}
