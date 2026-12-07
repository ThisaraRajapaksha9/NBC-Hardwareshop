using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace NBC_Hardwareshop
{
    public partial class frmReports : Form
    {
        public frmReports()
        {
            InitializeComponent();
        }

        private int formmode = 0;

        private void btnStockItems_Click(object sender, EventArgs e)
        {
            loadStockItems();
            formmode = 1;
        }

        private void loadStockItems()
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            cn.Dset.Reset();

            string stockview = @"SELECT *
                                FROM vw_ItemsWithSuppliers
                                ORDER BY itemId";

            cn.sqlda = new SqlDataAdapter(stockview, cn.conn);
            cn.sqlda.Fill(cn.Dset, "stock");
            dgvReportView.DataSource = cn.Dset.Tables["stock"];
        }

        private void btnPurchaseItems_Click(object sender, EventArgs e)
        {
            loadPurchasedItems();
            formmode = 2;
        }

        private void loadPurchasedItems()
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            cn.Dset.Reset();

            string purchaselist = @"SELECT *
                                FROM vw_PurchasedItems
                                ORDER BY itemId";

            cn.sqlda = new SqlDataAdapter(purchaselist, cn.conn);
            cn.sqlda.Fill(cn.Dset, "purchase");
            dgvReportView.DataSource = cn.Dset.Tables["purchase"];
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if(formmode > 2 || formmode == 0 || formmode < 1)
            {
                MessageBox.Show("Please select the report");
                return;
            }
            ReportViewer reportForm = new ReportViewer(formmode);
            reportForm.Show();
        }
    }
}
