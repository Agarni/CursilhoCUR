using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using MCC_CUR.Data;
using MCC_CUR.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using BlurMessageBox;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using MCC_CUR.Helpers;
using Utileco;

namespace MCC_CUR.ViewModel
{
    public class CandidatosViewModel : ViewModelBase
    {
        #region Propriedades
        public Candidato CandidatoOriginal = new Candidato();
        #endregion Propriedades

        #region Propriedades de binding
        private bool _IsCandidatoOpen;
        public bool IsCandidatoOpen
        {
            get => _IsCandidatoOpen;
            set
            {
                if (value == _IsCandidatoOpen)
                    return;

                _IsCandidatoOpen = value;
                RaisePropertyChanged(() => IsCandidatoOpen);
            }
        }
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
                    ListaCandidatos = new BindingList<Candidato>(candidatosConsulta);
                }
                else
                {
                    ListaCandidatos = new BindingList<Candidato>(candidatosConsulta.Where(
                        x => x.Nome.ToUpper().RemoveAccents()
                        .Contains(_nomeBusca.ToUpper().RemoveAccents())).ToList());
                }
            }
        }
        private BindingList<Cidade> _listaCidades;
        public BindingList<Cidade> ListaCidades
        {
            get => _listaCidades;
            set
            {
                if (_listaCidades == value)
                    return;

                _listaCidades = value;
                RaisePropertyChanged(() => ListaCidades);

                ListaCidadesSelecionaveis = new BindingList<Cidade>(ListaCidades
                    .Where(x => x.CidadeId > 0 && x.CidadeAtiva == 1).ToList());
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
        private Cidade _cidadeSelecionada;
        public Cidade CidadeSelecionada
        {
            get => _cidadeSelecionada;
            set
            {
                if (_cidadeSelecionada == value)
                    return;

                _cidadeSelecionada = value;
                RaisePropertyChanged(() => CidadeSelecionada);

                VerCidadeGrid = (value.CidadeId == 0 ? Visibility.Visible : Visibility.Hidden);

                // Carregando candidatos
                CarregarCandidatos(_cidadeSelecionada.CidadeId);
            }
        }
        private int _OrdemCidadePadrinho = -1;
        public int OrdemCidadePadrinho
        {
            get => _OrdemCidadePadrinho;
            set
            {
                if (value == _OrdemCidadePadrinho)
                    return;

                _OrdemCidadePadrinho = value;
                RaisePropertyChanged(() => OrdemCidadePadrinho);
            }
        }
        private BindingList<Candidato> _listaCandidatos;
        public BindingList<Candidato> ListaCandidatos
        {
            get => _listaCandidatos;
            set
            {
                if (_listaCandidatos == value)
                    return;

                _listaCandidatos = value;
                RaisePropertyChanged(() => ListaCandidatos);
                CalculaTotais();
            }
        }
        private int _totalFeminino;
        public int TotalFeminino
        {
            get => _totalFeminino;
            set
            {
                if (_totalFeminino != value)
                {
                    _totalFeminino = value;
                    RaisePropertyChanged(() => TotalFeminino);
                }
            }
        }
        private int _totalMasculino;
        public int TotalMasculino
        {
            get => _totalMasculino;
            set
            {
                if (_totalMasculino != value)
                {
                    _totalMasculino = value;
                    RaisePropertyChanged(() => TotalMasculino);
                }
            }
        }
        private Candidato _candidatoSelecionado;
        public Candidato CandidatoSelecionado
        {
            get => _candidatoSelecionado;
            set
            {
                if (value == _candidatoSelecionado)
                    return;

                _candidatoSelecionado = value;
                RaisePropertyChanged(() => CandidatoSelecionado);
            }
        }
        private bool _permiteIncluir = false;
        public bool PermiteIncluir
        {
            get => _permiteIncluir;
            set
            {
                if (value == _permiteIncluir)
                    return;

                _permiteIncluir = value;
                RaisePropertyChanged(() => PermiteIncluir);
            }
        }
        private Cidade _padrinhoCidade;
        public Cidade PadrinhoCidadeSelecionado
        {
            get => _padrinhoCidade;
            set
            {
                if (value == _padrinhoCidade)
                    return;

                _padrinhoCidade = value;
                RaisePropertyChanged(() => PadrinhoCidadeSelecionado);
            }
        }
        private Visibility _verCidadeGrid = Visibility.Collapsed;
        public Visibility VerCidadeGrid
        {
            get => _verCidadeGrid;
            set
            {
                if (_verCidadeGrid != value)
                {
                    _verCidadeGrid = value;

                    RaisePropertyChanged(() => VerCidadeGrid);
                }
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

        public RelayCommand CmdExcluirCandidato { get; set; }
        #endregion Propriedades de binding

        #region Variáveis globais
        private List<Candidato> _candidatos;
        private List<Candidato> candidatosConsulta;
        #endregion Variáveis globais

        public CandidatosViewModel()
        {
            IsCandidatoOpen = false;
            CmdExcluirCandidato = new RelayCommand(ExcluirCandidato, () => CanExcluirCandidato());
        }

        #region Métodos de consulta
        public void CarregarCidades()
        {
            var cidades = new List<Cidade>()
            {
                new Cidade()
                {
                    CidadeId = 0, NomeCidade = "Todas cidades"
                }
            };

            using (var DbContext = new DBCursilho())
            {
                DbContext.Cidades.Where(x => x.CidadeAtiva == 1).OrderBy(x => x.NomeCidade).Load();
                cidades.AddRange(DbContext.Cidades.Local);
                ListaCidades = new BindingList<Cidade>(cidades);
            }

            CidadeSelecionada = ListaCidades.FirstOrDefault();
        }

        public void CarregarCandidatos(int idCidade = 0)
        {
            using (var ctx = new DBCursilho())
            {
                var candidatos = (idCidade == 0 ?
                    ctx.Candidatos.Where(x => x.CursilhoId == App.Parametros.CursilhoId) :
                    ctx.Candidatos.Where(x => x.CursilhoId == App.Parametros.CursilhoId && x.CandidatoCidade.CidadeId == idCidade))
                    .Include("CandidatoCidade").Include("PadrinhoCidade").Include("Grupo");
                _candidatos = candidatos.ToList();
            }

            if (_candidatos != null)
            {
                candidatosConsulta = _candidatos.OrderBy(x => x.Nome).ToList();
                ListaCandidatos = new BindingList<Candidato>(candidatosConsulta);
                CandidatoSelecionado = ListaCandidatos.FirstOrDefault();
            }
            else
            {
                ListaCandidatos = new BindingList<Candidato>();
                candidatosConsulta = new List<Candidato>();
            }

            NomeBusca = "";
            PermiteIncluir = CanNovoCandidato();

            CarregarGrupos();
        }

        public void CarregarGrupos()
        {
            using (var ctx = new DBCursilho())
            {
                ListaGruposSelecionaveis = new BindingList<Grupo>(ctx.Grupos
                    .Where(g => g.Cursilho.CursilhoId == App.Parametros.CursilhoId)
                    .OrderBy(g => g.Nome).ToList());
            }
        }
        #endregion Métodos de consulta

        #region Manutenção de candidatos
        public bool CanNovoCandidato()
        {
            return (ListaCidades.Count > 0 && CidadeSelecionada?.CidadeId > 0);
        }

        public void NovoCandidato()
        {
            PadrinhoCidadeSelecionado = ListaCidadesSelecionaveis
                .FirstOrDefault(p => p.CidadeId == CidadeSelecionada.CidadeId);
            CandidatoSelecionado = new Candidato()
            {
                CursilhoId = App.Parametros.CursilhoId,
                CandidatoCidade = CidadeSelecionada,
                PadrinhoCidade = PadrinhoCidadeSelecionado,
                Grupo = ListaGruposSelecionaveis.FirstOrDefault(g => g.Nome.Contains("#"))
            };
        }

        public bool AtualizarCandidato()
        {
            var retorno = false;
            var novo = (CandidatoSelecionado.Id == 0);
            
            using (var ctx = new DBCursilho())
            {
                try
                {
                    // Verifica erros no model
                    var erro = "";
                    var errosModel = ValidarModel.GetErrors(CandidatoSelecionado);

                    foreach (var erroEncontrado in errosModel)
                    {
                        erro += erroEncontrado.MensagemErro + Environment.NewLine;
                    }

                    if (!string.IsNullOrEmpty(erro))
                    {
                        throw new Exception(erro);
                    }

                    // Cidade do candidato
                    if (novo)
                    {
                        if (ctx.Entry(CidadeSelecionada).State == EntityState.Detached)
                            ctx.Cidades.Attach(CidadeSelecionada);

                        CandidatoSelecionado.CandidatoCidade = CidadeSelecionada;
                        ctx.Entry(CidadeSelecionada).State = EntityState.Unchanged;
                    }

                    // Cidade do padrinho
                    if (novo || CandidatoSelecionado.PadrinhoCidadeId != PadrinhoCidadeSelecionado.CidadeId)
                    {
                        if (ctx.Entry(PadrinhoCidadeSelecionado).State == EntityState.Detached)
                            ctx.Cidades.Attach(PadrinhoCidadeSelecionado);

                        ctx.Entry(PadrinhoCidadeSelecionado).State = EntityState.Unchanged;
                        CandidatoSelecionado.PadrinhoCidade = PadrinhoCidadeSelecionado;
                    }

                    // Grupo participante no CUR
                    int idGrupo = CandidatoSelecionado.Grupo.GrupoId;
                    CandidatoSelecionado.Grupo = ctx.Grupos
                        .FirstOrDefault(g => g.GrupoId == CandidatoSelecionado.Grupo.GrupoId);

                    //if (grupoSelecionado.GrupoId != 0 || grupoSelecionado.GrupoId != CandidatoSelecionado.GrupoId)
                    //{
                    //    //if (ctx.Entry(grupoSelecionado).State != EntityState.Detached)
                    //    //    ctx.Entry(grupoSelecionado).State = EntityState.Detached;

                    //    //ctx.Grupos.Attach(grupoSelecionado);
                    //    //ctx.Entry(grupoSelecionado).State = EntityState.Unchanged;


                    //    CandidatoSelecionado.Grupo = ctx.Grupos.FirstOrDefault(g => g.GrupoId == grupoSelecionado.GrupoId);
                    //}
                    //else
                    //{
                    //    CandidatoSelecionado.Grupo = null;
                    //}

                    // Atualiza dados do candidato
                    ctx.Candidatos.Attach(CandidatoSelecionado);

                    // Aplicando atualizações no BD
                    ctx.Entry(CandidatoSelecionado).State = (novo ? EntityState.Added : EntityState.Modified);

                    // Nome no crachá
                    CandidatoSelecionado.Nome = CandidatoSelecionado.Nome.Trim();
                    if (string.IsNullOrWhiteSpace(CandidatoSelecionado.NomeCracha))
                        CandidatoSelecionado.NomeCracha = CandidatoSelecionado.Nome.Trim().Contains(" ") ? CandidatoSelecionado.Nome
                            .Substring(0, CandidatoSelecionado.Nome.IndexOf(" ")) : CandidatoSelecionado.Nome.Trim();
                    CandidatoSelecionado.Grupo = ctx.Grupos
                        .FirstOrDefault(g => g.GrupoId == idGrupo);

                    try
                    {
                        ctx.SaveChanges();

                        CalculaTotais();
                    }
                    catch (Exception e) // Tratamento de contorno devido ao erro de SQLite
                    {
                        var exc = (e.Message + e.InnerException.Message).ToUpper();
                        if (exc.Contains("UNIQUE") && exc.Contains("CANDIDATOS.ID"))
                        {
                            CandidatoSelecionado.Id = 0;
                            ctx.Entry(CandidatoSelecionado).State = EntityState.Added;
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

            if (novo)
            {
                CarregarCandidatos(CidadeSelecionada.CidadeId);
            }

            NomeBusca = "";

            return retorno;
        }

        private void CalculaTotais()
        {
            TotalFeminino = ListaCandidatos.Count(x => x.SexoPessoa == Sexo.Feminino);
            TotalMasculino = ListaCandidatos.Count(x => x.SexoPessoa == Sexo.Masculino);
        }

        public bool CanExcluirCandidato()
        {
            return (CandidatoSelecionado != null && CandidatoSelecionado.Id != 0);
        }

        public void ExcluirCandidato()
        {
            MainWindow wPrincipal = (MainWindow)Application.Current.MainWindow;

            var result = MsgBox.Show($"Tem certeza que deseja excluir \"{CandidatoSelecionado.Nome}\"?", "Excluir candidato (a)",
                Buttons.YesNo, Icons.Question, AnimateStyle.ZoomIn, wPrincipal);

            if (result != System.Windows.Forms.DialogResult.Yes)
                return;

            try
            {
                using (var ctx = new DBCursilho())
                {
                    ctx.Entry(CandidatoSelecionado).State = EntityState.Deleted;
                    ctx.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MsgBox.Show("Erro ao excluir Candidato! Verifique: " + Environment.NewLine +
                    ex.Message, "Exclusão de candidato", Buttons.OK, Icons.Error);
            }

            CarregarCandidatos(CidadeSelecionada.CidadeId);
        }
        #endregion Atualizações de candidatos
    }
}
