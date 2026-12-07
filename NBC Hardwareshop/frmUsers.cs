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
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();
        }

        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            loadusers();
        }

        private void loadusers()
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            cn.Dset.Reset();

            string query = @"SELECT * FROM Users";

            cn.sqlda = new SqlDataAdapter(query, cn.conn);
            cn.sqlda.Fill(cn.Dset, "users");
            dgvReportView.DataSource = cn.Dset.Tables["users"];
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text == "" || txtLastName.Text == "" || txtUsername.Text == "" || txtPassword.Text == "" || txtEmail.Text == "" || txtMobile.Text == "")
            {
                lblmessage.Text = "Please fill all the fields";
                return;
            }

            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();


            string insertusers = @"INSERT INTO dbo.Users
                                    VALUES (@firstName, @lastName, @userName,@userPassword,'Staff', @email, @mobile);";

            cn.cmd.Connection = cn.conn;
            cn.cmd.Parameters.Clear();

            cn.cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text.Trim());
            cn.cmd.Parameters.AddWithValue("@lastName", txtLastName.Text.Trim());
            cn.cmd.Parameters.AddWithValue("@userName", txtUsername.Text.Trim());
            cn.cmd.Parameters.AddWithValue("@userPassword", txtPassword.Text);
            cn.cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
            cn.cmd.Parameters.AddWithValue("@mobile", txtMobile.Text.Trim());

            try
            {
                cn.conn.Open();


                cn.cmd.Connection = cn.conn;
                cn.cmd.CommandText = insertusers;
                cn.cmd.ExecuteNonQuery();

                lblmessage.Text = "User saved!";
                loadusers();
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(txtDeleteID.Text == "")
            {
                lblmessage.Text = "Please enter a user ID";
            }

            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();
            try
            {
                string query = @"SELECT CASE
                                        WHEN EXISTS (
                                            SELECT 1
                                            FROM Users
                                            WHERE userId = @userId
                                        )
                                        THEN 1
                                        ELSE 0
                                    END AS IsAvailable;";

                string deletequery = @"DELETE FROM Users
                                        WHERE userId = @userId;";

                cn.cmd.Connection = cn.conn;
                cn.cmd.Parameters.Clear();
                cn.cmd.Parameters.AddWithValue("@userId", txtDeleteID.Text.Trim());

                cn.conn.Open();
                cn.cmd.Connection = cn.conn;
                cn.cmd.CommandText = query;
                int isAvailable = Convert.ToInt32(cn.cmd.ExecuteScalar());

                if(isAvailable == 0)
                {
                    lblmessage.Text = "ID you entered is not available";
                    return;
                }

                cn.cmd.CommandText = deletequery;
                cn.cmd.ExecuteNonQuery();

                lblmessage.Text = "User deleted";
                loadusers();

            }
            catch (SqlException)
            {
                
            }
            finally
            {
                cn.conn.Close();
            }
        }
    }
}
