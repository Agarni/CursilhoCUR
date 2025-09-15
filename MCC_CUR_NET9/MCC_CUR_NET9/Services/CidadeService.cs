using System.Collections.ObjectModel;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Services;

public interface ICidadeService
{
    ObservableCollection<Cidade> GetCidadesAtivas();
    Task<Cidade?> GetCidadeByIdAsync(int cidadeId);
    Task<bool> AdicionarCidadeAsync(Cidade cidade);
    Task<bool> AtualizarCidadeAsync(Cidade cidade);
    Task<bool> RemoverCidadeAsync(int cidadeId);
    Task<bool> DesativarCidadeAsync(int cidadeId);
    event EventHandler<CidadeChangedEventArgs>? CidadeChanged;
}

public class CidadeService : ICidadeService
{
    private readonly ObservableCollection<Cidade> _cidades;
    
    public event EventHandler<CidadeChangedEventArgs>? CidadeChanged;

    public CidadeService()
    {
        // Inicializa com dados de exemplo
        _cidades =
        [
            new() { CidadeId = 1, NomeCidade = "Jaboticabal", CidadeAtiva = true },
            new() { CidadeId = 2, NomeCidade = "Monte Alto", CidadeAtiva = true },
            new() { CidadeId = 3, NomeCidade = "Guariba", CidadeAtiva = true },
            new() { CidadeId = 4, NomeCidade = "Pitangueiras", CidadeAtiva = true },
            new() { CidadeId = 5, NomeCidade = "Taquaritinga", CidadeAtiva = true },
            new() { CidadeId = 6, NomeCidade = "Matão", CidadeAtiva = true }
        ];
    }

    public ObservableCollection<Cidade> GetCidadesAtivas()
    {
        return new ObservableCollection<Cidade>(
            _cidades.Where(c => c.CidadeAtiva).OrderBy(c => c.NomeCidade)
        );
    }

    public async Task<Cidade?> GetCidadeByIdAsync(int cidadeId)
    {
        await Task.Delay(1); // Simula operação assíncrona
        return _cidades.FirstOrDefault(c => c.CidadeId == cidadeId);
    }

    public async Task<bool> AdicionarCidadeAsync(Cidade cidade)
    {
        try
        {
            await Task.Delay(1); // Simula operação assíncrona
            
            // Gera novo ID
            cidade.CidadeId = _cidades.Count > 0 ? _cidades.Max(c => c.CidadeId) + 1 : 1;
            cidade.CidadeAtiva = true;
            
            _cidades.Add(cidade);
            
            // Notifica mudança
            CidadeChanged?.Invoke(this, new CidadeChangedEventArgs 
            { 
                Cidade = cidade, 
                Action = CidadeAction.Added 
            });
            
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> AtualizarCidadeAsync(Cidade cidade)
    {
        try
        {
            await Task.Delay(1); // Simula operação assíncrona
            
            var cidadeExistente = _cidades.FirstOrDefault(c => c.CidadeId == cidade.CidadeId);
            if (cidadeExistente == null)
                return false;

            var index = _cidades.IndexOf(cidadeExistente);
            _cidades[index] = cidade;
            
            // Notifica mudança
            CidadeChanged?.Invoke(this, new CidadeChangedEventArgs 
            { 
                Cidade = cidade, 
                Action = CidadeAction.Updated 
            });
            
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> RemoverCidadeAsync(int cidadeId)
    {
        try
        {
            await Task.Delay(1); // Simula operação assíncrona
            
            var cidade = _cidades.FirstOrDefault(c => c.CidadeId == cidadeId);
            if (cidade == null)
                return false;

            _cidades.Remove(cidade);
            
            // Notifica mudança
            CidadeChanged?.Invoke(this, new CidadeChangedEventArgs 
            { 
                Cidade = cidade, 
                Action = CidadeAction.Removed 
            });
            
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DesativarCidadeAsync(int cidadeId)
    {
        try
        {
            await Task.Delay(1); // Simula operação assíncrona
            
            var cidade = _cidades.FirstOrDefault(c => c.CidadeId == cidadeId);
            if (cidade == null)
                return false;

            cidade.CidadeAtiva = false;
            
            // Notifica mudança
            CidadeChanged?.Invoke(this, new CidadeChangedEventArgs 
            { 
                Cidade = cidade, 
                Action = CidadeAction.Deactivated 
            });
            
            return true;
        }
        catch
        {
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