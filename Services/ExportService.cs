using ClosedXML.Excel;
using RNT.Comunicacao.Models;

namespace RNT.Comunicacao.Services
{
    public class ExportService
    {
        public byte[] ExportSurveyResultsToExcel(List<SurveySubmission> submissions, Survey survey)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Resultados da Pesquisa");
                
                // Add headers
                worksheet.Cell(1, 1).Value = "ID da Submissão";
                worksheet.Cell(1, 2).Value = "Data de Submissão";
                worksheet.Cell(1, 3).Value = "Direcção/Gabinete/Região";
                worksheet.Cell(1, 4).Value = "Cargo/Função";
                worksheet.Cell(1, 5).Value = "Faixa Etária";
                worksheet.Cell(1, 6).Value = "Gênero";
                
                // Add satisfaction questions headers
                var satisfactionQuestions = survey.Questions
                    .Where(q => q.QuestionType == "likert")
                    .OrderBy(q => q.QuestionOrder)
                    .ToList();
                
                for (int i = 0; i < satisfactionQuestions.Count; i++)
                {
                    worksheet.Cell(1, 7 + i).Value = satisfactionQuestions[i].QuestionText;
                }
                
                // Add comment column
                worksheet.Cell(1, 7 + satisfactionQuestions.Count).Value = "Comentários";
                
                // Add data
                for (int i = 0; i < submissions.Count; i++)
                {
                    var submission = submissions[i];
                    var row = i + 2; // Start from row 2 (after headers)
                    
                    worksheet.Cell(row, 1).Value = submission.SubmissionId;
                    worksheet.Cell(row, 2).Value = submission.SubmittedAt.ToString("yyyy-MM-dd HH:mm:ss");
                    
                    // Get demographic answers
                    var demographicAnswers = submission.Answers
                        .Where(a => a.Question != null && a.Question.QuestionType == "demographic")
                        .OrderBy(a => a.Question?.QuestionOrder)
                        .ToList();
                    
                    for (int j = 0; j < demographicAnswers.Count; j++)
                    {
                        worksheet.Cell(row, 3 + j).Value = demographicAnswers[j].Comment ?? "";
                    }
                    
                    // Get satisfaction answers
                    var satisfactionAnswers = submission.Answers
                        .Where(a => a.Question != null && a.Question.QuestionType == "likert")
                        .OrderBy(a => a.Question?.QuestionOrder)
                        .ToList();
                    
                    for (int j = 0; j < satisfactionAnswers.Count; j++)
                    {
                        worksheet.Cell(row, 7 + j).Value = satisfactionAnswers[j].Rating?.ToString() ?? "";
                    }
                    
                    // Get comment answer
                    var commentAnswer = submission.Answers
                        .FirstOrDefault(a => a.Question != null && a.Question.QuestionType == "comment");
                    
                    worksheet.Cell(row, 7 + satisfactionQuestions.Count).Value = commentAnswer?.Comment ?? "";
                }
                
                // Auto-fit columns
                worksheet.Columns().AdjustToContents();
                
                // Save to memory stream
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}