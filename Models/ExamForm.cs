using System.ComponentModel.DataAnnotations;

namespace ExamPortalBackend.Models
{
    public class ExamForm
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime ExamDate { get; set; }
        public decimal Fee { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
