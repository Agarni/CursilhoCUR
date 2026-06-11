using MCC_CUR_NET9.Models;
using System.Collections.ObjectModel;

namespace MCC_CUR_NET9.Services;

public interface ICandidatoService
{
    ObservableCollection<Candidato> GetCandidatos();
    ObservableCollection<Candidato> GetCandidatosPorCursilho(int cursilhoId);
    Task RecarregarCandidatosAsync();
    Task<bool> AdicionarCandidatoAsync(Candidato candidato);
    Task<bool> AtualizarCandidatoAsync(Candidato candidato);
    Task<bool> RemoverCandidatoAsync(int candidatoId);
    Task<Candidato?> GetCandidatoPorIdAsync(int candidatoId);
    
    event EventHandler<CandidatoChangedEventArgs>? CandidatoChanged;
}

public class CandidatoChangedEventArgs : EventArgs
{
    public Candidato? Candidato { get; set; }
    public string Action { get; set; } = string.Empty; // "Added", "Updated", "Deleted"
}
