using System.Collections.ObjectModel;
using System.Windows.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Dados;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.ViewModels.Cadastros
{
    public partial class GruposViewModel : ObservableObject
    {
        private readonly AppConfig? appConfig;

        [ObservableProperty]
        private ObservableCollection<Grupo> grupos = new();

        [ObservableProperty]
        private Grupo? grupoSelecionado;

        [ObservableProperty]
        private Grupo? selectedListItem;

        [ObservableProperty]
        private bool showDeleteConfirm;

        [ObservableProperty]
        private bool showDeleteBlocked;

        [ObservableProperty]
        private string deleteBlockedMessage = string.Empty;

        [ObservableProperty]
        private string pendingDeleteName = string.Empty;

        [ObservableProperty]
        private bool isNovoGrupo;

        [ObservableProperty]
        private ObservableCollection<Cursilho> cursilhosDisponiveis = new();

        [ObservableProperty]
        private Cursilho? cursilhoPadrao;

        partial void OnCursilhoPadraoChanged(Cursilho? value)
        {
            OnPropertyChanged(nameof(GruposFiltrados));
        }

        public IEnumerable<Grupo> GruposFiltrados =>
            CursilhoPadrao == null
                ? Enumerable.Empty<Grupo>()
                : Grupos.Where(g => g.CursilhoId == CursilhoPadrao.CursilhoId);

        private Grupo? _pendingDelete;

        public GruposViewModel() : this(null)
        {
        }

        public GruposViewModel(AppConfig? config)
        {
            appConfig = config;
            
            // Sincroniza com o cursilho padrão do AppConfig
            if (appConfig != null)
            {
                CursilhoPadrao = appConfig.CursilhoPadrao;
                appConfig.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(appConfig.CursilhoPadrao))
                    {
                        CursilhoPadrao = appConfig.CursilhoPadrao;
                    }
                };
            }
            
            // Carrega dados do banco de dados
            _ = LoadGruposFromDatabaseAsync();
            _ = LoadCursilhosFromDatabaseAsync();
        }

        [RelayCommand]
        private void Novo()
        {
            SelectedListItem = null;
            IsNovoGrupo = true;
            GrupoSelecionado = new Grupo
            {
                CursilhoId = CursilhoPadrao?.CursilhoId ?? 0
            };
        }

        [RelayCommand]
        private void Editar(Grupo? grupo)
        {
            if (grupo == null) return;

            SelectedListItem = grupo;
            IsNovoGrupo = false;

            GrupoSelecionado = new Grupo
            {
                GrupoId = grupo.GrupoId,
                Nome = grupo.Nome,
                CursilhoId = grupo.CursilhoId
            };
        }

        [RelayCommand]
        private async Task Salvar()
        {
            if (GrupoSelecionado == null) return;

            if (IsNovoGrupo)
            {
                // Novo grupo - salva no banco
                await SaveGrupoToDatabaseAsync(GrupoSelecionado);
            }
            else if (SelectedListItem != null)
            {
                // Editando existente - atualiza no banco
                GrupoSelecionado.GrupoId = SelectedListItem.GrupoId;
                await UpdateGrupoInDatabaseAsync(GrupoSelecionado);
            }

            GrupoSelecionado = null;
            SelectedListItem = null;
            IsNovoGrupo = false;
        }

        [RelayCommand]
        private void Cancelar()
        {
            GrupoSelecionado = null;
            SelectedListItem = null;
            IsNovoGrupo = false;
            ShowDeleteConfirm = false;
            ShowDeleteBlocked = false;
            _pendingDelete = null;
            PendingDeleteName = string.Empty;
            DeleteBlockedMessage = string.Empty;
        }

        [RelayCommand]
        private void Excluir(Grupo? grupo)
        {
            if (grupo == null) return;

            // Verifica vínculos que impedem exclusão
            var vinculos = new List<string>();
            if (grupo.Responsaveis?.Count > 0)
                vinculos.Add("responsáveis associados");
            if (grupo.Candidatos?.Count > 0)
                vinculos.Add("candidatos associados");

            if (vinculos.Count > 0)
            {
                DeleteBlockedMessage = "Não é possível excluir: " + string.Join(", ", vinculos) + ".";
                ShowDeleteBlocked = true;
                return;
            }

            _pendingDelete = grupo;
            PendingDeleteName = grupo.Nome;
            ShowDeleteConfirm = true;
        }

        [RelayCommand]
        private async Task ConfirmDelete()
        {
            if (_pendingDelete != null && Grupos.Contains(_pendingDelete))
            {
                await DeleteGrupoFromDatabaseAsync(_pendingDelete);
            }

            _pendingDelete = null;
            PendingDeleteName = string.Empty;
            ShowDeleteConfirm = false;
        }

        private async Task LoadGruposFromDatabaseAsync()
        {
            try
            {
                using var context = new CursilhoDbContext();
                
                var grupos = await context.Grupos
                    .Include(g => g.Cursilho)
                    .OrderBy(g => g.Nome)
                    .ToListAsync();

                Grupos.Clear();
                foreach (var grupo in grupos)
                {
                    Grupos.Add(grupo);
                }

                OnPropertyChanged(nameof(GruposFiltrados));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar grupos: {ex.Message}");
            }
        }

        private async Task LoadCursilhosFromDatabaseAsync()
        {
            try
            {
                using var context = new CursilhoDbContext();
                
                var cursilhos = await context.Cursilhos
                    .OrderBy(c => c.DescricaoCursilho)
                    .ToListAsync();

                CursilhosDisponiveis.Clear();
                foreach (var cursilho in cursilhos)
                {
                    CursilhosDisponiveis.Add(cursilho);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar cursilhos: {ex.Message}");
            }
        }

        private async Task SaveGrupoToDatabaseAsync(Grupo grupo)
        {
            try
            {
                using var context = new CursilhoDbContext();
                
                context.Grupos.Add(grupo);
                await context.SaveChangesAsync();
                
                // Recarrega lista
                await LoadGruposFromDatabaseAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao salvar grupo: {ex.Message}");
            }
        }

        private async Task UpdateGrupoInDatabaseAsync(Grupo grupo)
        {
            try
            {
                using var context = new CursilhoDbContext();
                
                context.Grupos.Update(grupo);
                await context.SaveChangesAsync();
                
                // Recarrega lista
                await LoadGruposFromDatabaseAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao atualizar grupo: {ex.Message}");
            }
        }

        private async Task DeleteGrupoFromDatabaseAsync(Grupo grupo)
        {
            try
            {
                using var context = new CursilhoDbContext();
                
                var grupoToDelete = await context.Grupos.FindAsync(grupo.GrupoId);
                if (grupoToDelete != null)
                {
                    context.Grupos.Remove(grupoToDelete);
                    await context.SaveChangesAsync();
                    
                    // Remove da lista local
                    Grupos.Remove(grupo);
                    OnPropertyChanged(nameof(GruposFiltrados));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao excluir grupo: {ex.Message}");
            }
        }
    }
}
