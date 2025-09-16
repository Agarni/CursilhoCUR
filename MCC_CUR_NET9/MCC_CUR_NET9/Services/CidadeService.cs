using System.Collections.ObjectModel;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Dados;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.Services;

public interface ICidadeService
{
    ObservableCollection<Cidade> GetCidadesAtivas();
    Task<Cidade?> GetCidadeByIdAsync(int cidadeId);
    Task<bool> AdicionarCidadeAsync(Cidade cidade);
    Task<bool> AtualizarCidadeAsync(Cidade cidade);
    Task<bool> RemoverCidadeAsync(int cidadeId);
    Task<bool> DesativarCidadeAsync(int cidadeId);
    Task RecarregarCidadesAsync();
    event EventHandler<CidadeChangedEventArgs>? CidadeChanged;
}

public class CidadeService : ICidadeService
{
    private readonly ObservableCollection<Cidade> _cidades;
    
    public event EventHandler<CidadeChangedEventArgs>? CidadeChanged;

    public CidadeService()
    {
        _cidades = new ObservableCollection<Cidade>();
        _ = Task.Run(LoadCidadesFromDatabase);
    }

    private async Task LoadCidadesFromDatabase()
    {
        try
        {
            using var context = new CursilhoDbContext();
            var cidades = await context.Cidades
                .Where(c => c.CidadeAtiva)
                .OrderBy(c => c.NomeCidade)
                .ToListAsync();

            _cidades.Clear();
            foreach (var cidade in cidades)
            {
                _cidades.Add(cidade);
            }

            System.Diagnostics.Debug.WriteLine($"CidadeService: Carregadas {_cidades.Count} cidades do banco");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CidadeService: Erro ao carregar cidades: {ex.Message}");
        }
    }

    public async Task RecarregarCidadesAsync()
    {
        await LoadCidadesFromDatabase();
    }

    public ObservableCollection<Cidade> GetCidadesAtivas()
    {
        // Retorna sempre a mesma instância para que as mudanças sejam refletidas automaticamente
        return _cidades;
    }

    public async Task<Cidade?> GetCidadeByIdAsync(int cidadeId)
    {
        try
        {
            using var context = new CursilhoDbContext();
            return await context.Cidades.FindAsync(cidadeId);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> AdicionarCidadeAsync(Cidade cidade)
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            context.Cidades.Add(cidade);
            await context.SaveChangesAsync();
            
            // Adiciona à lista local
            _cidades.Add(cidade);
            
            // Notifica mudança
            CidadeChanged?.Invoke(this, new CidadeChangedEventArgs 
            { 
                Cidade = cidade, 
                Action = CidadeAction.Added 
            });
            
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CidadeService: Erro ao adicionar cidade: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> AtualizarCidadeAsync(Cidade cidade)
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            context.Cidades.Update(cidade);
            await context.SaveChangesAsync();
            
            // Atualiza na lista local
            var cidadeExistente = _cidades.FirstOrDefault(c => c.CidadeId == cidade.CidadeId);
            if (cidadeExistente != null)
            {
                var index = _cidades.IndexOf(cidadeExistente);
                _cidades[index] = cidade;
            }
            
            // Notifica mudança
            CidadeChanged?.Invoke(this, new CidadeChangedEventArgs 
            { 
                Cidade = cidade, 
                Action = CidadeAction.Updated 
            });
            
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CidadeService: Erro ao atualizar cidade: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> RemoverCidadeAsync(int cidadeId)
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            var cidade = await context.Cidades.FindAsync(cidadeId);
            if (cidade == null)
                return false;

            context.Cidades.Remove(cidade);
            await context.SaveChangesAsync();
            
            // Remove da lista local
            var cidadeLocal = _cidades.FirstOrDefault(c => c.CidadeId == cidadeId);
            if (cidadeLocal != null)
            {
                _cidades.Remove(cidadeLocal);
            }
            
            // Notifica mudança
            CidadeChanged?.Invoke(this, new CidadeChangedEventArgs 
            { 
                Cidade = cidade, 
                Action = CidadeAction.Removed 
            });
            
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CidadeService: Erro ao remover cidade: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DesativarCidadeAsync(int cidadeId)
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            var cidade = await context.Cidades.FindAsync(cidadeId);
            if (cidade == null)
                return false;

            cidade.CidadeAtiva = false;
            context.Cidades.Update(cidade);
            await context.SaveChangesAsync();
            
            // Remove da lista local (pois só mostra ativas)
            var cidadeLocal = _cidades.FirstOrDefault(c => c.CidadeId == cidadeId);
            if (cidadeLocal != null)
            {
                _cidades.Remove(cidadeLocal);
            }
            
            // Notifica mudança
            CidadeChanged?.Invoke(this, new CidadeChangedEventArgs 
            { 
                Cidade = cidade, 
                Action = CidadeAction.Deactivated 
            });
            
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CidadeService: Erro ao desativar cidade: {ex.Message}");
            return false;
        }
    }
}

public class CidadeChangedEventArgs : EventArgs
{
    public required Cidade Cidade { get; set; }
    public required CidadeAction Action { get; set; }
}

public enum CidadeAction
{
    Added,
    Updated,
    Removed,
    Deactivated
}