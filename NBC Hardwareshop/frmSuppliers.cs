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

namespace NBC_Hardwareshop
{
    public partial class frmSuppliers : Form
    {
        public frmSuppliers()
        {
            InitializeComponent();
        }

        private void frmSuppliers_Load(object sender, EventArgs e)
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            cn.Dset.Reset();

            string supplierdatagrid = @"SELECT
                                            supplierId      AS ID,
                                            supplierName    AS Supplier,
                                            supplierAddress AS Address,
                                            contactNo       AS Contact,
                                            email           AS Email
                                        FROM dbo.Suppliers";

            cn.sqlda = new SqlDataAdapter(supplierdatagrid, cn.conn);
            cn.sqlda.Fill(cn.Dset, "supgrid");
            dgvSupllierDetails.DataSource = cn.Dset.Tables["supgrid"];
        }

        private void LoadSupplierItems(int suppid)
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();

            if (cn.Dset.Tables.Contains("supitem"))
            {
                cn.Dset.Tables["supitem"].Clear();
            }

            string loadsupplieritems = @"SELECT
                                            i.itemId          AS [Item ID],
                                            i.itemName        AS [Item Name],
                                            i.itemCategory    AS [Category],
                                            i.unitPrice       AS [Price],
                                            i.quantityInStock AS [Stock]
                                        FROM dbo.SupplierItems AS si
                                        INNER JOIN dbo.Items AS i
                                            ON si.itemId = i.itemId
                                        WHERE si.supplierId = @supplierId";

            cn.sqlda = new SqlDataAdapter(loadsupplieritems, cn.conn);
            cn.sqlda.SelectCommand.Parameters.Add("@supplierId", SqlDbType.Int).Value = suppid;

            cn.sqlda.Fill(cn.Dset, "supitem");
            dgvSupplierItems.DataSource = cn.Dset.Tables["supitem"];
        }

        private void dgvSupllierDetails_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string idText = dgvSupllierDetails.Rows[e.RowIndex].Cells["ID"].Value?.ToString() ?? "";
            string suppliername = dgvSupllierDetails.Rows[e.RowIndex].Cells["Supplier"].Value?.ToString() ?? "";

            lblSuplierDetails.Text = "Items supplied by : " + suppliername;

            if (int.TryParse(idText, out int supplierId))
            {
                LoadSupplierItems(supplierId);
            }
            else
            {
                MessageBox.Show("Please select a valid supplier row.", "Invalid Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void FilterSuppliers(string searchText)
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            cn.Dset.Reset();

            string searchbox = @"SELECT
                                s.supplierId      AS ID,
                                s.supplierName    AS Supplier,
                                s.supplierAddress AS Address,
                                s.contactNo       AS Contact,
                                s.email           AS Email
                            FROM dbo.Suppliers AS s
                            WHERE s.supplierName LIKE @search
                               OR s.supplierAddress LIKE @search
                               OR s.contactNo LIKE @search
                               OR s.email LIKE @search
                            ORDER BY s.supplierName ASC;";
            try
            {
                cn.cmd.CommandText = searchbox;
                cn.cmd.Connection = cn.conn;

                cn.cmd.Parameters.Clear();
                cn.cmd.Parameters.AddWithValue("@search", "%" + searchText.Trim() + "%");

                cn.sqlda = new SqlDataAdapter(searchbox, cn.conn);
                cn.sqlda.SelectCommand = cn.cmd;

                cn.sqlda.Fill(cn.Dset, "supgrid");
                dgvSupllierDetails.DataSource = cn.Dset.Tables["supgrid"];
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Database Connection Error"+ ex);
            }
            finally
            {

            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterSuppliers(txtSearch.Text);
        }
    }
}