using System;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using DevExpress.XtraReports.UI;
using MCC_CUR.Data;
using MCC_CUR.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Threading;

namespace MCC_CUR.Relatorios
{
    public partial class RptCusilhistasPaisagem : XtraReport
    {
        public bool ImprimirCracha;

        public RptCusilhistasPaisagem(bool imprimirCracha = false)
        {
            InitializeComponent();

            this.ImprimirCracha = imprimirCracha;

            // Definindo configurações para Português-Brasil
            Thread.CurrentThread.CurrentCulture = new CultureInfo("pt-BR");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("pt-BR");
        }

        private void xrlblPeriodo_BeforePrint(object sender, CancelEventArgs e)
        {
            var quadrante = (DataSource as List<Candidato>);

            if (quadrante.Count > 0)
            {
                var cursilho = quadrante[0].Cursilho;
                xrlblPeriodo.Text = string.Format("{0} a {1} de {2} de {3}",
                    cursilho.DataInicioCUR.ToString("dd") + 
                    (cursilho.DataInicioCUR.Month == cursilho.DataFimCUR.Month ? "" : cursilho.DataInicioCUR.ToString("/MM")),
                    cursilho.DataFimCUR.ToString("dd"),
                    cursilho.DataFimCUR.ToString("MMMM"),
                    cursilho.DataFimCUR.ToString("yyyy"));
            }
        }

        private void xrlTitTelefoneCracha_BeforePrint(object sender, CancelEventArgs e)
        {
            if (ImprimirCracha)
            {
                xrlTitEmail.Visible = false;
                xrlEmail.DataBindings.Clear();
                xrlEmail.Text = "";
                xrlTitTelefoneCracha.Text = "Crachá";
                xrlTelefoneCracha.DataBindings.Clear();
                xrlTelefoneCracha.DataBindings.AddRange(new XRBinding[] { new XRBinding("Text", null, "NomeCracha") });
            }
        }

        private void xrTableCell3_BeforePrint(object sender, CancelEventArgs e)
        {
            var quadrante = (DataSource as List<Candidato>);

            if (quadrante.Count > 0)
            {
                Grupo _grupo = ((Candidato)GetCurrentRow()).Grupo;
                xrlGrupo.Text = _grupo.Nome;

                if (!_grupo.Nome.Contains("#"))
                {
                    if (((Candidato)GetCurrentRow()).Observacoes == null)
                    {
                        using (DBCursilho ctx = new DBCursilho())
                        {
                            var responsaveis = ctx.Responsaveis
                                .Where(r => r.GrupoId == _grupo.GrupoId && r.EhResponsavelGrupo).ToList();

                            if (responsaveis.Count > 0)
                            {
                                xrlGrupo.Text += "         " + (responsaveis.Count > 1 ? "Responsáveis" : "Responsável") + ": ";

                                for (int i = 0; i < responsaveis.Count; i++)
                                {
                                    xrlGrupo.Text += (i > 0 ? "/" : "") + responsaveis[i].NomeCracha;
                                }
                            }

                            responsaveis = ctx.Responsaveis.Where(r => r.GrupoId == _grupo.GrupoId && !r.EhResponsavelGrupo).ToList();

                            if (responsaveis.Count > 0)
                            {
                                xrlGrupo.Text += "  -  " + (responsaveis.Count > 1 ? "Auxiliares" : "Auxiliar") + ": ";

                                for (int i = 0; i < responsaveis.Count; i++)
                                {
                                    xrlGrupo.Text += (i > 0 ? "/" : "") + responsaveis[i].NomeCracha;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
