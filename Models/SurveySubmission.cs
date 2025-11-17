using System.ComponentModel.DataAnnotations;

namespace RNT.Comunicacao.Models
{
    public class SurveySubmission
    {
        public int SubmissionId { get; set; }
        
        public int SurveyId { get; set; }
        public Survey? Survey { get; set; }
        
        [StringLength(64)]
        public string SessionHash { get; set; } = string.Empty;
        
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public ICollection<SubmissionAnswer> Answers { get; set; } = new List<SubmissionAnswer>();
    }
}