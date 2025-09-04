using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Data;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.Services;

public enum TipoListaResponsaveis
{
    Vanguarda,
    Retaguarda,
    Todos
}

public interface IDataService
{
    Task<List<CursilhistaDTO>> GetCursilhistasAsync(bool listarCandidatos = true, bool listarResponsaveis = true);
    Task<List<CursilhistaDTO>> GetResponsaveisAsync(TipoListaResponsaveis tipoListaResponsaveis);
    Task<List<Candidato>> GetCandidatosComIncludesAsync(int cursilhoId);
    Task<List<Candidato>> GetCandidatosParaGruposAsync(int cursilhoId);
}

public class DataService : IDataService
{
    private readonly DBCursilho _context;

    public DataService(DBCursilho context)
    {
        _context = context;
    }

    public async Task<List<CursilhistaDTO>> GetCursilhistasAsync(bool listarCandidatos = true, bool listarResponsaveis = true)
    {
        List<CursilhistaDTO> dados = new();

        if (listarCandidatos)
        {
            var dsCandidatos = await _context.Candidatos
                .Include(c => c.Cursilho)
                .Include(c => c.CandidatoCidade)
                .Include(c => c.Grupo)
                .Where(c => c.CursilhoId == GetCurrentCursilhoId())
                .Select(x => new CursilhistaDTO
                {
                    CursilhoRealizado = x.Cursilho.DescricaoCursilho,
                    Nome = x.Nome,
                    NomeCracha = x.NomeCracha ?? x.Nome,
                    NomeCidade = x.CandidatoCidade.NomeCidade,
                    NomeGrupo = x.Grupo.Nome,
                    Telefones = x.Telefones,
                    Email = x.Email
                }).ToListAsync();

            dados.AddRange(dsCandidatos);
        }

        if (listarResponsaveis)
        {
            dados.AddRange(await GetResponsaveisAsync(TipoListaResponsaveis.Todos));
        }

        return dados;
    }

    public async Task<List<CursilhistaDTO>> GetResponsaveisAsync(TipoListaResponsaveis tipoListaResponsaveis)
    {
        IQueryable<Responsavel> lstResponsaveis = _context.Responsaveis
            .Include(r => r.Cursilho)
            .Include(r => r.Cidade)
            .Include(r => r.Grupo)
            .Include(r => r.Mensagem);

        lstResponsaveis = tipoListaResponsaveis switch
        {
            TipoListaResponsaveis.Vanguarda => lstResponsaveis.Where(c => c.CursilhoId == GetCurrentCursilhoId() && c.Equipe == Equipe.Vanguarda),
            TipoListaResponsaveis.Retaguarda => lstResponsaveis.Where(c => c.CursilhoId == GetCurrentCursilhoId() && c.Equipe == Equipe.Retaguarda),
            _ => lstResponsaveis.Where(c => c.CursilhoId == GetCurrentCursilhoId())
        };

        return await lstResponsaveis.Select(x => new CursilhistaDTO
        {
            CursilhoRealizado = x.Cursilho.DescricaoCursilho,
            Nome = x.Nome,
            NomeCracha = x.NomeCracha ?? x.Nome,
            NomeCidade = x.Cidade.NomeCidade,
            EquipeAtuacao = x.Equipe,
            DescricaoFuncao = x.Funcao,
            EquipeFuncional = x.EquipeFuncional,
            NomeGrupo = x.Grupo.Nome,
            Mensagem = x.Mensagem.NomeMensagem,
            Telefones = x.Telefones,
            Email = x.Email
        }).ToListAsync();
    }

    public async Task<List<Candidato>> GetCandidatosComIncludesAsync(int cursilhoId)
    {
        return await _context.Candidatos
            .Include(c => c.Cursilho)
            .Include(c => c.Grupo)
            .Include(c => c.CandidatoCidade)
            .Where(c => c.CursilhoId == cursilhoId)
            .OrderBy(c => c.GrupoId)
            .ThenBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<List<Candidato>> GetCandidatosParaGruposAsync(int cursilhoId)
    {
        return await _context.Candidatos
            .Include(c => c.Cursilho)
            .Include(c => c.Grupo)
            .Include(c => c.CandidatoCidade)
            .Where(c => c.CursilhoId == cursilhoId)
            .OrderBy(c => c.GrupoId)
            .ThenBy(c => c.SexoPessoa)
            .ThenBy(c => c.Nome)
            .ToListAsync();
    }

    private int GetCurrentCursilhoId()
    {
        // TODO: Implementar lógica para obter o ID do cursilho atual
        // Por enquanto, retorna 1 como padrão
        return 1;
    }
}