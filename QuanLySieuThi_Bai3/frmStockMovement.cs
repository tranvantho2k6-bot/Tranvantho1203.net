using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLySieuThi_Bai3
{
    public class frmStockMovement : Form
    {
        private BindingList<StockMovement> movements;
        private BindingSource bindingSource;
        private TextBox txtProductName;
        private ComboBox cboType;
        private NumericUpDown numQuantity;
        private TextBox txtNote;
        private DataGridView dgvMovements;

        public frmStockMovement()
        {
            InitializeForm();
            InitializeData();
        }

        private void InitializeForm()
        {
            Text = "Quản lý nhập xuất";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(850, 570);
            MinimumSize = new Size(700, 450);
            Font = new Font("Segoe UI", 9F);

            GroupBox group = new GroupBox();
            group.Text = "Thông tin phiếu nhập / xuất";
            group.Dock = DockStyle.Top;
            group.Height = 145;
            Controls.Add(group);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(8);
            layout.ColumnCount = 4;
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            group.Controls.Add(layout);

            txtProductName = new TextBox();
            cboType = new ComboBox();
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.Items.AddRange(new object[] { "Nhập kho", "Xuất kho" });
            cboType.SelectedIndex = 0;
            numQuantity = new NumericUpDown();
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 1000000;
            txtNote = new TextBox();

            AddInput(layout, "Sản phẩm:", txtProductName, 0, 0);
            AddInput(layout, "Loại phiếu:", cboType, 2, 0);
            AddInput(layout, "Số lượng:", numQuantity, 0, 1);
            AddInput(layout, "Ghi chú:", txtNote, 2, 1);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Top;
            buttons.Height = 43;
            buttons.Padding = new Padding(7, 4, 7, 4);
            Controls.Add(buttons);
            Button add = new Button();
            add.Text = "Thêm phiếu";
            add.Width = 95;
            add.Click += add_Click;
            Button delete = new Button();
            delete.Text = "Xóa phiếu";
            delete.Width = 85;
            delete.Click += delete_Click;
            buttons.Controls.Add(add);
            buttons.Controls.Add(delete);

            dgvMovements = new DataGridView();
            dgvMovements.Dock = DockStyle.Fill;
            dgvMovements.AutoGenerateColumns = false;
            dgvMovements.ReadOnly = true;
            dgvMovements.AllowUserToAddRows = false;
            dgvMovements.AllowUserToDeleteRows = false;
            dgvMovements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovements.MultiSelect = false;
            dgvMovements.RowHeadersVisible = false;
            dgvMovements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovements.BackgroundColor = Color.White;
            AddColumn("Time", "Thời gian", 20);
            AddColumn("ProductName", "Sản phẩm", 25);
            AddColumn("MovementType", "Loại phiếu", 18);
            AddColumn("Quantity", "Số lượng", 12);
            AddColumn("Note", "Ghi chú", 25);
            Controls.Add(dgvMovements);
            // Dung TableLayoutPanel de danh sach nhap/xuat luon hien ro ben duoi form.
            TableLayoutPanel rootLayout = new TableLayoutPanel();
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Padding = new Padding(0);
            rootLayout.ColumnCount = 1;
            rootLayout.RowCount = 3;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Controls.Remove(group);
            Controls.Remove(buttons);
            Controls.Remove(dgvMovements);
            group.Dock = DockStyle.Fill;
            buttons.Dock = DockStyle.Fill;
            dgvMovements.Dock = DockStyle.Fill;
            rootLayout.Controls.Add(group, 0, 0);
            rootLayout.Controls.Add(buttons, 0, 1);
            rootLayout.Controls.Add(dgvMovements, 0, 2);
            Controls.Add(rootLayout);
        }

        private void AddInput(TableLayoutPanel layout, string caption, Control control, int column, int row)
        {
            Label label = new Label();
            label.Text = caption;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(label, column, row);
            control.Dock = DockStyle.Fill;
            layout.Controls.Add(control, column + 1, row);
        }

        private void AddColumn(string property, string header, float weight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.FillWeight = weight;
            dgvMovements.Columns.Add(column);
        }

        private void InitializeData()
        {
            movements = new BindingList<StockMovement>();
            bindingSource = new BindingSource();
            bindingSource.DataSource = movements;
            dgvMovements.DataSource = bindingSource;
        }

        private void add_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.");
                txtProductName.Focus();
                return;
            }

            StockMovement movement = new StockMovement();
            movement.Time = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            movement.ProductName = txtProductName.Text.Trim();
            movement.MovementType = cboType.SelectedItem.ToString();
            movement.Quantity = Decimal.ToInt32(numQuantity.Value);
            movement.Note = txtNote.Text.Trim();
            movements.Insert(0, movement);
            if (dgvMovements.Rows.Count > 0)
            {
                dgvMovements.ClearSelection();
                dgvMovements.CurrentCell = dgvMovements.Rows[0].Cells[0];
                dgvMovements.Rows[0].Selected = true;
            }
            txtNote.Clear();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            StockMovement movement = bindingSource.Current as StockMovement;
            if (movement == null)
                return;
            if (MessageBox.Show("Xóa phiếu đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                movements.Remove(movement);
        }
    }
}
