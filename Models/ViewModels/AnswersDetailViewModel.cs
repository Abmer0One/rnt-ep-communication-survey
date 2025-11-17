using System.Collections.Generic;
using RNT.Comunicacao.Models;

namespace RNT.Comunicacao.Models.ViewModels
{
    public class AnswersDetailViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalSurveys { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalSubmissions { get; set; }
        public int TotalAnswers { get; set; }
        
        public List<Question> Questions { get; set; } = new();
        public Dictionary<int, int> AnswersByQuestion { get; set; } = new();
        
        public Dictionary<string, QuestionTypeAnalysis> AnalysisByType { get; set; } = new();
        
        public List<SurveySubmission> RecentSubmissions { get; set; } = new();
        public List<SubmissionAnswer> SampleAnswers { get; set; } = new();
    }
    
    public class QuestionTypeAnalysis
    {
        public int TotalQuestions { get; set; }
        public int TotalAnswers { get; set; }
        public int RatingAnswers { get; set; }
        public int CommentAnswers { get; set; }
    }
}