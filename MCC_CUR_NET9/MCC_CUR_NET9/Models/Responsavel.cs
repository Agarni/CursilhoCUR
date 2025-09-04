using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MCC_CUR_NET9.Models;

[Table("Responsaveis")]
public class Responsavel
{
    // Classe Pessoa
    public int Id { get; set; }
    public int CursilhoId { get; set; }
    
    [Required(ErrorMessage = "O nome deve ser preenchido")]
    [MaxLength(100, ErrorMessage = "Nome não pode ser superior a 100 caracteres")]
    public string Nome { get; set; } = string.Empty;
    
    public DateTime? DataNascimento { get; set; }
    public Sexo SexoPessoa { get; set; }
    
    [MaxLength(300, ErrorMessage = "Endereço não pode ser superior a 300 caracteres")]
    public string? Endereco { get; set; }
    
    [MaxLength(150, ErrorMessage = "E-mail não pode ser superior a 150 caracteres")]
    public string? Email { get; set; }
    
    [MaxLength(50, ErrorMessage = "Nºs telefone não podem ser superiores a 50 caracteres")]
    public string? Telefones { get; set; }
    
    public EstadoCivil EstadoCivil { get; set; }
    
    [MaxLength(50)]
    public string? Profissao { get; set; }
    
    public NivelEscolaridade Escolaridade { get; set; }

    // Responsável específico
    [MaxLength(20)]
    public string? NomeCracha { get; set; }
    
    public TipoFuncao TipoFuncao { get; set; }
    
    [MaxLength(30)]
    public string? Funcao { get; set; }
    
    public Equipe Equipe { get; set; }
    
    [MaxLength(30)]
    public string? EquipeFuncional { get; set; }
    
    [Description("Cursilho que fez")]
    [MaxLength(50)]
    public string? NomeCUR { get; set; }
    
    public int AnoCUR { get; set; }
    public int MensagemId { get; set; }
    public int GrupoId { get; set; }
    public int CidadeId { get; set; }
    public bool EhResponsavelGrupo { get; set; }

    // Relacionamentos
    public virtual Cursilho Cursilho { get; set; } = null!;
    public virtual Mensagem Mensagem { get; set; } = null!;
    public virtual Grupo Grupo { get; set; } = null!;
    public virtual Cidade Cidade { get; set; } = null!;

    public Responsavel()
    {
        TipoFuncao = TipoFuncao.Responsavel;
        EstadoCivil = EstadoCivil.Solteiro;
        Equipe = Equipe.Vanguarda;
    }
}