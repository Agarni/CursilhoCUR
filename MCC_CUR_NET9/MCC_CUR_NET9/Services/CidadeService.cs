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
    private readonly IDbContextFactory<CursilhoDbContext> _contextFactory;
    
    public event EventHandler<CidadeChangedEventArgs>? CidadeChanged;

    public CidadeService(IDbContextFactory<CursilhoDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
        _cidades = new ObservableCollection<Cidade>();
        _ = Task.Run(LoadCidadesFromDatabase);
    }

    private async Task LoadCidadesFromDatabase()
    {
        try
        {
            using var context = await _contextFactory.CreateDbContextAsync();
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
        return _cidades;
    }

    public async Task<Cidade?> GetCidadeByIdAsync(int cidadeId)
    {
        try
        {
            using var context = await _contextFactory.CreateDbContextAsync();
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
            using var context = await _contextFactory.CreateDbContextAsync();
            
            context.Cidades.Add(cidade);
            await context.SaveChangesAsync();
            
            _cidades.Add(cidade);
            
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
            using var context = await _contextFactory.CreateDbContextAsync();
            
            context.Cidades.Update(cidade);
            await context.SaveChangesAsync();
            
            var cidadeExistente = _cidades.FirstOrDefault(c => c.CidadeId == cidade.CidadeId);
            if (cidadeExistente != null)
            {
                var index = _cidades.IndexOf(cidadeExistente);
                _cidades[index] = cidade;
            }
            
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
            using var context = await _contextFactory.CreateDbContextAsync();
            
            var cidade = await context.Cidades.FindAsync(cidadeId);
            if (cidade == null)
                return false;

            context.Cidades.Remove(cidade);
            await context.SaveChangesAsync();
            
            var cidadeLocal = _cidades.FirstOrDefault(c => c.CidadeId == cidadeId);
            if (cidadeLocal != null)
            {
                _cidades.Remove(cidadeLocal);
            }
            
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
            using var context = await _contextFactory.CreateDbContextAsync();
            
            var cidade = await context.Cidades.FindAsync(cidadeId);
            if (cidade == null)
                return false;

            cidade.CidadeAtiva = false;
            context.Cidades.Update(cidade);
            await context.SaveChangesAsync();
            
            var cidadeLocal = _cidades.FirstOrDefault(c => c.CidadeId == cidadeId);
            if (cidadeLocal != null)
            {
                _cidades.Remove(cidadeLocal);
            }
            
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