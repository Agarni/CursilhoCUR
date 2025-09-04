using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlurMessageBox;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using MCC_CUR.Helpers;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using MCC_CUR.Data;
using MCC_CUR.Models;
using System.ComponentModel;
using System.Windows;
using Utileco;

namespace MCC_CUR.ViewModel
{
    public class ResponsaveisViewModel : ViewModelBase
    {
        #region Propriedades

        #endregion Propriedades

        #region Variáveis globais
        private CadastrosViewModel cadastroViewModel;
        private int numAuxVanguarda = 0;
        private int numAuxRetaguarda = 0;
        #endregion Variáveis globais

        #region Propriedades de binding
        private string _nomeBusca;
        public string NomeBusca
        {
            get => _nomeBusca;
            set
            {
                if (_nomeBusca == value)
                    return;

                _nomeBusca = value;
                RaisePropertyChanged(() => NomeBusca);

                if (_nomeBusca.Trim() == "")
                {
                    ListaResponsaveis = new BindingList<Responsavel>(responsaveisConsulta);
                }
                else
                {
                    ListaResponsaveis = new BindingList<Responsavel>(responsaveisConsulta.Where(
                        x => x.Nome.ToUpper().RemoveAccents()
                        .Contains(_nomeBusca.ToUpper().RemoveAccents())).ToList());
                }
            }
        }
        private BindingList<Responsavel> _listaResponsaveis;
        public BindingList<Responsavel> ListaResponsaveis
        {
            get => _listaResponsaveis;
            set
            {
                if (_listaResponsaveis != value)
                {
                    _listaResponsaveis = value;
                    RaisePropertyChanged(() => ListaResponsaveis);

                    // Atualizando totais
                    TotalRetaguarda = value.Count(x => x.Equipe == Equipe.Retaguarda);
                    numAuxRetaguarda = value.Count(x => x.Equipe == Equipe.Retaguarda &&
                        x.TipoFuncao == TipoFuncao.Auxiliar);
                    TotalVanguarda = value.Count(x => x.Equipe == Equipe.Vanguarda);
                    numAuxVanguarda = value.Count(x => x.Equipe == Equipe.Vanguarda &&
                        x.TipoFuncao == TipoFuncao.Auxiliar);

                    TotalAuxiliaresVanguarda = (numAuxVanguarda > 0 ? $"({numAuxVanguarda} auxiliar" +
                        (numAuxVanguarda == 1 ? ")" : "es)") : "");
                    TotalAuxiliaresRetaguarda = (numAuxRetaguarda > 0 ? $"({numAuxRetaguarda} auxiliar" +
                        (numAuxRetaguarda == 1 ? ")" : "es)") : "");
                }
            }
        }
        private Responsavel _responsavelSelecionado;
        public Responsavel ResponsavelSelecionado
        {
            get => _responsavelSelecionado;
            set
            {
                if (_responsavelSelecionado != value)
                {
                    _responsavelSelecionado = value;
                    RaisePropertyChanged(() => ResponsavelSelecionado);
                }
            }
        }

        private BindingList<Cidade> _ListaCidadesSelecionaveis;
        public BindingList<Cidade> ListaCidadesSelecionaveis
        {
            get => _ListaCidadesSelecionaveis;
            set
            {
                if (value == _ListaCidadesSelecionaveis)
                    return;

                _ListaCidadesSelecionaveis = value;
                RaisePropertyChanged(() => ListaCidadesSelecionaveis);
            }
        }
        private BindingList<Grupo> _ListaGruposSelecionaveis;
        public BindingList<Grupo> ListaGruposSelecionaveis
        {
            get => _ListaGruposSelecionaveis;
            set
            {
                if (_ListaGruposSelecionaveis != value)
                {
                    _ListaGruposSelecionaveis = value;

                    RaisePropertyChanged(() => ListaGruposSelecionaveis);
                }
            }
        }
        private BindingList<Mensagem> _ListaMensagensSelecionaveis;
        private List<Responsavel> responsaveisConsulta;

        public BindingList<Mensagem> ListaMensagensSelecionaveis
        {
            get => _ListaMensagensSelecionaveis;
            set
            {
                if (_ListaMensagensSelecionaveis != value)
                {
                    _ListaMensagensSelecionaveis = value;
                    RaisePropertyChanged(() => ListaMensagensSelecionaveis);
                }
            }
        }

        private int totalVanguarda;
        public int TotalVanguarda
        {
            get => totalVanguarda;
            set
            {
                if (totalVanguarda != value)
                {
                    totalVanguarda = value;
                    RaisePropertyChanged(() => TotalVanguarda);
                }
            }
        }

        private int totalRetaguarda;
        public int TotalRetaguarda
        {
            get => totalRetaguarda;
            set
            {
                if (totalRetaguarda != value)
                {
                    totalRetaguarda = value;
                    RaisePropertyChanged(() => TotalRetaguarda);
                }
            }
        }

        private string totalAuxiliaresVanguarda;
        public string TotalAuxiliaresVanguarda
        {
            get => totalAuxiliaresVanguarda;
            set
            {
                if (totalAuxiliaresVanguarda != value)
                {
                    totalAuxiliaresVanguarda = value;
                    RaisePropertyChanged(() => TotalAuxiliaresVanguarda);
                }
            }
        }
        private string totalAuxiliaresRetaguarda;
        public string TotalAuxiliaresRetaguarda
        {
            get => totalAuxiliaresRetaguarda;
            set
            {
                if (totalAuxiliaresRetaguarda != value)
                {
                    totalAuxiliaresRetaguarda = value;
                    RaisePropertyChanged(() => TotalAuxiliaresRetaguarda);
                }
            }
        }
        #endregion Propriedades de binding

        #region Commands
        public RelayCommand CmdIncluirResponsavel { get; set; }
        public RelayCommand CmdExcluirResponsavel { get; set; }
        #endregion Commands

        public ResponsaveisViewModel(CadastrosViewModel cadastrosVM)
        {
            cadastroViewModel = cadastrosVM;
            CarregarResponsaveis();
            ListaCidadesSelecionaveis = cadastroViewModel.ListarCidadesSelecionaveis();
            CmdExcluirResponsavel = new RelayCommand(ExcluirResponsavel, () => CanExcluirResponsavel());
        }

        private bool CanExcluirResponsavel()
        {
            return (ResponsavelSelecionado != null && ResponsavelSelecionado.Id != 0);
        }

        #region Métodos de consulta
        public void CarregarResponsaveis()
        {
            using (DBCursilho ctx = new DBCursilho())
            {
                ctx.Responsaveis.Where(r => r.CursilhoId == App.Parametros.CursilhoId)
                    .Include("Cidade").Include("Grupo").Include("Mensagem")
                    .OrderBy(r => r.Nome).Load();
                responsaveisConsulta = ctx.Responsaveis.Local.ToList();
                ListaResponsaveis = new BindingList<Responsavel>(responsaveisConsulta);
            }

            NomeBusca = "";
        }
        #endregion Métodos de consulta

        #region Métodos de atualização
        public void NovoResponsavel()
        {
            ListaCidadesSelecionaveis = cadastroViewModel.ListarCidadesSelecionaveis();
            ListaGruposSelecionaveis = cadastroViewModel.ListarGrupos();
            ListaMensagensSelecionaveis = cadastroViewModel.ListarMensagens();

            using (DBCursilho ctx = new DBCursilho())
            {
                var mensagem = ctx.Mensagens.FirstOrDefault(m => m.NomeMensagem.Contains("#"));
                var grupo = ctx.Grupos.FirstOrDefault(g => g.CursilhoId == App.Parametros.CursilhoId && g.Nome.Contains("#"));

                ResponsavelSelecionado = new Responsavel()
                {
                    Cursilho = App.Parametros.Cursilho,
                    Mensagem = ListaMensagensSelecionaveis.FirstOrDefault(m => m.MensagemId == mensagem.MensagemId),
                    Grupo = ListaGruposSelecionaveis.FirstOrDefault(g => g.GrupoId == grupo.GrupoId)
                };
            }
        }

        public void CarregarResponsavel()
        {
            ListaCidadesSelecionaveis = cadastroViewModel.ListarCidadesSelecionaveis();
            ListaGruposSelecionaveis = cadastroViewModel.ListarGrupos();
            ListaMensagensSelecionaveis = cadastroViewModel.ListarMensagens();

            ResponsavelSelecionado.Cidade = ListaCidadesSelecionaveis
                .FirstOrDefault(c => c.CidadeId == ResponsavelSelecionado.CidadeId);
            ResponsavelSelecionado.Grupo = ListaGruposSelecionaveis
                .FirstOrDefault(g => g.GrupoId == ResponsavelSelecionado.GrupoId);
            ResponsavelSelecionado.Mensagem = ListaMensagensSelecionaveis
                .FirstOrDefault(m => m.MensagemId == ResponsavelSelecionado.MensagemId);
        }

        internal bool AtualizarResponsavel()
        {
            var retorno = false;
            var novo = (ResponsavelSelecionado.Id == 0);

            using (var ctx = new DBCursilho())
            {
                try
                {
                    // Verifica erros no model
                    var erro = "";
                    var errosModel = ValidarModel.GetErrors(ResponsavelSelecionado);

                    foreach (var erroEncontrado in errosModel)
                    {
                        erro += erroEncontrado.MensagemErro + Environment.NewLine;
                    }

                    if (ResponsavelSelecionado.Cidade == null)
                        erro += "Cidade deve ser informada!" + Environment.NewLine;

                    if (ResponsavelSelecionado.Grupo == null)
                        erro += "Por favor selecione um grupo" + Environment.NewLine;

                    if (ResponsavelSelecionado.Mensagem == null)
                        erro += "Por favor selecione uma mensagem" + Environment.NewLine;

                    if (!string.IsNullOrEmpty(erro))
                    {
                        throw new Exception(erro);
                    }

                    // Atualizando Chaves estrangeiras
                    ResponsavelSelecionado.Grupo = ctx.Grupos
                        .FirstOrDefault(g => g.GrupoId == ResponsavelSelecionado.Grupo.GrupoId);
                    ResponsavelSelecionado.Mensagem = ctx.Mensagens
                        .FirstOrDefault(m => m.MensagemId == ResponsavelSelecionado.Mensagem.MensagemId);

                    // Atualiza dados do candidato
                    ctx.Responsaveis.Attach(ResponsavelSelecionado);

                    // Aplicando atualizações no BD
                    ctx.Entry(ResponsavelSelecionado).State = (novo ? EntityState.Added : EntityState.Modified);

                    // Nome no crachá
                    ResponsavelSelecionado.Nome = ResponsavelSelecionado.Nome.Trim();
                    if (string.IsNullOrWhiteSpace(ResponsavelSelecionado.NomeCracha))
                        ResponsavelSelecionado.NomeCracha = ResponsavelSelecionado.Nome.Trim().Contains(" ") ? ResponsavelSelecionado.Nome
                            .Substring(0, ResponsavelSelecionado.Nome.IndexOf(" ")) : ResponsavelSelecionado.Nome.Trim();

                    try
                    {
                        ctx.SaveChanges();
                    }
                    catch (Exception e) // Tratamento de contorno devido ao erro de SQLite
                    {
                        var exc = (e.Message + e.InnerException.Message).ToUpper();
                        if (exc.Contains("UNIQUE") && exc.Contains("RESPONSAVEIS.ID"))
                        {
                            ResponsavelSelecionado.Id = 0;
                            ctx.Entry(ResponsavelSelecionado).State = EntityState.Added;
                            ctx.SaveChanges();
                        }
                        else
                        {
                            throw e;
                        }
                    }

                    retorno = true;
                }
                catch (Exception ex)
                {
                    var erros = "";

                    if (string.IsNullOrEmpty(erros.Trim()))
                    {
                        erros = ex.Message;

                        if (erros.ToUpper().Contains("INNER EXCEPTION FOR DETAILS"))
                        {
                            erros += Environment.NewLine + ex.InnerException.Message;
                        }
                    }

                    MsgBox.Show(erros, "Erro de atualização", Buttons.OK, Icons.Error);
                    return false;
                }
            }

            if (retorno)
            {
                var idResponsavel = ResponsavelSelecionado.Id;
                CarregarResponsaveis();
                NomeBusca = "";

                ResponsavelSelecionado = ListaResponsaveis.FirstOrDefault(r => r.Id == idResponsavel);
            }

            return retorno;
        }

        internal void ExcluirResponsavel()
        {
            MainWindow wPrincipal = (MainWindow)Application.Current.MainWindow;

            var result = MsgBox.Show($"Tem certeza que deseja excluir \"{ResponsavelSelecionado.Nome}\"?", "Excluir responsável",
                Buttons.YesNo, Icons.Question, AnimateStyle.ZoomIn, wPrincipal);

            if (result != System.Windows.Forms.DialogResult.Yes)
                return;

            try
            {
                using (var ctx = new DBCursilho())
                {
                    ctx.Entry(ResponsavelSelecionado).State = EntityState.Deleted;
                    ctx.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MsgBox.Show("Erro ao excluir Responsável! Verifique: " + Environment.NewLine +
                    ex.Message, "Exclusão de responsável", Buttons.OK, Icons.Error);
            }

            CarregarResponsaveis();
        }
        #endregion Métodos de atualização

    }
}
