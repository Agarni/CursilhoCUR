using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlurMessageBox;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using MCC_CUR.Data;
using MCC_CUR.Helpers;
using MCC_CUR.Models;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace MCC_CUR.ViewModel
{
    public class CursilhosViewModel : ViewModelBase
    {
        #region Propriedades

        #endregion Propriedades

        #region Variáveis globais
        private CadastrosViewModel cadastroViewModel;
        private List<Cursilho> cursilhosConsulta;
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
                    ListaCursilhos = new BindingList<Cursilho>(cursilhosConsulta);
                }
                else
                {
                    ListaCursilhos = new BindingList<Cursilho>(cursilhosConsulta.Where(
                        x => x.DescricaoCursilho.ToUpper().Contains(_nomeBusca.ToUpper())).ToList());
                }
            }
        }

        internal void CarregarCursilho()
        {
            CursilhoSelecionado.Cidade = ListaCidadesSelecionaveis
                .FirstOrDefault(c => c.CidadeId == CursilhoSelecionado.CidadeId);
        }

        private BindingList<Cursilho> _listaCursilhos;
        public BindingList<Cursilho> ListaCursilhos
        {
            get => _listaCursilhos;
            set
            {
                if (_listaCursilhos != value)
                {
                    _listaCursilhos = value;
                    RaisePropertyChanged(() => ListaCursilhos);
                }
            }
        }
        private Cursilho _CursilhoSelecionado;
        public Cursilho CursilhoSelecionado
        {
            get => _CursilhoSelecionado;
            set
            {
                if (_CursilhoSelecionado != value)
                {
                    _CursilhoSelecionado = value;
                    RaisePropertyChanged(() => CursilhoSelecionado);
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
        #endregion Propriedades de binding

        #region Commands
        public RelayCommand CmdIncluirCursilho { get; set; }
        public RelayCommand CmdExcluirCursilho { get; set; }
        #endregion Commands

        public CursilhosViewModel(CadastrosViewModel cadastrosVM)
        {
            cadastroViewModel = cadastrosVM;
            CarregarCursilhos();
            ListaCidadesSelecionaveis = cadastroViewModel.ListarCidadesSelecionaveis();
            CmdExcluirCursilho = new RelayCommand(ExcluirCursilho, () => CanExcluirCursilho());
        }

        public bool CanExcluirCursilho()
        {
            if (CursilhoSelecionado == null)
                return false;

            return (CursilhoSelecionado.CursilhoId != 0);
        }

        #region Métodos de consulta
        public void CarregarCursilhos()
        {
            using (DBCursilho ctx = new DBCursilho())
            {
                ctx.Cursilhos.Where(r => r.CursilhoId == App.Parametros.CursilhoId)
                    .OrderBy(r => r.DescricaoCursilho).Load();
                cursilhosConsulta = ctx.Cursilhos.Local.ToList();
                ListaCursilhos = new BindingList<Cursilho>(cursilhosConsulta);
            }

            NomeBusca = "";
        }
        #endregion Métodos de consulta

        #region Métodos de atualização
        public void NovoCursilho()
        {
            using (DBCursilho ctx = new DBCursilho())
            {
                var mensagem = ctx.Mensagens.FirstOrDefault(m => m.NomeMensagem.Contains("#"));
                var cursilho = ctx.Cursilhos.FirstOrDefault(g => g.CursilhoId == App.Parametros.CursilhoId && 
                    g.DescricaoCursilho.Contains("#"));

                CursilhoSelecionado = new Cursilho();
            }
        }

        internal bool AtualizarCursilho()
        {
            var retorno = false;
            var novo = (CursilhoSelecionado.CursilhoId == 0);

            using (var ctx = new DBCursilho())
            {
                try
                {
                    // Verifica erros no model
                    var erro = "";
                    var errosModel = ValidarModel.GetErrors(CursilhoSelecionado);

                    foreach (var erroEncontrado in errosModel)
                    {
                        erro += erroEncontrado.MensagemErro + Environment.NewLine;
                    }

                    if (CursilhoSelecionado.Cidade == null)
                        erro += "Cidade deve ser informada!" + Environment.NewLine;

                    if (!string.IsNullOrEmpty(erro))
                    {
                        throw new Exception(erro);
                    }

                    // Atualiza dados do cursilho
                    ctx.Cursilhos.Attach(CursilhoSelecionado);

                    // Aplicando atualizações no BD
                    ctx.Entry(CursilhoSelecionado).State = (novo ? EntityState.Added : EntityState.Modified);

                    try
                    {
                        ctx.SaveChanges();
                    }
                    catch (Exception e) // Tratamento de contorno devido ao erro de SQLite
                    {
                        var exc = (e.Message + e.InnerException.Message).ToUpper();
                        if (exc.Contains("UNIQUE") && exc.Contains("Cursilhos.CursilhoId"))
                        {
                            CursilhoSelecionado.CursilhoId = 0;
                            ctx.Entry(CursilhoSelecionado).State = EntityState.Added;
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
                var idCursilho = CursilhoSelecionado.CursilhoId;
                CarregarCursilhos();
                NomeBusca = "";

                CursilhoSelecionado = ListaCursilhos.FirstOrDefault(r => r.CursilhoId == idCursilho);
            }

            return retorno;
        }

        internal void ExcluirCursilho()
        {
            MainWindow wPrincipal = (MainWindow)Application.Current.MainWindow;

            var result = MsgBox.Show($"Tem certeza que deseja excluir \"{CursilhoSelecionado.DescricaoCursilho}\"?", "Excluir cursilho",
                Buttons.YesNo, Icons.Question, AnimateStyle.ZoomIn, wPrincipal);

            if (result != System.Windows.Forms.DialogResult.Yes)
                return;

            try
            {
                using (var ctx = new DBCursilho())
                {
                    if (ctx.Candidatos.FirstOrDefault(c => c.CursilhoId == CursilhoSelecionado.CursilhoId) != null ||
                        ctx.Responsaveis.FirstOrDefault(c => c.CursilhoId == CursilhoSelecionado.CursilhoId) != null)
                    {
                        MsgBox.Show("Não é possível excluir esse cursilho enquanto existirem dados associados a ele!",
                            "Excluir cursilho", Buttons.OK, Icons.Exclamation);
                        return;
                    }

                    ctx.Entry(CursilhoSelecionado).State = EntityState.Deleted;
                    ctx.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MsgBox.Show("Erro ao excluir Cursilho! Verifique: " + Environment.NewLine +
                    ex.Message, "Exclusão de cursilho", Buttons.OK, Icons.Error);
            }

            CarregarCursilhos();
        }
        #endregion Métodos de atualização
    }
}
