using Microsoft.AspNetCore.Mvc;
using RNT.Comunicacao.Data;
using RNT.Comunicacao.Models;
using RNT.Comunicacao.Models.ViewModels;
using RNT.Comunicacao.Services;

namespace RNT.Comunicacao.Controllers;

public class PublicController : Controller
{
    private readonly AppDbContext _context;
    private readonly AuthService _authService;
    private readonly ILogger<PublicController> _logger;

    public PublicController(AppDbContext context, AuthService authService, ILogger<PublicController> logger)
    {
        _context = context;
        _authService = authService;
        _logger = logger;
    }

    public IActionResult Index()
    {
        // Get the active survey
        var activeSurvey = _context.Surveys
            .Where(s => s.IsActive && s.StartDate <= DateTime.UtcNow && s.EndDate >= DateTime.UtcNow)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefault();

        if (activeSurvey == null)
        {
            ViewBag.Message = "Não há pesquisas ativas no momento.";
            _logger.LogInformation("Nenhuma pesquisa ativa encontrada");
            return View();
        }

        _logger.LogInformation($"Pesquisa ativa encontrada: {activeSurvey.SurveyId} - {activeSurvey.Title}");
        return View();
    }

    public IActionResult Introduction()
    {
        // Get the active survey
        var activeSurvey = _context.Surveys
            .Where(s => s.IsActive && s.StartDate <= DateTime.UtcNow && s.EndDate >= DateTime.UtcNow)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefault();

        if (activeSurvey == null)
        {
            ViewBag.Message = "Não há pesquisas ativas no momento.";
            _logger.LogInformation("Nenhuma pesquisa ativa encontrada na introdução");
            return View("Index");
        }

        // Generate session hash to identify unique users
        var sessionHash = _authService.GenerateSessionHash();
        
        // Check if this session has already submitted
        var existingSubmission = _context.SurveySubmissions
            .Any(s => s.SessionHash == sessionHash && s.SurveyId == activeSurvey.SurveyId);

        if (existingSubmission)
        {
            ViewBag.Message = "Você já respondeu a esta pesquisa.";
            return View("SurveySubmitted");
        }

        ViewBag.ActiveSurvey = activeSurvey;
        _logger.LogInformation($"Pesquisa ativa passada para introdução: {activeSurvey.SurveyId} - {activeSurvey.Title}");
        return View();
    }

    public IActionResult Debug()
    {
        // Get all surveys
        var surveys = _context.Surveys.ToList();
        ViewBag.Surveys = surveys;
        
        // Get active survey
        var activeSurvey = surveys
            .Where(s => s.IsActive && s.StartDate <= DateTime.UtcNow && s.EndDate >= DateTime.UtcNow)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefault();
            
        if (activeSurvey != null)
        {
            // Get questions for active survey
            var questions = _context.Questions
                .Where(q => q.SurveyId == activeSurvey.SurveyId)
                .OrderBy(q => q.QuestionOrder)
                .ToList();
            ViewBag.Questions = questions;
        }
        
        return View();
    }

    public IActionResult Survey(int id)
    {
        var survey = _context.Surveys
            .Where(s => s.SurveyId == id && s.IsActive && s.StartDate <= DateTime.UtcNow && s.EndDate >= DateTime.UtcNow)
            .FirstOrDefault();

        if (survey == null)
        {
            ViewBag.Message = "Pesquisa não encontrada ou não está ativa.";
            return View("Index");
        }

        // Generate session hash to identify unique users
        var sessionHash = _authService.GenerateSessionHash();
        
        // Check if this session has already submitted
        var existingSubmission = _context.SurveySubmissions
            .Any(s => s.SessionHash == sessionHash && s.SurveyId == survey.SurveyId);

        if (existingSubmission)
        {
            ViewBag.Message = "Você já respondeu a esta pesquisa.";
            return View("SurveySubmitted");
        }

        var viewModel = new SurveyViewModel
        {
            SurveyId = survey.SurveyId,
            Title = survey.Title,
            Description = survey.Description,
            StartDate = survey.StartDate,
            EndDate = survey.EndDate,
            IsActive = survey.IsActive
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(SurveyViewModel model)
    {
        // Check if survey exists and is active
        var survey = _context.Surveys
            .Where(s => s.SurveyId == model.SurveyId && s.IsActive && s.StartDate <= DateTime.UtcNow && s.EndDate >= DateTime.UtcNow)
            .FirstOrDefault();

        if (survey == null)
        {
            ViewBag.Message = "Pesquisa não encontrada ou não está ativa.";
            return View("Survey", model);
        }

        // Generate session hash to prevent duplicate submissions
        var sessionHash = _authService.GenerateSessionHash();

        // Check if this session has already submitted
        var existingSubmission = _context.SurveySubmissions
            .Any(s => s.SessionHash == sessionHash && s.SurveyId == model.SurveyId);

        if (existingSubmission)
        {
            ViewBag.Message = "Você já respondeu a esta pesquisa.";
            return View("Survey", model);
        }

        // Create submission
        var submission = new SurveySubmission
        {
            SurveyId = model.SurveyId,
            SessionHash = sessionHash,
            SubmittedAt = DateTime.UtcNow
        };

        _context.SurveySubmissions.Add(submission);
        _context.SaveChanges();

        // Get questions for this survey
        var questions = _context.Questions
            .Where(q => q.SurveyId == model.SurveyId)
            .OrderBy(q => q.QuestionOrder)
            .ToList();
        
        _logger.LogInformation($"Found {questions.Count} questions for survey {model.SurveyId}");
        
        // Log all question texts for debugging
        foreach (var q in questions)
        {
            _logger.LogInformation($"Question ID: {q.QuestionId}, Text: '{q.QuestionText}'");
        }

        // Save demographic answers
        _logger.LogInformation("Saving demographic answers...");
        SaveDemographicAnswer(submission, questions, "Direcção/Gabinete/Região", model.Direction);
        SaveDemographicAnswer(submission, questions, "Cargo/Função", model.Position);
        SaveDemographicAnswer(submission, questions, "Há quanto tempo trabalha na RNT?", model.TimeAtRNT);

        // Save communication channels
        _logger.LogInformation("Saving communication channels...");
        var channels = new List<string>();
        if (model.Email) channels.Add("E-mail corporativo");
        if (model.Intranet) channels.Add("Intranet");
        if (model.BulletinBoard) channels.Add("Comunicados em mural");
        if (model.WhatsAppTeams) channels.Add("Grupos de WhatsApp / Microsoft Teams");
        if (model.LinkedIn) channels.Add("LinkedIn");
        if (model.Website) channels.Add("Website");
        if (!string.IsNullOrEmpty(model.OtherChannels)) channels.Add($"Outros: {model.OtherChannels}");
        
        if (channels.Any())
        {
            SaveCommentAnswer(submission, questions, "Que canais de Comunicação utiliza com mais frequência?", string.Join(", ", channels));
        }

        // Save channel effectiveness
        _logger.LogInformation("Saving channel effectiveness...");
        var effectivenessLabels = new[] { "Muito eficazes", "Eficazes", "Pouco eficazes", "Ineficazes" };
        if (model.ChannelEffectiveness >= 1 && model.ChannelEffectiveness <= 4)
        {
            var effectivenessText = effectivenessLabels[model.ChannelEffectiveness - 1];
            if (!string.IsNullOrEmpty(model.OtherEffectiveness))
            {
                effectivenessText += $" (Outros: {model.OtherEffectiveness})";
            }
            SaveCommentAnswer(submission, questions, "Como avalia a eficácia dos canais de comunicação interna utilizados pela RNT?", effectivenessText);
        }

        // Save content clarity
        _logger.LogInformation("Saving content clarity...");
        var clarityLabels = new[] { "Muito eficazes", "Eficazes", "Pouco eficazes", "Ineficazes" };
        if (model.ContentClarity >= 1 && model.ContentClarity <= 4)
        {
            SaveCommentAnswer(submission, questions, "As informações partilhadas pela comunicação interna são claras e compreensíveis?", clarityLabels[model.ContentClarity - 1]);
        }

        // Save content relevance
        _logger.LogInformation("Saving content relevance...");
        var relevanceLabels = new[] { "Discordo totalmente", "Discordo parcialmente", "Neutro", "Concordo parcialmente", "Concordo totalmente" };
        if (model.ContentRelevance >= 1 && model.ContentRelevance <= 5)
        {
            SaveRatingAnswer(submission, questions, "O conteúdo transmitido é relevante para o seu trabalho?", model.ContentRelevance);
        }

        // Save content tone
        _logger.LogInformation("Saving content tone...");
        var toneLabels = new[] { "Discordo totalmente", "Discordo parcialmente", "Concordo parcialmente", "Concordo totalmente" };
        if (model.ContentTone >= 1 && model.ContentTone <= 4)
        {
            var toneText = toneLabels[model.ContentTone - 1];
            if (!string.IsNullOrEmpty(model.OtherContentComments))
            {
                toneText += $" (Outros: {model.OtherContentComments})";
            }
            SaveCommentAnswer(submission, questions, "O tom das mensagens é adequado (respeitoso, profissional, acessível)?", toneText);
        }

        // Save communication frequency
        _logger.LogInformation("Saving communication frequency...");
        var frequencyLabels = new[] { "Diariamente", "Semanalmente", "Quinzenalmente", "Raramente", "Nunca" };
        if (model.CommunicationFrequency >= 1 && model.CommunicationFrequency <= 5)
        {
            SaveCommentAnswer(submission, questions, "Com que frequência você recebe comunicações institucionais da RNT?", frequencyLabels[model.CommunicationFrequency - 1]);
        }

        // Save response time
        _logger.LogInformation("Saving response time...");
        var responseLabels = new[] { "Muito eficazes", "Eficazes", "Pouco eficazes", "Ineficazes" };
        if (model.ResponseTime >= 1 && model.ResponseTime <= 4)
        {
            var responseText = responseLabels[model.ResponseTime - 1];
            if (!string.IsNullOrEmpty(model.OtherResponseComments))
            {
                responseText += $" (Outros: {model.OtherResponseComments})";
            }
            SaveCommentAnswer(submission, questions, "Quando precisa de informação, você sente que recebe retorno de forma rápida?", responseText);
        }

        // Save overall satisfaction
        _logger.LogInformation("Saving overall satisfaction...");
        SaveRatingAnswer(submission, questions, "Em uma escala de 1 a 10, qual sua satisfação geral com a comunicação interna da RNT?", model.OverallSatisfaction);

        // Save strong points
        _logger.LogInformation("Saving strong points...");
        if (!string.IsNullOrEmpty(model.StrongPoints))
        {
            SaveCommentAnswer(submission, questions, "O que você considera como pontos fortes da comunicação interna da RNT?", model.StrongPoints);
        }

        // Save suggestions
        _logger.LogInformation("Saving suggestions...");
        if (!string.IsNullOrEmpty(model.Suggestions))
        {
            SaveCommentAnswer(submission, questions, "O que você sugere para melhorar a comunicação interna?", model.Suggestions);
        }

        var answersCount = _context.SubmissionAnswers.Count();
        _context.SaveChanges();
        var newAnswersCount = _context.SubmissionAnswers.Count();
        
        _logger.LogInformation($"Saved {newAnswersCount - answersCount} answers for submission {submission.SubmissionId}");

        ViewBag.Message = "Obrigado por participar da pesquisa! Sua resposta foi registrada com sucesso.";
        return View("SurveySubmitted");
    }

    private void SaveDemographicAnswer(SurveySubmission submission, List<Question> questions, string questionText, string answer)
    {
        var question = questions.FirstOrDefault(q => q.QuestionText == questionText);
        if (question != null)
        {
            _logger.LogInformation($"Saving demographic answer for question: {questionText}");
            var answerEntity = new SubmissionAnswer
            {
                SubmissionId = submission.SubmissionId,
                QuestionId = question.QuestionId,
                Comment = answer
            };
            _context.SubmissionAnswers.Add(answerEntity);
        }
        else
        {
            _logger.LogWarning($"Question not found: {questionText}");
        }
    }

    private void SaveRatingAnswer(SurveySubmission submission, List<Question> questions, string questionText, int rating)
    {
        var question = questions.FirstOrDefault(q => q.QuestionText == questionText);
        if (question != null)
        {
            _logger.LogInformation($"Saving rating answer for question: {questionText} with rating: {rating}");
            var answerEntity = new SubmissionAnswer
            {
                SubmissionId = submission.SubmissionId,
                QuestionId = question.QuestionId,
                Rating = rating
            };
            _context.SubmissionAnswers.Add(answerEntity);
        }
        else
        {
            _logger.LogWarning($"Question not found: {questionText}");
        }
    }

    private void SaveCommentAnswer(SurveySubmission submission, List<Question> questions, string questionText, string comment)
    {
        var question = questions.FirstOrDefault(q => q.QuestionText == questionText);
        if (question != null)
        {
            _logger.LogInformation($"Saving comment answer for question: {questionText} with comment: {comment}");
            var answerEntity = new SubmissionAnswer
            {
                SubmissionId = submission.SubmissionId,
                QuestionId = question.QuestionId,
                Comment = comment
            };
            _context.SubmissionAnswers.Add(answerEntity);
        }
        else
        {
            _logger.LogWarning($"Question not found: {questionText}");
        }
    }
}