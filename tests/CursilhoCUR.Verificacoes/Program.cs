using CursilhoCUR.Dados;
using CursilhoCUR.Models;
using CursilhoCUR.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

var arquivo = Path.Combine(Path.GetTempPath(), $"mcc-verificacao-{Guid.NewGuid():N}.db");
try
{
    var options = new DbContextOptionsBuilder<CursilhoDbContext>().UseSqlite($"Data Source={arquivo}").Options;
    var factory = new Factory(options);
    await using (var db = factory.CreateDbContext())
    {
        await db.Database.MigrateAsync();
        db.Cidades.Add(new Cidade { NomeCidade = "Cidade de teste", CidadeAtiva = true });
        db.Cursilhos.Add(new Cursilho { DescricaoCursilho = "Cursilho de teste", DataInicioCUR = new DateTime(2027, 5, 10), DataFimCUR = new DateTime(2027, 5, 12) });
        db.Mensagens.AddRange(new Mensagem { NomeMensagem = "Com vínculo" }, new Mensagem { NomeMensagem = "Sem vínculo" });
        await db.SaveChangesAsync();
        db.Responsaveis.Add(new Responsavel { Nome = "Responsável de teste", CidadeId = 1, CursilhoId = 1, MensagemId = 1 });
        await db.SaveChangesAsync();
    }

    var service = new MensagemService(factory);
    Assert(await service.PossuiResponsaveisAsync(1), "Vínculo persistido deve ser encontrado.");
    Assert(!await service.PossuiResponsaveisAsync(2), "Mensagem sem vínculo não deve ser bloqueada.");
    try { await service.DeleteMensagemAsync(1); throw new Exception("Exclusão com vínculo foi permitida."); }
    catch (InvalidOperationException) { }
    await service.DeleteMensagemAsync(2);
    await using (var db = factory.CreateDbContext())
    {
        Assert(await db.Mensagens.AnyAsync(m => m.MensagemId == 1), "Mensagem vinculada deve permanecer.");
        Assert(!await db.Mensagens.AnyAsync(m => m.MensagemId == 2), "Mensagem sem vínculo deve ser excluída.");
        Assert(await db.Responsaveis.AnyAsync(r => r.MensagemId == 1), "Vínculo deve permanecer.");
    }
    Assert(ValidacaoCadastro.PrimeiroErro(new Grupo { Nome = new string('a', 51) }) != null, "Limite do nome deve ser validado.");
    Assert(ValidacaoCadastro.PrimeiroErro(new Grupo { Nome = "Grupo válido" }) == null, "Nome válido deve ser aceito.");
    var cultura = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");
    Assert(ValidacaoCadastro.TaxaValida("15,50", cultura, out var taxa) && taxa == 15.50m, "Taxa válida deve ser aceita.");
    foreach (var texto in new[] { "abc", "-1", "1,234", "100000000" })
        Assert(!ValidacaoCadastro.TaxaValida(texto, cultura, out _), $"Taxa inválida aceita: {texto}");
    var inicio = new DateTime(2027, 5, 10);
    Assert(ValidacaoCadastro.PeriodosValidos(inicio.AddDays(-10), inicio.AddDays(-1), inicio, inicio.AddDays(2)), "Períodos válidos devem ser aceitos.");
    Assert(!ValidacaoCadastro.PeriodosValidos(inicio.AddDays(-10), inicio, inicio, inicio.AddDays(2)), "Inscrições não podem terminar no dia do cursilho.");
    Assert(!ValidacaoCadastro.PeriodosValidos(inicio.AddDays(-1), inicio.AddDays(-2), inicio, inicio.AddDays(2)), "Inscrições não podem terminar antes de começar.");
    var pdf = new PdfReportService().GerarListaCursilhistasSimples(new List<Candidato>
    {
        new() { Nome = "Cursilhista de teste", CandidatoCidade = new Cidade { NomeCidade = "Cidade de teste" } }
    });
    Assert(pdf.Length > 5 && System.Text.Encoding.ASCII.GetString(pdf, 0, 5) == "%PDF-", "Relatório deve gerar um PDF válido.");

    var eventoPdf = new Cursilho { DescricaoCursilho = "Cursilho de teste", DataInicioCUR = inicio, DataFimCUR = inicio.AddDays(2) };
    var cidadePdf = new Cidade { NomeCidade = "Cidade de teste" };
    var grupoPdf = new Grupo { GrupoId = 1, Nome = "Grupo de teste" };
    var pessoaPdf = new Candidato { Nome = "Nome de teste", NomeCracha = "Nome", Cursilho = eventoPdf, CandidatoCidade = cidadePdf, Grupo = grupoPdf, GrupoId = 1 };
    var relatoriosPdf = new PdfReportService();
    var crachasCandidatos = relatoriosPdf.GerarCrachas(new List<Candidato> { pessoaPdf });
    var crachasEquipe = relatoriosPdf.GerarCrachasResponsaveis(new List<Responsavel> { new() { Nome = "Equipe de teste", Cursilho = eventoPdf, Cidade = cidadePdf, Grupo = grupoPdf } }, "#2196F3", "#4CAF50");
    var capas = relatoriosPdf.GerarCapasPastas(new List<Candidato> { pessoaPdf, new() { Nome = "Outra pessoa", Cursilho = eventoPdf, CandidatoCidade = cidadePdf, Grupo = new Grupo { GrupoId = 2, Nome = "Outro grupo" }, GrupoId = 2 } });
    foreach (var gerado in new[] { crachasCandidatos, crachasEquipe, capas })
        Assert(gerado.Length > 5 && System.Text.Encoding.ASCII.GetString(gerado, 0, 5) == "%PDF-", "Crachás e capas devem gerar PDFs válidos.");

    using var bitmapTeste = new SkiaSharp.SKBitmap(10, 10);
    bitmapTeste.Erase(SkiaSharp.SKColors.Blue);
    using var imagemSkia = SkiaSharp.SKImage.FromBitmap(bitmapTeste);
    using var imagemCodificada = imagemSkia.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
    var imagemTeste = imagemCodificada.ToArray();
    var config = new ConfiguracaoImpressao { CursilhoId = 1, CrachaLarguraMm = 85, CrachaAlturaMm = 55, ImagemCracha = imagemTeste, ImagemCapa = imagemTeste, PosicaoImagemCracha = "Marca d'água", TituloCapaResponsaveis = "EQUIPE DE VANGUARDA" };
    Assert(config.Validar() == null, "Configuração válida deve ser aceita.");
    var configInvalida = new ConfiguracaoImpressao { CrachaLarguraMm = 190, MargemMm = 20 };
    Assert(configInvalida.Validar() != null, "Crachá que ultrapassa a folha deve ser recusado.");
    await using (var db = factory.CreateDbContext()) { db.ConfiguracoesImpressao.Add(config); await db.SaveChangesAsync(); }
    await using (var db = factory.CreateDbContext())
    {
        var salvo = await db.ConfiguracoesImpressao.SingleAsync(c => c.CursilhoId == 1);
        Assert(salvo.CrachaLarguraMm == 85 && salvo.TituloCapaResponsaveis == "EQUIPE DE VANGUARDA" && salvo.ImagemCapa!.SequenceEqual(imagemTeste), "As preferências e a imagem devem persistir no cursilho.");
    }
    await using (var db = factory.CreateDbContext())
    {
        var salvo = await db.ConfiguracoesImpressao.SingleAsync(c => c.CursilhoId == 1);
        salvo.ImprimirCursilhoCapa = false;
        salvo.ImprimirPeriodoCapa = false;
        salvo.ImprimirTemaLemaCapa = false;
        await db.SaveChangesAsync();
    }
    await using (var db = factory.CreateDbContext())
    {
        var salvo = await db.ConfiguracoesImpressao.SingleAsync(c => c.CursilhoId == 1);
        Assert(!salvo.ImprimirCursilhoCapa && !salvo.ImprimirPeriodoCapa && !salvo.ImprimirTemaLemaCapa, "As opções desmarcadas devem persistir.");
    }
    int outroCursilhoId;
    await using (var db = factory.CreateDbContext())
    {
        var outro = new Cursilho { DescricaoCursilho = "Outro cursilho", DataInicioCUR = inicio, DataFimCUR = inicio.AddDays(2) };
        db.Cursilhos.Add(outro);
        await db.SaveChangesAsync();
        outroCursilhoId = outro.CursilhoId;
        db.ConfiguracoesImpressao.Add(new ConfiguracaoImpressao { CursilhoId = outroCursilhoId, ImprimirCursilhoCapa = false, ImprimirPeriodoCapa = false, ImprimirTemaLemaCapa = false });
        await db.SaveChangesAsync();
    }
    await using (var db = factory.CreateDbContext())
    {
        var salvo = await db.ConfiguracoesImpressao.SingleAsync(c => c.CursilhoId == outroCursilhoId);
        Assert(!salvo.ImprimirCursilhoCapa && !salvo.ImprimirPeriodoCapa && !salvo.ImprimirTemaLemaCapa, "As opções desmarcadas devem persistir em uma configuração nova.");
    }
    var crachasPersonalizados = relatoriosPdf.GerarCrachasPersonalizados(Enumerable.Repeat(pessoaPdf, 6).ToList(), config);
    var responsaveisPdf = new List<Responsavel> { new() { Nome = "Responsável de teste", EquipeFuncional = "Liturgia", Funcao = "Sacristão", NomeCracha = "Nome do crachá", Cidade = cidadePdf, Equipe = Equipe.Vanguarda, Cursilho = eventoPdf } };
    var capasResponsaveis = relatoriosPdf.GerarCapasResponsaveis(eventoPdf, responsaveisPdf, config);
    var capaQuadrante = relatoriosPdf.GerarCapaQuadrante(eventoPdf, config);
    var eventoLongo = new Cursilho { DescricaoCursilho = "CURSILHO TESTE", DataInicioCUR = inicio, DataFimCUR = inicio.AddDays(2), TemaCursilho = "TEMA TESTE " + new string('T', 270), LemaCursilho = "LEMA TESTE " + new string('L', 270) };
    var duasPessoas = new List<Responsavel> { responsaveisPdf[0], new() { Nome = "Outro nome", Cidade = cidadePdf, EquipeFuncional = "Equipe", Funcao = "Função" } };
    for (var opcoes = 0; opcoes < 8; opcoes++)
    {
        var configCapa = new ConfiguracaoImpressao { ImprimirCursilhoCapa = (opcoes & 1) != 0, ImprimirPeriodoCapa = (opcoes & 2) != 0, ImprimirTemaLemaCapa = (opcoes & 4) != 0 };
        var pdfCapa = relatoriosPdf.GerarCapasResponsaveis(eventoLongo, duasPessoas, configCapa);
        Assert(pdfCapa.Length > 5 && System.Text.Encoding.ASCII.GetString(pdfCapa, 0, 5) == "%PDF-", "Todas as combinações de capa devem gerar PDF.");
    }


    foreach (var gerado in new[] { crachasPersonalizados, capasResponsaveis, capaQuadrante })
        Assert(gerado.Length > 5 && System.Text.Encoding.ASCII.GetString(gerado, 0, 5) == "%PDF-", "Documentos personalizados devem gerar PDF válido.");
    var diretorioMerge = Path.Combine(Path.GetTempPath(), "teste-pdf-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(diretorioMerge);
    try
    {
        var capaPath = Path.Combine(diretorioMerge, "capa.pdf");
        var relatorioPath = Path.Combine(diretorioMerge, "relatorio.pdf");
        var destinoPath = Path.Combine(diretorioMerge, "resultado.pdf");
        await File.WriteAllBytesAsync(capaPath, capaQuadrante);
        await File.WriteAllBytesAsync(relatorioPath, pdf);
        QuestPDF.Fluent.DocumentOperation.LoadFile(capaPath).MergeFile(relatorioPath).Save(destinoPath);
        Assert(new FileInfo(destinoPath).Length > 5, "A capa e o quadrante devem ser combinados.");
    }
    finally { Directory.Delete(diretorioMerge, true); }

    var arquivoAntigo = Path.Combine(Path.GetTempPath(), $"mcc-migracao-{Guid.NewGuid():N}.db");
    try
    {
        var antigasOpcoes = new DbContextOptionsBuilder<CursilhoDbContext>().UseSqlite($"Data Source={arquivoAntigo}").Options;
        await using var antigo = new CursilhoDbContext(antigasOpcoes);
        await antigo.GetService<IMigrator>().MigrateAsync("20260621014817_AddNumeroQuartoToResponsaveis");
        await antigo.Database.ExecuteSqlRawAsync("INSERT INTO Cursilhos (DescricaoCursilho, DataInicioCUR, DataFimCUR, TaxaResponsavel, TaxaCursilhista) VALUES ('Cursilho anterior', '2027-05-10', '2027-05-12', '0', '0')");
        await antigo.Database.MigrateAsync();
        var preservado = await antigo.Cursilhos.SingleAsync();
        Assert(preservado.DescricaoCursilho == "Cursilho anterior" && preservado.DataInicioCUR == inicio && preservado.DataInicioInscricoes == null && preservado.DataFimInscricoes == null, "Migração deve preservar os dados anteriores.");
    }
    finally
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(arquivoAntigo)) File.Delete(arquivoAntigo);
    }
    Console.WriteLine("Verificações concluídas com sucesso.");
}
finally
{
    SqliteConnection.ClearAllPools();
    if (File.Exists(arquivo)) File.Delete(arquivo);
}

static void Assert(bool condicao, string mensagem)
{
    if (!condicao) throw new Exception(mensagem);
}

sealed class Factory(DbContextOptions<CursilhoDbContext> options) : IDbContextFactory<CursilhoDbContext>
{
    public CursilhoDbContext CreateDbContext() => new(options);
}
