namespace RntSurvey.Domain.Entities;

public class Area : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativa { get; set; } = true;
    public int TotalColaboradores { get; set; } = 0; // Número de colaboradores na área para inquéritos físicos

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    public ICollection<Inquerito> Inqueritos { get; set; } = new List<Inquerito>();
    public ICollection<FichaFisica> FichasFisicas { get; set; } = new List<FichaFisica>();
}
