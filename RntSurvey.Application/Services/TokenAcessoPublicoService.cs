using RntSurvey.Application.DTOs.Inquerito;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class TokenAcessoPublicoService
{
    private readonly IUnitOfWork _unitOfWork;

    public TokenAcessoPublicoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<TokenAcessoPublicoDto>> GetByInqueritoAsync(int inqueritoId)
    {
        var tokens = await _unitOfWork.TokensAcessoPublico.GetByInqueritoAsync(inqueritoId);
        return tokens.Select(t => new TokenAcessoPublicoDto
        {
            Id = t.Id,
            InqueritoId = t.InqueritoId,
            Token = t.Token,
            MaximoSubmissoes = t.MaximoSubmissoes,
            SubmissoesAtuais = t.SubmissoesAtuais,
            Ativo = t.Ativo,
            DataExpiracao = t.DataExpiracao,
            Descricao = t.Descricao,
            CreatedAt = t.CreatedAt
        });
    }

    public async Task<TokenAcessoPublicoDto> CreateAsync(TokenAcessoPublicoCreateDto dto)
    {
        var token = new TokenAcessoPublico
        {
            InqueritoId = dto.InqueritoId,
            MaximoSubmissoes = dto.MaximoSubmissoes,
            DataExpiracao = dto.DataExpiracao,
            Descricao = dto.Descricao,
            Ativo = true,
            SubmissoesAtuais = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _unitOfWork.TokensAcessoPublico.AddAsync(token);
        await _unitOfWork.SaveChangesAsync();

        return new TokenAcessoPublicoDto
        {
            Id = token.Id,
            InqueritoId = token.InqueritoId,
            Token = token.Token,
            MaximoSubmissoes = token.MaximoSubmissoes,
            SubmissoesAtuais = token.SubmissoesAtuais,
            Ativo = token.Ativo,
            DataExpiracao = token.DataExpiracao,
            Descricao = token.Descricao,
            CreatedAt = token.CreatedAt
        };
    }

    public async Task<bool> ValidarTokenAsync(string token)
    {
        var tokenAcesso = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(token);
        
        if (tokenAcesso == null || !tokenAcesso.Ativo)
            return false;

        // Verificar expiração
        if (tokenAcesso.DataExpiracao.HasValue && DateTime.UtcNow > tokenAcesso.DataExpiracao.Value)
            return false;

        // Verificar limite de submissões
        if (tokenAcesso.MaximoSubmissoes.HasValue && tokenAcesso.SubmissoesAtuais >= tokenAcesso.MaximoSubmissoes.Value)
            return false;

        return true;
    }

    public async Task IncrementarSubmissoesAsync(string token)
    {
        var tokenAcesso = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(token);
        if (tokenAcesso != null)
        {
            await _unitOfWork.TokensAcessoPublico.IncrementarSubmissoesAsync(tokenAcesso.Id);
        }
    }

    public async Task DesativarTokenAsync(int tokenId)
    {
        var token = await _unitOfWork.TokensAcessoPublico.GetByIdAsync(tokenId);
        if (token != null)
        {
            token.Ativo = false;
            token.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
