using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;



namespace NBC_Hardwareshop
{
    public partial class frmLogin : Form
    {
        

        public frmLogin()
        {
            InitializeComponent();
            //min/close button configurations
            foreach (var b in new[] { btnClose, btnMinimize })
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = panel3.BackColor;      
                b.ForeColor = Color.Black;
                b.Font = new Font("Segoe UI", 12F);
                b.Size = new Size(40, panel3.Height);
                b.Cursor = Cursors.Hand;
                b.TabStop = false;
                b.UseVisualStyleBackColor = false;

                //button colour change
                btnSignin.UseVisualStyleBackColor = false;
                btnSignin.FlatStyle = FlatStyle.Flat;
                btnSignin.FlatAppearance.BorderSize = 0;
                btnSignin.BackColor = ColorTranslator.FromHtml("#14B8A6");
                btnSignin.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#14B8A6");
                btnSignin.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#14B8A6");
            }

            btnClose.Text = "✕";
            btnMinimize.Text = "—";

            btnClose.Dock = DockStyle.Right;
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.BringToFront(); 
            btnSignin.BackColor = Color.FromArgb(20, 184, 166);
        }
        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            //to move the window 
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnSignin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if(username == "" || password == "")
            {
                lblsigninfeedback.Text = "Please enter both username and password!";
                return;
            }

            Connection cn = new Connection();

            try
            {
                
                cn.conn.ConnectionString = cn.getDs();

                string userdata = @"SELECT userId, userRole 
                                FROM Users 
                                WHERE userName = @user 
                                AND userPassword = @pass";

                cn.cmd.Connection = cn.conn;
                cn.cmd.CommandText = userdata;
                cn.cmd.Parameters.Clear();

                cn.cmd.Parameters.AddWithValue("@user", username);
                cn.cmd.Parameters.AddWithValue("@pass", password);

                cn.conn.Open();

                SqlDataReader reader = cn.cmd.ExecuteReader();
                {
                    if(reader.Read())
                    {
                        int id = Convert.ToInt32(reader["userId"]);
                        string role = reader["userRole"].ToString();

                        MidDashboard dash = new MidDashboard(role, id);
                        dash.Show();
                        this.Hide();
                    }
                    else
                    {
                        lblsigninfeedback.Text = "Incorrect Username or Password!";
                        txtPassword.Clear();
                    }
                }
            }
            catch(SqlException)
            {
                lblsigninfeedback.Text = "Cannot connect to the database";
            }
            finally
            {
                cn.conn.Close();
            }
        }

        private void chkShowPW_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPW.Checked;
        }
    }
}
