using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RntSurvey.Application.DTOs.Audit;
using RntSurvey.Application.Services;
using RntSurvey.Domain.Enums;

namespace RntSurvey.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AuditLogsController : Controller
{
    private readonly AuditService _auditService;

    public AuditLogsController(AuditService auditService)
    {
        _auditService = auditService;
    }

    public async Task<IActionResult> Index(AuditLogFilterDto filtro)
    {
        IEnumerable<Domain.Entities.AuditLog> logs;

        // Aplicar filtros
        if (filtro.UsuarioId.HasValue)
        {
            logs = await _auditService.GetLogsByUsuarioAsync(
                filtro.UsuarioId.Value,
                filtro.DataInicio,
                filtro.DataFim);
        }
        else if (!string.IsNullOrEmpty(filtro.Entidade))
        {
            logs = await _auditService.GetLogsByEntidadeAsync(
                filtro.Entidade,
                filtro.EntidadeId);
        }
        else if (filtro.Acao.HasValue)
        {
            logs = await _auditService.GetLogsByAcaoAsync(
                (AuditTipoAcao)filtro.Acao.Value,
                filtro.DataInicio,
                filtro.DataFim);
        }
        else
        {
            logs = await _auditService.GetLogsRecentesAsync(200);
        }

        // Mapear para DTO
        var logsDto = logs.Select(l => new AuditLogDto
        {
            Id = l.Id,
            UsuarioId = l.UsuarioId,
            UserName = l.UserName ?? "Sistema",
            AcaoNome = GetAcaoNome(l.Acao),
            Entidade = l.Entidade,
            EntidadeId = l.EntidadeId,
            Descricao = l.Descricao,
            EnderecoIP = l.EnderecoIP,
            CreatedAt = l.CreatedAt
        }).ToList();

        ViewBag.Filtro = filtro;
        ViewBag.Acoes = GetAcoesList();
        ViewBag.Entidades = GetEntidadesList();

        return View(logsDto);
    }

    public async Task<IActionResult> Details(int id)
    {
        var logs = await _auditService.GetLogsRecentesAsync(1000);
        var log = logs.FirstOrDefault(l => l.Id == id);

        if (log == null)
            return NotFound();

        var logDto = new AuditLogDto
        {
            Id = log.Id,
            UsuarioId = log.UsuarioId,
            UserName = log.UserName ?? "Sistema",
            AcaoNome = GetAcaoNome(log.Acao),
            Entidade = log.Entidade,
            EntidadeId = log.EntidadeId,
            Descricao = log.Descricao,
            EnderecoIP = log.EnderecoIP,
            CreatedAt = log.CreatedAt
        };

        ViewBag.DadosAntigos = log.DadosAntigos;
        ViewBag.DadosNovos = log.DadosNovos;
        ViewBag.UserAgent = log.UserAgent;

        return View(logDto);
    }

    private string GetAcaoNome(AuditTipoAcao acao)
    {
        return acao switch
        {
            AuditTipoAcao.Create => "Criação",
            AuditTipoAcao.Update => "Atualização",
            AuditTipoAcao.Delete => "Exclusão",
            AuditTipoAcao.Login => "Login",
            AuditTipoAcao.Logout => "Logout",
            AuditTipoAcao.View => "Visualização",
            AuditTipoAcao.Export => "Exportação",
            AuditTipoAcao.Submit => "Submissão",
            _ => acao.ToString()
        };
    }

    private List<SelectListItem> GetAcoesList()
    {
        return Enum.GetValues<AuditTipoAcao>()
            .Select(e => new SelectListItem
            {
                Text = GetAcaoNome(e),
                Value = ((int)e).ToString()
            })
            .ToList();
    }

    private List<SelectListItem> GetEntidadesList()
    {
        return new List<SelectListItem>
        {
            new() { Text = "Inquérito", Value = "Inquerito" },
            new() { Text = "Questão", Value = "Questao" },
            new() { Text = "Usuário", Value = "Usuario" },
            new() { Text = "Área", Value = "Area" },
            new() { Text = "Indicador", Value = "Indicador" },
            new() { Text = "Resposta", Value = "RespostaInquerito" },
            new() { Text = "Token Acesso", Value = "TokenAcessoPublico" }
        };
    }
}
