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
    public partial class RptCusilhistas : XtraReport
    {
        public bool ImprimirCracha;

        public RptCusilhistas(bool imprimirCracha = false)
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
    }
}
