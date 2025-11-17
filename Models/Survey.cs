using System.ComponentModel.DataAnnotations;

namespace RNT.Comunicacao.Models
{
    public class Survey
    {
        public int SurveyId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        public bool IsActive { get; set; }
        
        // Navigation properties
        public int CreatedBy { get; set; }
        public User? Creator { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<SurveySubmission> Submissions { get; set; } = new List<SurveySubmission>();
    }
}