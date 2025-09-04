using System.ComponentModel.DataAnnotations.Schema;

namespace MCC_CUR_NET9.Models;

[NotMapped]
public class CursilhistaDTO
{
    public string Nome { get; set; } = string.Empty;
    public string NomeCracha { get; set; } = string.Empty;
    public string CursilhoRealizado { get; set; } = string.Empty;
    public string? Telefones { get; set; }
    public string? Email { get; set; }
    public string NomeCidade { get; set; } = string.Empty;
    public string? NomeGrupo { get; set; }
    public Equipe EquipeAtuacao { get; set; }
    public string? DescricaoFuncao { get; set; }
    public string? EquipeFuncional { get; set; }
    public string? Mensagem { get; set; }
}