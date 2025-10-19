using System.ComponentModel.DataAnnotations;

namespace ExamPortalBackend.Models
{
    public class Submission
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int FormId { get; set; }
        public string Details { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
