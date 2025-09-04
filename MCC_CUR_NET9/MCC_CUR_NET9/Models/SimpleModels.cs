namespace MCC_CUR_NET9.Models;

// Modelos simplificados para teste da interface
public class SimpleCandidato
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string NomeCracha { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Grupo { get; set; } = string.Empty;
}

public class SimpleResponsavel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string NomeCracha { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Grupo { get; set; } = string.Empty;
}