using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;


namespace NBC_Hardwareshop
{
    public partial class frmItem : Form
    {
        public frmItem(int value)
        {
            InitializeComponent();
            if(value == 1) //ADD button config
            {
                txtId.Text = "Item ID will be added automatically";
                btnDelete.Enabled = false;
                btnUpdate.Enabled = false;
                txtId.Enabled = false;
                lblDeleteinfo.Text = "";

            }
            else if(value == 2) //Update button config
            {
                lblDescription.Text = "Enter the item ID That you need to be managed";
                lblTopic.Text = "Manage Items";
                btnAdd.Enabled = false;
            }
        }

        private int supplierid = -1; //pass supplier id to add and update button
        private void loadSuppliers()
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();

            using (SqlDataAdapter da = new SqlDataAdapter("SELECT supplierId, supplierName FROM dbo.Suppliers", cn.conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbSupplier.DisplayMember = "supplierName";
                cmbSupplier.ValueMember = "supplierId";
                cmbSupplier.DataSource = dt;
                cmbSupplier.SelectedIndex = -1;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(txtItemname.Text == "" || cmbCategory.Text == "" || txtQuan.Text == "" || txtPrice.Text == "" || cmbSupplier.Text == "")
            {
                lblmessage.Text = "Please fill all the fields";
                return;
            }

            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();

            
            object itemid = new object();
            int item_id = 0;
            supplierid = Convert.ToInt32(cmbSupplier.SelectedValue);


            string sqlsave = "INSERT INTO Items OUTPUT INSERTED.itemId VALUES(@name, @category, @price, @quan)";
            string sqlsupplierid = "INSERT INTO SupplierItems VALUES(@supid,@itemid)";

            cn.cmd.Parameters.AddWithValue("@name",txtItemname.Text.Trim());
            cn.cmd.Parameters.AddWithValue("@category",cmbCategory.Text.Trim());
            cn.cmd.Parameters.AddWithValue("@price",txtPrice.Text.Trim());
            cn.cmd.Parameters.AddWithValue("@quan",txtQuan.Text.Trim());

            try
            {
                cn.conn.Open();


                cn.cmd.Connection = cn.conn;
                cn.cmd.CommandText = sqlsave;
                itemid = cn.cmd.ExecuteScalar(); //saves the items in item table

            

                supplierid = Convert.ToInt32(cmbSupplier.SelectedValue);
                item_id = Convert.ToInt32(itemid);

                cn.cmd.Parameters.AddWithValue("@supid", supplierid);
                cn.cmd.Parameters.AddWithValue("@itemid", item_id);

                cn.cmd.CommandText = sqlsupplierid;
                cn.cmd.ExecuteNonQuery(); //connects the newly added item with a supplier
                lblmessage.Text = "New item saved!";

            }
            catch (SqlException)
            {
                MessageBox.Show("sql error");
            }
            finally
            {
                
                cn.conn.Close();
            }
        }

        private void frmItem_Load_1(object sender, EventArgs e)
        {
            loadSuppliers();
        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtQuan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            char decimalSeparator = Convert.ToChar(
        System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);

            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            {
                return;
            }

            if (e.KeyChar == decimalSeparator)
            {
                TextBox tb = (TextBox)sender;
                if (!tb.Text.Contains(decimalSeparator) && tb.SelectionStart > 0)
                {
                    return;
                }
            }

            e.Handled = true;
        }

        private int itemIdValidation(int itemId)
        {
            int res = -1;

            string searchitemid = @"SELECT CASE 
                               WHEN EXISTS (SELECT itemId FROM dbo.Items WHERE itemId = @itemId) 
                               THEN 1 
                               ELSE 0 
                               END";

            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            cn.cmd.Connection = cn.conn;

            try
            {
                cn.conn.Open();
                cn.cmd.CommandText = searchitemid;
                cn.cmd.Parameters.Clear();
                cn.cmd.Parameters.Add("@itemId", SqlDbType.Int).Value = itemId;

                object found = cn.cmd.ExecuteScalar();
                if (found != null && found != DBNull.Value)
                {
                    res = Convert.ToInt32(found);
                }
            }
            catch (SqlException ex)
            {
                lblmessage.Text = "Error while validating ID: " + ex.Message;
            }
            finally
            {
                if (cn.conn.State == ConnectionState.Open)
                {
                    cn.conn.Close();
                }
            }

            return res;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(txtId.Text == "")
            {
                lblmessage.Text = "Please enter a valid Item ID";
                return;
            }
            else if(itemIdValidation(Convert.ToInt32(txtId.Text)) == 0)
            {
                lblmessage.Text = "Item ID does not exist";
                return;
            }

            if (txtItemname.Text == "" || cmbCategory.Text == "" || txtQuan.Text == "" || txtPrice.Text == "" || cmbSupplier.Text == "")
            {
                lblmessage.Text = "Please fill all the fields";
                return;
            }

            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();

            try
            {
                string updatequery = @"UPDATE Items
                                    SET 
                                        itemName = @itemName,
                                        itemCategory = @itemCategory,
                                        unitPrice = @unitPrice,
                                        quantityInStock = @quantityInStock
                                    WHERE itemId = @itemId;";

                cn.cmd.Parameters.Clear();
                cn.cmd.Parameters.AddWithValue("@itemName", txtItemname.Text.Trim());
                cn.cmd.Parameters.AddWithValue("@itemCategory", cmbCategory.Text.Trim());
                cn.cmd.Parameters.AddWithValue("@unitPrice", txtPrice.Text.Trim());
                cn.cmd.Parameters.AddWithValue("@quantityInStock", txtQuan.Text.Trim());
                cn.cmd.Parameters.AddWithValue("@itemId", txtId.Text.Trim());

                cn.conn.Open();
                cn.cmd.CommandText = updatequery;
                cn.cmd.Connection = cn.conn;
                int rowsAffected = cn.cmd.ExecuteNonQuery();

                lblmessage.Text = "Successfully Updated!";
            }
            finally
            {
                if (cn.conn.State == ConnectionState.Open)
                {
                    cn.conn.Close();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            cn.cmd.Connection = cn.conn;

            SqlTransaction tx = null; //sql transaction: executes both or rolls

            try
            {
                cn.conn.Open();
                tx = cn.conn.BeginTransaction();
                cn.cmd.Transaction = tx;

                cn.cmd.CommandText = "DELETE FROM SupplierItems WHERE itemId = @itemId;";
                cn.cmd.Parameters.Clear();
                cn.cmd.Parameters.AddWithValue("@itemId", txtId.Text);
                cn.cmd.ExecuteNonQuery();

                cn.cmd.CommandText = "DELETE FROM dbo.Items WHERE itemId = @itemId;";
                cn.cmd.Parameters.Clear();
                cn.cmd.Parameters.AddWithValue("@itemId", txtId.Text);
                int rowsDeleted = cn.cmd.ExecuteNonQuery();

                tx.Commit();

                if (rowsDeleted == 0)
                {
                    lblmessage.Text = "No item found with that ID.";
                }
                else
                {
                    lblmessage.Text = "Item deleted Successfully.";
                }
                txtId.Clear();
            }
            catch (SqlException ex)
            {
                tx?.Rollback();
                lblmessage.Text = "Delete failed: " + ex.Message;
            }
            finally
            {
                cn.conn.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtItemname.Clear();
            txtPrice.Clear();
            txtQuan.Clear();
        }

        //code for drag from top bar
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;
        private void pnlTitle_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }
    }
}
