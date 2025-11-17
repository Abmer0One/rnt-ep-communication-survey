using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RNT.Comunicacao.Models;

namespace RNT.Comunicacao.Data
{
    public static class DbInitializer
    {
        public static async Task SeedDatabaseAsync(AppDbContext context)
        {
            // Ensure the database is created
            await context.Database.EnsureCreatedAsync();
            
            // Always check and update questions
            await UpdateQuestionsAsync(context);
            
            Console.WriteLine("Database seeding completed");
        }
        
        private static async Task UpdateQuestionsAsync(AppDbContext context)
        {
            // Create or get admin user
            var adminUser = context.Users
                .FirstOrDefault(u => u.Username == "rntadmin");
            
            if (adminUser == null)
            {
                adminUser = new User
                {
                    Username = "rntadmin",
                    Email = "admin@rnt-ep.ao",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("RNT@2025Admin"),
                    FullName = "Administrador RNT-EP",
                    Role = "admin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                
                context.Users.Add(adminUser);
                await context.SaveChangesAsync();
                Console.WriteLine($"Admin user created with ID: {adminUser.UserId}");
            }
            
            // Get or create survey
            var survey = context.Surveys
                .FirstOrDefault(s => s.Title == "Pesquisa de Satisfação da Comunicação Interna 2025");
            
            if (survey == null)
            {
                survey = new Survey
                {
                    Title = "Pesquisa de Satisfação da Comunicação Interna 2025",
                    Description = "Pesquisa para avaliar a satisfação dos colaboradores com a comunicação interna da RNT-EP",
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddDays(30),
                    IsActive = true,
                    CreatedBy = adminUser.UserId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                
                context.Surveys.Add(survey);
                await context.SaveChangesAsync();
                Console.WriteLine($"Survey created with ID: {survey.SurveyId}");
            }
            
            // Update existing questions or create new ones
            await UpdateOrCreateQuestionsAsync(context, survey);
            Console.WriteLine("Questions updated successfully");
        }
        
        private static async Task UpdateOrCreateQuestionsAsync(AppDbContext context, Survey survey)
        {
            // Define the correct questions
            var correctQuestions = new List<(string text, string type, int order, bool required)>
            {
                ("Direcção/Gabinete/Região", "demographic", 1, true),
                ("Cargo/Função", "demographic", 2, true),
                ("Há quanto tempo trabalha na RNT?", "demographic", 3, true),
                ("Que canais de Comunicação utiliza com mais frequência?", "multiple", 4, true),
                ("Como avalia a eficácia dos canais de comunicação interna utilizados pela RNT?", "multiple", 5, true),
                ("As informações partilhadas pela comunicação interna são claras e compreensíveis?", "multiple", 6, true),
                ("O conteúdo transmitido é relevante para o seu trabalho?", "likert", 7, true),
                ("O tom das mensagens é adequado (respeitoso, profissional, acessível)?", "multiple", 8, true),
                ("Com que frequência você recebe comunicações institucionais da RNT?", "multiple", 9, true),
                ("Quando precisa de informação, você sente que recebe retorno de forma rápida?", "multiple", 10, true),
                ("Em uma escala de 1 a 10, qual sua satisfação geral com a comunicação interna da RNT?", "rating", 11, true),
                ("O que você considera como pontos fortes da comunicação interna da RNT?", "comment", 12, false),
                ("O que você sugere para melhorar a comunicação interna?", "comment", 13, false)
            };
            
            // Get existing questions
            var existingQuestions = context.Questions
                .Where(q => q.SurveyId == survey.SurveyId)
                .ToList();
            
            // Update or create questions
            foreach (var (text, type, order, required) in correctQuestions)
            {
                var existingQuestion = existingQuestions
                    .FirstOrDefault(q => q.QuestionOrder == order);
                
                if (existingQuestion != null)
                {
                    // Update existing question
                    existingQuestion.QuestionText = text;
                    existingQuestion.QuestionType = type;
                    existingQuestion.IsRequired = required;
                    existingQuestion.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    // Create new question
                    var newQuestion = new Question
                    {
                        SurveyId = survey.SurveyId,
                        QuestionText = text,
                        QuestionType = type,
                        QuestionOrder = order,
                        IsRequired = required,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    context.Questions.Add(newQuestion);
                }
            }
            
            await context.SaveChangesAsync();
            Console.WriteLine($"{correctQuestions.Count} questions processed");
        }
    }
}