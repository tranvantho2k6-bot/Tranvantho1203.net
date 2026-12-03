using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QuanLySieuThi_Bai3
{
    public class frmProductCatalog : Form
    {
        private BindingList<Product> products;
        private BindingSource bindingSource;
        private ErrorProvider errorProvider;
        private string selectedImagePath;

        private TextBox txtProductId;
        private TextBox txtProductName;
        private ComboBox cboCategory;
        private TextBox txtPrice;
        private NumericUpDown numQuantity;
        private TextBox txtImagePath;
        private PictureBox picImage;
        private DataGridView dgvProducts;
        private ToolStripStatusLabel lblSummary;
        private bool loadingPrice;

        public frmProductCatalog()
        {
            InitializeForm();
            InitializeData();
            ConfigureGrid();
            ConfigureBindings();
            UpdateSummary();
        }

        private void InitializeForm()
        {
            Text = "Quản lý sản phẩm";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1120, 720);
            MinimumSize = new Size(900, 600);
            Font = new Font("Segoe UI", 9F);

            GroupBox grp = new GroupBox();
            grp.Text = "Thông tin sản phẩm";
            grp.Dock = DockStyle.Top;
            grp.Height = 205;
            Controls.Add(grp);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(8);
            layout.ColumnCount = 4;
            layout.RowCount = 3;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
            grp.Controls.Add(layout);

            txtProductId = new TextBox();
            txtProductId.ReadOnly = true;
            txtProductName = new TextBox();
            cboCategory = new ComboBox();
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Items.AddRange(new object[] { "Thực phẩm", "Đồ uống", "Điện tử", "Gia dụng", "Văn phòng phẩm", "Khác" });
            txtPrice = new TextBox();
            txtPrice.TextChanged += txtPrice_TextChanged;
            numQuantity = new NumericUpDown();
            numQuantity.Minimum = 0;
            numQuantity.Maximum = 1000000;
            numQuantity.ThousandsSeparator = true;
            txtImagePath = new TextBox();
            txtImagePath.ReadOnly = true;
            picImage = new PictureBox();
            picImage.Width = 105;
            picImage.Height = 78;
            picImage.SizeMode = PictureBoxSizeMode.Zoom;
            picImage.BorderStyle = BorderStyle.FixedSingle;
            picImage.BackColor = Color.White;

            AddInput(layout, "Mã sản phẩm:", txtProductId, 0, 0);
            AddInput(layout, "Tên sản phẩm:", txtProductName, 2, 0);
            AddInput(layout, "Loại sản phẩm:", cboCategory, 0, 1);
            AddInput(layout, "Đơn giá:", txtPrice, 2, 1);
            AddInput(layout, "Số lượng:", numQuantity, 0, 2);

            Label lblImage = new Label();
            lblImage.Text = "Ảnh sản phẩm:";
            lblImage.Dock = DockStyle.Fill;
            lblImage.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(lblImage, 2, 2);
            FlowLayoutPanel imagePanel = new FlowLayoutPanel();
            imagePanel.Dock = DockStyle.Fill;
            imagePanel.WrapContents = false;
            txtImagePath.Width = 230;
            Button btnChooseImage = new Button();
            btnChooseImage.Text = "Chọn ảnh";
            btnChooseImage.Width = 80;
            btnChooseImage.Click += btnChooseImage_Click;
            imagePanel.Controls.Add(txtImagePath);
            imagePanel.Controls.Add(btnChooseImage);
            imagePanel.Controls.Add(picImage);
            layout.Controls.Add(imagePanel, 3, 2);

            FlowLayoutPanel commands = new FlowLayoutPanel();
            commands.Dock = DockStyle.Top;
            commands.Height = 46;
            commands.Padding = new Padding(6, 4, 6, 4);
            Controls.Add(commands);
            AddButton(commands, "Thêm", btnAdd_Click, 72);
            AddButton(commands, "Cập nhật", btnUpdate_Click, 85);
            AddButton(commands, "Xóa", btnDelete_Click, 65);
            AddButton(commands, "Làm mới", btnClear_Click, 75);
            AddButton(commands, "Nhập CSV", btnImport_Click, 85);
            AddButton(commands, "Xuất CSV", btnExport_Click, 85);

            dgvProducts = new DataGridView();
            dgvProducts.Dock = DockStyle.Fill;
            Controls.Add(dgvProducts);
            dgvProducts.CellClick += dgvProducts_CellClick;

            StatusStrip status = new StatusStrip();
            lblSummary = new ToolStripStatusLabel();
            status.Items.Add(lblSummary);
            Controls.Add(status);

            // Dung TableLayoutPanel de co dinh tung khu vuc giao dien,
            // tranh DataGridView bi GroupBox hoac thanh chuc nang che mat.
            TableLayoutPanel rootLayout = new TableLayoutPanel();
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Padding = new Padding(0);
            rootLayout.ColumnCount = 1;
            rootLayout.RowCount = 4;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));

            Controls.Remove(grp);
            Controls.Remove(commands);
            Controls.Remove(dgvProducts);
            Controls.Remove(status);
            grp.Dock = DockStyle.Fill;
            commands.Dock = DockStyle.Fill;
            dgvProducts.Dock = DockStyle.Fill;
            status.Dock = DockStyle.Fill;
            rootLayout.Controls.Add(grp, 0, 0);
            rootLayout.Controls.Add(commands, 0, 1);
            rootLayout.Controls.Add(dgvProducts, 0, 2);
            rootLayout.Controls.Add(status, 0, 3);
            Controls.Add(rootLayout);

            errorProvider = new ErrorProvider();
            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        private void AddInput(TableLayoutPanel layout, string caption, Control input, int column, int row)
        {
            Label label = new Label();
            label.Text = caption;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(label, column, row);
            input.Dock = DockStyle.Fill;
            layout.Controls.Add(input, column + 1, row);
        }

        private void AddButton(FlowLayoutPanel panel, string text, EventHandler handler, int width)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = width;
            button.Height = 32;
            button.Click += handler;
            panel.Controls.Add(button);
        }

        private void InitializeData()
        {
            products = new BindingList<Product>();
            bindingSource = new BindingSource();
            bindingSource.DataSource = products;
            products.ListChanged += products_ListChanged;
            products.Add(new Product { ProductId = Product.CreateId(), ProductName = "Sữa tươi", Category = "Thực phẩm", Price = 32000, Quantity = 30, ImagePath = "" });
            products.Add(new Product { ProductId = Product.CreateId(), ProductName = "Nước suối", Category = "Đồ uống", Price = 7000, Quantity = 50, ImagePath = "" });
        }

        private void ConfigureGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            AddColumn("ProductId", "Mã sản phẩm", 18);
            AddColumn("ProductName", "Tên sản phẩm", 22);
            AddColumn("Category", "Loại", 14);
            DataGridViewTextBoxColumn price = AddColumn("Price", "Đơn giá", 13);
            price.DefaultCellStyle.Format = "#,##0 'đ'";
            DataGridViewTextBoxColumn quantity = AddColumn("Quantity", "Số lượng", 10);
            quantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            AddColumn("ImagePath", "Đường dẫn ảnh", 23);
            dgvProducts.DataSource = bindingSource;
        }

        private DataGridViewTextBoxColumn AddColumn(string property, string header, float weight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.Name = property;
            column.HeaderText = header;
            column.FillWeight = weight;
            dgvProducts.Columns.Add(column);
            return column;
        }

        private void ConfigureBindings()
        {
            txtProductId.DataBindings.Add("Text", bindingSource, "ProductId", true, DataSourceUpdateMode.Never);
            txtProductName.DataBindings.Add("Text", bindingSource, "ProductName", true, DataSourceUpdateMode.OnPropertyChanged);
            cboCategory.DataBindings.Add("SelectedItem", bindingSource, "Category", true, DataSourceUpdateMode.OnPropertyChanged);
            numQuantity.DataBindings.Add("Value", bindingSource, "Quantity", true, DataSourceUpdateMode.OnPropertyChanged);
            bindingSource.PositionChanged += bindingSource_PositionChanged;
            bindingSource.Position = -1;
            dgvProducts.ClearSelection();
            LoadCurrentProduct();
        }

        private bool ValidateInput(out decimal price)
        {
            bool valid = true;
            price = 0;
            errorProvider.Clear();
            if (String.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider.SetError(txtProductName, "Vui lòng nhập tên sản phẩm.");
                valid = false;
            }
            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại sản phẩm.");
                valid = false;
            }
            if (!Decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) || price < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá không hợp lệ.");
                valid = false;
            }
            return valid;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal price;
            if (!ValidateInput(out price))
                return;
            Product p = new Product();
            p.ProductId = Product.CreateId();
            p.ProductName = txtProductName.Text.Trim();
            p.Category = cboCategory.SelectedItem.ToString();
            p.Price = price;
            p.Quantity = Decimal.ToInt32(numQuantity.Value);
            p.ImagePath = selectedImagePath;
            products.Add(p);
            int newIndex = products.Count - 1;
            bindingSource.Position = newIndex;
            dgvProducts.ClearSelection();
            if (newIndex >= 0 && newIndex < dgvProducts.Rows.Count)
            {
                dgvProducts.CurrentCell = dgvProducts.Rows[newIndex].Cells[0];
                dgvProducts.Rows[newIndex].Selected = true;
                dgvProducts.FirstDisplayedScrollingRowIndex = newIndex;
            }
            dgvProducts.Refresh();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            decimal price;
            if (!ValidateInput(out price))
                return;
            Product p = bindingSource.Current as Product;
            if (p == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật.");
                return;
            }
            bindingSource.EndEdit();
            p.ProductName = txtProductName.Text.Trim();
            p.Category = cboCategory.SelectedItem.ToString();
            p.Price = price;
            p.Quantity = Decimal.ToInt32(numQuantity.Value);
            p.ImagePath = selectedImagePath;
            dgvProducts.Refresh();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Product p = bindingSource.Current as Product;
            if (p == null)
                return;
            if (MessageBox.Show("Xóa sản phẩm đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                products.Remove(p);
                if (products.Count > 0)
                {
                    bindingSource.Position = 0;
                    dgvProducts.ClearSelection();
                    dgvProducts.Rows[0].Selected = true;
                }
                else
                {
                    ClearForm();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            bindingSource.Position = -1;
            dgvProducts.ClearSelection();
            txtProductId.Clear();
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtImagePath.Clear();
            selectedImagePath = "";
            SetPicture(null);
            errorProvider.Clear();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < products.Count)
                bindingSource.Position = e.RowIndex;
        }

        private void bindingSource_PositionChanged(object sender, EventArgs e)
        {
            LoadCurrentProduct();
        }

        private void LoadCurrentProduct()
        {
            Product p = bindingSource.Current as Product;
            if (p == null)
            {
                loadingPrice = true;
                txtPrice.Clear();
                loadingPrice = false;
                txtImagePath.Clear();
                selectedImagePath = "";
                SetPicture(null);
                return;
            }
            loadingPrice = true;
            txtPrice.Text = p.Price.ToString("0.##", CultureInfo.CurrentCulture);
            loadingPrice = false;
            selectedImagePath = p.ImagePath;
            txtImagePath.Text = p.ImagePath;
            LoadPicture(p.ImagePath);
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            if (loadingPrice)
                return;
            Product p = bindingSource.Current as Product;
            decimal price;
            if (p != null && Decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) && price >= 0)
                p.Price = price;
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.png;*.bmp";
            dialog.Title = "Chọn ảnh sản phẩm";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = dialog.FileName;
                txtImagePath.Text = selectedImagePath;
                LoadPicture(selectedImagePath);
            }
        }

        private void LoadPicture(string path)
        {
            if (String.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                SetPicture(null);
                return;
            }
            try
            {
                using (Image image = Image.FromFile(path))
                    SetPicture(new Bitmap(image));
            }
            catch
            {
                SetPicture(null);
            }
        }

        private void SetPicture(Image image)
        {
            Image old = picImage.Image;
            picImage.Image = image;
            if (old != null)
                old.Dispose();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            if (dialog.ShowDialog() != DialogResult.OK)
                return;
            try
            {
                List<Product> list = new List<Product>();
                using (StreamReader reader = new StreamReader(dialog.FileName, Encoding.UTF8))
                {
                    string line;
                    bool first = true;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (String.IsNullOrWhiteSpace(line))
                            continue;
                        List<string> fields = CsvHelper.ParseLine(line);
                        if (first && fields.Count > 0 && fields[0].Equals("ProductId", StringComparison.OrdinalIgnoreCase))
                        {
                            first = false;
                            continue;
                        }
                        first = false;
                        if (fields.Count < 6)
                            continue;
                        decimal price;
                        int quantity;
                        Decimal.TryParse(fields[3], NumberStyles.Number, CultureInfo.InvariantCulture, out price);
                        Int32.TryParse(fields[4], out quantity);
                        list.Add(new Product
                        {
                            ProductId = fields[0], ProductName = fields[1], Category = fields[2],
                            Price = price, Quantity = quantity, ImagePath = fields[5]
                        });
                    }
                }
                products.RaiseListChangedEvents = false;
                products.Clear();
                int i;
                for (i = 0; i < list.Count; i++)
                    products.Add(list[i]);
                products.RaiseListChangedEvents = true;
                bindingSource.ResetBindings(false);
                UpdateSummary();
                if (products.Count > 0)
                    bindingSource.Position = 0;
                else
                    ClearForm();
                MessageBox.Show("Đã nhập " + list.Count + " sản phẩm.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nhập CSV: " + ex.Message);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV files (*.csv)|*.csv";
            dialog.FileName = "DanhSachSanPham.csv";
            if (dialog.ShowDialog() != DialogResult.OK)
                return;
            try
            {
                using (StreamWriter writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                {
                    writer.WriteLine("ProductId,ProductName,Category,Price,Quantity,ImagePath");
                    int i;
                    for (i = 0; i < products.Count; i++)
                    {
                        Product p = products[i];
                        writer.WriteLine(CsvHelper.ToCsvField(p.ProductId) + "," + CsvHelper.ToCsvField(p.ProductName) + "," +
                            CsvHelper.ToCsvField(p.Category) + "," + p.Price.ToString(CultureInfo.InvariantCulture) + "," +
                            p.Quantity.ToString() + "," + CsvHelper.ToCsvField(p.ImagePath));
                    }
                }
                MessageBox.Show("Đã xuất CSV thành công.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất CSV: " + ex.Message);
            }
        }

        private void products_ListChanged(object sender, ListChangedEventArgs e)
        {
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            int quantity = 0;
            decimal value = 0;
            int i;
            for (i = 0; i < products.Count; i++)
            {
                quantity += products[i].Quantity;
                value += products[i].Price * products[i].Quantity;
            }
            if (lblSummary != null)
                lblSummary.Text = "Số sản phẩm: " + products.Count + " | Tổng tồn: " + quantity.ToString("N0") + " | Giá trị: " + value.ToString("N0") + " đ";
        }
    }
}
