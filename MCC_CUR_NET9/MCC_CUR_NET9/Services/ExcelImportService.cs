using ClosedXML.Excel;
using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MCC_CUR_NET9.Services;

public class ImportResult
{
    public int CandidatosImportados { get; set; }
    public int ResponsaveisImportados { get; set; }
    public int CidadesCriadas { get; set; }
    public List<string> Erros { get; set; } = new();
    public List<string> Avisos { get; set; } = new();
}

public class ExcelImportService
{
    private readonly IDbContextFactory<CursilhoDbContext> _contextFactory;

    public ExcelImportService(IDbContextFactory<CursilhoDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<ImportResult> ImportarAsync(string filePath, int cursilhoId)
    {
        var result = new ImportResult();

        using var workbook = new XLWorkbook(filePath);
        await using var db = await _contextFactory.CreateDbContextAsync();

        var cidadesExistentes = await db.Cidades.ToListAsync();
        var cidadeDict = cidadesExistentes.ToDictionary(c => c.NomeCidade.Trim().ToUpperInvariant(), c => c);

        var gruposExistentes = await db.Grupos.Where(g => g.CursilhoId == cursilhoId).ToListAsync();

        if (TryGetWorksheetByCandidates(workbook, out var wsCandidatos, "Fichas Candidatos"))
        {
            await ImportarCandidatos(wsCandidatos, cursilhoId, db, cidadeDict, gruposExistentes, result);
        }
        else
        {
            result.Erros.Add($"Aba 'Fichas Candidatos' não encontrada no arquivo. Abas disponíveis: {string.Join(", ", workbook.Worksheets.Select(w => w.Name))}");
        }

        if (TryGetWorksheetByCandidates(workbook, out var wsResponsaveis, "Fichas Responsveis", "Fichas Responsáveis"))
        {
            await ImportarResponsaveis(wsResponsaveis, cursilhoId, db, cidadeDict, result);
        }
        else
        {
            result.Erros.Add($"Aba 'Fichas Responsáveis' não encontrada no arquivo. Abas disponíveis: {string.Join(", ", workbook.Worksheets.Select(w => w.Name))}");
        }

        await db.SaveChangesAsync();
        return result;
    }

    private async Task ImportarCandidatos(IXLWorksheet ws, int cursilhoId, CursilhoDbContext db,
        Dictionary<string, Cidade> cidadeDict, List<Grupo> grupos, ImportResult result)
    {
        var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

        for (int row = 2; row <= lastRow; row++)
        {
            try
            {
                var nome = ws.Cell(row, 2).GetString()?.Trim(); // B - NOME COMPLETO
                if (string.IsNullOrWhiteSpace(nome)) continue;

                var cidadeNome = ws.Cell(row, 1).GetString()?.Trim(); // A - CIDADE
                var cidade = await ObterOuCriarCidade(cidadeNome, db, cidadeDict, result);

                // Criar um grupo padrão se necessário
                var grupo = grupos.FirstOrDefault();
                if (grupo == null)
                {
                    grupo = new Grupo { Nome = "Sem Grupo", CursilhoId = cursilhoId };
                    db.Grupos.Add(grupo);
                    await db.SaveChangesAsync();
                    grupos.Add(grupo);
                }

                var candidato = new Candidato
                {
                    CursilhoId = cursilhoId,
                    Nome = nome,
                    NomeCracha = ws.Cell(row, 3).GetString()?.Trim(), // C
                    DataNascimento = ParseDate(ws.Cell(row, 4)), // D
                    Telefones = ws.Cell(row, 5).GetString()?.Trim(), // E
                    Profissao = ws.Cell(row, 6).GetString()?.Trim(), // F
                    Escolaridade = ParseEscolaridade(ws.Cell(row, 7).GetString()?.Trim()), // G
                    EstadoCivil = ParseEstadoCivil(ws.Cell(row, 8).GetString()?.Trim()), // H
                    RestricaoAlimentar = ws.Cell(row, 10).GetString()?.Trim(), // J
                    Observacoes = ws.Cell(row, 11).GetString()?.Trim(), // K
                    SexoPessoa = Sexo.Masculino,
                    CandidatoCidadeId = cidade.CidadeId,
                    PadrinhoCidadeId = cidade.CidadeId, // padrão: mesma cidade
                    GrupoId = grupo.GrupoId,
                };

                // Sacramentos (coluna I)
                var sacramentos = ws.Cell(row, 9).GetString()?.ToUpperInvariant() ?? "";
                candidato.SacramentoBatismo = sacramentos.Contains("BATISMO");
                candidato.SacramentoEucaristia = sacramentos.Contains("EUCARISTIA");
                candidato.SacramentoCrisma = sacramentos.Contains("CRISMA");
                candidato.SacramentoOrdemMatrimonio = sacramentos.Contains("ORDEM") || sacramentos.Contains("MATRIM");

                db.Candidatos.Add(candidato);
                result.CandidatosImportados++;
            }
            catch (Exception ex)
            {
                result.Erros.Add($"Erro na linha {row} (Candidatos): {ex.Message}");
            }
        }
    }

    private async Task ImportarResponsaveis(IXLWorksheet ws, int cursilhoId, CursilhoDbContext db,
        Dictionary<string, Cidade> cidadeDict, ImportResult result)
    {
        var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

        for (int row = 2; row <= lastRow; row++)
        {
            try
            {
                var nome = ws.Cell(row, 2).GetString()?.Trim(); // B - NOME COMPLETO
                if (string.IsNullOrWhiteSpace(nome)) continue;

                var cidadeNome = ws.Cell(row, 1).GetString()?.Trim(); // A - CIDADE
                var cidade = await ObterOuCriarCidade(cidadeNome, db, cidadeDict, result);

                var responsavel = new Responsavel
                {
                    CursilhoId = cursilhoId,
                    Nome = nome,
                    NomeCracha = ws.Cell(row, 3).GetString()?.Trim(), // C
                    DataNascimento = ParseDateNullable(ws.Cell(row, 4)), // D
                    Telefones = ws.Cell(row, 5).GetString()?.Trim(), // E
                    Profissao = ws.Cell(row, 6).GetString()?.Trim(), // F
                    Escolaridade = ParseEscolaridade(ws.Cell(row, 7).GetString()?.Trim()), // G
                    EstadoCivil = ParseEstadoCivil(ws.Cell(row, 8).GetString()?.Trim()), // H
                    Equipe = ParseEquipe(ws.Cell(row, 9).GetString()?.Trim()), // I
                    SexoPessoa = Sexo.Masculino,
                    CidadeId = cidade.CidadeId,
                    TipoFuncao = TipoFuncao.Responsavel,
                };

                db.Responsaveis.Add(responsavel);
                result.ResponsaveisImportados++;
            }
            catch (Exception ex)
            {
                result.Erros.Add($"Erro na linha {row} (Responsáveis): {ex.Message}");
            }
        }
    }

    private async Task<Cidade> ObterOuCriarCidade(string? cidadeNome, CursilhoDbContext db,
        Dictionary<string, Cidade> cidadeDict, ImportResult result)
    {
        if (string.IsNullOrWhiteSpace(cidadeNome))
            cidadeNome = "Não informada";

        var key = cidadeNome.Trim().ToUpperInvariant();

        if (cidadeDict.TryGetValue(key, out var cidade))
            return cidade;

        // Criar nova cidade
        cidade = new Cidade { NomeCidade = cidadeNome.Trim(), CidadeAtiva = true };
        db.Cidades.Add(cidade);
        await db.SaveChangesAsync(); // para gerar o Id
        cidadeDict[key] = cidade;
        result.CidadesCriadas++;
        result.Avisos.Add($"Cidade '{cidadeNome}' criada automaticamente.");

        return cidade;
    }

    private DateTime ParseDate(IXLCell cell)
    {
        try
        {
            if (cell.DataType == XLDataType.DateTime)
                return cell.GetDateTime();
            if (DateTime.TryParse(cell.GetString(), out var dt))
                return dt;
        }
        catch { }
        return DateTime.Today.AddYears(-30);
    }

    private DateTime? ParseDateNullable(IXLCell cell)
    {
        try
        {
            if (cell.DataType == XLDataType.DateTime)
                return cell.GetDateTime();
            if (DateTime.TryParse(cell.GetString(), out var dt))
                return dt;
        }
        catch { }
        return null;
    }

    private EstadoCivil ParseEstadoCivil(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return EstadoCivil.Solteiro;
        var v = valor.ToUpperInvariant().Trim();
        return v switch
        {
            "CASADO" or "CASADA" => EstadoCivil.Casado,
            "SOLTEIRO" or "SOLTEIRA" => EstadoCivil.Solteiro,
            "SEPARADO" or "SEPARADA" => EstadoCivil.Separado,
            "DIVORCIADO" or "DIVORCIADA" => EstadoCivil.Divorciado,
            _ when v.Contains("VIUV") || v.Contains("VIV") => EstadoCivil.Viuvo,
            _ when v.Contains("UNIO") || v.Contains("UNIÃO") => EstadoCivil.SegundaUniao,
            _ => EstadoCivil.Solteiro
        };
    }

    private NivelEscolaridade ParseEscolaridade(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return NivelEscolaridade.NaoInformado;
        var v = valor.ToUpperInvariant().Trim();
        return v switch
        {
            _ when v.Contains("POS") || v.Contains("PÓS") => NivelEscolaridade.PosGraduacao,
            _ when v.Contains("SUPERIOR") && v.Contains("INCOMPL") => NivelEscolaridade.SuperiorIncompleto,
            _ when v.Contains("SUPERIOR") || v.Contains("3") => NivelEscolaridade.SuperiorCompleto,
            _ when v.Contains("MEDIO") || v.Contains("MÉDIO") || v.Contains("2") => NivelEscolaridade.MedioCompleto,
            _ when v.Contains("FUNDAMENTAL") || v.Contains("PRIMARIO") || v.Contains("PRIMÁRI") || v.Contains("1") => NivelEscolaridade.FundamentalCompleto,
            _ => NivelEscolaridade.NaoInformado
        };
    }

    private Equipe ParseEquipe(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return Equipe.Vanguarda;
        var v = valor.ToUpperInvariant().Replace("\u00a0", " ").Trim();
        return v switch
        {
            _ when v.Contains("AUXILIAR") && v.Contains("RETAGUARDA") => Equipe.AuxiliarRetaguarda,
            _ when v.Contains("AUXILIAR") && v.Contains("VANGUARDA") => Equipe.AuxiliarVanguarda,
            _ when v.Contains("RETAGUARDA") => Equipe.Retaguarda,
            _ => Equipe.Vanguarda
        };
    }

    private static bool TryGetWorksheetByCandidates(XLWorkbook workbook, out IXLWorksheet worksheet, params string[] candidateNames)
    {
        // 1) Tenta correspondência exata primeiro
        foreach (var candidate in candidateNames)
        {
            if (workbook.TryGetWorksheet(candidate, out worksheet))
            {
                return true;
            }
        }

        // 2) Tenta correspondência normalizada (acentos, espaços extras, pontuação, caixa)
        var normalizedCandidates = candidateNames
            .Select(NormalizeWorksheetName)
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .ToHashSet(StringComparer.Ordinal);

        foreach (var ws in workbook.Worksheets)
        {
            var normalizedWsName = NormalizeWorksheetName(ws.Name);
            if (normalizedCandidates.Contains(normalizedWsName))
            {
                worksheet = ws;
                return true;
            }
        }

        worksheet = null!;
        return false;
    }

    private static string NormalizeWorksheetName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return string.Empty;
        }

        var normalized = name.Trim().Replace("\u00a0", " ").Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(ch))
            {
                sb.Append(char.ToUpperInvariant(ch));
            }
            else if (char.IsWhiteSpace(ch))
            {
                sb.Append(' ');
            }
        }

        return Regex.Replace(sb.ToString(), "\\s+", " ").Trim();
    }
}

