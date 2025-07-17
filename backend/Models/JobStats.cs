using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class JobStats
    {
        [Required]
        public required string JobId { get; set; }
        public int Views { get; set; }
        public int Applications { get; set; }
        public int SavedCount { get; set; }
        public DateTime LastActivity { get; set; } = DateTime.UtcNow;
    }
}
