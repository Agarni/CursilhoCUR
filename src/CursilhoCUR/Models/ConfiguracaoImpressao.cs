namespace CursilhoCUR.Models;

/// <summary>Preferências de impressão vinculadas a um cursilho.</summary>
public class ConfiguracaoImpressao
{
    public int CursilhoId { get; set; }
    public Cursilho Cursilho { get; set; } = null!;
    public int LimiteImagemMb { get; set; } = 5;
    public double CrachaLarguraMm { get; set; } = 90;
    public double CrachaAlturaMm { get; set; } = 60;
    public double MargemMm { get; set; } = 10;
    public double EspacamentoMm { get; set; } = 3;
    public string PosicaoImagemCracha { get; set; } = "Superior";
    public double OpacidadeMarcaDagua { get; set; } = 0.15;
    public byte[]? ImagemCracha { get; set; }
    public byte[]? ImagemCapa { get; set; }
    public bool ImprimirCursilhoCapa { get; set; } = true;
    public bool ImprimirPeriodoCapa { get; set; } = true;
    public bool ImprimirTemaLemaCapa { get; set; } = true;
    public string TituloCapaResponsaveis { get; set; } = "RESPONSÁVEL";
    public string TituloCapaQuadrante { get; set; } = "QUADRANTE";
    public string TextoCapa { get; set; } = "MOVIMENTO DE CURSILHOS DE CRISTANDADE";
    public double AlturaImagemCapaMm { get; set; } = 40;
    public string CorNome { get; set; } = "#2196F3";
    public string CorCidade { get; set; } = "#4CAF50";

    public string? Validar()
    {
        if (LimiteImagemMb < 1 || LimiteImagemMb > 25)
            return "O limite de cada imagem deve estar entre 1 e 25 MB.";
        if ((ImagemCracha?.Length ?? 0) > LimiteImagemMb * 1024 * 1024 || (ImagemCapa?.Length ?? 0) > LimiteImagemMb * 1024 * 1024)
            return "Uma imagem excede o limite configurado.";
        if (string.IsNullOrWhiteSpace(TituloCapaQuadrante) || string.IsNullOrWhiteSpace(TextoCapa))
            return "Preencha o título do quadrante e o texto da capa.";
        if (!double.IsFinite(AlturaImagemCapaMm) || AlturaImagemCapaMm < 10 || AlturaImagemCapaMm > 80)
            return "A altura da imagem da capa deve estar entre 10 e 80 mm.";
        if (!System.Text.RegularExpressions.Regex.IsMatch(CorNome ?? "", "^#[0-9A-Fa-f]{6}$") || !System.Text.RegularExpressions.Regex.IsMatch(CorCidade ?? "", "^#[0-9A-Fa-f]{6}$"))
            return "As cores devem estar no formato hexadecimal, por exemplo #2196F3.";
        if (!double.IsFinite(CrachaLarguraMm) || CrachaLarguraMm < 40 || CrachaLarguraMm > 190)
            return "A largura do crachá deve estar entre 40 e 190 mm.";
        if (!double.IsFinite(CrachaAlturaMm) || CrachaAlturaMm < 30 || CrachaAlturaMm > 277)
            return "A altura do crachá deve estar entre 30 e 277 mm.";
        if (!double.IsFinite(MargemMm) || MargemMm < 0 || MargemMm > 30 || CrachaLarguraMm + 2 * MargemMm > 210 || CrachaAlturaMm + 2 * MargemMm > 297)
            return "As medidas do crachá e das margens devem caber em uma folha A4.";
        if (!double.IsFinite(EspacamentoMm) || EspacamentoMm < 0 || EspacamentoMm > 20)
            return "O espaçamento deve estar entre 0 e 20 mm.";
        if (!double.IsFinite(OpacidadeMarcaDagua) || OpacidadeMarcaDagua < 0 || OpacidadeMarcaDagua > 1)
            return "A opacidade deve estar entre 0 e 1.";
        if (PosicaoImagemCracha is not ("Superior" or "Esquerda" or "Direita" or "Marca d'água" or "Sem imagem"))
            return "Selecione uma posição de imagem válida.";
        return null;
    }
}
