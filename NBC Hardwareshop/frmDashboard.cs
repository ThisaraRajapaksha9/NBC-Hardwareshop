using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Text;
using System.Runtime.CompilerServices;


namespace NBC_Hardwareshop
{
    public partial class frmDashboard : Form
    {
        private readonly int uid;
        private string name;
        private string email;
        private string role;
        public frmDashboard(int id)
        {
            InitializeComponent();
            uid = id;
        }


        private void frmDashboard_Load(object sender, EventArgs e)
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            cn.Dset.Reset();

            string filterdata = "SELECT * FROM LowStockView";

            string userName = @"
        SELECT firstName + ' ' + lastName
        FROM Users
        WHERE userId = @uid";

            string userEmail = @"
        SELECT email
        FROM Users
        WHERE userId = @uid";

            string userRole = @"
        SELECT userRole
        FROM Users
        WHERE userId = @uid";

            string lowStockCount = @"
        SELECT COUNT(itemId)
        FROM Items
        WHERE quantityInStock > 0
        AND quantityInStock < 5";

            string outOfStock = @"
        SELECT COUNT(itemId)
        FROM Items
        WHERE quantityInStock = 0";

         
        string purchaseCount = @"
        SELECT COUNT(SaleId)
        FROM Sales
        WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)";

            try
            {
                cn.conn.Open();

                cn.cmd.Connection = cn.conn;
                cn.cmd.Parameters.Clear();
                cn.cmd.Parameters.Add("@uid", SqlDbType.Int).Value = uid;

                // Get username
                cn.cmd.CommandText = userName;
                object nameResult = cn.cmd.ExecuteScalar();
                name = nameResult.ToString();

                // Get email
                cn.cmd.CommandText = userEmail;
                object emailResult = cn.cmd.ExecuteScalar();
                email =  emailResult.ToString();

                // Get role
                cn.cmd.CommandText = userRole;
                object roleResult = cn.cmd.ExecuteScalar();
                role = roleResult.ToString();

                // Get low stock count
                cn.cmd.Parameters.Clear();
                cn.cmd.CommandText = lowStockCount;
                lblLowStockCount.Text = cn.cmd.ExecuteScalar().ToString();

                // Get out of stock count
                cn.cmd.CommandText = outOfStock;
                lblOutOfStock.Text = cn.cmd.ExecuteScalar().ToString();

                //Get today's purchases
                cn.cmd.CommandText = purchaseCount;
                lblPurchasesCount.Text = cn.cmd.ExecuteScalar().ToString();

                // Display user information
                lblWelcomeBack.Text = "Welcome Back, " + name;
                lblRole.Text = role + " | " + email;

                // Load low stock items
                cn.sqlda = new SqlDataAdapter(filterdata, cn.conn);

                DataTable dt = new DataTable();

                cn.sqlda.Fill(dt);

                dgvLowStock.DataSource = dt;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "SQL Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                    cn.conn.Close();
            }

            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

    }
}
