using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QuanLyKho_Bai2
{
    public class frmInventoryManager : Form
    {
        private BindingList<Product> products;
        private BindingSource bindingSource;
        private ErrorProvider errorProvider;
        private string selectedImagePath;
        private bool allowClose;

        private TextBox txtProductId;
        private TextBox txtProductName;
        private ComboBox cboCategory;
        private TextBox txtPrice;
        private NumericUpDown numQuantity;
        private TextBox txtImagePath;
        private PictureBox picProductImage;
        private DataGridView dgvProducts;
        private ToolStripStatusLabel lblTotalQuantity;
        private ToolStripStatusLabel lblStockValue;
        private ToolStripStatusLabel lblClock;
        private Timer clockTimer;
        private ToolStrip toolbar;
        private GroupBox inputGroup;
        private FlowLayoutPanel actionPanel;
        private StatusStrip mainStatusStrip;
        private bool loadingPrice;

        public frmInventoryManager()
        {
            InitializeForm();
            InitializeData();
            ConfigureGrid();
            ConfigureBindings();
            UpdateStatus();
        }

        private void InitializeForm()
        {
            Text = "Bài 2 - Quản lý kho và xuất báo cáo tổng hợp";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1000, 650);
            Size = new Size(1200, 780);
            Font = new Font("Segoe UI", 9F);

            BuildMenu();
            BuildToolStrip();

            GroupBox grpInput = new GroupBox();
            inputGroup = grpInput;
            grpInput.Text = "Thông tin sản phẩm";
            grpInput.Dock = DockStyle.Top;
            grpInput.Height = 225;
            Controls.Add(grpInput);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(10);
            layout.ColumnCount = 4;
            layout.RowCount = 3;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
            grpInput.Controls.Add(layout);

            txtProductId = new TextBox();
            txtProductId.ReadOnly = true;
            txtProductName = new TextBox();
            cboCategory = new ComboBox();
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Items.AddRange(new object[] { "Điện thoại", "Máy tính", "Linh kiện", "Thiết bị mạng", "Phụ kiện", "Khác" });
            txtPrice = new TextBox();
            txtPrice.TextChanged += txtPrice_TextChanged;
            numQuantity = new NumericUpDown();
            numQuantity.Minimum = 0;
            numQuantity.Maximum = 1000000;
            numQuantity.ThousandsSeparator = true;
            txtImagePath = new TextBox();
            txtImagePath.ReadOnly = true;
            picProductImage = new PictureBox();
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            picProductImage.BorderStyle = BorderStyle.FixedSingle;
            picProductImage.Dock = DockStyle.Fill;
            picProductImage.BackColor = Color.White;

            AddInput(layout, "Mã sản phẩm:", txtProductId, 0, 0);
            AddInput(layout, "Tên sản phẩm:", txtProductName, 2, 0);
            AddInput(layout, "Loại sản phẩm:", cboCategory, 0, 1);
            AddInput(layout, "Đơn giá:", txtPrice, 2, 1);
            AddInput(layout, "Số lượng:", numQuantity, 0, 2);

            FlowLayoutPanel imagePanel = new FlowLayoutPanel();
            imagePanel.Dock = DockStyle.Fill;
            imagePanel.WrapContents = false;
            imagePanel.Controls.Add(txtImagePath);
            txtImagePath.Width = 250;
            Button btnChooseImage = new Button();
            btnChooseImage.Text = "Chọn ảnh";
            btnChooseImage.Width = 85;
            btnChooseImage.Click += btnChooseImage_Click;
            imagePanel.Controls.Add(btnChooseImage);
            imagePanel.Controls.Add(picProductImage);
            picProductImage.Width = 100;
            picProductImage.Height = 78;
            Label lblImage = new Label();
            lblImage.Text = "Ảnh sản phẩm:";
            lblImage.TextAlign = ContentAlignment.MiddleLeft;
            lblImage.Dock = DockStyle.Fill;
            layout.Controls.Add(lblImage, 2, 2);
            layout.Controls.Add(imagePanel, 3, 2);

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel();
            actionPanel = buttonPanel;
            buttonPanel.Dock = DockStyle.Top;
            buttonPanel.Height = 45;
            buttonPanel.Padding = new Padding(8, 4, 8, 4);
            Controls.Add(buttonPanel);
            Button btnAdd = CreateButton("Thêm mới", 90);
            Button btnUpdate = CreateButton("Cập nhật", 90);
            Button btnDelete = CreateButton("Xóa", 80);
            Button btnClear = CreateButton("Làm mới", 85);
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            buttonPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            dgvProducts = new DataGridView();
            dgvProducts.Dock = DockStyle.Fill;
            Controls.Add(dgvProducts);
            dgvProducts.CellClick += dgvProducts_CellClick;

            StatusStrip status = new StatusStrip();
            mainStatusStrip = status;
            lblTotalQuantity = new ToolStripStatusLabel("Tổng số lượng: 0");
            lblStockValue = new ToolStripStatusLabel("Tổng giá trị kho: 0 đ");
            lblClock = new ToolStripStatusLabel();
            status.Items.Add(lblTotalQuantity);
            status.Items.Add(new ToolStripStatusLabel(" | "));
            status.Items.Add(lblStockValue);
            status.Items.Add(new ToolStripStatusLabel(" | "));
            status.Items.Add(lblClock);
            Controls.Add(status);

            errorProvider = new ErrorProvider();
            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            clockTimer = new Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += clockTimer_Tick;
            clockTimer.Start();

            FormClosing += frmInventoryManager_FormClosing;

            // Dung TableLayoutPanel lam khung chinh de cac khu vuc
            // khong bi chong len nhau khi su dung Dock.
            TableLayoutPanel rootLayout = new TableLayoutPanel();
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Padding = new Padding(0);
            rootLayout.ColumnCount = 1;
            rootLayout.RowCount = 6;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 225F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));

            Control menuControl = MainMenuStrip;
            Controls.Remove(menuControl);
            Controls.Remove(toolbar);
            Controls.Remove(inputGroup);
            Controls.Remove(actionPanel);
            Controls.Remove(dgvProducts);
            Controls.Remove(mainStatusStrip);

            menuControl.Dock = DockStyle.Fill;
            toolbar.Dock = DockStyle.Fill;
            inputGroup.Dock = DockStyle.Fill;
            actionPanel.Dock = DockStyle.Fill;
            dgvProducts.Dock = DockStyle.Fill;
            mainStatusStrip.Dock = DockStyle.Fill;

            rootLayout.Controls.Add(menuControl, 0, 0);
            rootLayout.Controls.Add(toolbar, 0, 1);
            rootLayout.Controls.Add(inputGroup, 0, 2);
            rootLayout.Controls.Add(actionPanel, 0, 3);
            rootLayout.Controls.Add(dgvProducts, 0, 4);
            rootLayout.Controls.Add(mainStatusStrip, 0, 5);
            Controls.Add(rootLayout);
        }

        private void BuildMenu()
        {
            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem system = new ToolStripMenuItem("System");
            ToolStripMenuItem open = new ToolStripMenuItem("Open File");
            ToolStripMenuItem save = new ToolStripMenuItem("Save Report");
            ToolStripMenuItem exit = new ToolStripMenuItem("Exit");
            open.Click += delegate { ImportCsv(); };
            save.Click += delegate { ExportCsv(); };
            exit.Click += delegate { Close(); };
            system.DropDownItems.AddRange(new ToolStripItem[] { open, save, new ToolStripSeparator(), exit });

            ToolStripMenuItem tools = new ToolStripMenuItem("Tools");
            ToolStripMenuItem import = new ToolStripMenuItem("Import CSV");
            ToolStripMenuItem export = new ToolStripMenuItem("Export CSV");
            import.Click += delegate { ImportCsv(); };
            export.Click += delegate { ExportCsv(); };
            tools.DropDownItems.AddRange(new ToolStripItem[] { import, export });
            menu.Items.AddRange(new ToolStripItem[] { system, tools });
            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void BuildToolStrip()
        {
            ToolStrip tools = new ToolStrip();
            toolbar = tools;
            tools.Dock = DockStyle.Top;
            ToolStripButton btnOpen = new ToolStripButton("Mở CSV");
            btnOpen.Image = SystemIcons.Application.ToBitmap();
            btnOpen.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            btnOpen.Click += delegate { ImportCsv(); };
            ToolStripButton btnSave = new ToolStripButton("Xuất CSV");
            btnSave.Image = SystemIcons.Information.ToBitmap();
            btnSave.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            btnSave.Click += delegate { ExportCsv(); };
            tools.Items.Add(btnOpen);
            tools.Items.Add(btnSave);
            Controls.Add(tools);
        }

        private void AddInput(TableLayoutPanel panel, string caption, Control input, int column, int row)
        {
            Label label = new Label();
            label.Text = caption;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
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
            products = new BindingList<Product>();
            bindingSource = new BindingSource();
            bindingSource.DataSource = products;
            products.ListChanged += products_ListChanged;

            products.Add(new Product { ProductId = Product.CreateId(), ProductName = "Bàn phím", Category = "Phụ kiện", Price = 350000, Quantity = 12, ImagePath = "" });
            products.Add(new Product { ProductId = Product.CreateId(), ProductName = "Màn hình", Category = "Linh kiện", Price = 2800000, Quantity = 4, ImagePath = "" });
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

            AddGridColumn("ProductId", "Mã sản phẩm", 18);
            AddGridColumn("ProductName", "Tên sản phẩm", 23);
            AddGridColumn("Category", "Loại", 14);
            DataGridViewTextBoxColumn price = AddGridColumn("Price", "Đơn giá", 15);
            price.DefaultCellStyle.Format = "#,##0 'đ'";
            price.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            DataGridViewTextBoxColumn quantity = AddGridColumn("Quantity", "Số lượng", 10);
            quantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            AddGridColumn("ImagePath", "Đường dẫn ảnh", 30);
            dgvProducts.DataSource = bindingSource;
        }

        private DataGridViewTextBoxColumn AddGridColumn(string property, string header, float weight)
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
            errorProvider.SetError(txtProductName, "");
            errorProvider.SetError(cboCategory, "");
            errorProvider.SetError(txtPrice, "");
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
            Product product = new Product();
            product.ProductId = Product.CreateId();
            product.ProductName = txtProductName.Text.Trim();
            product.Category = cboCategory.SelectedItem.ToString();
            product.Price = price;
            product.Quantity = Decimal.ToInt32(numQuantity.Value);
            product.ImagePath = selectedImagePath;
            products.Add(product);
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
            Product product = bindingSource.Current as Product;
            if (product == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật.");
                return;
            }
            bindingSource.EndEdit();
            product.ProductName = txtProductName.Text.Trim();
            product.Category = cboCategory.SelectedItem.ToString();
            product.Price = price;
            product.Quantity = Decimal.ToInt32(numQuantity.Value);
            product.ImagePath = selectedImagePath;
            dgvProducts.Refresh();
            UpdateStatus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Product product = bindingSource.Current as Product;
            if (product == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                products.Remove(product);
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
                UpdateStatus();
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
            Product product = bindingSource.Current as Product;
            if (product == null)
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
            txtPrice.Text = product.Price.ToString("0.##", CultureInfo.CurrentCulture);
            loadingPrice = false;
            selectedImagePath = product.ImagePath;
            txtImagePath.Text = product.ImagePath;
            LoadPicture(product.ImagePath);
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            if (loadingPrice)
                return;
            Product product = bindingSource.Current as Product;
            decimal price;
            if (product != null && Decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) && price >= 0)
                product.Price = price;
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Chọn ảnh sản phẩm";
            dialog.Filter = "Image Files|*.jpg;*.png;*.bmp|JPEG Files|*.jpg|PNG Files|*.png|Bitmap Files|*.bmp";
            dialog.Multiselect = false;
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
                {
                    SetPicture(new Bitmap(image));
                }
            }
            catch
            {
                SetPicture(null);
            }
        }

        private void SetPicture(Image image)
        {
            Image oldImage = picProductImage.Image;
            picProductImage.Image = image;
            if (oldImage != null)
                oldImage.Dispose();
        }

        private void products_ListChanged(object sender, ListChangedEventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            int totalQuantity = 0;
            decimal totalValue = 0;
            int i;
            for (i = 0; i < products.Count; i++)
            {
                totalQuantity += products[i].Quantity;
                totalValue += products[i].Price * products[i].Quantity;
            }
            lblTotalQuantity.Text = "Tổng số lượng: " + totalQuantity.ToString("N0");
            lblStockValue.Text = "Tổng giá trị kho: " + totalValue.ToString("N0") + " đ";
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void ImportCsv()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Chọn file CSV cần nhập";
            dialog.Filter = "CSV files (*.csv)|*.csv|Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                List<Product> imported = new List<Product>();
                using (StreamReader reader = new StreamReader(dialog.FileName, Encoding.UTF8))
                {
                    string line;
                    bool firstLine = true;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (String.IsNullOrWhiteSpace(line))
                            continue;
                        List<string> fields = CsvHelper.ParseLine(line);
                        if (firstLine && fields.Count > 0 && fields[0].Trim().Equals("ProductId", StringComparison.OrdinalIgnoreCase))
                        {
                            firstLine = false;
                            continue;
                        }
                        firstLine = false;
                        if (fields.Count < 6)
                            continue;
                        decimal price;
                        int quantity;
                        if (!Decimal.TryParse(fields[3], NumberStyles.Number, CultureInfo.InvariantCulture, out price))
                            price = 0;
                        if (!Int32.TryParse(fields[4], out quantity))
                            quantity = 0;
                        imported.Add(new Product
                        {
                            ProductId = String.IsNullOrWhiteSpace(fields[0]) ? Product.CreateId() : fields[0],
                            ProductName = fields[1],
                            Category = fields[2],
                            Price = price,
                            Quantity = quantity,
                            ImagePath = fields[5]
                        });
                    }
                }

                products.RaiseListChangedEvents = false;
                products.Clear();
                int i;
                for (i = 0; i < imported.Count; i++)
                    products.Add(imported[i]);
                products.RaiseListChangedEvents = true;
                bindingSource.ResetBindings(false);
                UpdateStatus();
                if (products.Count > 0)
                    bindingSource.Position = 0;
                else
                    ClearForm();
                MessageBox.Show("Đã nhập " + imported.Count + " sản phẩm.", "Import CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể đọc file CSV. Chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportCsv()
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Lưu báo cáo kho";
            dialog.Filter = "CSV files (*.csv)|*.csv";
            dialog.FileName = "BaoCaoKho.csv";
            dialog.OverwritePrompt = true;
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
                        string line = CsvHelper.ToCsvField(p.ProductId) + "," +
                                      CsvHelper.ToCsvField(p.ProductName) + "," +
                                      CsvHelper.ToCsvField(p.Category) + "," +
                                      p.Price.ToString(CultureInfo.InvariantCulture) + "," +
                                      p.Quantity.ToString() + "," +
                                      CsvHelper.ToCsvField(p.ImagePath);
                        writer.WriteLine(line);
                    }
                }
                MessageBox.Show("Đã xuất báo cáo thành công.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu file. Chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmInventoryManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (allowClose)
                return;
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
                e.Cancel = true;
            else
            {
                allowClose = true;
                if (clockTimer != null)
                    clockTimer.Stop();
            }
        }
    }
}
