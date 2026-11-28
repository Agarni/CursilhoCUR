using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CursilhoCUR.Models;

[Table("Mensagens")]
public class Mensagem
{
    [Key]
    public int MensagemId { get; set; }
    
    [MaxLength(50)]
    public string NomeMensagem { get; set; } = string.Empty;
    
    public bool EhMeditacao { get; set; }
    public bool MensagemAtiva { get; set; }

    // Relacionamentos
    public virtual ICollection<Responsavel> Responsaveis { get; set; } = [];
}