using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySieuThi_Bai3
{
    public class frmAsyncReport : Form
    {
        private Button btnLoadReport;
        private Button btnSync;
        private Label lblReportResult;
        private Label lblSyncStatus;
        private DataGridView dgvSyncLog;
        private BindingList<SyncLogItem> syncLogs;
        private BindingSource syncBindingSource;
        private CancellationTokenSource syncCancellation;
        private Task syncTask;

        public frmAsyncReport()
        {
            InitializeForm();
            InitializeSyncGrid();
        }

        private void InitializeForm()
        {
            Text = "Báo cáo thống kê và đồng bộ dữ liệu";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(900, 620);
            MinimumSize = new Size(750, 500);
            Font = new Font("Segoe UI", 9F);

            FlowLayoutPanel commandPanel = new FlowLayoutPanel();
            commandPanel.Dock = DockStyle.Top;
            commandPanel.Height = 48;
            commandPanel.Padding = new Padding(8, 6, 8, 4);
            Controls.Add(commandPanel);

            btnLoadReport = new Button();
            btnLoadReport.Text = "Tải Báo Cáo Doanh Thu";
            btnLoadReport.Width = 185;
            btnLoadReport.Height = 32;
            btnLoadReport.Click += btnLoadReport_Click;
            commandPanel.Controls.Add(btnLoadReport);

            btnSync = new Button();
            btnSync.Text = "Dừng đồng bộ";
            btnSync.Width = 120;
            btnSync.Height = 32;
            btnSync.Click += btnSync_Click;
            commandPanel.Controls.Add(btnSync);

            lblReportResult = new Label();
            lblReportResult.Text = "Chưa tải báo cáo.";
            lblReportResult.Dock = DockStyle.Top;
            lblReportResult.Height = 38;
            lblReportResult.Padding = new Padding(10, 8, 10, 5);
            Controls.Add(lblReportResult);

            lblSyncStatus = new Label();
            lblSyncStatus.Text = "Đang chờ đồng bộ...";
            lblSyncStatus.Dock = DockStyle.Bottom;
            lblSyncStatus.Height = 32;
            lblSyncStatus.Padding = new Padding(10, 7, 10, 5);
            Controls.Add(lblSyncStatus);

            dgvSyncLog = new DataGridView();
            dgvSyncLog.Dock = DockStyle.Fill;
            Controls.Add(dgvSyncLog);

            Load += frmAsyncReport_Load;
            FormClosed += frmAsyncReport_FormClosed;
            // Sap xep cac vung bang TableLayoutPanel de bang log luon co
            // vung hien thi rieng va khong bi cac Label che len.
            TableLayoutPanel rootLayout = new TableLayoutPanel();
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Padding = new Padding(0);
            rootLayout.ColumnCount = 1;
            rootLayout.RowCount = 4;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

            Controls.Remove(commandPanel);
            Controls.Remove(lblReportResult);
            Controls.Remove(dgvSyncLog);
            Controls.Remove(lblSyncStatus);
            commandPanel.Dock = DockStyle.Fill;
            lblReportResult.Dock = DockStyle.Fill;
            dgvSyncLog.Dock = DockStyle.Fill;
            lblSyncStatus.Dock = DockStyle.Fill;
            rootLayout.Controls.Add(commandPanel, 0, 0);
            rootLayout.Controls.Add(lblReportResult, 0, 1);
            rootLayout.Controls.Add(dgvSyncLog, 0, 2);
            rootLayout.Controls.Add(lblSyncStatus, 0, 3);
            Controls.Add(rootLayout);
        }

        private void InitializeSyncGrid()
        {
            syncLogs = new BindingList<SyncLogItem>();
            syncBindingSource = new BindingSource();
            syncBindingSource.DataSource = syncLogs;

            dgvSyncLog.AutoGenerateColumns = false;
            dgvSyncLog.ReadOnly = true;
            dgvSyncLog.AllowUserToAddRows = false;
            dgvSyncLog.AllowUserToDeleteRows = false;
            dgvSyncLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSyncLog.MultiSelect = false;
            dgvSyncLog.RowHeadersVisible = false;
            dgvSyncLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSyncLog.BackgroundColor = Color.White;

            DataGridViewTextBoxColumn time = new DataGridViewTextBoxColumn();
            time.DataPropertyName = "Time";
            time.HeaderText = "Thời gian";
            time.FillWeight = 25;
            dgvSyncLog.Columns.Add(time);

            DataGridViewTextBoxColumn message = new DataGridViewTextBoxColumn();
            message.DataPropertyName = "Message";
            message.HeaderText = "Thông tin đồng bộ";
            message.FillWeight = 75;
            dgvSyncLog.Columns.Add(message);

            dgvSyncLog.DataSource = syncBindingSource;
        }

        private void frmAsyncReport_Load(object sender, EventArgs e)
        {
            StartSync();
        }

        private async void btnLoadReport_Click(object sender, EventArgs e)
        {
            if (!btnLoadReport.Enabled)
                return;

            btnLoadReport.Enabled = false;
            frmMain mainForm = MdiParent as frmMain;
            if (mainForm != null)
                mainForm.BeginProgress("Đang tải báo cáo doanh thu...");

            try
            {
                IProgress<int> progress = new Progress<int>(delegate(int value)
                {
                    if (mainForm != null)
                        mainForm.UpdateProgress(value);
                });

                // Tac vu gia lap 3-5 giay chay tren thread phu.
                long total = await Task.Run(delegate
                {
                    long sum = 0;
                    int i;
                    for (i = 1; i <= 100; i++)
                    {
                        Thread.Sleep(35);
                        sum += i * 1250;
                        progress.Report(i);
                    }
                    return sum;
                });

                lblReportResult.Text = "Đã tải báo cáo. Tổng doanh thu giả lập: " + total.ToString("N0") + " đ";
                if (mainForm != null)
                    mainForm.EndProgress("Tải báo cáo hoàn tất");
            }
            catch (Exception ex)
            {
                lblReportResult.Text = "Không thể tải báo cáo: " + ex.Message;
                if (mainForm != null)
                    mainForm.EndProgress("Tải báo cáo thất bại");
            }
            finally
            {
                btnLoadReport.Enabled = true;
            }
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            if (syncCancellation == null)
            {
                StartSync();
                btnSync.Text = "Dừng đồng bộ";
            }
            else
            {
                StopSync();
                btnSync.Text = "Bắt đầu đồng bộ";
            }
        }

        private void StartSync()
        {
            if (syncCancellation != null)
                return;

            syncCancellation = new CancellationTokenSource();
            CancellationToken token = syncCancellation.Token;

            syncTask = Task.Run(async delegate
            {
                int count = 0;
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(2000, token);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }

                    if (token.IsCancellationRequested)
                        break;

                    count++;
                    string message = "Đã nhận dữ liệu mới lần " + count + " - Số đơn hàng giả lập: " + (100 + count * 3);
                    AddSyncLogSafe(message);
                }
            });

            lblSyncStatus.Text = "Tiến trình đồng bộ đang chạy (mỗi 2 giây).";
            btnSync.Text = "Dừng đồng bộ";
        }

        private void StopSync()
        {
            if (syncCancellation != null)
            {
                syncCancellation.Cancel();
                syncCancellation = null;
            }
            lblSyncStatus.Text = "Đã dừng tiến trình đồng bộ.";
        }

        // Phuong thuc nay co the duoc goi tu thread phu.
        // Invoke chuyen viec cap nhat Label va BindingList ve UI Thread.
        private void AddSyncLogSafe(string message)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new Action<string>(AddSyncLogSafe), message);
                }
                catch (ObjectDisposedException)
                {
                }
                catch (InvalidOperationException)
                {
                }
                return;
            }

            SyncLogItem item = new SyncLogItem();
            item.Time = DateTime.Now.ToString("HH:mm:ss");
            item.Message = message;
            syncLogs.Insert(0, item);
            lblSyncStatus.Text = message;
        }

        private void frmAsyncReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            StopSync();
        }
    }
}
