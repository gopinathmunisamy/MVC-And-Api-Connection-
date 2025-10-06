namespace LaborsApi.Models
{
    public class Labor
    {
        public int Id { get; set; } // Primary Key
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Skill { get; set; }
        public decimal HourlyRate { get; set; }
        public bool IsAvailable { get; set; }
    }
}