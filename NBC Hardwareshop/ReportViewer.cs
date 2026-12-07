using System;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace NBC_Hardwareshop
{
    public partial class ReportViewer : Form
    {
        private ReportDocument _rpt;

        public ReportViewer(int formmode)
        {
            InitializeComponent();
            if(formmode == 1)
            {
                this.Load += ReportViewer_Load;
            }
            else
            {
                this.Load += ReportViewer2_Load;
            }
        }

        private void ReportViewer_Load(object sender, EventArgs e)
        {
            try
            {
                string rptPath = Path.Combine(Application.StartupPath, "StockItemReport.rpt");
                if (!File.Exists(rptPath))
                {
                    rptPath = @"E:\DSE26\Sem 2\1st Half\C#\NBC Hardwareshop\NBC Hardwareshop\StockItemReport.rpt";
                }

                _rpt = new ReportDocument();
                _rpt.Load(rptPath);

                crystalReportViewer1.ReportSource = _rpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        private void ReportViewer2_Load(object sender, EventArgs e)
        {
            try
            {
                string rptPath = Path.Combine(Application.StartupPath, "PurchaseItems.rpt");
                if (!File.Exists(rptPath))
                {
                    rptPath = @"E:\DSE26\Sem 2\1st Half\C#\NBC Hardwareshop\NBC Hardwareshop\PurchaseItems.rpt";
                }

                _rpt = new ReportDocument();
                _rpt.Load(rptPath);

                crystalReportViewer1.ReportSource = _rpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_rpt != null)
            {
                _rpt.Close();
                _rpt.Dispose();
            }
            base.OnFormClosed(e);
        }
    }
}