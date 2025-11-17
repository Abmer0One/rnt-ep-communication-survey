using System.ComponentModel.DataAnnotations;

namespace RNT.Comunicacao.Models.ViewModels
{
    public class SurveyViewModel
    {
        public int SurveyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        
        // Demographic questions
        public string Direction { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string TimeAtRNT { get; set; } = string.Empty;
        
        // Communication channels
        public bool Email { get; set; }
        public bool Intranet { get; set; }
        public bool BulletinBoard { get; set; }
        public bool WhatsAppTeams { get; set; }
        public bool LinkedIn { get; set; }
        public bool Website { get; set; }
        public string OtherChannels { get; set; } = string.Empty;
        
        // Channel effectiveness
        public int ChannelEffectiveness { get; set; } // 1-4 scale
        public string OtherEffectiveness { get; set; } = string.Empty;
        
        // Content quality
        public int ContentClarity { get; set; } // 1-4 scale
        public int ContentRelevance { get; set; } // 1-5 scale
        public int ContentTone { get; set; } // 1-5 scale
        public string OtherContentComments { get; set; } = string.Empty;
        
        // Frequency and response time
        public int CommunicationFrequency { get; set; } // 1-5 scale
        public int ResponseTime { get; set; } // 1-4 scale
        public string OtherResponseComments { get; set; } = string.Empty;
        
        // Overall satisfaction
        public int OverallSatisfaction { get; set; } // 1-10 scale
        public string StrongPoints { get; set; } = string.Empty;
        public string Suggestions { get; set; } = string.Empty;
    }
}