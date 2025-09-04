using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MCC_CUR.Data;
using MCC_CUR.Relatorios;
using DevExpress.XtraReports.UI;
using System.ComponentModel;
using System.Windows.Media;
using Utileco;
using MCC_CUR.Models;
using System.IO;

namespace MCC_CUR.ViewModel
{
    public class ImpressaoCrachasViewModel : ViewModelBase
    {
        #region Variáveis de Binding
        private bool imprimeCandidatos;
        public bool ImprimeCandidatos
        {
            get => imprimeCandidatos;
            set
            {
                if (imprimeCandidatos != value)
                {
                    imprimeCandidatos = value;
                    RaisePropertyChanged(() => ImprimeCandidatos);
                }
            }
        }
        private bool imprimeResponsaveis;
        public bool ImprimeResponsaveis
        {
            get => imprimeResponsaveis;
            set
            {
                if (imprimeResponsaveis != value)
                {
                    imprimeResponsaveis = value;
                    RaisePropertyChanged(() => ImprimeResponsaveis);
                }
            }
        }

        private Color? _corNome;
        public Color? CorNome
        {
            get => _corNome;
            set
            {
                if (_corNome != value)
                {
                    _corNome = value;
                    RaisePropertyChanged(() => CorNome);
                    Util.Settings.Update("CorNome", value.ToString());
                }
            }
        }
        private Color? _corCidade;
        public Color? CorCidade
        {
            get => _corCidade;
            set
            {
                if (_corCidade != value)
                {
                    _corCidade = value;
                    RaisePropertyChanged(() => CorCidade);
                    Util.Settings.Update("CorCidade", value.ToString());
                }
            }
        }
        private string _arquivoImagem;
        public string ArquivoImagem
        {
            get => _arquivoImagem;
            set
            {
                if (_arquivoImagem != value)
                {
                    _arquivoImagem = value;
                    RaisePropertyChanged(() => ArquivoImagem);
                }
            }
        }
        #endregion Variáveis de Binding

        #region Commands
        public RelayCommand CmdImprimeCrachas { get; set; }
        public RelayCommand CmdImprimeCapas { get; set; }
        public RelayCommand CmdLocalizarArquivo { get; set; }
        #endregion Commands

        #region Variáveis globais
        private rptCrachas rptImpressaoCrachas = new rptCrachas();
        #endregion Variáveis globais

        public ImpressaoCrachasViewModel()
        {
            ImprimeCandidatos = true;
            imprimeResponsaveis = false;
            CmdImprimeCrachas = new RelayCommand(ImprimeCrachas);
            CmdImprimeCapas = new RelayCommand(ImprimeCapas);
            CmdLocalizarArquivo = new RelayCommand(LocalizarArquivo);
            ArquivoImagem = Util.Settings.Get("ArquivoImagemPastas");
            CorNome = Colors.Black;
            CorCidade = Colors.Navy;
        }

        public void ImprimeCrachas()
        {
            var cursilhistas = new List<Models.CursilhistaDTO>();
            cursilhistas = ServicoDbContext.GetCursilhistas(ImprimeCandidatos, ImprimeResponsaveis);
            rptImpressaoCrachas = null;
            rptImpressaoCrachas = new rptCrachas();

            if (cursilhistas.Count == 0)
            {
                BlurMessageBox.MsgBox.Show(string.Format("Não existem {0} cadastrados para imprimir crachás!",
                    imprimeCandidatos ? "Candidatos" : "Responsáveis"), "Impressão de crachás",
                    BlurMessageBox.Buttons.OK, BlurMessageBox.Icons.Exclamation);
                return;
            }

            // Título Cursilho
            rptImpressaoCrachas.xrLblCursilho.Font = new System.Drawing.Font("Verdana", 16, 
                System.Drawing.FontStyle.Bold);
            rptImpressaoCrachas.xrLblCursilho.ForeColor = Helpers.HelpersMCC.SysColorToDrawColor(Colors.Black);
            rptImpressaoCrachas.xrLblCursilho.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // Nome
            rptImpressaoCrachas.xrLblNome.ForeColor = Helpers.HelpersMCC.SysColorToDrawColor(CorNome.Value);
            rptImpressaoCrachas.xrLblCidade.ForeColor = Helpers.HelpersMCC.SysColorToDrawColor(CorCidade.Value);
            rptImpressaoCrachas.DataSource = cursilhistas.OrderBy(x => x.NomeCidade).ThenBy(x => x.NomeCracha);
            rptImpressaoCrachas.ShowPreview();

            ReportPrintTool rpt = new ReportPrintTool(rptImpressaoCrachas);
            rpt.PreviewForm.Text = "Visualização dos crachás";
            rpt.PreviewForm.FormClosed += PreviewForm_FormClosed;
            rpt.PreviewForm.ShowDialog();
            rptImpressaoCrachas.ClosePreview();
        }

        private void PreviewForm_FormClosed(object sender, System.Windows.Forms.FormClosedEventArgs e)
        {
            if (rptImpressaoCrachas != null)
                rptImpressaoCrachas.ClosePreview();
        }

        #region Impressão de pastas
        public void ImprimeCapas()
        {
            #region Arquivo das pastas
            if (!File.Exists(ArquivoImagem))
            {
                BlurMessageBox.MsgBox.Show("Arquivo não encontrado para impressão!", "Impressão de capas de pastas",
                    BlurMessageBox.Buttons.OK, BlurMessageBox.Icons.Exclamation);
                return;
            }

            Util.Settings.Update("ArquivoImagemPastas", ArquivoImagem);
            #endregion Arquivo das pastas

            rptCapaPastas rptCapaPastas = new rptCapaPastas();
            var lstResponsaveis = ServicoDbContext
                .GetResponsaveis(ServicoDbContext.TipoListaResponsaveis.Vanguarda)?.OrderBy(x => x.EquipeFuncional)
                .ThenBy(x => x.DescricaoFuncao).ToList();

            if (lstResponsaveis.Count() == 0)
            {
                BlurMessageBox.MsgBox.Show("Não existem responsáveis cadastrados para imprimir",
                    "Imprimir capa das pastas", BlurMessageBox.Buttons.OK, BlurMessageBox.Icons.Error);
                return;
            }

            lstResponsaveis.AddRange(new List<CursilhistaDTO>()
            {
                new CursilhistaDTO { NomeCracha = "Auxiliar", NomeCidade = "Diocese de Jaboticabal" },
                new CursilhistaDTO { NomeCracha = "Auxiliar", NomeCidade = "Diocese de Jaboticabal" }
            });

            rptCapaPastas.xrLblCursilho.Text = lstResponsaveis[0].CursilhoRealizado.ToUpper() + Environment.NewLine +
                App.Parametros.Cursilho.DataInicioCUR.ToString("dd") + " A " +
                App.Parametros.Cursilho.DataFimCUR.ToString("dd") + " DE " +
                App.Parametros.Cursilho.DataFimCUR.ToString("MMMM").ToUpper() + " DE " +
                App.Parametros.Cursilho.DataFimCUR.ToString("yyyy") + Environment.NewLine +
                "DIOCESE DE JABOTICABAL";
            rptCapaPastas.xrPctImagemCapa.ImageUrl = ArquivoImagem;
            rptCapaPastas.DataSource = lstResponsaveis;

            ReportPrintTool tool = new ReportPrintTool(rptCapaPastas);
            tool.PreviewForm.Text = "Preview das capas das pastas";
            tool.ShowPreviewDialog();
        }

        void LocalizarArquivo()
        {
            System.Windows.Forms.OpenFileDialog arquivo = new System.Windows.Forms.OpenFileDialog()
            {
                Title = "Selecione o arquivo de imagem",
                Filter = "Arquivos JPEG (*.jpg)|*.jpg;*.jpeg|Arquivos PNG (*.png)|*.png|Todos arquivos (*.*)|*.*",
                RestoreDirectory = true
            };

            if (arquivo.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ArquivoImagem = arquivo.FileName;
            }
        }
    }
    #endregion Impressão de pastas
}