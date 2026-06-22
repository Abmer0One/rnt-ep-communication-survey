using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Enums;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class AuditService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task RegistrarAsync(
        AuditTipoAcao acao,
        string entidade,
        int? entidadeId,
        string descricao,
        object? dadosAntigos = null,
        object? dadosNovos = null)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        
        var auditLog = new AuditLog
        {
            UsuarioId = GetUsuarioId(),
            UserName = GetUserName(),
            Acao = acao,
            Entidade = entidade,
            EntidadeId = entidadeId,
            Descricao = descricao,
            DadosAntigos = dadosAntigos != null ? System.Text.Json.JsonSerializer.Serialize(dadosAntigos) : null,
            DadosNovos = dadosNovos != null ? System.Text.Json.JsonSerializer.Serialize(dadosNovos) : null,
            EnderecoIP = GetIpAddress(),
            UserAgent = GetUserAgent(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _unitOfWork.AuditLogs.RegistrarAsync(auditLog);
    }

    public async Task<IEnumerable<AuditLog>> GetLogsRecentesAsync(int quantidade = 100)
    {
        return await _unitOfWork.AuditLogs.GetRecentesAsync(quantidade);
    }

    public async Task<IEnumerable<AuditLog>> GetLogsByUsuarioAsync(int usuarioId, DateTime? dataInicio = null, DateTime? dataFim = null)
    {
        return await _unitOfWork.AuditLogs.GetByUsuarioAsync(usuarioId, dataInicio, dataFim);
    }

    public async Task<IEnumerable<AuditLog>> GetLogsByEntidadeAsync(string entidade, int? entidadeId = null)
    {
        return await _unitOfWork.AuditLogs.GetByEntidadeAsync(entidade, entidadeId);
    }

    public async Task<IEnumerable<AuditLog>> GetLogsByAcaoAsync(AuditTipoAcao acao, DateTime? dataInicio = null, DateTime? dataFim = null)
    {
        return await _unitOfWork.AuditLogs.GetByAcaoAsync(acao, dataInicio, dataFim);
    }

    private int? GetUsuarioId()
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userId, out var id) ? id : null;
    }

    private string? GetUserName()
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name) ??
               _httpContextAccessor.HttpContext?.User?.FindFirstValue("Username");
    }

    private string? GetIpAddress()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return null;
        
        return httpContext.Connection.RemoteIpAddress?.ToString() ??
               httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
    }

    private string? GetUserAgent()
    {
        return _httpContextAccessor.HttpContext?.Request?.Headers["User-Agent"].ToString();
    }
}
