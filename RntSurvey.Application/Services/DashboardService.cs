using AutoMapper;
using RntSurvey.Application.Interfaces;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DashboardService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DashboardDto> GetDashboardAsync(int? areaId = null)
    {
        var inqueritos = areaId.HasValue
            ? await _unitOfWork.Inqueritos.GetByAreaAsync(areaId.Value)
            : await _unitOfWork.Inqueritos.GetAllAsync();

        var inqueritosList = inqueritos.ToList();
        var totalInqueritos = inqueritosList.Count;
        var inqueritosAtivos = inqueritosList.Count(i => i.Ativo && i.DataInicio <= DateTime.UtcNow && i.DataFim >= DateTime.UtcNow);

        var totalRespostas = 0;
        var totalQuestoes = 0;
        foreach (var inquerito in inqueritosList)
        {
            totalRespostas += await _unitOfWork.RespostasInquerito.CountByInqueritoAsync(inquerito.Id);
            totalQuestoes += await _unitOfWork.Questoes.CountAsync(q => q.InqueritoId == inquerito.Id);
        }

        var fichasFisicas = await _unitOfWork.FichasFisicas.GetAllAsync();
        var fichasList = fichasFisicas.ToList();
        var totalFichas = fichasList.Count;
        var fichasPreenchidas = fichasList.Count(f => f.Preenchida);

        // Calcular taxa de participação: (Total de Respostas / Total de Destinatários Esperados) × 100
        var totalDestinatariosEsperados = inqueritosList.Sum(i => i.TotalDestinatariosEsperados ?? 0);
        double taxaParticipacao = totalDestinatariosEsperados > 0 
            ? (double)totalRespostas / totalDestinatariosEsperados * 100 
            : 0;

        return new DashboardDto
        {
            TotalInqueritos = totalInqueritos,
            InqueritosAtivos = inqueritosAtivos,
            TotalRespostas = totalRespostas,
            TaxaParticipacao = Math.Round(taxaParticipacao, 2),
            TotalQuestoes = totalQuestoes,
            TotalFichasFisicas = totalFichas,
            FichasPreenchidas = fichasPreenchidas
        };
    }

    public async Task<IEnumerable<InqueritoResumoDto>> GetInqueritosResumoAsync(int? areaId = null)
    {
        var inqueritos = areaId.HasValue
            ? await _unitOfWork.Inqueritos.GetByAreaAsync(areaId.Value)
            : await _unitOfWork.Inqueritos.GetAllAsync();

        var resultado = new List<InqueritoResumoDto>();

        foreach (var inquerito in inqueritos)
        {
            var totalRespostas = await _unitOfWork.RespostasInquerito.CountByInqueritoAsync(inquerito.Id);
            resultado.Add(new InqueritoResumoDto
            {
                Id = inquerito.Id,
                Titulo = inquerito.Titulo,
                AreaNome = inquerito.Area?.Nome ?? "N/A",
                TotalRespostas = totalRespostas,
                DataInicio = inquerito.DataInicio,
                DataFim = inquerito.DataFim,
                Ativo = inquerito.Ativo && inquerito.DataInicio <= DateTime.UtcNow && inquerito.DataFim >= DateTime.UtcNow
            });
        }

        return resultado.OrderByDescending(i => i.DataInicio);
    }
}
