using CursilhoCUR.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SkiaSharp;

namespace CursilhoCUR.Reports;

public class CrachasReport : BaseQuestPDFReport
{
    private readonly ConfiguracaoImpressao _config;

    public CrachasReport(List<Candidato> candidatos, string corNome = "#2196F3", string corCidade = "#4CAF50", bool imprimeCandidatos = true, ConfiguracaoImpressao? configuracao = null) : base(candidatos)
        => _config = configuracao ?? new ConfiguracaoImpressao { CorNome = corNome, CorCidade = corCidade };

    public override byte[] GeneratePDF()
    {
        var erro = _config.Validar();
        if (erro != null) throw new ArgumentException(erro);
        var largura = (float)_config.CrachaLarguraMm;
        var altura = (float)_config.CrachaAlturaMm;
        var margem = (float)_config.MargemMm;
        var espaco = (float)_config.EspacamentoMm;
        var colunas = Math.Max(1, (int)Math.Floor((210 - 2 * margem + espaco) / (largura + espaco)));
        var imagem = _config.ImagemCracha ?? Helpers.Helpers.LoadLogoBytes();
        if (imagem != null && _config.PosicaoImagemCracha == "Marca d'água")
            imagem = AplicarOpacidade(imagem, _config.OpacidadeMarcaDagua);

        return Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(margem, Unit.Millimetre);
            page.Content().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    for (var i = 0; i < colunas; i++)
                    {
                        columns.ConstantColumn(largura, Unit.Millimetre);
                        if (i < colunas - 1) columns.ConstantColumn(espaco, Unit.Millimetre);
                    }
                });
                for (var i = 0; i < _candidatos.Count; i++)
                {
                    if (i > 0 && i % colunas == 0)
                        table.Cell().ColumnSpan((uint)(colunas * 2 - 1)).Height(espaco, Unit.Millimetre);
                    if (i % colunas != 0) table.Cell();
                    var pessoa = _candidatos[i];
                    table.Cell().Height(altura, Unit.Millimetre).Border(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(5).Layers(layers =>
                    {
                        if (imagem != null && _config.PosicaoImagemCracha != "Sem imagem")
                        {
                            var layer = layers.Layer();
                            if (_config.PosicaoImagemCracha == "Marca d'água")
                                layer.AlignCenter().AlignMiddle().Width(largura * 0.60f, Unit.Millimetre).Height(altura * 0.60f, Unit.Millimetre).Image(imagem).FitArea();
                            else
                            {
                                var alinhado = _config.PosicaoImagemCracha == "Esquerda" ? layer.AlignLeft() : _config.PosicaoImagemCracha == "Direita" ? layer.AlignRight() : layer.AlignCenter();
                                alinhado.AlignTop().Width(largura * 0.23f, Unit.Millimetre).Height(altura * 0.23f, Unit.Millimetre).Image(imagem).FitArea();
                            }
                        }
                        layers.PrimaryLayer().AlignMiddle().PaddingTop(_config.PosicaoImagemCracha == "Superior" ? altura * 0.2f : 0, Unit.Millimetre).PaddingHorizontal(4).ScaleToFit().Column(c =>
                        {
                            c.Item().AlignCenter().Text(string.IsNullOrWhiteSpace(pessoa.NomeCracha) ? pessoa.Nome : pessoa.NomeCracha).FontSize(16).Bold().FontColor(_config.CorNome);
                            c.Item().PaddingTop(4).AlignCenter().Text(pessoa.CandidatoCidade?.NomeCidade ?? "").FontSize(11).FontColor(_config.CorCidade);
                            if (pessoa.Grupo != null && !pessoa.Grupo.Nome.Contains('#'))
                                c.Item().PaddingTop(3).AlignCenter().Text(pessoa.Grupo.Nome).FontSize(9).FontColor(Colors.Grey.Darken2);
                        });
                    });
                }
            });
        })).GeneratePdf();
    }

    private static byte[] AplicarOpacidade(byte[] imagem, double opacidade)
    {
        using var origem = SKBitmap.Decode(imagem) ?? throw new ArgumentException("Imagem de crachá inválida.");
        using var bitmap = new SKBitmap(origem.Width, origem.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Transparent);
        using var paint = new SKPaint { Color = SKColors.White.WithAlpha((byte)Math.Round(255 * opacidade)) };
        canvas.DrawBitmap(origem, 0, 0, paint);
        using var img = SKImage.FromBitmap(bitmap);
        using var data = img.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
}
