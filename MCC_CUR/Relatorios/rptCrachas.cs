using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace MCC_CUR.Relatorios
{
    public partial class rptCrachas : DevExpress.XtraReports.UI.XtraReport
    {
        public rptCrachas()
        {
            InitializeComponent();
           
        }

        private void rptCrachas_AfterPrint(object sender, EventArgs e)
        {
            this.ClosePreview();
        }
    }
}
