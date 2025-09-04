using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MCC_CUR_NET9.Models;

[Table("Candidatos")]
public class Candidato
{
    // Classe Pessoa
    public int Id { get; set; }
    public int CursilhoId { get; set; }
    
    [Required(ErrorMessage = "O nome deve ser preenchido")]
    [MaxLength(100, ErrorMessage = "Nome não pode ser superior a 100 caracteres")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Data de nascimento")]
    public DateTime? DataNascimento { get; set; }

    public Sexo SexoPessoa { get; set; }
    
    [MaxLength(150)]
    public string? Email { get; set; }
    
    [MaxLength(50)]
    [Display(Name = "Telefone (Celular - WhatsApp)")]
    public string? Telefones { get; set; }

    [Display(Name = "Estado civil")]
    public EstadoCivil EstadoCivil { get; set; }
    
    [MaxLength(50)]
    [Display(Name = "Profissão")]
    public string? Profissao { get; set; }
    
    public NivelEscolaridade Escolaridade { get; set; }

    // Candidato específico
    [MaxLength(20)]
    public string? NomeCracha { get; set; }
    
    [MaxLength(50)]
    public string? Paroquia { get; set; }
    
    [MaxLength(100)]
    [Display(Name = "Restrição alimentar")]
    public string? RestricaoAlimentar { get; set; }
    
    [MaxLength(50)]
    public string? NomePadrinho { get; set; }
    
    [MaxLength(50)]
    [Display(Name = "CUR do padrinho")]
    public string? CURPadrinho { get; set; }
    
    [MaxLength(50)]
    public string? PadrinhoTelefones { get; set; }
    
    [MaxLength(50)]
    public string? PadrinhoParoquia { get; set; }
    
    public int GrupoId { get; set; }
    public int CandidatoCidadeId { get; set; }
    public int PadrinhoCidadeId { get; set; }

    // Relacionamentos
    [Required(ErrorMessage = "Informe a cidade do candidato")]
    public virtual Cidade CandidatoCidade { get; set; } = null!;
    
    [Required(ErrorMessage = "Informe a cidade do padrinho")]
    public virtual Cidade PadrinhoCidade { get; set; } = null!;
    
    public virtual Grupo Grupo { get; set; } = null!;
    public virtual Cursilho Cursilho { get; set; } = null!;

    // Campos calculados
    [NotMapped]
    public int? Idade
    {
        get
        {
            if (DataNascimento != null)
            {
                var hoje = DateTime.Today;
                var idade = (hoje.Year - DataNascimento.Value.Year);
                if (DataNascimento.Value > hoje)
                    idade--;

                return idade;
            }

            return null;
        }
    }

    [NotMapped]
    public string? Observacoes { get; set; }
}