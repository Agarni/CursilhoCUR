using GalaSoft.MvvmLight;
using MCC_CUR.Domain;
using System.Linq;
using MCC_CUR.Models;
using MCC_CUR.Data;
using MCC_CUR.View;
using GalaSoft.MvvmLight.Command;
using MaterialDesignThemes.Wpf;
using Microsoft.EntityFrameworkCore;
using MCC_CUR.Relatorios;
using System.Collections.Generic;
using DevExpress.XtraReports.UI;
using System;
using System.Threading.Tasks;

namespace MCC_CUR.ViewModel
{
    public class MainWindowViewModel : ViewModelBase
    {
        #region Propriedades
        public OpcaoItem[] Opcoes { get; }
        public string NomeCUR { get; set; }
        private OpcaoItem _opcaoSelecionada;
        public OpcaoItem OpcaoSelecionada
        {
            get => _opcaoSelecionada;
            set
            {
                if (_opcaoSelecionada == value)
                    return;

                _opcaoSelecionada = value;
                RaisePropertyChanged(() => OpcaoSelecionada);
            }
        }

        #region Commands
        public RelayCommand ConfiguracoesCommand { get; set; }
        #endregion Commands

        #endregion Propriedades

        #region Variáveis globais
        private string ultimoErro;
        #endregion Variáveis globais

        public MainWindowViewModel()
        {
            NomeCUR = "Movimento de Cursilhos de Cristandade - MCC";

            // Carregando configurações
            Parametrizacao _parametros;
            using (var context = new DBCursilho())
            {
                _parametros = context.Parametros.Include("Cursilho").Single();

                // Verificando se existe a antiga configuração do responsável por grupo
                if (context.Responsaveis
                    .FirstOrDefault(x => x.TipoFuncao == TipoFuncao.ResponsavelGrupo) != null)
                {
                    ultimoErro = "";
                    Task.WaitAll(new Task[] { AtualizaResponsavelGrupo(context) });

                    if (ultimoErro != "")
                    {
                        BlurMessageBox.MsgBox.Show("Erro ao atualizar responsáveis!" + Environment.NewLine +
                            Environment.NewLine + ultimoErro, "Atualização de responsável",
                            BlurMessageBox.Buttons.OK, BlurMessageBox.Icons.Error);
                    }
                }
            }

            if (_parametros != null)
            {
                NomeCUR = _parametros.Cursilho.DescricaoCursilho;
            }
            else
            {
                _parametros = new Parametrizacao();
            }

            App.Parametros = _parametros;

            Opcoes = new[]
            {
                new OpcaoItem("MCC", new Home()),
                new OpcaoItem("Cadastros", new CadastrosView()),
                new OpcaoItem("Impressões", new ImpressoesView())
            };

            // Iniciando variáveis
            OpcaoSelecionada = Opcoes[0];
            ConfiguracoesCommand = new RelayCommand(Configuracoes);
        }

        public async Task<bool> AtualizaResponsavelGrupo(DBCursilho ctx)
        {
            try
            {
                var responsaveis = ctx.Responsaveis.Where(x => x.TipoFuncao == TipoFuncao.ResponsavelGrupo);
                await responsaveis.ForEachAsync(
                    r =>
                    {
                        r.EhResponsavelGrupo = true;
                        r.TipoFuncao = TipoFuncao.Responsavel;
                    });
                ctx.SaveChanges();
            }
            catch (Exception ex)
            {
                ultimoErro = ex.Message;
                return false;
            }

            return true;
        }

        #region Métodos dos Commands
        public async void Configuracoes()
        {
            var msg = new Helpers.MensagemDialog()
            {
                Message = { Text = "Configurações" }
            };

            await DialogHost.Show(msg, "RootDialog");
        }

        #endregion Métodos dos Commands
    }
}
