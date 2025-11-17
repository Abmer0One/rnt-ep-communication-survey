using System.ComponentModel.DataAnnotations;

namespace RNT.Comunicacao.Models
{
    public class Question
    {
        public int QuestionId { get; set; }
        
        public int SurveyId { get; set; }
        public Survey? Survey { get; set; }
        
        [Required]
        public string QuestionText { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string QuestionType { get; set; } = "likert"; // 'likert' | 'comment'
        
        public int QuestionOrder { get; set; }
        
        public bool IsRequired { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}