using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MCC_CUR_NET9.Models;

[Table("Cidades")]
public class Cidade
{
    public int CidadeId { get; set; }
    
    [MaxLength(70)]
    public string NomeCidade { get; set; } = string.Empty;
    
    public bool CidadeAtiva { get; set; }

    // Relacionamentos
    public virtual ICollection<Cursilho> Cursilhos { get; set; } = new List<Cursilho>();
    public virtual ICollection<Candidato> CidadeCandidatos { get; set; } = new List<Candidato>();
    public virtual ICollection<Candidato> CidadePadrinhos { get; set; } = new List<Candidato>();
    public virtual ICollection<Responsavel> CidadeResponsaveis { get; set; } = new List<Responsavel>();
}