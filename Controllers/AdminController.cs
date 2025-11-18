using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RNT.Comunicacao.Data;
using RNT.Comunicacao.Models;
using RNT.Comunicacao.Models.ViewModels;
using RNT.Comunicacao.Services;

namespace RNT.Comunicacao.Controllers;

public class AdminController : Controller
{
    private readonly AppDbContext _context;
    private readonly ExportService _exportService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(AppDbContext context, ExportService exportService, ILogger<AdminController> logger)
    {
        _context = context;
        _exportService = exportService;
        _logger = logger;
    }

    public IActionResult Dashboard()
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        var viewModel = new AdminDashboardViewModel();

        // Get total submissions
        viewModel.TotalSubmissions = _context.SurveySubmissions.Count();
        
        _logger.LogInformation($"Total submissions: {viewModel.TotalSubmissions}");

        // Calculate average completion time (simplified)
        viewModel.AverageCompletionTime = 3.5; // Placeholder - would need actual timing data

        // Calculate average satisfaction (1-10 scale)
        var satisfactionRatings = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "Em uma escala de 1 a 10, qual sua satisfação geral com a comunicação interna da RNT?" && 
                   a.Rating.HasValue)
            .Select(a => a.Rating.Value)
            .ToList();

        viewModel.AverageSatisfaction = satisfactionRatings.Any() ? satisfactionRatings.Average() : 0;

        // Get submissions by department
        _logger.LogInformation("Getting department data...");
        var departmentAnswers = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "Direcção/Gabinete/Região" && 
                   !string.IsNullOrEmpty(a.Comment))
            .GroupBy(a => a.Comment)
            .ToDictionary(g => g.Key, g => g.Count());
        
        _logger.LogInformation($"Department answers count: {departmentAnswers.Count}");
        foreach (var kvp in departmentAnswers)
        {
            _logger.LogInformation($"Department: {kvp.Key}, Count: {kvp.Value}");
        }

        viewModel.SubmissionsByDepartment = departmentAnswers;

        // Get submissions by position
        var positionAnswers = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "Cargo/Função" && 
                   !string.IsNullOrEmpty(a.Comment))
            .GroupBy(a => a.Comment)
            .ToDictionary(g => g.Key, g => g.Count());

        viewModel.SubmissionsByPosition = positionAnswers;

        // Get submissions by time at RNT
        var timeAtRNTAnswers = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "Há quanto tempo trabalha na RNT?" && 
                   !string.IsNullOrEmpty(a.Comment))
            .GroupBy(a => a.Comment)
            .ToDictionary(g => g.Key, g => g.Count());

        viewModel.SubmissionsByTimeAtRNT = timeAtRNTAnswers;

        // Get channel usage data
        _logger.LogInformation("Getting channel usage data...");
        var channelUsageAnswers = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "Que canais de Comunicação utiliza com mais frequência?" && 
                   !string.IsNullOrEmpty(a.Comment))
            .ToList();
        
        _logger.LogInformation($"Channel usage answers count: {channelUsageAnswers.Count}");

        var channelUsage = new Dictionary<string, int>();
        foreach (var answer in channelUsageAnswers)
        {
            _logger.LogInformation($"Channel usage answer: {answer.Comment}");
            var channels = answer.Comment.Split(',');
            foreach (var channel in channels)
            {
                var cleanChannel = channel.Trim();
                if (channelUsage.ContainsKey(cleanChannel))
                {
                    channelUsage[cleanChannel]++;
                }
                else
                {
                    channelUsage[cleanChannel] = 1;
                }
            }
        }
        
        _logger.LogInformation($"Channel usage count: {channelUsage.Count}");
        foreach (var kvp in channelUsage)
        {
            _logger.LogInformation($"Channel: {kvp.Key}, Count: {kvp.Value}");
        }

        viewModel.ChannelUsage = channelUsage;
        viewModel.MostUsedChannel = channelUsage.OrderByDescending(kvp => kvp.Value).FirstOrDefault().Key;

        // Get channel effectiveness data
        var channelEffectivenessAnswers = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "Como avalia a eficácia dos canais de comunicação interna utilizados pela RNT?" && 
                   !string.IsNullOrEmpty(a.Comment))
            .GroupBy(a => a.Comment)
            .ToDictionary(g => g.Key, g => g.Count());

        viewModel.ChannelEffectiveness = channelEffectivenessAnswers;
        viewModel.MostEffectiveChannel = channelEffectivenessAnswers.OrderByDescending(kvp => kvp.Value).FirstOrDefault().Key;

        // Get clarity ratings (1-5) - Agora é multiple choice, não likert
        var clarityAnswers = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "As informações partilhadas pela comunicação interna são claras e compreensíveis?" && 
                   !string.IsNullOrEmpty(a.Comment))
            .GroupBy(a => a.Comment)
            .ToDictionary(g => g.Key, g => g.Count());
        
        // Converter respostas de texto para escala 1-5
        var clarityRatings = new Dictionary<int, int>();
        for (int i = 1; i <= 5; i++) clarityRatings[i] = 0; // Inicializar todas com 0
        
        foreach (var kvp in clarityAnswers)
        {
            // Mapear respostas de texto para valores numéricos
            switch (kvp.Key)
            {
                case "Muito eficazes": clarityRatings[5] += kvp.Value; break;
                case "Eficazes": clarityRatings[4] += kvp.Value; break;
                case "Pouco eficazes": clarityRatings[2] += kvp.Value; break;
                case "Ineficazes": clarityRatings[1] += kvp.Value; break;
                case "Sem opinião": clarityRatings[3] += kvp.Value; break;
            }
        }

        viewModel.ClarityRatings = clarityRatings;

        // Get relevance ratings (1-5)
        var relevanceRatings = new Dictionary<int, int>();
        for (int i = 1; i <= 5; i++)
        {
            var count = _context.SubmissionAnswers
                .Where(a => a.Question != null && 
                       a.Question.QuestionText == "O conteúdo transmitido é relevante para o seu trabalho?" && 
                       a.Rating.HasValue && 
                       a.Rating.Value == i)
                .Count();
            relevanceRatings[i] = count;
        }

        viewModel.RelevanceRatings = relevanceRatings;

        // Get tone ratings (1-5) - Agora é multiple choice, não likert
        var toneAnswers = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "O tom das mensagens é adequado (respeitoso, profissional, acessível)?" && 
                   !string.IsNullOrEmpty(a.Comment))
            .GroupBy(a => a.Comment)
            .ToDictionary(g => g.Key, g => g.Count());
        
        // Converter respostas de texto para escala 1-5
        var toneRatings = new Dictionary<int, int>();
        for (int i = 1; i <= 5; i++) toneRatings[i] = 0; // Inicializar todas com 0
        
        foreach (var kvp in toneAnswers)
        {
            // Mapear respostas de texto para valores numéricos
            switch (kvp.Key)
            {
                case "Concordo totalmente": toneRatings[5] += kvp.Value; break;
                case "Concordo parcialmente": toneRatings[4] += kvp.Value; break;
                case "Discordo parcialmente": toneRatings[2] += kvp.Value; break;
                case "Discordo totalmente": toneRatings[1] += kvp.Value; break;
                case "Neutro": toneRatings[3] += kvp.Value; break;
            }
        }

        viewModel.ToneRatings = toneRatings;

        // Get communication frequency data
        var frequencyAnswers = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "Com que frequência você recebe comunicações institucionais da RNT?" && 
                   !string.IsNullOrEmpty(a.Comment))
            .GroupBy(a => a.Comment)
            .ToDictionary(g => g.Key, g => g.Count());

        viewModel.CommunicationFrequency = frequencyAnswers;

        // Get response time data
        var responseTimeAnswers = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "Quando precisa de informação, você sente que recebe retorno de forma rápida?" && 
                   !string.IsNullOrEmpty(a.Comment))
            .GroupBy(a => a.Comment)
            .ToDictionary(g => g.Key, g => g.Count());

        viewModel.ResponseTime = responseTimeAnswers;

        // Get satisfaction distribution (1-10)
        var satisfactionDistribution = new Dictionary<int, int>();
        for (int i = 1; i <= 10; i++)
        {
            var count = _context.SubmissionAnswers
                .Where(a => a.Question != null && 
                       a.Question.QuestionText == "Em uma escala de 1 a 10, qual sua satisfação geral com a comunicação interna da RNT?" && 
                       a.Rating.HasValue && 
                       a.Rating.Value == i)
                .Count();
            satisfactionDistribution[i] = count;
        }

        viewModel.SatisfactionDistribution = satisfactionDistribution;

        // Get strong points
        var strongPoints = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "O que você considera como pontos fortes da comunicação interna da RNT?" && 
                   !string.IsNullOrEmpty(a.Comment))
            .Select(a => a.Comment)
            .Take(10)
            .ToList();

        viewModel.StrongPoints = strongPoints;

        // Get suggestions
        var suggestions = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == "O que você sugere para melhorar a comunicação interna?" && 
                   !string.IsNullOrEmpty(a.Comment))
            .Select(a => a.Comment)
            .Take(10)
            .ToList();

        viewModel.Suggestions = suggestions;

        // Generate alerts
        var alerts = new List<string>();
        
        if (viewModel.AverageSatisfaction < 5)
        {
            alerts.Add("Baixo índice de satisfação geral (< 5)");
        }
        
        if (viewModel.TotalSubmissions == 0)
        {
            alerts.Add("Nenhuma resposta registrada");
        }
        
        viewModel.Alerts = alerts;

        return View(viewModel);
    }

    public IActionResult Surveys()
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        var surveys = _context.Surveys
            .OrderByDescending(s => s.CreatedAt)
            .ToList();

        return View(surveys);
    }

    public IActionResult Results(int surveyId)
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        var survey = _context.Surveys
            .Where(s => s.SurveyId == surveyId)
            .FirstOrDefault();

        if (survey == null)
        {
            return NotFound();
        }

        var submissions = _context.SurveySubmissions
            .Where(s => s.SurveyId == surveyId)
            .OrderByDescending(s => s.SubmittedAt)
            .ToList();

        ViewBag.Survey = survey;
        return View(submissions);
    }

    public IActionResult Export(int surveyId)
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        var survey = _context.Surveys
            .Where(s => s.SurveyId == surveyId)
            .FirstOrDefault();

        if (survey == null)
        {
            return NotFound();
        }

        var submissions = _context.SurveySubmissions
            .Where(s => s.SurveyId == surveyId)
            .Include(s => s.Answers)
            .ThenInclude(a => a.Question)
            .ToList();

        var excelData = _exportService.ExportSurveyResultsToExcel(submissions, survey);
        var fileName = $"Resultados_Pesquisa_{survey.Title.Replace(" ", "_")}_{DateTime.UtcNow:yyyyMMdd}.xlsx";

        return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    public IActionResult DebugQuestions()
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        var questions = _context.Questions
            .OrderBy(q => q.SurveyId)
            .ThenBy(q => q.QuestionOrder)
            .ToList();

        return View(questions);
    }

    public IActionResult DebugAnswers()
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        var submissions = _context.SurveySubmissions
            .Include(s => s.Answers)
            .ThenInclude(a => a.Question)
            .OrderByDescending(s => s.SubmittedAt)
            .ToList();

        return View(submissions);
    }

    public IActionResult DebugDatabase()
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        // Contar registros
        var userCount = _context.Users.Count();
        var surveyCount = _context.Surveys.Count();
        var questionCount = _context.Questions.Count();
        var submissionCount = _context.SurveySubmissions.Count();
        var answerCount = _context.SubmissionAnswers.Count();

        ViewBag.UserCount = userCount;
        ViewBag.SurveyCount = surveyCount;
        ViewBag.QuestionCount = questionCount;
        ViewBag.SubmissionCount = submissionCount;
        ViewBag.AnswerCount = answerCount;

        // Últimas submissões
        var latestSubmissions = _context.SurveySubmissions
            .Include(s => s.Answers)
            .OrderByDescending(s => s.SubmittedAt)
            .Take(5)
            .ToList();

        ViewBag.LatestSubmissions = latestSubmissions;

        // Amostra de respostas
        var sampleAnswers = _context.SubmissionAnswers
            .Include(a => a.Question)
            .Include(a => a.Submission)
            .OrderByDescending(a => a.AnswerId)
            .Take(10)
            .ToList();

        ViewBag.SampleAnswers = sampleAnswers;

        return View();
    }

    public IActionResult DebugAnswersDetail()
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        var viewModel = new AnswersDetailViewModel
        {
            TotalUsers = _context.Users.Count(),
            TotalSurveys = _context.Surveys.Count(),
            TotalQuestions = _context.Questions.Count(),
            TotalSubmissions = _context.SurveySubmissions.Count(),
            TotalAnswers = _context.SubmissionAnswers.Count(),
            Questions = _context.Questions.OrderBy(q => q.QuestionOrder).ToList(),
            RecentSubmissions = _context.SurveySubmissions
                .Include(s => s.Survey)
                .Include(s => s.Answers)
                .OrderByDescending(s => s.SubmittedAt)
                .Take(10)
                .ToList(),
            SampleAnswers = _context.SubmissionAnswers
                .Include(a => a.Question)
                .Include(a => a.Submission)
                .OrderByDescending(a => a.AnswerId)
                .Take(20)
                .ToList()
        };

        // Contar respostas por questão
        var answersByQuestion = _context.SubmissionAnswers
            .GroupBy(a => a.QuestionId)
            .ToDictionary(g => g.Key, g => g.Count());
        
        viewModel.AnswersByQuestion = answersByQuestion;

        // Análise por tipo de questão
        var questionTypes = _context.Questions
            .Select(q => q.QuestionType)
            .Distinct()
            .ToList();

        foreach (var type in questionTypes)
        {
            var questionsOfType = _context.Questions.Where(q => q.QuestionType == type).ToList();
            var questionIds = questionsOfType.Select(q => q.QuestionId).ToList();
            
            var totalAnswers = _context.SubmissionAnswers
                .Where(a => questionIds.Contains(a.QuestionId))
                .Count();
            
            var ratingAnswers = _context.SubmissionAnswers
                .Where(a => questionIds.Contains(a.QuestionId) && a.Rating.HasValue)
                .Count();
            
            var commentAnswers = _context.SubmissionAnswers
                .Where(a => questionIds.Contains(a.QuestionId) && !string.IsNullOrEmpty(a.Comment))
                .Count();
            
            viewModel.AnalysisByType[type] = new QuestionTypeAnalysis
            {
                TotalQuestions = questionsOfType.Count,
                TotalAnswers = totalAnswers,
                RatingAnswers = ratingAnswers,
                CommentAnswers = commentAnswers
            };
        }

        return View(viewModel);
    }

    private bool IsUserAuthenticated()
    {
        return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
    }

    private bool IsUserAdmin()
    {
        var role = HttpContext.Session.GetString("UserRole");
        return role == "admin";
    }

    public IActionResult CreateUser()
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateUser(string username, string email, string fullName, string password, string role)
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ViewBag.Error = "Por favor, preencha todos os campos obrigatórios.";
            return View();
        }

        // Check if user already exists
        if (_context.Users.Any(u => u.Username == username || u.Email == email))
        {
            ViewBag.Error = "Nome de usuário ou email já existente.";
            return View();
        }

        var user = new User
        {
            Username = username,
            Email = email,
            FullName = fullName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = role ?? "user",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        ViewBag.Success = "Usuário criado com sucesso!";
        return View();
    }

    public IActionResult ExportDashboardData()
    {
        // Check if user is authenticated
        if (!IsUserAuthenticated() || !IsUserAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        // Get all survey submissions with their answers
        var submissions = _context.SurveySubmissions
            .Include(s => s.Survey)
            .Include(s => s.Answers)
            .ThenInclude(a => a.Question)
            .OrderBy(s => s.SubmittedAt)
            .ToList();

        // Create Excel workbook
        using (var workbook = new ClosedXML.Excel.XLWorkbook())
        {
            // Create main worksheet
            var worksheet = workbook.Worksheets.Add("Dados da Pesquisa");
            
            // Add header
            worksheet.Cell("A1").Value = "Relatório de Pesquisa de Satisfação da Comunicação Interna";
            worksheet.Cell("A1").Style.Font.Bold = true;
            worksheet.Cell("A1").Style.Font.FontSize = 16;
            worksheet.Range("A1:N1").Merge();
            
            // Add date
            worksheet.Cell("A2").Value = $"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}";
            worksheet.Range("A2:N2").Merge();
            
            // Add empty row
            worksheet.Cell("A3").Value = "";
            
            // Create detailed data sheet
            var dataSheet = workbook.Worksheets.Add("Dados Detalhados");
            
            // Add headers for detailed data
            var headers = new[]
            {
                "ID Submissão", "Data", "Direcção/Gabinete/Região", "Cargo/Função", 
                "Tempo na RNT", "Canais Utilizados", "Eficácia dos Canais", 
                "Clareza das Informações", "Relevância do Conteúdo", "Tom das Mensagens",
                "Frequência das Comunicações", "Tempo de Resposta", "Satisfação Geral (1-10)",
                "Pontos Fortes", "Sugestões"
            };
            
            for (int i = 0; i < headers.Length; i++)
            {
                dataSheet.Cell(1, i + 1).Value = headers[i];
                dataSheet.Cell(1, i + 1).Style.Font.Bold = true;
                dataSheet.Cell(1, i + 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;
            }
            
            // Add data rows
            int row = 2;
            foreach (var submission in submissions)
            {
                // Get answers for this submission
                var answers = submission.Answers.ToDictionary(a => a.Question?.QuestionText ?? "", a => a);
                
                dataSheet.Cell(row, 1).Value = submission.SubmissionId;
                dataSheet.Cell(row, 2).Value = submission.SubmittedAt.ToString("dd/MM/yyyy HH:mm");
                
                // Demographic data
                dataSheet.Cell(row, 3).Value = answers.GetValueOrDefault("Direcção/Gabinete/Região")?.Comment ?? "";
                dataSheet.Cell(row, 4).Value = answers.GetValueOrDefault("Cargo/Função")?.Comment ?? "";
                dataSheet.Cell(row, 5).Value = answers.GetValueOrDefault("Há quanto tempo trabalha na RNT?")?.Comment ?? "";
                
                // Communication channels
                dataSheet.Cell(row, 6).Value = answers.GetValueOrDefault("Que canais de Comunicação utiliza com mais frequência?")?.Comment ?? "";
                dataSheet.Cell(row, 7).Value = answers.GetValueOrDefault("Como avalia a eficácia dos canais de comunicação interna utilizados pela RNT?")?.Comment ?? "";
                
                // Content quality
                dataSheet.Cell(row, 8).Value = answers.GetValueOrDefault("As informações partilhadas pela comunicação interna são claras e compreensíveis?")?.Comment ?? "";
                dataSheet.Cell(row, 9).Value = answers.GetValueOrDefault("O conteúdo transmitido é relevante para o seu trabalho?")?.Rating?.ToString() ?? "";
                dataSheet.Cell(row, 10).Value = answers.GetValueOrDefault("O tom das mensagens é adequado (respeitoso, profissional, acessível)?")?.Comment ?? "";
                
                // Frequency and response
                dataSheet.Cell(row, 11).Value = answers.GetValueOrDefault("Com que frequência você recebe comunicações institucionais da RNT?")?.Comment ?? "";
                dataSheet.Cell(row, 12).Value = answers.GetValueOrDefault("Quando precisa de informação, você sente que recebe retorno de forma rápida?")?.Comment ?? "";
                
                // Overall satisfaction
                dataSheet.Cell(row, 13).Value = answers.GetValueOrDefault("Em uma escala de 1 a 10, qual sua satisfação geral com a comunicação interna da RNT?")?.Rating?.ToString() ?? "";
                
                // Open questions
                dataSheet.Cell(row, 14).Value = answers.GetValueOrDefault("O que você considera como pontos fortes da comunicação interna da RNT?")?.Comment ?? "";
                dataSheet.Cell(row, 15).Value = answers.GetValueOrDefault("O que você sugere para melhorar a comunicação interna?")?.Comment ?? "";
                
                row++;
            }
            
            // Auto-fit columns
            dataSheet.Columns().AdjustToContents();
            
            // Create summary sheet
            var summarySheet = workbook.Worksheets.Add("Resumo");
            
            // Add summary headers
            summarySheet.Cell("A1").Value = "Resumo da Pesquisa";
            summarySheet.Cell("A1").Style.Font.Bold = true;
            summarySheet.Cell("A1").Style.Font.FontSize = 16;
            summarySheet.Range("A1:B1").Merge();
            
            // Add summary data
            summarySheet.Cell("A3").Value = "Total de Respostas";
            summarySheet.Cell("B3").Value = submissions.Count;
            
            summarySheet.Cell("A4").Value = "Satisfação Média Geral";
            var avgSatisfaction = submissions
                .SelectMany(s => s.Answers)
                .Where(a => a.Question != null && 
                       a.Question.QuestionText == "Em uma escala de 1 a 10, qual sua satisfação geral com a comunicação interna da RNT?" && 
                       a.Rating.HasValue)
                .Select(a => a.Rating.Value)
                .DefaultIfEmpty(0)
                .Average();
            summarySheet.Cell("B4").Value = Math.Round(avgSatisfaction, 2);
            
            // Add empty row
            summarySheet.Cell("A5").Value = "";
            
            // Add demographic summary
            summarySheet.Cell("A6").Value = "Distribuição Demográfica";
            summarySheet.Cell("A6").Style.Font.Bold = true;
            
            summarySheet.Cell("A7").Value = "Direcção/Gabinete/Região";
            summarySheet.Cell("A7").Style.Font.Bold = true;
            summarySheet.Cell("B7").Value = "Quantidade";
            summarySheet.Cell("B7").Style.Font.Bold = true;
            
            var departmentData = submissions
                .SelectMany(s => s.Answers)
                .Where(a => a.Question != null && 
                       a.Question.QuestionText == "Direcção/Gabinete/Região" && 
                       !string.IsNullOrEmpty(a.Comment))
                .GroupBy(a => a.Comment)
                .Select(g => new { Department = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count);
            
            int summaryRow = 8;
            foreach (var dept in departmentData)
            {
                summarySheet.Cell(summaryRow, 1).Value = dept.Department;
                summarySheet.Cell(summaryRow, 2).Value = dept.Count;
                summaryRow++;
            }
            
            // Auto-fit columns
            summarySheet.Columns().AdjustToContents();
            
            // Prepare stream for download
            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                var content = stream.ToArray();
                
                var fileName = $"Relatorio_Pesquisa_Comunicacao_Interna_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
    }

    private double GetAverageRatingForQuestion(string questionText)
    {
        var ratings = _context.SubmissionAnswers
            .Where(a => a.Question != null && 
                   a.Question.QuestionText == questionText && 
                   a.Rating.HasValue)
            .Select(a => a.Rating.Value)
            .ToList();

        return ratings.Any() ? ratings.Average() : 0;
    }
}