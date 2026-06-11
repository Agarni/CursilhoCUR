using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Dados;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MCC_CUR_NET9.Services;

public class CandidatoService : ICandidatoService
{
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
            using var context = new CursilhoDbContext();
            var candidatos = context.Candidatos
                .Include(c => c.CandidatoCidade)
                .Include(c => c.PadrinhoCidade)
                .Include(c => c.Grupo)
                .Include(c => c.Cursilho)
                .OrderBy(c => c.Nome)
                .ToList();

            var collection = new ObservableCollection<Candidato>(candidatos);
            Debug.WriteLine($"✓ Carregados {collection.Count} candidatos do banco de dados");
            return collection;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao carregar candidatos: {ex.Message}");
            return new ObservableCollection<Candidato>();
        }
    }

    public ObservableCollection<Candidato> GetCandidatosPorCursilho(int cursilhoId)
    {
        try
        {
            using var context = new CursilhoDbContext();
            var candidatos = context.Candidatos
                .Include(c => c.CandidatoCidade)
                .Include(c => c.PadrinhoCidade)
                .Include(c => c.Grupo)
                .Include(c => c.Cursilho)
                .Where(c => c.CursilhoId == cursilhoId)
                .OrderBy(c => c.Nome)
                .ToList();

            var collection = new ObservableCollection<Candidato>(candidatos);
            Debug.WriteLine($"✓ Carregados {collection.Count} candidatos do cursilho {cursilhoId}");
            return collection;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao carregar candidatos do cursilho {cursilhoId}: {ex.Message}");
            return new ObservableCollection<Candidato>();
        }
    }

    public async Task<bool> AdicionarCandidatoAsync(Candidato candidato)
    {
        try
        {
            Debug.WriteLine($"🔍 Iniciando AdicionarCandidatoAsync para: {candidato.Nome}");
            Debug.WriteLine($"🔍 CandidatoCidadeId: {candidato.CandidatoCidadeId}");
            Debug.WriteLine($"🔍 PadrinhoCidadeId: {candidato.PadrinhoCidadeId}");
            Debug.WriteLine($"🔍 CursilhoId: {candidato.CursilhoId}");
            Debug.WriteLine($"🔍 GrupoId: {candidato.GrupoId}");
            
            using var context = new CursilhoDbContext();
            
            // Valida que os IDs das entidades relacionadas existem
            if (candidato.CandidatoCidadeId <= 0)
            {
                Debug.WriteLine("✗ CandidatoCidadeId é obrigatório");
                return false;
            }
            
            if (candidato.PadrinhoCidadeId <= 0)
            {
                Debug.WriteLine("✗ PadrinhoCidadeId é obrigatório");
                return false;
            }
            
            if (candidato.CursilhoId <= 0)
            {
                Debug.WriteLine("✗ CursilhoId é obrigatório");
                return false;
            }
            
            if (candidato.CandidatoCidadeId > 0)
            {
                var cidadeExiste = await context.Cidades.AnyAsync(c => c.CidadeId == candidato.CandidatoCidadeId);
                if (!cidadeExiste)
                {
                    Debug.WriteLine($"✗ Cidade do candidato com ID {candidato.CandidatoCidadeId} não encontrada");
                    return false;
                }
            }
            
            if (candidato.PadrinhoCidadeId > 0)
            {
                var cidadeExiste = await context.Cidades.AnyAsync(c => c.CidadeId == candidato.PadrinhoCidadeId);
                if (!cidadeExiste)
                {
                    Debug.WriteLine($"✗ Cidade do padrinho com ID {candidato.PadrinhoCidadeId} não encontrada");
                    return false;
                }
            }
            
            if (candidato.CursilhoId > 0)
            {
                var cursilhoExiste = await context.Cursilhos.AnyAsync(c => c.CursilhoId == candidato.CursilhoId);
                if (!cursilhoExiste)
                {
                    Debug.WriteLine($"✗ Cursilho com ID {candidato.CursilhoId} não encontrado");
                    return false;
                }
            }

            Grupo? grupoSelecionado = null;
            if (candidato.GrupoId > 0)
            {
                grupoSelecionado = await context.Grupos.FirstOrDefaultAsync(g => g.GrupoId == candidato.GrupoId);
                if (grupoSelecionado == null)
                {
                    Debug.WriteLine($"✗ Grupo com ID {candidato.GrupoId} não encontrado");
                    return false;
                }

                candidato.CursilhoId = grupoSelecionado.CursilhoId;
            }
            
            // Para GrupoId, se for 0, busca o primeiro grupo do cursilho
            int grupoId = candidato.GrupoId;
            if (grupoId <= 0 && candidato.CursilhoId > 0)
            {
                var primeiroGrupo = await context.Grupos
                    .Where(g => g.CursilhoId == candidato.CursilhoId)
                    .FirstOrDefaultAsync();
                grupoId = primeiroGrupo?.GrupoId ?? 1;
                Debug.WriteLine($"⚠️ GrupoId não especificado, usando grupo {grupoId} do cursilho {candidato.CursilhoId}");
            }
            else if (grupoId <= 0)
            {
                // Se não tem cursilho também, usa o primeiro grupo disponível
                var primeiroGrupo = await context.Grupos.FirstOrDefaultAsync();
                grupoId = primeiroGrupo?.GrupoId ?? 1;
                Debug.WriteLine($"⚠️ GrupoId e CursilhoId não especificados, usando grupo padrão {grupoId}");
            }
            
            // Cria um novo candidato apenas com os dados necessários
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
            
            Debug.WriteLine($"✓ Candidato adicionado: {novoCandidato.Nome} (ID: {novoCandidato.Id})");
            CandidatoChanged?.Invoke(this, new CandidatoChangedEventArgs { Candidato = novoCandidato, Action = "Added" });
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao adicionar candidato: {ex.Message}");
            if (ex.InnerException != null)
            {
                Debug.WriteLine($"✗ Inner exception: {ex.InnerException.Message}");
                if (ex.InnerException.InnerException != null)
                {
                    Debug.WriteLine($"✗ Inner inner exception: {ex.InnerException.InnerException.Message}");
                }
            }
            Debug.WriteLine($"✗ Stack trace: {ex.StackTrace}");
            return false;
        }
    }

    public async Task<bool> AtualizarCandidatoAsync(Candidato candidato)
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            var candidatoExistente = await context.Candidatos.FindAsync(candidato.Id);
            if (candidatoExistente == null)
            {
                Debug.WriteLine($"✗ Candidato com ID {candidato.Id} não encontrado");
                return false;
            }

            if (candidato.GrupoId <= 0)
            {
                Debug.WriteLine("✗ GrupoId é obrigatório para atualizar o candidato");
                return false;
            }

            var grupoSelecionado = await context.Grupos.FirstOrDefaultAsync(g => g.GrupoId == candidato.GrupoId);
            if (grupoSelecionado == null)
            {
                Debug.WriteLine($"✗ Grupo com ID {candidato.GrupoId} não encontrado");
                return false;
            }
            
            // Atualiza os campos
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
            
            Debug.WriteLine($"✓ Candidato atualizado: {candidato.Nome} (ID: {candidato.Id})");
            CandidatoChanged?.Invoke(this, new CandidatoChangedEventArgs { Candidato = candidato, Action = "Updated" });
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao atualizar candidato: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> RemoverCandidatoAsync(int candidatoId)
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            var candidato = await context.Candidatos.FindAsync(candidatoId);
            if (candidato == null)
            {
                Debug.WriteLine($"✗ Candidato com ID {candidatoId} não encontrado");
                return false;
            }
            
            context.Candidatos.Remove(candidato);
            await context.SaveChangesAsync();
            
            Debug.WriteLine($"✓ Candidato removido: {candidato.Nome} (ID: {candidatoId})");
            CandidatoChanged?.Invoke(this, new CandidatoChangedEventArgs { Candidato = candidato, Action = "Deleted" });
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao remover candidato: {ex.Message}");
            return false;
        }
    }

    public async Task<Candidato?> GetCandidatoPorIdAsync(int candidatoId)
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            var candidato = await context.Candidatos
                .Include(c => c.CandidatoCidade)
                .Include(c => c.PadrinhoCidade)
                .Include(c => c.Cursilho)
                .FirstOrDefaultAsync(c => c.Id == candidatoId);
            
            if (candidato != null)
            {
                Debug.WriteLine($"✓ Candidato encontrado: {candidato.Nome} (ID: {candidatoId})");
            }
            else
            {
                Debug.WriteLine($"✗ Candidato com ID {candidatoId} não encontrado");
            }
            
            return candidato;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao buscar candidato: {ex.Message}");
            return null;
        }
    }
}
