using RntSurvey.Domain.Enums;

namespace RntSurvey.Domain.Entities;

public class Usuario : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Role Role { get; set; }
    public int? AreaId { get; set; }
    public bool Ativo { get; set; } = true;

    public Area? Area { get; set; }
    public ICollection<Inquerito> InqueritosCriados { get; set; } = new List<Inquerito>();
}
