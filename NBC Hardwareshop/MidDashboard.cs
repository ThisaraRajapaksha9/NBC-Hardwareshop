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

namespace NBC_Hardwareshop
{
    public partial class MidDashboard : Form
    {
        private readonly int userId;
        private readonly string userRole;

        private int childFormNumber = 0;

        public MidDashboard(string role,int uid)
        {
            InitializeComponent();

            SetupSidebarIcons();

            lblLogged.Text = "Logged in as : " + role ;

            if(role == "Staff")
            {
                btnReports.Visible = false;
                btnUsers.Visible = false;
            }

            //Top bar colour config
            Color barColor = ColorTranslator.FromHtml("#FFFFFF");
            Color symbolColor = ColorTranslator.FromHtml("#374151");
            Color hoverColor = ColorTranslator.FromHtml("#D1D5DB");

            foreach (var b in new[] { btnMinimize, btnMaximize, btnClose })
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.UseVisualStyleBackColor = false;
                b.BackColor = barColor;
                b.ForeColor = symbolColor;
                b.Font = new Font("Segoe UI Symbol", 10F);
                b.Size = new Size(46, titlePanel.Height);
                b.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                b.TabStop = false;
                b.Cursor = Cursors.Hand;
                b.FlatAppearance.MouseOverBackColor = hoverColor;
                b.FlatAppearance.MouseDownBackColor = hoverColor;
            }

            btnMinimize.Text = "—";
            btnMaximize.Text = "□";
            btnClose.Text = "✕";

            btnClose.Location = new Point(titlePanel.Width - 46, 0);
            btnMaximize.Location = new Point(titlePanel.Width - 92, 0);
            btnMinimize.Location = new Point(titlePanel.Width - 138, 0);

            btnClose.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#DC2626");
            btnClose.MouseEnter += (s, e) => btnClose.ForeColor = Color.White;
            btnClose.MouseLeave += (s, e) => btnClose.ForeColor = symbolColor;

            //topbar colour config: end
            //loggedn in usesr id and role passed from login form
            userRole = role;
            userId = uid;
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }
        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }
        // Top close,min,max button configureations
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            toggleWindowsize();
        }

        private void toggleWindowsize()
        {
            if(WindowState == FormWindowState.Normal)
            {
                MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
                WindowState = FormWindowState.Maximized;
                btnMaximize.Text = "❐";
            }
            else
            {
                WindowState = FormWindowState.Normal;
                btnMaximize.Text = "□";
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        //Top bar can be used to drag the window
        private void titlePanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && WindowState == FormWindowState.Normal)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void titlePanel_DoubleClick(object sender, EventArgs e)
        {
            toggleWindowsize();
        }
        // Top close,min,max button configureations: end

        //Dashboard button animations
        private Button activeButton;

        private readonly Dictionary<string, Image> iconCache = new Dictionary<string, Image>();

        private Image LoadIcon(string fileName, int gap = 10)
        {
            if (!iconCache.TryGetValue(fileName, out var img))
            {
                string path = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Icons", fileName);

                using (var original = Image.FromFile(path))
                {
                    var padded = new Bitmap(original.Width + gap, original.Height);
                    using (var g = Graphics.FromImage(padded))
                    {
                        g.DrawImage(original, 0, 0, original.Width, original.Height);
                    }
                    img = padded;
                }
                iconCache[fileName] = img;
            }
            return img;
        }

        private void SetupSidebarIcons()
        {
            foreach (var b in new[] { btnDashboard, btnStock, btnSuppliers,
                              btnPurchases, btnReports, btnUsers, btnLogout })
            {
                b.ImageAlign = ContentAlignment.TopLeft;
                b.TextImageRelation = TextImageRelation.ImageBeforeText;
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(5, 0, 10, 0);
            }
            btnLogout.Image = LoadIcon("logout.png");
        }

        private void SetActive(Button btn)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(31, 41, 55);
                activeButton.ForeColor = Color.FromArgb(156, 163, 175);
            }
            activeButton = btn;

            foreach (var (b, name) in new[] {(btnDashboard, "dashboard"), (btnStock, "stock"),
                                            (btnSuppliers, "suppliers"), (btnPurchases, "purchases"),
                                            (btnReports, "reports"),     (btnUsers, "users") })
            {
                b.Image = LoadIcon($"{name}_{(b == btn ? "active" : "normal")}.png");
            }

            btn.BackColor = Color.FromArgb(55, 65, 81);
            btn.ForeColor = Color.FromArgb(249, 250, 251);

            pnlIndicator.Height = btn.Height;
            pnlIndicator.Location = new Point(0, btn.Top);
            pnlIndicator.BringToFront();
        }
        //Dashboard button animations : end
        //opening and closing child forms 
        private void Opensubforms(Form frm)
        {
            foreach(Form f in MdiChildren)
                f.Close();

            frm.MdiParent = this;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            frm.Show();
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActive(btnDashboard);
            Opensubforms(new frmDashboard(userId));
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            SetActive(btnStock);
            Opensubforms(new frmStock(userRole));
        }

        private void MidDashboard_Load(object sender, EventArgs e)
        {
            SetActive(btnDashboard);
            Opensubforms(new frmDashboard(userId));
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            SetActive(btnSuppliers);
            Opensubforms(new frmSuppliers());
        }

        private void btnPurchases_Click(object sender, EventArgs e)
        {
            SetActive(btnPurchases);
            Opensubforms(new frmPurchase());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            SetActive(btnReports);
            Opensubforms(new frmReports());
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            SetActive(btnUsers);
            Opensubforms(new frmUsers());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout",MessageBoxButtons.YesNo,MessageBoxIcon.Question );

            if (result != DialogResult.Yes)
                return;

            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }

            frmLogin loginForm = new frmLogin();
            loginForm.Show();

            this.Close();
        }
    }
}
