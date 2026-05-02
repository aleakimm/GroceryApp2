using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace GroceryApp
{
    public class GroceryEditorForm : Form
    {
        private readonly TextBox txtName;
        private readonly TextBox txtPrice;
        private readonly ComboBox cboCategory;
        private readonly Button btnSave;
        private readonly int? productId;

        public GroceryEditorForm(int? productId = null)
        {
            this.productId = productId;
            this.Text = productId == null ? "Add Grocery" : "Edit Grocery";
            this.Width = 460;
            this.Height = 260;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.LightPink;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            var tbl = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 4
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

            var lblName = new Label() { Text = "Name:", Anchor = AnchorStyles.Left | AnchorStyles.Top, AutoSize = true };
            txtName = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            var lblPrice = new Label() { Text = "Price:", Anchor = AnchorStyles.Left | AnchorStyles.Top, AutoSize = true };
            txtPrice = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            var lblCat = new Label() { Text = "Category:", Anchor = AnchorStyles.Left | AnchorStyles.Top, AutoSize = true };
            cboCategory = new ComboBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right, DropDownStyle = ComboBoxStyle.DropDownList };

            btnSave = new Button() { Text = "Save", Width = 100, Height = 34 };
            btnSave.Click += BtnSave_Click;

            StyleButton(btnSave, Color.FromArgb(40, 167, 69));

            tbl.Controls.Add(lblName, 0, 0);
            tbl.Controls.Add(txtName, 1, 0);
            tbl.Controls.Add(lblPrice, 0, 1);
            tbl.Controls.Add(txtPrice, 1, 1);
            tbl.Controls.Add(lblCat, 0, 2);
            tbl.Controls.Add(cboCategory, 1, 2);

            var pnlBtns = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            pnlBtns.Controls.Add(btnSave);

            tbl.Controls.Add(pnlBtns, 1, 3);

            this.Controls.Add(tbl);

            LoadCategories();

            if (productId.HasValue)
                LoadProduct(productId.Value);

            // simple validation
            txtName.TextChanged += (s, e) => UpdateSaveEnabled();
            txtPrice.TextChanged += (s, e) => UpdateSaveEnabled();
            cboCategory.SelectedIndexChanged += (s, e) => UpdateSaveEnabled();

            UpdateSaveEnabled();
        }

        private void StyleButton(Button b, Color back)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = back;
            b.ForeColor = Color.MistyRose;
            b.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            b.Margin = new Padding(6);
        }

        private void UpdateSaveEnabled()
        {
            decimal outp;
            btnSave.Enabled = !string.IsNullOrWhiteSpace(txtName.Text) && decimal.TryParse(txtPrice.Text, out outp) && cboCategory.SelectedItem != null;
        }

        private void LoadCategories()
        {
            using (var db = new GroceryDbEntities())
            {
                var cats = db.CategoryTs.Select(c => new { c.CategoryId, c.CategoryName }).ToList();
                cboCategory.DataSource = cats;
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
            }
        }

        private void LoadProduct(int id)
        {
            using (var db = new GroceryDbEntities())
            {
                var p = db.GroceryItemTs.Find(id);
                if (p != null)
                {
                    txtName.Text = p.ProdName;
                    txtPrice.Text = p.Price?.ToString() ?? string.Empty;
                    if (p.CategoryId.HasValue)
                        cboCategory.SelectedValue = p.CategoryId.Value;
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            decimal.TryParse(txtPrice.Text, out var price);

            using (var db = new GroceryDbEntities())
            {
                var item = productId.HasValue
                    ? db.GroceryItemTs.Find(productId.Value)
                    : new GroceryItemT();

                if (productId.HasValue && item == null) return;
                if (!productId.HasValue) db.GroceryItemTs.Add(item);

                item.ProdName = txtName.Text.Trim();
                item.Price = price;
                item.CategoryId = (int?)cboCategory.SelectedValue;

                db.SaveChanges();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // GroceryEditorForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "GroceryEditorForm";
            this.Load += new System.EventHandler(this.GroceryEditorForm_Load);
            this.ResumeLayout(false);

        }

        private void GroceryEditorForm_Load(object sender, EventArgs e)
        {

        }
    }
}
