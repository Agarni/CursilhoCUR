using DevExpress.Mvvm;
using DevExpress.XtraReports.UI;
using GalaSoft.MvvmLight.Command;
using MCC_CUR.Data;
using MCC_CUR.Models;
using MCC_CUR.Relatorios;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCC_CUR.ViewModel
{
    public class ImpressoesViewModel : ViewModelBase
    {
        #region Variáveis de binding
        #endregion Variáveis de binding

        #region Variáveis globais
        private bool _quadranteNormal;
        public bool QuadranteNormal
        {
            get => _quadranteNormal;
            set
            {
                if (_quadranteNormal != value)
                {
                    _quadranteNormal = value;
                    RaisePropertyChanged(() => QuadranteNormal);
                }
            }
        }
        private bool _quadranteCapas;
        public bool QuadranteCapas
        {
            get => _quadranteCapas;
            set
            {
                if (_quadranteCapas != value)
                {
                    _quadranteCapas = value;
                    RaisePropertyChanged(() => QuadranteCapas);
                }
            }
        }
        private bool _quadrantePaisagem;
        public bool QuadrantePaisagem
        {
            get => _quadrantePaisagem;
            set
            {
                if (_quadrantePaisagem != value)
                {
                    _quadrantePaisagem = value;
                    RaisePropertyChanged(() => QuadrantePaisagem);
                }
            }
        }
        private bool _quadranteGrupos;
        public bool QuadranteGrupos
        {
            get => _quadranteGrupos;
            set
            {
                if (_quadranteGrupos != value)
                {
                    _quadranteGrupos = value;
                    RaisePropertyChanged(() => QuadranteGrupos);
                }
            }
        }
        #endregion Variáveis globais

        #region Commands
        public RelayCommand CmdImprimeQuadrante { get; set; }
        #endregion Commands

        public ImpressoesViewModel()
        {
            QuadranteNormal = true;

            CmdImprimeQuadrante = new RelayCommand(ImprimirQuadrante);
        }

        public void ImprimirQuadrante()
        {
            // Quando for impressão de grupos
            if (QuadranteGrupos)
            {
                ImprimirGrupos();
                return;
            }

            // Quando for capas dos quadrantes
            if (QuadranteCapas)
            {
                return;
            }

            var candidatos = new List<Candidato>();

            using (var ctx = new DBCursilho())
            {
                // Carregando responsáveis
                var listResponsaveis = ctx.Responsaveis.Where(r => r.CursilhoId == App.Parametros.CursilhoId &&
                    r.TipoFuncao != TipoFuncao.Atualizacao).Include("Cidade").Include("Mensagem")
                    .OrderBy(r => r.Equipe).ThenBy(r => r.Nome).ToList();
                foreach (var item in listResponsaveis)
                {
                    var idGrupo = -2;
                    var nomeGrupo = "RESPONSÁVEIS " + item.Equipe.ToString().ToUpper();

                    switch (item.TipoFuncao)
                    {
                        case TipoFuncao.AssessorEclesiastico:
                            idGrupo = -5;
                            nomeGrupo = "DIREÇÃO ESPIRITUAL";
                            break;

                        case TipoFuncao.Coordenador:
                            idGrupo = -4;
                            nomeGrupo = "COORDENADORES";
                            break;

                        case TipoFuncao.Base:
                            idGrupo = -3;
                            nomeGrupo = "BASES";
                            break;

                        default:
                            if (item.Equipe == Equipe.Retaguarda)
                                idGrupo = -1;
                            break;
                    }

                    candidatos.Add(new Candidato()
                    {
                        Cursilho = App.Parametros.Cursilho,
                        Nome = item.Nome,
                        NomeCracha = item.NomeCracha,
                        CandidatoCidade = item.Cidade,
                        Telefones = item.Telefones,
                        DataNascimento = item.DataNascimento,
                        Email = item.Email,
                        Grupo = new Grupo()
                        {
                            Cursilho = App.Parametros.Cursilho,
                            GrupoId = idGrupo,
                            Nome = nomeGrupo
                        },
                        GrupoId = idGrupo,
                        Observacoes = item.Mensagem.NomeMensagem.Contains("#") ? "" :
                            item.Mensagem.NomeMensagem
                    });
                }

                // Carregando cursilhistas de atualização
                listResponsaveis = ctx.Responsaveis.Where(r => r.CursilhoId == App.Parametros.CursilhoId &&
                    r.TipoFuncao == TipoFuncao.Atualizacao).Include("Cidade").Include("Mensagem")
                    .OrderBy(r => r.Equipe).ThenBy(r => r.Nome).ToList();

                foreach (var item in listResponsaveis)
                {
                    candidatos.Add(new Candidato()
                    {
                        Cursilho = App.Parametros.Cursilho,
                        Nome = item.Nome,
                        NomeCracha = item.NomeCracha,
                        CandidatoCidade = item.Cidade,
                        Telefones = item.Telefones,
                        DataNascimento = item.DataNascimento,
                        Email = item.Email,
                        Grupo = new Grupo()
                        {
                            Cursilho = App.Parametros.Cursilho,
                            GrupoId = 0,
                            Nome = "ATUALIZAÇÃO"
                        },
                        GrupoId = 0,
                        Observacoes = item.Mensagem.NomeMensagem.Contains("#") ? "" :
                            item.Mensagem.NomeMensagem
                    });
                }

                // Carregando candidatos
                candidatos.AddRange(ctx.Candidatos
                    .Where(c => c.CursilhoId == App.Parametros.CursilhoId)
                    .Include("Cursilho")
                    .Include("Grupo")
                    .Include("CandidatoCidade")
                    .OrderBy(c => c.GrupoId).ThenBy(c => c.Nome)
                    .ToList());
            }

            XtraReport rpt;

            if (QuadrantePaisagem)
            {
                rpt = new RptCusilhistasPaisagem();
            }
            else
            {
                rpt = new RptCusilhistas(QuadranteCapas);
            }

            rpt.DataSource = candidatos;

            ReportPrintTool tool = new ReportPrintTool(rpt);
            tool.PreviewForm.Text = "Preview do quadrante";
            tool.ShowPreviewDialog();
        }

        private void ImprimirGrupos()
        {
            var candidatos = new List<Candidato>();

            using (var ctx = new DBCursilho())
            {
                // Carregando candidatos
                candidatos.AddRange(ctx.Candidatos
                    .Where(c => c.CursilhoId == App.Parametros.CursilhoId)
                    .Include("Cursilho")
                    .Include("Grupo")
                    .Include("CandidatoCidade")
                    .OrderBy(c => c.GrupoId).ThenBy(g => g.SexoPessoa).ThenBy(c => c.Nome)
                    .ToList());
            }

            RptGrupos rptGrupos = new RptGrupos()
            {
                DataSource = candidatos
            };

            ReportPrintTool tool = new ReportPrintTool(rptGrupos);
            tool.PreviewForm.Text = "Preview dos grupos";
            tool.ShowPreviewDialog();
        }
    }
}
