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

    // Igualdade por CidadeId — necessário para SelectedItem do ComboBox funcionar
    public override bool Equals(object? obj)
    {
        if (obj is Cidade outra)
            return CidadeId == outra.CidadeId && CidadeId != 0;
        return false;
    }

    public override int GetHashCode() => CidadeId.GetHashCode();

    public override string ToString() => NomeCidade;
}