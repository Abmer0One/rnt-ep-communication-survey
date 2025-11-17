namespace RNT.Comunicacao.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        // KPIs Principais
        public int TotalSubmissions { get; set; }
        public double AverageSatisfaction { get; set; }
        public double AverageCompletionTime { get; set; } // Tempo médio de preenchimento em minutos
        public string MostUsedChannel { get; set; } = string.Empty;
        public string MostEffectiveChannel { get; set; } = string.Empty;
        
        // Demographics
        public Dictionary<string, int> SubmissionsByDepartment { get; set; } = new();
        public Dictionary<string, int> SubmissionsByPosition { get; set; } = new();
        public Dictionary<string, int> SubmissionsByTimeAtRNT { get; set; } = new();
        
        // Communication Channels
        public Dictionary<string, int> ChannelUsage { get; set; } = new();
        public Dictionary<string, int> ChannelEffectiveness { get; set; } = new();
        
        // Content Quality
        public Dictionary<int, int> ClarityRatings { get; set; } = new(); // 1-5 scale
        public Dictionary<int, int> RelevanceRatings { get; set; } = new(); // 1-5 scale
        public Dictionary<int, int> ToneRatings { get; set; } = new(); // 1-5 scale
        
        // Frequency and Response
        public Dictionary<string, int> CommunicationFrequency { get; set; } = new();
        public Dictionary<string, int> ResponseTime { get; set; } = new();
        
        // Overall Satisfaction
        public Dictionary<int, int> SatisfactionDistribution { get; set; } = new(); // 1-10 scale
        
        // Open Questions
        public List<string> StrongPoints { get; set; } = new();
        public List<string> Suggestions { get; set; } = new();
        
        // Alerts
        public List<string> Alerts { get; set; } = new();
    }
}