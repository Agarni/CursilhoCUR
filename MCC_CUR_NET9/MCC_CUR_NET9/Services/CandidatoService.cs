using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Dados;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MCC_CUR_NET9.Services;

public class CandidatoService : ICandidatoService
{
    private readonly IDbContextFactory<CursilhoDbContext> _contextFactory;

    public CandidatoService(IDbContextFactory<CursilhoDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public event EventHandler<CandidatoChangedEventArgs>? CandidatoChanged;

    public Task RecarregarCandidatosAsync()
    {
        CandidatoChanged?.Invoke(this, new CandidatoChangedEventArgs { Action = "Reload" });
        return Task.CompletedTask;
    }

    public ObservableCollection<Candidato> GetCandidatos()
    {
        try
        {
            using var context = _contextFactory.CreateDbContext();
            var candidatos = context.Candidatos
                .Include(c => c.CandidatoCidade)
                .Include(c => c.PadrinhoCidade)
                .Include(c => c.Grupo)
                .Include(c => c.Cursilho)
                .OrderBy(c => c.Nome)
                .ToList();

            var collection = new ObservableCollection<Candidato>(candidatos);
            return collection;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"✗ Erro ao carregar candidatos: {ex.Message}");
            return new ObservableCollection<Candidato>();
        }
    }

    public ObservableCollection<Candidato> GetCandidatosPorCursilho(int cursilhoId)
    {
        try
        {
            using var context = _contextFactory.CreateDbContext();
            var candidatos = context.Candidatos
                .Include(c => c.CandidatoCidade)
                .Include(c => c.PadrinhoCidade)
                .Include(c => c.Grupo)
                .Include(c => c.Cursilho)
                .Where(c => c.CursilhoId == cursilhoId)
                .OrderBy(c => c.Nome)
                .ToList();

            var collection = new ObservableCollection<Candidato>(candidatos);
            return collection;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"✗ Erro ao carregar candidatos do cursilho {cursilhoId}: {ex.Message}");
            return new ObservableCollection<Candidato>();
        }
    }

    public async Task<bool> AdicionarCandidatoAsync(Candidato candidato)
    {
        try
        {
            
            using var context = await _contextFactory.CreateDbContextAsync();
            
            if (candidato.CandidatoCidadeId <= 0)
            {
                return false;
            }
            
            if (candidato.PadrinhoCidadeId <= 0)
            {
                return false;
            }
            
            if (candidato.CursilhoId <= 0)
            {
                return false;
            }
            
            if (candidato.CandidatoCidadeId > 0)
            {
                var cidadeExiste = await context.Cidades.AnyAsync(c => c.CidadeId == candidato.CandidatoCidadeId);
                if (!cidadeExiste)
                {
                    return false;
                }
            }
            
            if (candidato.PadrinhoCidadeId > 0)
            {
                var cidadeExiste = await context.Cidades.AnyAsync(c => c.CidadeId == candidato.PadrinhoCidadeId);
                if (!cidadeExiste)
                {
                    return false;
                }
            }
            
            if (candidato.CursilhoId > 0)
            {
                var cursilhoExiste = await context.Cursilhos.AnyAsync(c => c.CursilhoId == candidato.CursilhoId);
                if (!cursilhoExiste)
                {
                    return false;
                }
            }

            Grupo? grupoSelecionado = null;
            if (candidato.GrupoId > 0)
            {
                grupoSelecionado = await context.Grupos.FirstOrDefaultAsync(g => g.GrupoId == candidato.GrupoId);
                if (grupoSelecionado == null)
                {
                    return false;
                }

                candidato.CursilhoId = grupoSelecionado.CursilhoId;
            }
            
            int grupoId = candidato.GrupoId;
            if (grupoId <= 0 && candidato.CursilhoId > 0)
            {
                var primeiroGrupo = await context.Grupos
                    .Where(g => g.CursilhoId == candidato.CursilhoId)
                    .FirstOrDefaultAsync();
                grupoId = primeiroGrupo?.GrupoId ?? 1;
            }
            else if (grupoId <= 0)
            {
                var primeiroGrupo = await context.Grupos.FirstOrDefaultAsync();
                grupoId = primeiroGrupo?.GrupoId ?? 1;
            }
            
            var novoCandidato = new Candidato
            {
                Nome = candidato.Nome,
                NomeCracha = candidato.NomeCracha,
                DataNascimento = candidato.DataNascimento,
                SexoPessoa = candidato.SexoPessoa,
                Email = candidato.Email,
                Telefones = candidato.Telefones,
                EstadoCivil = candidato.EstadoCivil,
                Profissao = candidato.Profissao,
                Escolaridade = candidato.Escolaridade,
                Paroquia = candidato.Paroquia,
                PastoralQueParticipa = candidato.PastoralQueParticipa,
                RestricaoAlimentar = candidato.RestricaoAlimentar,
                NumeroQuarto = candidato.NumeroQuarto,
                NomePadrinho = candidato.NomePadrinho,
                CURPadrinho = candidato.CURPadrinho,
                PadrinhoTelefones = candidato.PadrinhoTelefones,
                PadrinhoParoquia = candidato.PadrinhoParoquia,
                CandidatoCidadeId = candidato.CandidatoCidadeId,
                PadrinhoCidadeId = candidato.PadrinhoCidadeId,
                CursilhoId = candidato.CursilhoId,
                GrupoId = grupoId,
                SacramentoBatismo = candidato.SacramentoBatismo,
                SacramentoEucaristia = candidato.SacramentoEucaristia,
                SacramentoCrisma = candidato.SacramentoCrisma,
                SacramentoOrdemMatrimonio = candidato.SacramentoOrdemMatrimonio,
                Observacoes = candidato.Observacoes ?? string.Empty
            };
            
            context.Candidatos.Add(novoCandidato);
            await context.SaveChangesAsync();
            
            CandidatoChanged?.Invoke(this, new CandidatoChangedEventArgs { Candidato = novoCandidato, Action = "Added" });
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"✗ Erro ao adicionar candidato: {ex.Message}");
            if (ex.InnerException != null)
            {
                System.Diagnostics.Trace.TraceError($"✗ Inner exception: {ex.InnerException.Message}");
                if (ex.InnerException.InnerException != null)
                {
                    System.Diagnostics.Trace.TraceError($"✗ Inner inner exception: {ex.InnerException.InnerException.Message}");
                }
            }
            System.Diagnostics.Trace.TraceError($"✗ Stack trace: {ex.StackTrace}");
            return false;
        }
    }

    public async Task<bool> AtualizarCandidatoAsync(Candidato candidato)
    {
        try
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            
            var candidatoExistente = await context.Candidatos.FindAsync(candidato.Id);
            if (candidatoExistente == null)
            {
                return false;
            }

            if (candidato.GrupoId <= 0)
            {
                return false;
            }

            var grupoSelecionado = await context.Grupos.FirstOrDefaultAsync(g => g.GrupoId == candidato.GrupoId);
            if (grupoSelecionado == null)
            {
                return false;
            }
            
            candidatoExistente.Nome = candidato.Nome;
            candidatoExistente.NomeCracha = candidato.NomeCracha;
            candidatoExistente.DataNascimento = candidato.DataNascimento;
            candidatoExistente.SexoPessoa = candidato.SexoPessoa;
            candidatoExistente.Email = candidato.Email;
            candidatoExistente.Telefones = candidato.Telefones;
            candidatoExistente.EstadoCivil = candidato.EstadoCivil;
            candidatoExistente.Profissao = candidato.Profissao;
            candidatoExistente.Escolaridade = candidato.Escolaridade;
            candidatoExistente.Paroquia = candidato.Paroquia;
            candidatoExistente.PastoralQueParticipa = candidato.PastoralQueParticipa;
            candidatoExistente.RestricaoAlimentar = candidato.RestricaoAlimentar;
            candidatoExistente.NumeroQuarto = candidato.NumeroQuarto;
            candidatoExistente.NomePadrinho = candidato.NomePadrinho;
            candidatoExistente.CURPadrinho = candidato.CURPadrinho;
            candidatoExistente.PadrinhoTelefones = candidato.PadrinhoTelefones;
            candidatoExistente.PadrinhoParoquia = candidato.PadrinhoParoquia;
            candidatoExistente.CandidatoCidadeId = candidato.CandidatoCidadeId;
            candidatoExistente.PadrinhoCidadeId = candidato.PadrinhoCidadeId;
            candidatoExistente.CursilhoId = grupoSelecionado.CursilhoId;
            candidatoExistente.GrupoId = candidato.GrupoId;
            candidatoExistente.SacramentoBatismo = candidato.SacramentoBatismo;
            candidatoExistente.SacramentoEucaristia = candidato.SacramentoEucaristia;
            candidatoExistente.SacramentoCrisma = candidato.SacramentoCrisma;
            candidatoExistente.SacramentoOrdemMatrimonio = candidato.SacramentoOrdemMatrimonio;
            candidatoExistente.Observacoes = candidato.Observacoes;
            
            await context.SaveChangesAsync();
            
            CandidatoChanged?.Invoke(this, new CandidatoChangedEventArgs { Candidato = candidato, Action = "Updated" });
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"✗ Erro ao atualizar candidato: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> RemoverCandidatoAsync(int candidatoId)
    {
        try
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            
            var candidato = await context.Candidatos.FindAsync(candidatoId);
            if (candidato == null)
            {
                return false;
            }
            
            context.Candidatos.Remove(candidato);
            await context.SaveChangesAsync();
            
            CandidatoChanged?.Invoke(this, new CandidatoChangedEventArgs { Candidato = candidato, Action = "Deleted" });
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"✗ Erro ao remover candidato: {ex.Message}");
            return false;
        }
    }

    public async Task<Candidato?> GetCandidatoPorIdAsync(int candidatoId)
    {
        try
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            
            var candidato = await context.Candidatos
                .Include(c => c.CandidatoCidade)
                .Include(c => c.PadrinhoCidade)
                .Include(c => c.Cursilho)
                .FirstOrDefaultAsync(c => c.Id == candidatoId);
            
            if (candidato != null)
            {
            }
            else
            {
            }
            
            return candidato;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"✗ Erro ao buscar candidato: {ex.Message}");
            return null;
        }
    }
}
