using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace GroceryApp
{
    public class GroceryForm : Form
    {
        private readonly DataGridView grid;
        private readonly Button btnAdd;
        private readonly Button btnEdit;
        private readonly Button btnDelete;
        private readonly Button btnRefresh;

        public GroceryForm()
        {
            this.Text = "Groceries";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 900;
            this.Height = 560;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            grid = new DataGridView()
            {
                Left = 10,
                Top = 10,
                Width = 860,
                Height = 440,
                ReadOnly = true,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                GridColor = Color.LightGray,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Better spacing and selection visuals
            grid.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            grid.RowTemplate.Height = 34;

            btnAdd = new Button() { Text = "Add", Width = 90, Height = 34 };
            btnEdit = new Button() { Text = "Edit", Width = 90, Height = 34 };
            btnDelete = new Button() { Text = "Delete", Width = 90, Height = 34 };
            btnRefresh = new Button() { Text = "Refresh", Width = 90, Height = 34 };

            // Style buttons for a modern flat look
            StyleButton(btnAdd, Color.FromArgb(40, 167, 69));   // green
            StyleButton(btnEdit, Color.FromArgb(255, 193, 7));  // amber
            StyleButton(btnDelete, Color.FromArgb(220, 53, 69)); // red
            StyleButton(btnRefresh, Color.FromArgb(108, 117, 125)); // gray

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += BtnRefresh_Click;

            // Use a FlowLayoutPanel to align buttons nicely at the bottom-right
            var panelButtons = new FlowLayoutPanel()
            {
                Left = 10,
                Top = 460,
                Width = 860,
                Height = 54,
                FlowDirection = FlowDirection.RightToLeft,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.Transparent,
                Padding = new Padding(6)
            };

            // Add buttons in order (right-to-left flow)
            panelButtons.Controls.Add(btnRefresh);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Controls.Add(btnEdit);
            panelButtons.Controls.Add(btnAdd);

            this.Controls.Add(grid);
            this.Controls.Add(panelButtons);

            SetupGridColumns();
            LoadData();
        }

        private void StyleButton(Button b, Color back)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            b.Margin = new Padding(8, 6, 8, 6);
        }

        private void SetupGridColumns()
        {
            grid.Columns.Clear();
            grid.AutoGenerateColumns = false;

            var colId = new DataGridViewTextBoxColumn() { DataPropertyName = "ProductId", HeaderText = "ID", Width = 60 };
            colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colId.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colName = new DataGridViewTextBoxColumn() { DataPropertyName = "ProdName", HeaderText = "Product Name", Width = 360 };
            colName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colName.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

            var colPrice = new DataGridViewTextBoxColumn() { DataPropertyName = "Price", HeaderText = "Price", Width = 110 };
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPrice.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPrice.DefaultCellStyle.Format = "C2"; // currency format

            var colCategory = new DataGridViewTextBoxColumn() { DataPropertyName = "CategoryName", HeaderText = "Category", Width = 300 };
            colCategory.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colCategory.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Header style
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 6, 8, 6);

            // Add columns
            grid.Columns.Add(colId);
            grid.Columns.Add(colName);
            grid.Columns.Add(colPrice);
            grid.Columns.Add(colCategory);

            // Prevent sorting visual indicator for a cleaner look
            foreach (DataGridViewColumn c in grid.Columns)
            {
                c.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void LoadData()
        {
            using (var db = new GroceryDbEntities())
            {
                var list = db.GroceryItemTs.Include(g => g.CategoryT)
                    .Select(g => new {
                        g.ProductId,
                        g.ProdName,
                        g.Price,
                        g.CategoryT.CategoryName
                    }).ToList();

                grid.DataSource = list;
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var editor = new GroceryEditorForm();
            if (editor.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            var id = (int)grid.SelectedRows[0].Cells[0].Value;
            var editor = new GroceryEditorForm(id);
            if (editor.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            var id = (int)grid.SelectedRows[0].Cells[0].Value;

            var c = MessageBox.Show("Are you sure you want to delete this item?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (c != DialogResult.Yes) return;

            using (var db = new GroceryDbEntities())
            {
                var item = db.GroceryItemTs.Find(id);
                if (item != null)
                {
                    db.GroceryItemTs.Remove(item);
                    db.SaveChanges();
                }
            }

            LoadData();
        }
    }
}
