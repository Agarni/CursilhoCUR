using BlurMessageBox;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using MCC_CUR.Data;
using MCC_CUR.Helpers;
using MCC_CUR.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MCC_CUR.ViewModel
{
    public class GruposViewModel : ViewModelBase
    {
        #region Propriedades

        #endregion Propriedades

        #region Variáveis globais
        private CadastrosViewModel cadastroViewModel;
        private List<Grupo> gruposConsulta;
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
                    ListaGrupos = new BindingList<Grupo>(gruposConsulta);
                }
                else
                {
                    ListaGrupos = new BindingList<Grupo>(gruposConsulta.Where(
                        x => x.Nome.ToUpper().Contains(_nomeBusca.ToUpper())).ToList());
                }
            }
        }
        private BindingList<Grupo> _listaGrupos;
        public BindingList<Grupo> ListaGrupos
        {
            get => _listaGrupos;
            set
            {
                if (_listaGrupos != value)
                {
                    _listaGrupos = value;
                    RaisePropertyChanged(() => ListaGrupos);
                }
            }
        }
        private Grupo _GrupoSelecionado;
        public Grupo GrupoSelecionado
        {
            get => _GrupoSelecionado;
            set
            {
                if (_GrupoSelecionado != value)
                {
                    _GrupoSelecionado = value;
                    RaisePropertyChanged(() => GrupoSelecionado);
                }
            }
        }
        #endregion Propriedades de binding

        #region Commands
        public RelayCommand CmdIncluirGrupo { get; set; }
        public RelayCommand CmdExcluirGrupo { get; set; }
        #endregion Commands

        public GruposViewModel(CadastrosViewModel cadastrosVM)
        {
            cadastroViewModel = cadastrosVM;
            CarregarGrupos();
            CmdExcluirGrupo = new RelayCommand(ExcluirGrupo, () => CanExcluirGrupo());
        }

        public bool CanExcluirGrupo()
        {
            if (GrupoSelecionado == null)
                return false;

            return (GrupoSelecionado.GrupoId != 0 &&
                !GrupoSelecionado.Nome.ToUpper().Contains("#SEM GRUPO#"));
        }

        #region Métodos de consulta
        public void CarregarGrupos()
        {
            using (DBCursilho ctx = new DBCursilho())
            {
                ctx.Grupos.Where(r => r.CursilhoId == App.Parametros.CursilhoId)
                    .OrderBy(r => r.Nome).Load();
                gruposConsulta = ctx.Grupos.Local.ToList();
                ListaGrupos = new BindingList<Grupo>(gruposConsulta);
                GrupoSelecionado = ListaGrupos?.FirstOrDefault();
            }

            NomeBusca = "";
        }
        #endregion Métodos de consulta

        #region Métodos de atualização
        public void NovoGrupo()
        {
            GrupoSelecionado = new Grupo()
            {
                Cursilho = App.Parametros.Cursilho,
            };
        }

        internal bool AtualizarGrupo()
        {
            var retorno = false;
            var novo = (GrupoSelecionado.GrupoId == 0);

            using (var ctx = new DBCursilho())
            {
                try
                {
                    // Verifica erros no model
                    var erro = "";
                    var errosModel = ValidarModel.GetErrors(GrupoSelecionado);

                    foreach (var erroEncontrado in errosModel)
                    {
                        erro += erroEncontrado.MensagemErro + Environment.NewLine;
                    }

                    if (!string.IsNullOrEmpty(erro))
                    {
                        throw new Exception(erro);
                    }

                    // Atualiza dados do grupo
                    ctx.Grupos.Attach(GrupoSelecionado);

                    // Aplicando atualizações no BD
                    ctx.Entry(GrupoSelecionado).State = (novo ? EntityState.Added : EntityState.Modified);

                    try
                    {
                        ctx.SaveChanges();
                    }
                    catch (Exception e) // Tratamento de contorno devido ao erro de SQLite
                    {
                        var exc = (e.Message + e.InnerException.Message).ToUpper();
                        if (exc.Contains("UNIQUE") && exc.Contains("Grupos.ID"))
                        {
                            GrupoSelecionado.GrupoId = 0;
                            ctx.Entry(GrupoSelecionado).State = EntityState.Added;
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
                var idGrupo = GrupoSelecionado.GrupoId;
                CarregarGrupos();
                NomeBusca = "";

                GrupoSelecionado = ListaGrupos.FirstOrDefault(r => r.GrupoId == idGrupo);
            }

            return retorno;
        }

        internal void ExcluirGrupo()
        {
            MainWindow wPrincipal = (MainWindow)Application.Current.MainWindow;

            var result = MsgBox.Show($"Tem certeza que deseja excluir \"{GrupoSelecionado.Nome}\"?", "Excluir grupo",
                Buttons.YesNo, Icons.Question, AnimateStyle.ZoomIn, wPrincipal);

            if (result != System.Windows.Forms.DialogResult.Yes)
                return;

            try
            {
                using (var ctx = new DBCursilho())
                {
                    if (ctx.Candidatos.FirstOrDefault(c => c.GrupoId == GrupoSelecionado.GrupoId) != null ||
                        ctx.Responsaveis.FirstOrDefault(c => c.GrupoId == GrupoSelecionado.GrupoId) != null)
                    {
                        MsgBox.Show("Não é possível excluir esse grupo enquanto existirem candidatos ou responsáveis associaos a ele!",
                            "Excluir grupo", Buttons.OK, Icons.Exclamation);
                        return;
                    }

                    ctx.Entry(GrupoSelecionado).State = EntityState.Deleted;
                    ctx.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MsgBox.Show("Erro ao excluir Grupo! Verifique: " + Environment.NewLine +
                    ex.Message, "Exclusão de grupo", Buttons.OK, Icons.Error);
            }

            CarregarGrupos();
        }
        #endregion Métodos de atualização
    }
}
