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
    public partial class frmStock : Form
    {
        public frmStock(string role)
        {
            InitializeComponent();

            if(role == "Manager")
            {
                btbDelete.Visible = true;
                btnAdd.Visible = true;
            }
            else
            {
                btbDelete.Visible = false;
                btnAdd.Visible = false;
            }
        }
        private bool isLoading = false;   

        private void loadCategories()
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();

            string sql = "SELECT DISTINCT itemCategory FROM Items ORDER BY itemCategory";

            try
            {
                isLoading = true;

                cn.conn.Open();
                cn.sqlda = new SqlDataAdapter(sql, cn.conn);

                DataTable dt = new DataTable();
                cn.sqlda.Fill(dt);

                
                DataRow all = dt.NewRow();
                all["itemCategory"] = "All categories";
                dt.Rows.InsertAt(all, 0);

                cmbCategory.DataSource = dt;
                cmbCategory.DisplayMember = "itemCategory";
                cmbCategory.ValueMember = "itemCategory";
                cmbCategory.SelectedIndex = 0;
            }
            catch (SqlException)
            {
                lblMessage.Text = "Could not load the categories.";
            }
            finally
            {
                cn.conn.Close();
                isLoading = false;
            }
        }

        private void filterStock()
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            cn.Dset.Reset();

            string sql = @"SELECT i.itemId AS ItemId,
                        i.itemName        AS ItemName,
                        i.itemCategory    AS Category,
                        i.quantityInStock AS Quantity,
                        i.unitPrice       AS UnitPrice,
         STRING_AGG(s.supplierName, ', ') AS SupplierName
         FROM Items i
         LEFT JOIN SupplierItems si ON i.itemId = si.itemId
         LEFT JOIN Suppliers s      ON si.supplierId = s.supplierId
         WHERE (i.itemName LIKE @search
                OR CAST(i.itemId AS VARCHAR(10)) LIKE @search)
           AND (@category = 'All categories' OR i.itemCategory = @category)
         GROUP BY i.itemId, i.itemName, i.itemCategory, i.quantityInStock, i.unitPrice
         ORDER BY i.itemId";

            try
            {
                cn.sqlda = new SqlDataAdapter(sql, cn.conn);
                cn.sqlda.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                cn.sqlda.SelectCommand.Parameters.AddWithValue("@category", cmbCategory.Text);

                DataTable dt = new DataTable();
                cn.sqlda.Fill(dt);

                dgvStock.DataSource = dt;
                lblMessage.Text = (dt.Rows.Count == 0) ? "No items found." : "";
            }
            catch (SqlException)
            {
                lblMessage.Text = "Could not filter the stock. Please try again.";
            }
        }

        public void loadStock()
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            cn.Dset.Reset();

            string sql = @"SELECT i.itemId AS ItemId,
                        i.itemName        AS ItemName,
                        i.itemCategory    AS Category,
                        i.quantityInStock AS Quantity,
                        i.unitPrice       AS UnitPrice,
                        STRING_AGG(s.supplierName, ', ') AS SupplierName
                        FROM Items i
                        LEFT JOIN SupplierItems si ON i.itemId = si.itemId
                        LEFT JOIN Suppliers s      ON si.supplierId = s.supplierId
                        GROUP BY i.itemId, i.itemName, i.itemCategory,i.quantityInStock, i.unitPrice
                        ORDER BY i.itemId";

            try
            {

                cn.sqlda = new SqlDataAdapter(sql, cn.conn);

                DataTable dt = new DataTable();

                cn.sqlda.Fill(dt);

                dgvStock.DataSource = dt;
            }
            catch (SqlException ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        private void frmStock_Load(object sender, EventArgs e)
        {
            loadCategories();
            loadStock();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            filterStock();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading)
                return;
            filterStock();
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();

            string sql = @"SELECT i.itemId          AS ItemId,
                             i.itemName        AS ItemName,
                             i.itemCategory    AS Category,
                             i.quantityInStock AS Quantity,
                             i.unitPrice       AS UnitPrice,
                             STRING_AGG(s.supplierName, ', ') AS SupplierName
                             FROM Items i
                             LEFT JOIN SupplierItems si ON i.itemId = si.itemId
                             LEFT JOIN Suppliers s      ON si.supplierId = s.supplierId
                             WHERE i.quantityInStock < 5
                             GROUP BY i.itemId, i.itemName, i.itemCategory, i.quantityInStock, i.unitPrice
                             ORDER BY i.quantityInStock";

            try
            {
                cn.conn.Open();

                cn.sqlda = new SqlDataAdapter(sql, cn.conn);

                DataTable dt = new DataTable();
                cn.sqlda.Fill(dt);

                dgvStock.DataSource = dt;
                lblMessage.Text = (dt.Rows.Count == 0) ? "No items are low on stock." : "";
            }
            catch (SqlException)
            {
                lblMessage.Text = "Could not load the low stock items. Please try again.";
            }
            finally
            {
                cn.conn.Close();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmItem it = new frmItem(1);
            it.StartPosition = FormStartPosition.CenterParent;
            it.ShowDialog(this);
        }

        private void btbDelete_Click(object sender, EventArgs e)
        {
            frmItem it = new frmItem(2);
            it.StartPosition = FormStartPosition.CenterParent;
            it.ShowDialog(this);
        }
    }
}
