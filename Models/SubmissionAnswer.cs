using System.ComponentModel.DataAnnotations;

namespace RNT.Comunicacao.Models
{
    public class SubmissionAnswer
    {
        public int AnswerId { get; set; }
        
        public int SubmissionId { get; set; }
        public SurveySubmission? Submission { get; set; }
        
        public int QuestionId { get; set; }
        public Question? Question { get; set; }
        
        public int? Rating { get; set; } // 1-5 for likert scale
        
        public string? Comment { get; set; } // For comment questions
    }
}