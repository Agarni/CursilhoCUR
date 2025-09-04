using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Services;

public interface IDataService
{
    Task<List<Candidato>> GetCandidatosComIncludesAsync(int cursilhoId);
    Task<List<Candidato>> GetCandidatosParaGruposAsync(int cursilhoId);
}

public interface IPdfReportService
{
    byte[] GerarRelatorioQuadrante(List<Candidato> candidatos, bool paisagem);
    byte[] GerarRelatorioCursilhistas(List<Candidato> candidatos, bool comCracha);
    byte[] GerarRelatorioGrupos(List<Candidato> candidatos);
}