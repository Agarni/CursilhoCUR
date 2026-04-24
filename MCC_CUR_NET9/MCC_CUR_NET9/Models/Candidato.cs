    // ...existing code...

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

    [Required(ErrorMessage = "A data de nascimento deve ser preenchida")]
    [Display(Name = "Data de nascimento")]
    public DateTime DataNascimento { get; set; } = DateTime.Today.AddYears(-18);

    public Sexo SexoPessoa { get; set; }
    
    [MaxLength(150)]
    public string? Email { get; set; }
    
    [MaxLength(50)]
    [Display(Name = "Telefone (Celular - WhatsApp)")]
    public string? Telefones { get; set; }

    [Display(Name = "Estado civil")]
    public EstadoCivil EstadoCivil { get; set; }
    
    [MaxLength(50)]
    [Display(Name = "Profissão (Aposentado ou Funcionário Público: informar atividade atual ou última exercida)")]
    public string? Profissao { get; set; }
    
    public NivelEscolaridade Escolaridade { get; set; }

    // Candidato específico
    [MaxLength(20)]
    public string? NomeCracha { get; set; }
    
    [MaxLength(50)]
    public string? Paroquia { get; set; }

    public bool SacramentoBatismo { get; set; }
    public bool SacramentoEucaristia { get; set; }
    public bool SacramentoCrisma { get; set; }
    public bool SacramentoOrdemMatrimonio { get; set; }

    [Display(Name = "Participa de pastoral?")]
    public string? PastoralQueParticipa { get; set; }

    [MaxLength(100)]
    [Display(Name = "Restrição alimentar")]
    public string? RestricaoAlimentar { get; set; }

    [MaxLength(20)]
    public string? NumeroQuarto { get; set; }
    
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
            var hoje = DateTime.Today;
            var idade = (hoje.Year - DataNascimento.Year);
            if (DataNascimento > hoje)
                idade--;

            return idade;
        }
    }

    [NotMapped]
    public string? Observacoes { get; set; }
    public Candidato Clone()
    {
        return new Candidato
        {
            Id = this.Id,
            CursilhoId = this.CursilhoId,
            Nome = this.Nome,
            DataNascimento = this.DataNascimento,
            SexoPessoa = this.SexoPessoa,
            Email = this.Email,
            Telefones = this.Telefones,
            EstadoCivil = this.EstadoCivil,
            Profissao = this.Profissao,
            Escolaridade = this.Escolaridade,
            NomeCracha = this.NomeCracha,
            Paroquia = this.Paroquia,
            SacramentoBatismo = this.SacramentoBatismo,
            SacramentoEucaristia = this.SacramentoEucaristia,
            SacramentoCrisma = this.SacramentoCrisma,
            SacramentoOrdemMatrimonio = this.SacramentoOrdemMatrimonio,
            PastoralQueParticipa = this.PastoralQueParticipa,
            RestricaoAlimentar = this.RestricaoAlimentar,
            NumeroQuarto = this.NumeroQuarto,
            NomePadrinho = this.NomePadrinho,
            CURPadrinho = this.CURPadrinho,
            PadrinhoTelefones = this.PadrinhoTelefones,
            PadrinhoParoquia = this.PadrinhoParoquia,
            GrupoId = this.GrupoId,
            CandidatoCidadeId = this.CandidatoCidadeId,
            PadrinhoCidadeId = this.PadrinhoCidadeId,
            CandidatoCidade = this.CandidatoCidade,
            PadrinhoCidade = this.PadrinhoCidade,
            Grupo = this.Grupo,
            Cursilho = this.Cursilho,
            Observacoes = this.Observacoes
        };
    }
}