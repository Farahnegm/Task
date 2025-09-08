using System.Diagnostics;
using WinForm_Task.Models;
using WinForm_Task.Services;
using WinForm_Task.Repository;

namespace WinForm_Task
{
    public partial class Form1 : Form
    {
        private List<ProcessInfo> allProcesses = new List<ProcessInfo>();
        private string filterText = "";
        private readonly IProcessService _processService;
        private readonly IProcessTerminator _processTerminator;
        private readonly IProcessRepository _processRepository;
        private bool _isRefreshing = false;
        private readonly object _refreshLock = new object();    

        public Form1()
        {
            InitializeComponent();
            _processService = new ProcessService();
            _processRepository = new FileRepository();
            _processTerminator = new ProcessTerminator();
            SetupDataGridView();
            SetupTimer();
            SetupTrayIcon();
            _ = LoadProcessesAsync();
        }

        private void SetupDataGridView()
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Columns.Add("ProcessName", "Process Name");
            dataGridView1.Columns.Add("PID", "PID");
            dataGridView1.Columns.Add("Memory", "Memory (MB)");
            dataGridView1.Columns.Add("StartTime", "Start Time");
            dataGridView1.Columns.Add("Responding", "Responding");

            dataGridView1.Columns["ProcessName"].FillWeight = 200;
            dataGridView1.Columns["PID"].FillWeight = 60;
            dataGridView1.Columns["Memory"].FillWeight = 80;
            dataGridView1.Columns["StartTime"].FillWeight = 150;
            dataGridView1.Columns["Responding"].FillWeight = 70;
        }

        private void SetupTimer()
        {
            timer1.Interval = 2000;
            timer1.Tick += Timer1_Tick;
            timer1.Start();
        }

        private void SetupTrayIcon()
        {
            notifyIcon1.Icon = SystemIcons.Application;
            notifyIcon1.Text = "Mini Task Manager";
            notifyIcon1.Visible = true;
        }

        private void Timer1_Tick(object? sender, EventArgs e)
        {
            _ = LoadProcessesAsync();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            _ = LoadProcessesAsync();
        }

      
        private async Task LoadProcessesAsync()
        {
            
            lock (_refreshLock)
            {
                if (_isRefreshing)
                    return;
                _isRefreshing = true;
            }

            try
            {
               
                if (InvokeRequired)
                {
                    Invoke(new Action(() => {
                        UpdateStatusBar("Refreshing...");
                    }));
                }
                else
                {
                    UpdateStatusBar("Refreshing...");
                }

               
                var processes = await _processService.GetProcessesAsync();
               
                if (InvokeRequired)
                {
                    Invoke(new Action(() =>
                    {
                        // current scroll position
                        int firstDisplayedRow = dataGridView1.FirstDisplayedScrollingRowIndex;

                        //  currently selected row 
                        int selectedRowIndex = dataGridView1.CurrentRow?.Index ?? -1;

                        
                        allProcesses = processes;
                        ApplyFilter();
                        UpdateStatusBar();

                      
                        if (firstDisplayedRow >= 0 && firstDisplayedRow < dataGridView1.RowCount)
                        {
                            dataGridView1.FirstDisplayedScrollingRowIndex = firstDisplayedRow;
                        }

                     
                        if (selectedRowIndex >= 0 && selectedRowIndex < dataGridView1.RowCount)
                        {
                            dataGridView1.CurrentCell = dataGridView1.Rows[selectedRowIndex].Cells[0];
                        }
                    }));
                }
                else
                {
                    
                    int firstDisplayedRow = dataGridView1.FirstDisplayedScrollingRowIndex;

                    int selectedRowIndex = dataGridView1.CurrentRow?.Index ?? -1;

                    // Update the data
                    allProcesses = processes;
                    ApplyFilter();
                    UpdateStatusBar();

                    
                    if (firstDisplayedRow >= 0 && firstDisplayedRow < dataGridView1.RowCount)
                    {
                        dataGridView1.FirstDisplayedScrollingRowIndex = firstDisplayedRow;
                    }

                   
                    if (selectedRowIndex >= 0 && selectedRowIndex < dataGridView1.RowCount)
                    {
                        dataGridView1.CurrentCell = dataGridView1.Rows[selectedRowIndex].Cells[0];
                    }
                }

              
                await Task.Run(() => _processRepository.Save(processes));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading processes: {ex.Message}");
                
               
                if (InvokeRequired)
                {
                    Invoke(new Action(() => {
                        UpdateStatusBar($"Error: {ex.Message}");
                    }));
                }
                else
                {
                    UpdateStatusBar($"Error: {ex.Message}");
                }
            }
            finally
            {
                lock (_refreshLock)
                {
                    _isRefreshing = false;
                }
            }
        }

        private void ApplyFilter()
        {
            if (dataGridView1 == null) return;
            
            dataGridView1.Rows.Clear();

            var filteredProcesses = string.IsNullOrEmpty(filterText)
                ? allProcesses
                : allProcesses.Where(p => p.ProcessName.ToLower().Contains(filterText.ToLower())).ToList();

            foreach (var process in filteredProcesses)
            {
                dataGridView1.Rows.Add(
                    process.ProcessName,
                    process.PID,
                    process.Memory,
                    process.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    process.Responding ? "Yes" : "No"
                );
            }
        }

        private void UpdateStatusBar(string? customMessage = null)
        {
            if (toolStripStatusLabel1 != null)
            {
                if (!string.IsNullOrEmpty(customMessage))
                    toolStripStatusLabel1.Text = customMessage;
                else
                    toolStripStatusLabel1.Text = $"Last refresh: {DateTime.Now:HH:mm:ss}";
            }
            if (toolStripStatusLabel2 != null)
                toolStripStatusLabel2.Text = $"Processes: {allProcesses.Count}";
        }


        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; 
                this.Hide();
                notifyIcon1.Visible = true;
            }
            else
            {
               
                notifyIcon1?.Dispose();
                timer1?.Stop();
                timer1?.Dispose();
            }
        }

        private void ShowForm()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon1.Visible = false;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            _ = LoadProcessesAsync();
        }

        private void textBox1_TextChanged(object? sender, EventArgs e)
        {
            if (textBox1 != null)
            {
                filterText = textBox1.Text;
                ApplyFilter();
            }
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ShowForm();
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            CleanupResources();
            
           
            Environment.Exit(0);
        }

        private void CleanupResources()
        {
            try
            {
                timer1?.Stop();
                timer1?.Dispose();
                notifyIcon1?.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error during cleanup: {ex.Message}");
            }
        }

        private async void endProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1?.SelectedRows == null || dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a process row first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var selectedRow = dataGridView1.SelectedRows[0];
                if (selectedRow.Cells["PID"].Value is null)
                {
                    MessageBox.Show("Unable to determine the selected process PID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(selectedRow.Cells["PID"].Value.ToString(), out var pid))
                {
                    MessageBox.Show("Invalid PID in selected row.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var processName = selectedRow.Cells["ProcessName"].Value?.ToString() ?? pid.ToString();

                var confirm = MessageBox.Show($"End process '{processName}' (PID {pid})?", "Confirm End Process", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                UpdateStatusBar("Ending process...");
                await _processTerminator.TerminateByPidAsync(pid);
                await LoadProcessesAsync();
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                MessageBox.Show($"Access denied or unable to terminate process.\n{ex.Message}", "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatusBar("Operation failed");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatusBar("Error occurred");
            }
        }
    }
}
