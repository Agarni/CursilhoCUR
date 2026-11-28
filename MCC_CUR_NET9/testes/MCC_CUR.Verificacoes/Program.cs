using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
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
