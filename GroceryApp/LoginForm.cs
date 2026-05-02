using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace GroceryApp
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnCancel;
        private CheckBox chkShow;

        public LoginForm()
        {
            this.Text = "Sign in - GroceryApp";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Width = 420;
            this.Height = 260;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // Left panel with brand
            var pnlBrand = new Panel()
            {
                Left = 12,
                Top = 12,
                Width = 140,
                Height = 200,
                BackColor = Color.FromArgb(30, 144, 255)
            };

            var lblTitle = new Label()
            {
                Text = "GroceryApp",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            var lblSub = new Label()
            {
                Text = "Manage your store",
                ForeColor = Color.WhiteSmoke,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Dock = DockStyle.Top,
                Height = 30
            };

            pnlBrand.Controls.Add(lblSub);
            pnlBrand.Controls.Add(lblTitle);

            // Right area: inputs and actions
            var pnlRight = new Panel()
            {
                Left = 164,
                Top = 12,
                Width = 228,
                Height = 200,
                BackColor = Color.Transparent
            };

            var tbl = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(6),
                AutoSize = false
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            var lblUser = new Label() { Text = "Username:", Anchor = AnchorStyles.Left | AnchorStyles.Top, AutoSize = true };
            txtUsername = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            var lblPass = new Label() { Text = "Password:", Anchor = AnchorStyles.Left | AnchorStyles.Top, AutoSize = true };
            txtPassword = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right, UseSystemPasswordChar = true };

            chkShow = new CheckBox() { Text = "Show", Anchor = AnchorStyles.Left };
            chkShow.CheckedChanged += (s, e) => txtPassword.UseSystemPasswordChar = !chkShow.Checked;

            btnLogin = new Button() { Text = "Sign In", Width = 100, Height = 34 };
            btnLogin.Click += BtnLogin_Click;

            btnCancel = new Button() { Text = "Cancel", Width = 80, Height = 34 };
            btnCancel.Click += (s, e) => this.Close();

            // Style buttons
            StyleButton(btnLogin, Color.FromArgb(40, 167, 69));
            StyleButton(btnCancel, Color.FromArgb(108, 117, 125));

            // Add to table
            tbl.Controls.Add(lblUser, 0, 0);
            tbl.Controls.Add(txtUsername, 1, 0);
            tbl.Controls.Add(lblPass, 0, 1);
            tbl.Controls.Add(txtPassword, 1, 1);
            tbl.Controls.Add(chkShow, 1, 2);

            var panelBtns = new FlowLayoutPanel() { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            panelBtns.Controls.Add(btnLogin);
            panelBtns.Controls.Add(btnCancel);

            tbl.Controls.Add(panelBtns, 1, 3);

            pnlRight.Controls.Add(tbl);

            this.Controls.Add(pnlBrand);
            this.Controls.Add(pnlRight);

            this.AcceptButton = btnLogin;
            this.CancelButton = btnCancel;

            // Enable/disable login based on input
            txtUsername.TextChanged += (s, e) => UpdateLoginEnabled();
            txtPassword.TextChanged += (s, e) => UpdateLoginEnabled();

            UpdateLoginEnabled();

            this.FormClosed += LoginForm_FormClosed;
        }

        private void StyleButton(Button b, Color back)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            b.Margin = new Padding(6);
        }

        private void UpdateLoginEnabled()
        {
            btnLogin.Enabled = !string.IsNullOrWhiteSpace(txtUsername.Text) && !string.IsNullOrWhiteSpace(txtPassword.Text);
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text?.Trim();
            var password = txtPassword.Text ?? string.Empty;

            using (var db = new GroceryDbEntities())
            {
                var user = db.UsersTs.FirstOrDefault(u => u.UserName == username);
                if (user == null)
                {
                    MessageBox.Show("No users found!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (user.Password != password)
                {
                    MessageBox.Show("Incorrect Password", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var groceryForm = new GroceryForm();
                groceryForm.FormClosed += (s, args) => this.Close();
                groceryForm.Show();
                this.Hide();
            }
        }
    }
}
