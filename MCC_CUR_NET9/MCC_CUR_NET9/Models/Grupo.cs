using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MCC_CUR_NET9.Models;

[Table("Grupos")]
public class Grupo
{
    public int GrupoId { get; set; }
    
    [Required(ErrorMessage = "O nome deve ser preenchido")]
    [MaxLength(50)]
    public string Nome { get; set; } = string.Empty;
    
    public int CursilhoId { get; set; }

    // Relacionamentos
    public virtual Cursilho Cursilho { get; set; } = null!;
    public virtual ICollection<Responsavel> Responsaveis { get; set; } = new List<Responsavel>();
    public virtual ICollection<Candidato> Candidatos { get; set; } = new List<Candidato>();
}