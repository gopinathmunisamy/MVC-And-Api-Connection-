using System.ComponentModel.DataAnnotations;

namespace LaborsMVC.Models
{
    public class Labor
    {
        public int Id { get; set; }

        [Required]
        public required string FirstName { get; set; }

        [Required]
        public required string LastName { get; set; }

        [Required]
        public required string Skill { get; set; }

        [Range(0, 1000)] // Example validation
        public decimal HourlyRate { get; set; }

        public bool IsAvailable { get; set; }
    }
}