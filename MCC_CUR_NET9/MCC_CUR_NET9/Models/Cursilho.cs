using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MCC_CUR_NET9.Models;

[Table("Cursilhos")]
public class Cursilho
{
    public int CursilhoId { get; set; }
    
    [MaxLength(200)]
    [Required(ErrorMessage = "Nome do cursilho deve ser informado")]
    public string DescricaoCursilho { get; set; } = string.Empty;
    
    [MaxLength(300)]
    public string? TemaCursilho { get; set; }
    
    [MaxLength(300)]
    public string? LemaCursilho { get; set; }
    
    public DateTime DataInicioCUR { get; set; }
    public DateTime DataFimCUR { get; set; }
    public int CidadeId { get; set; }

    // Relacionamentos
    public virtual Cidade Cidade { get; set; } = null!;
    public virtual ICollection<Responsavel> Responsaveis { get; set; } = new List<Responsavel>();
    public virtual ICollection<Candidato> Candidatos { get; set; } = new List<Candidato>();
    public virtual ICollection<Grupo> Grupos { get; set; } = new List<Grupo>();
}