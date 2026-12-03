using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLyThietBi_Bai1
{
    public class frmDeviceManager : Form
    {
        private BindingList<Device> devices;
        private BindingSource bindingSource;
        private ErrorProvider errorProvider;

        private TextBox txtDeviceId;
        private TextBox txtDeviceName;
        private ComboBox cboCategory;
        private TextBox txtPrice;
        private NumericUpDown numQuantity;
        private DataGridView dgvDevices;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private bool loadingPrice;

        public frmDeviceManager()
        {
            InitializeForm();
            InitializeData();
            ConfigureGrid();
            ConfigureBindings();
        }

        private void InitializeForm()
        {
            Text = "Bài 1 - Quản lý danh mục thiết bị điện tử";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(850, 560);
            Size = new Size(1050, 680);
            Font = new Font("Segoe UI", 9F);

            // Dung TableLayoutPanel lam bo cuc chinh de tranh DataGridView
            // bi cac khu vuc Dock Top che mat.
            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.ColumnCount = 1;
            mainLayout.RowCount = 3;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 195F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.Padding = new Padding(6);
            Controls.Add(mainLayout);

            GroupBox grpInput = new GroupBox();
            grpInput.Text = "Thông tin thiết bị";
            grpInput.Dock = DockStyle.Fill;
            mainLayout.Controls.Add(grpInput, 0, 0);

            TableLayoutPanel inputLayout = new TableLayoutPanel();
            inputLayout.Dock = DockStyle.Fill;
            inputLayout.Padding = new Padding(10);
            inputLayout.ColumnCount = 4;
            inputLayout.RowCount = 3;
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            grpInput.Controls.Add(inputLayout);

            txtDeviceId = new TextBox();
            txtDeviceId.ReadOnly = true;
            txtDeviceName = new TextBox();
            cboCategory = new ComboBox();
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Items.AddRange(new object[] { "Điện thoại", "Máy tính", "Linh kiện", "Thiết bị mạng", "Phụ kiện", "Khác" });
            txtPrice = new TextBox();
            txtPrice.TextChanged += txtPrice_TextChanged;
            numQuantity = new NumericUpDown();
            numQuantity.Minimum = 0;
            numQuantity.Maximum = 1000000;
            numQuantity.ThousandsSeparator = true;
            numQuantity.Dock = DockStyle.Fill;

            AddInput(inputLayout, "Mã thiết bị:", txtDeviceId, 0, 0);
            AddInput(inputLayout, "Tên thiết bị:", txtDeviceName, 2, 0);
            AddInput(inputLayout, "Loại thiết bị:", cboCategory, 0, 1);
            AddInput(inputLayout, "Đơn giá:", txtPrice, 2, 1);
            AddInput(inputLayout, "Số lượng tồn:", numQuantity, 0, 2);

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel();
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.Height = 48;
            buttonPanel.Padding = new Padding(10, 7, 10, 5);
            buttonPanel.FlowDirection = FlowDirection.LeftToRight;
            buttonPanel.WrapContents = false;
            mainLayout.Controls.Add(buttonPanel, 0, 1);

            btnAdd = CreateButton("Thêm mới", 95);
            btnUpdate = CreateButton("Cập nhật", 95);
            btnDelete = CreateButton("Xóa", 85);
            btnClear = CreateButton("Làm mới / Hủy", 125);
            buttonPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            dgvDevices = new DataGridView();
            dgvDevices.Dock = DockStyle.Fill;
            mainLayout.Controls.Add(dgvDevices, 0, 2);

            errorProvider = new ErrorProvider();
            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvDevices.CellClick += dgvDevices_CellClick;
        }

        private void AddInput(TableLayoutPanel panel, string caption, Control input, int column, int row)
        {
            Label label = new Label();
            label.Text = caption;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Dock = DockStyle.Fill;
            panel.Controls.Add(label, column, row);
            input.Dock = DockStyle.Fill;
            panel.Controls.Add(input, column + 1, row);
        }

        private Button CreateButton(string text, int width)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = width;
            button.Height = 32;
            return button;
        }

        private void InitializeData()
        {
            devices = new BindingList<Device>();
            bindingSource = new BindingSource();
            bindingSource.DataSource = devices;

            // Du lieu mau de kiem tra giao dien.
            devices.Add(new Device { DeviceId = Device.CreateId(), DeviceName = "Laptop", Category = "Máy tính", Price = 15000000, Quantity = 5 });
            devices.Add(new Device { DeviceId = Device.CreateId(), DeviceName = "Chuột không dây", Category = "Phụ kiện", Price = 250000, Quantity = 20 });
        }

        private void ConfigureGrid()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AllowUserToDeleteRows = false;
            dgvDevices.RowHeadersVisible = false;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevices.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevices.BackgroundColor = Color.White;
            dgvDevices.BorderStyle = BorderStyle.Fixed3D;
            dgvDevices.AllowUserToResizeRows = false;
            dgvDevices.Columns.Clear();

            AddGridColumn("DeviceId", "Mã thiết bị", 18);
            AddGridColumn("DeviceName", "Tên thiết bị", 25);
            AddGridColumn("Category", "Loại thiết bị", 18);
            DataGridViewTextBoxColumn priceColumn = AddGridColumn("Price", "Đơn giá", 20);
            priceColumn.DefaultCellStyle.Format = "#,##0 'đ'";
            priceColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            AddGridColumn("Quantity", "Số lượng", 12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvDevices.DataSource = bindingSource;
        }

        private DataGridViewTextBoxColumn AddGridColumn(string propertyName, string header, float weight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = propertyName;
            column.Name = propertyName;
            column.HeaderText = header;
            column.FillWeight = weight;
            dgvDevices.Columns.Add(column);
            return column;
        }

        private void ConfigureBindings()
        {
            txtDeviceId.DataBindings.Add("Text", bindingSource, "DeviceId", true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", bindingSource, "DeviceName", true, DataSourceUpdateMode.OnPropertyChanged);
            cboCategory.DataBindings.Add("SelectedItem", bindingSource, "Category", true, DataSourceUpdateMode.OnPropertyChanged);
            numQuantity.DataBindings.Add("Value", bindingSource, "Quantity", true, DataSourceUpdateMode.OnPropertyChanged);
            bindingSource.PositionChanged += bindingSource_PositionChanged;

            bindingSource.Position = -1;
            dgvDevices.ClearSelection();
            LoadCurrentDevice();
        }

        private void bindingSource_PositionChanged(object sender, EventArgs e)
        {
            LoadCurrentDevice();
        }

        private void LoadCurrentDevice()
        {
            Device device = bindingSource.Current as Device;
            loadingPrice = true;
            if (device == null)
                txtPrice.Clear();
            else
                txtPrice.Text = device.Price.ToString("0.##", CultureInfo.CurrentCulture);
            loadingPrice = false;
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            if (loadingPrice)
                return;
            Device device = bindingSource.Current as Device;
            decimal price;
            if (device != null && Decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) && price >= 0)
                device.Price = price;
        }

        private bool ValidateInput(out decimal price)
        {
            bool valid = true;
            price = 0;
            errorProvider.SetError(txtDeviceName, "");
            errorProvider.SetError(cboCategory, "");
            errorProvider.SetError(txtPrice, "");

            if (String.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider.SetError(txtDeviceName, "Vui lòng nhập tên thiết bị.");
                valid = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
                valid = false;
            }

            if (!Decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) || price < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và không nhỏ hơn 0.");
                valid = false;
            }

            return valid;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal price;
            if (!ValidateInput(out price))
                return;

            Device device = new Device();
            device.DeviceId = Device.CreateId();
            device.DeviceName = txtDeviceName.Text.Trim();
            device.Category = cboCategory.SelectedItem.ToString();
            device.Price = price;
            device.Quantity = Decimal.ToInt32(numQuantity.Value);

            // BindingList tu dong thong bao khi them, ResetBindings giup lam moi
            // giao dien trong truong hop BindingSource chua nhan thong bao.
            devices.Add(device);
            bindingSource.ResetBindings(false);
            bindingSource.Position = devices.Count - 1;

            if (dgvDevices.Rows.Count > 0)
            {
                int newRowIndex = dgvDevices.Rows.Count - 1;
                dgvDevices.ClearSelection();
                dgvDevices.CurrentCell = dgvDevices.Rows[newRowIndex].Cells[0];
                dgvDevices.Rows[newRowIndex].Selected = true;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            decimal price;
            if (!ValidateInput(out price))
                return;

            Device device = bindingSource.Current as Device;
            if (device == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bindingSource.EndEdit();
            device.DeviceName = txtDeviceName.Text.Trim();
            device.Category = cboCategory.SelectedItem.ToString();
            device.Price = price;
            device.Quantity = Decimal.ToInt32(numQuantity.Value);
            dgvDevices.Refresh();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Device device = bindingSource.Current as Device;
            if (device == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa thiết bị này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                devices.Remove(device);
                ClearForm();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            bindingSource.Position = -1;
            dgvDevices.ClearSelection();
            txtDeviceId.Clear();
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            errorProvider.Clear();
        }

        private void dgvDevices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < devices.Count)
                bindingSource.Position = e.RowIndex;
        }
    }
}
