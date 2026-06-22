using Microsoft.AspNetCore.Mvc;
using RntSurvey.Application.DTOs.Resposta;
using RntSurvey.Application.Interfaces;
using RntSurvey.Application.Services;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Web.Controllers;

[AllowAnonymous]
public class PublicoController : Controller
{
    private readonly IInqueritoService _inqueritoService;
    private readonly IRespostaService _respostaService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TokenAcessoPublicoService _tokenService;
    private readonly ILogger<PublicoController> _logger;

    public PublicoController(IInqueritoService inqueritoService, IRespostaService respostaService, IUnitOfWork unitOfWork, TokenAcessoPublicoService tokenService, ILogger<PublicoController> logger)
    {
        _inqueritoService = inqueritoService;
        _respostaService = respostaService;
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpGet("survey/{token}")]
    public async Task<IActionResult> BoasVindas(string token)
    {
        _logger.LogInformation("[BoasVindas] Acessando token: {Token}", token);
        
        // Tentar obter inquérito pelo token público ou validar token com limite
        var inquerito = await _inqueritoService.GetByTokenAsync(token);
        
        // Se não encontrou pelo token público, verificar se é um token com limite
        if (inquerito == null)
        {
            _logger.LogInformation("[BoasVindas] Token público não encontrado, verificando token com limite...");
            
            var tokenAcesso = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(token);
            
            if (tokenAcesso == null)
            {
                _logger.LogWarning("[BoasVindas] Token com limite NÃO encontrado no banco: {Token}", token);
                return View("TokenInvalido");
            }
            
            _logger.LogInformation("[BoasVindas] Token com limite encontrado: Ativo={Ativo}, Submissoes={Atual}/{Maximo}", 
                tokenAcesso.Ativo, tokenAcesso.SubmissoesAtuais, tokenAcesso.MaximoSubmissoes);
            
            // Validar o token
            if (!tokenAcesso.Ativo)
            {
                _logger.LogWarning("[BoasVindas] Token está desativado: {Token}", token);
                return View("TokenInvalido");
            }
            
            if (tokenAcesso.DataExpiracao.HasValue && DateTime.UtcNow > tokenAcesso.DataExpiracao.Value)
            {
                _logger.LogWarning("[BoasVindas] Token expirado em {Data}: {Token}", tokenAcesso.DataExpiracao.Value, token);
                return View("TokenInvalido");
            }
            
            if (tokenAcesso.MaximoSubmissoes.HasValue && tokenAcesso.SubmissoesAtuais >= tokenAcesso.MaximoSubmissoes.Value)
            {
                _logger.LogWarning("[BoasVindas] Token atingiu limite de submissões {Atual}/{Maximo}: {Token}", 
                    tokenAcesso.SubmissoesAtuais, tokenAcesso.MaximoSubmissoes.Value, token);
                return View("TokenInvalido");
            }
            
            // Obter o inquérito associado a este token
            inquerito = await _inqueritoService.GetByTokenAsync(tokenAcesso.Inquerito.TokenPublico);
        }
        
        if (inquerito == null || !inquerito.Ativo)
            return NotFound();

        _logger.LogInformation("[BoasVindas] Inquérito encontrado: {Titulo}", inquerito.Titulo);
        ViewBag.Token = token;
        return View(inquerito);
    }

    [HttpGet("survey/{token}/enquadramento")]
    public async Task<IActionResult> Enquadramento(string token)
    {
        // Tentar obter inquérito pelo token público ou validar token com limite
        var inquerito = await _inqueritoService.GetByTokenAsync(token);
        
        // Se não encontrou pelo token público, verificar se é um token com limite
        if (inquerito == null)
        {
            var tokenAcesso = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(token);
            if (tokenAcesso != null)
            {
                inquerito = await _inqueritoService.GetByTokenAsync(tokenAcesso.Inquerito.TokenPublico);
            }
        }
        
        if (inquerito == null || !inquerito.Ativo)
            return NotFound();

        ViewBag.Token = token;
        return View(inquerito);
    }

    [HttpGet("survey/{token}/inquérito")]
    public async Task<IActionResult> Inquerito(string token)
    {
        _logger.LogInformation("[Inquerito] Acessando token: {Token}", token);
        
        // Tentar obter inquérito pelo token público ou token com limite
        var inquerito = await _inqueritoService.GetByTokenAsync(token);
        
        // Se não encontrou pelo token público, verificar se é um token com limite
        if (inquerito == null)
        {
            _logger.LogInformation("[Inquerito] Token público não encontrado, verificando token com limite...");
            
            var tokenAcesso = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(token);
            
            if (tokenAcesso == null)
            {
                _logger.LogWarning("[Inquerito] Token com limite NÃO encontrado: {Token}", token);
                return View("TokenInvalido");
            }
            
            _logger.LogInformation("[Inquerito] Token com limite encontrado: Ativo={Ativo}, Submissoes={Atual}/{Maximo}",
                tokenAcesso.Ativo, tokenAcesso.SubmissoesAtuais, tokenAcesso.MaximoSubmissoes);
            
            // Validar o token
            if (!tokenAcesso.Ativo)
            {
                _logger.LogWarning("[Inquerito] Token desativado: {Token}", token);
                return View("TokenInvalido");
            }
            
            if (tokenAcesso.DataExpiracao.HasValue && DateTime.UtcNow > tokenAcesso.DataExpiracao.Value)
            {
                _logger.LogWarning("[Inquerito] Token expirado em {Data}: {Token}", tokenAcesso.DataExpiracao.Value, token);
                return View("TokenInvalido");
            }
            
            if (tokenAcesso.MaximoSubmissoes.HasValue && tokenAcesso.SubmissoesAtuais >= tokenAcesso.MaximoSubmissoes.Value)
            {
                _logger.LogWarning("[Inquerito] Token atingiu limite {Atual}/{Maximo}: {Token}",
                    tokenAcesso.SubmissoesAtuais, tokenAcesso.MaximoSubmissoes.Value, token);
                return View("TokenInvalido");
            }
            
            inquerito = await _inqueritoService.GetByTokenAsync(tokenAcesso.Inquerito.TokenPublico);
        }
        
        _logger.LogInformation("[Inquerito] Inquérito encontrado: {Titulo}, Ativo={Ativo}", inquerito?.Titulo, inquerito?.Ativo);
        
        if (inquerito == null || !inquerito.Ativo)
        {
            _logger.LogWarning("[Inquerito] Inquérito não encontrado ou inativo");
            return NotFound();
        }

        // Verificar se o inquérito está no período válido
        if (DateTime.UtcNow < inquerito.DataInicio || DateTime.UtcNow > inquerito.DataFim)
        {
            _logger.LogWarning("[Inquerito] Inquérito fora do período válido");
            return View("ForaPeriodo", inquerito);
        }

        // Verificar se este dispositivo já respondeu (via cookie ou session)
        var cookieKey = $"fingerprint_{token}";
        var fingerprint = Request.Cookies[cookieKey];
        
        _logger.LogInformation("[Inquerito] Cookie key: {CookieKey}, Fingerprint encontrado: {HasFingerprint}",
            cookieKey, !string.IsNullOrEmpty(fingerprint));
        
        if (!string.IsNullOrEmpty(fingerprint))
        {
            _logger.LogInformation("[Inquerito] Verificando fingerprint no banco...");
            var jaRespondeu = await _unitOfWork.RespostasFingerprint.ExisteRespostaAsync(inquerito.Id, fingerprint);
            _logger.LogInformation("[Inquerito] Já respondeu: {JaRespondeu}", jaRespondeu);
            
            if (jaRespondeu)
            {
                return RedirectToAction("JaRespondeu", new { token = token });
            }
        }

        ViewBag.Token = token;
        return View(inquerito);
    }

    [HttpPost("survey/{token}/inquérito")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inquerito(string token, RespostaSubmitDto dto)
    {
        Console.WriteLine($"POST Inquerito - Token: {token}, DTO Token: {dto.TokenInquerito}");
        Console.WriteLine($"Respostas count: {dto.Respostas?.Count ?? 0}");
        Console.WriteLine($"Fingerprint: {dto.Fingerprint}");
        
        if (token != dto.TokenInquerito)
        {
            Console.WriteLine("ERRO: Tokens não coincidem");
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            Console.WriteLine("ERRO: ModelState inválido");
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine($"  - {error.ErrorMessage}");
            }
            
            // Buscar o inquérito completo (suportando token público ou com limite)
            var inq = await _inqueritoService.GetByTokenAsync(token);
            
            if (inq == null)
            {
                Console.WriteLine($"POST - Token público não encontrado, buscando token com limite...");
                var tokenAcesso = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(token);
                
                if (tokenAcesso != null)
                {
                    Console.WriteLine($"POST - Token com limite encontrado, buscando inquérito pelo TokenPublico: {tokenAcesso.Inquerito.TokenPublico}");
                    inq = await _inqueritoService.GetByTokenAsync(tokenAcesso.Inquerito.TokenPublico);
                }
                else
                {
                    Console.WriteLine($"POST - Token com limite NÃO encontrado!");
                }
            }
            
            if (inq == null)
            {
                Console.WriteLine($"POST - ERRO CRÍTICO: Não foi possível encontrar o inquérito!");
                return NotFound("Inquérito não encontrado");
            }
            
            Console.WriteLine($"POST - Inquérito encontrado: {inq.Titulo}, Questões: {inq.Questoes?.Count ?? 0}");
            ViewBag.Token = token;
            return View(inq);
        }

        try
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            Console.WriteLine($"A submeter resposta...");
            var respostaId = await _respostaService.SubmitAsync(dto, ipAddress);
            Console.WriteLine($"Resposta submetida com ID: {respostaId}");
            
            // Guardar o fingerprint se foi enviado
            if (!string.IsNullOrEmpty(dto.Fingerprint))
            {
                Console.WriteLine($"A guardar fingerprint...");
                var inquerito = await _inqueritoService.GetByTokenAsync(token);
                if (inquerito != null)
                {
                    var fingerprint = new RespostaFingerprint
                    {
                        InqueritoId = inquerito.Id,
                        Fingerprint = dto.Fingerprint,
                        IpAddress = ipAddress,
                        DataResposta = DateTime.UtcNow,
                        RespostaInqueritoId = respostaId,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.RespostasFingerprint.AddAsync(fingerprint);
                    await _unitOfWork.SaveChangesAsync();
                    Console.WriteLine($"Fingerprint guardado");
                    
                    // Salvar cookie para evitar nova submissão (usar o token atual como chave)
                    Response.Cookies.Append($"fingerprint_{token}", dto.Fingerprint, new CookieOptions
                    {
                        Expires = DateTime.UtcNow.AddDays(365),
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict
                    });
                    Console.WriteLine($"Cookie de fingerprint salvo para token");
                }
            }
            
            Console.WriteLine($"Redirecionando para confirmação...");
            
            // Se estiver usando um token com limite, incrementar contador
            var tokenAcesso = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(token);
            if (tokenAcesso != null)
            {
                await _tokenService.IncrementarSubmissoesAsync(token);
            }
            
            return Redirect($"/survey/{token}/confirmacao");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO AO SUBMETER: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            
            ModelState.AddModelError(string.Empty, $"Erro: {ex.Message}");
            var inquerito = await _inqueritoService.GetByTokenAsync(token);
            ViewBag.Token = token;
            return View(inquerito);
        }
    }

    [HttpGet("survey/{token}/confirmacao")]
    public async Task<IActionResult> Confirmacao(string token)
    {
        // Tentar obter inquérito pelo token público ou token com limite
        var inquerito = await _inqueritoService.GetByTokenAsync(token);
        
        if (inquerito == null)
        {
            // Verificar se é um token com limite
            var tokenAcesso = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(token);
            if (tokenAcesso != null)
            {
                inquerito = await _inqueritoService.GetByTokenAsync(tokenAcesso.Inquerito.TokenPublico);
            }
        }
        
        if (inquerito == null)
            return NotFound();

        ViewBag.Token = token;
        return View(inquerito);
    }

    // Endpoint para verificar se o dispositivo já respondeu
    [HttpPost("survey/{token}/verificar-acesso")]
    public async Task<IActionResult> VerificarAcesso(string token, [FromBody] VerificarAcessoRequest request)
    {
        // Tentar obter inquérito pelo token público ou token com limite
        var inquerito = await _inqueritoService.GetByTokenAsync(token);
        
        if (inquerito == null)
        {
            // Verificar se é um token com limite
            var tokenAcesso = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(token);
            if (tokenAcesso != null)
            {
                inquerito = await _inqueritoService.GetByTokenAsync(tokenAcesso.Inquerito.TokenPublico);
            }
        }
        
        if (inquerito == null || !inquerito.Ativo)
            return Json(new { podeAceder = false, mensagem = "Inquérito não encontrado" });

        // Verificar se este fingerprint já respondeu
        var jaRespondeu = await _unitOfWork.RespostasFingerprint.ExisteRespostaAsync(inquerito.Id, request.Fingerprint);
        
        return Json(new { podeAceder = !jaRespondeu });
    }

    // Página para quem já respondeu
    [HttpGet("survey/{token}/ja-respondeu")]
    public async Task<IActionResult> JaRespondeu(string token)
    {
        // Tentar obter inquérito pelo token público ou token com limite
        var inquerito = await _inqueritoService.GetByTokenAsync(token);
        
        if (inquerito == null)
        {
            // Verificar se é um token com limite
            var tokenAcesso = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(token);
            if (tokenAcesso != null)
            {
                inquerito = await _inqueritoService.GetByTokenAsync(tokenAcesso.Inquerito.TokenPublico);
            }
        }
        
        if (inquerito == null)
            return NotFound();

        return View(inquerito);
    }

    public class VerificarAcessoRequest
    {
        public string Fingerprint { get; set; } = string.Empty;
    }
}
