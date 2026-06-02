using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ServiceProcess;
using PrintXCore;

namespace PrintXAdmin
{
    public sealed partial class MainForm : Form
    {
        private string _databasePath;
        private readonly Timer _dashboardRefreshTimer;
        private bool _dashboardRefreshInProgress;
        private bool _printLogRefreshInProgress;
        private bool _printLogInitialized;
        private bool _servicesInitialized;
        private bool _servicesRefreshInProgress;
        private string _resolvedServiceName;
        private bool _reportsInitialized;
        private bool _reportRefreshInProgress;
        private ReportResult _currentReportResult;
        private bool _settingsInitialized;
        private bool _settingsLoadInProgress;
        private bool _catalogInitialized;
        private bool _catalogRefreshInProgress;
        private readonly PipeClient _pipeClient = new PipeClient();

        public MainForm()
        {
            InitializeComponent();

            try
            {
                var icoPath = Path.Combine(
                    Path.GetDirectoryName(Application.ExecutablePath),
                    "Wlogo.ico");
                if (File.Exists(icoPath))
                {
                    this.Icon = new Icon(icoPath);
                }
            }
            catch { }

            _dashboardRefreshTimer = new Timer();
            _dashboardRefreshTimer.Interval = 10000;
            _dashboardRefreshTimer.Tick += DashboardRefreshTimer_Tick;

            printTypeFilterComboBox.SelectedIndex = 0;
            reportsFromDatePicker.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            reportsToDatePicker.Value = DateTime.Today;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await LoadShellStatusAsync();
            await CheckServiceHealthAsync();
            await RefreshDashboardAsync();
            _dashboardRefreshTimer.Start();
        }

        private async Task LoadShellStatusAsync()
        {
            try
            {
                var resolvedPath = await Task.Run(() =>
                {
                    return Database.GetDefaultDatabasePath();
                }).ConfigureAwait(false);

                if (!IsHandleCreated)
                {
                    return;
                }

                var dbExists = File.Exists(resolvedPath);

                BeginInvoke((Action)(() =>
                {
                    _databasePath = resolvedPath;
                    databasePathStatusLabel.Text = "Database: " + _databasePath;

                    if (dbExists)
                    {
                        lastRefreshStatusLabel.Text = "Last refresh: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        lastRefreshStatusLabel.Text = "Waiting for service to create database...";
                    }
                }));
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    _databasePath = Database.GetDefaultDatabasePath();
                    databasePathStatusLabel.Text = "Database: " + _databasePath;
                    lastRefreshStatusLabel.Text = "Database path error: " + ex.Message;
                }));
            }
        }

        private async Task CheckServiceHealthAsync()
        {
            try
            {
                var response = await Task.Run(() => _pipeClient.Ping()).ConfigureAwait(false);

                if (!IsHandleCreated)
                {
                    return;
                }

                if (!response.Success)
                {
                    BeginInvoke((Action)(() =>
                    {
                        lastRefreshStatusLabel.Text =
                            "Warning: PrintX Service is not responding. Some features may be unavailable.";
                    }));
                }
            }
            catch
            {
                // Non-blocking — if the ping fails, the status label already shows a warning
            }
        }

        private async void DashboardRefreshTimer_Tick(object sender, EventArgs e)
        {
            await RefreshDashboardAsync();
        }

        private async Task RefreshDashboardAsync()
        {
            if (_dashboardRefreshInProgress || string.IsNullOrWhiteSpace(_databasePath))
            {
                return;
            }

            if (!File.Exists(_databasePath))
            {
                return;
            }

            _dashboardRefreshInProgress = true;
            try
            {
                var data = await Task.Run(() =>
                {
                    using (var database = CreateDatabase())
                    {
                        return new DashboardViewData
                        {
                            Summary = database.GetDashboardSummary(),
                            RecentJobs = database.GetRecentJobs(10)
                        };
                    }
                }).ConfigureAwait(false);

                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    jobsTodayValueLabel.Text = data.Summary.JobsToday.ToString();
                    pagesTodayValueLabel.Text = data.Summary.PagesToday.ToString();
                    revenueTodayValueLabel.Text = data.Summary.RevenueToday.ToString("0.00");
                    jobsThisMonthValueLabel.Text = data.Summary.JobsThisMonth.ToString();
                    revenueThisMonthValueLabel.Text = data.Summary.RevenueThisMonth.ToString("0.00");
                    serviceRevenueTodayValueLabel.Text = data.Summary.ServiceRevenueToday.ToString("0.00");
                    serviceRevenueThisMonthValueLabel.Text = data.Summary.ServiceRevenueThisMonth.ToString("0.00");
                    recentJobsDataGridView.DataSource = data.RecentJobs;
                    lastRefreshStatusLabel.Text = "Last refresh: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                }));
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    MessageBox.Show(
                        this,
                        "Failed to refresh the dashboard.\r\n\r\n" + ex.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }));
            }
            finally
            {
                _dashboardRefreshInProgress = false;
            }
        }

        private async void PrintLogTabPage_Enter(object sender, EventArgs e)
        {
            if (_printLogInitialized)
            {
                return;
            }

            _printLogInitialized = true;
            await RefreshPrintLogAsync(BuildPrintLogFilterFromControls());
        }

        private async void applyPrintLogFilterButton_Click(object sender, EventArgs e)
        {
            await RefreshPrintLogAsync(BuildPrintLogFilterFromControls());
        }

        private async void clearPrintLogFilterButton_Click(object sender, EventArgs e)
        {
            printLogFromDatePicker.Checked = false;
            printLogToDatePicker.Checked = false;
            printerFilterTextBox.Text = string.Empty;
            printTypeFilterComboBox.SelectedIndex = 0;
            needsReviewOnlyCheckBox.Checked = false;
            await RefreshPrintLogAsync(BuildPrintLogFilterFromControls());
        }

        private PrintJobFilter BuildPrintLogFilterFromControls()
        {
            return new PrintJobFilter
            {
                DateFrom = printLogFromDatePicker.Checked ? (DateTime?)printLogFromDatePicker.Value.Date : null,
                DateTo = printLogToDatePicker.Checked ? (DateTime?)printLogToDatePicker.Value.Date : null,
                PrinterName = string.IsNullOrWhiteSpace(printerFilterTextBox.Text) ? null : printerFilterTextBox.Text.Trim(),
                PrintType = printTypeFilterComboBox.SelectedIndex <= 0 ? null : Convert.ToString(printTypeFilterComboBox.SelectedItem),
                NeedsReviewOnly = needsReviewOnlyCheckBox.Checked
            };
        }

        private async Task RefreshPrintLogAsync(PrintJobFilter filter)
        {
            if (_printLogRefreshInProgress || string.IsNullOrWhiteSpace(_databasePath))
            {
                return;
            }

            if (!File.Exists(_databasePath))
            {
                return;
            }

            _printLogRefreshInProgress = true;
            try
            {
                var rows = await Task.Run(() =>
                {
                    using (var database = CreateDatabase())
                    {
                        return database.ListPrintJobs(filter);
                    }
                }).ConfigureAwait(false);

                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    printLogDataGridView.DataSource = rows;
                    printLogRowCountLabel.Text = string.Format("Showing {0} jobs", rows.Count);
                    lastRefreshStatusLabel.Text = "Last refresh: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                }));
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    MessageBox.Show(
                        this,
                        "Failed to load the print log.\r\n\r\n" + ex.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }));
            }
            finally
            {
                _printLogRefreshInProgress = false;
            }
        }

        private Database CreateDatabase()
        {
            var path = string.IsNullOrWhiteSpace(_databasePath)
                ? Database.GetDefaultDatabasePath()
                : _databasePath;

            return new Database(path);
        }

        private async void ServicesTabPage_Enter(object sender, EventArgs e)
        {
            if (_servicesInitialized)
            {
                return;
            }

            _servicesInitialized = true;
            await RefreshServicesAsync();
        }

        private async void refreshServiceStatusButton_Click(object sender, EventArgs e)
        {
            await RefreshServicesAsync();
        }

        private async void serviceStartButton_Click(object sender, EventArgs e)
        {
            await ExecuteServiceOperationAsync(ServiceOperation.Start);
        }

        private async void serviceStopButton_Click(object sender, EventArgs e)
        {
            await ExecuteServiceOperationAsync(ServiceOperation.Stop);
        }

        private async void serviceRestartButton_Click(object sender, EventArgs e)
        {
            await ExecuteServiceOperationAsync(ServiceOperation.Restart);
        }

        private async Task RefreshServicesAsync()
        {
            if (_servicesRefreshInProgress)
            {
                return;
            }

            _servicesRefreshInProgress = true;
            try
            {
                var data = await Task.Run(() =>
                {
                    var logPath = ResolveServiceLogPath();
                    var installedServiceName = TryResolveInstalledServiceName();
                    var logTail = ReadLogTail(logPath, 20);

                    if (string.IsNullOrWhiteSpace(installedServiceName))
                    {
                        return new ServicesViewData
                        {
                            Installed = false,
                            StatusText = "PrintX Service: Not Installed",
                            InstalledAsText = "Service installed as: PrintXService",
                            LogPath = logPath,
                            LogTail = logTail
                        };
                    }

                    using (var controller = new ServiceController(installedServiceName))
                    {
                        return new ServicesViewData
                        {
                            Installed = true,
                            ServiceName = installedServiceName,
                            StatusText = "PrintX Service: " + controller.Status,
                            InstalledAsText = "Service installed as: PrintXService",
                            LogPath = logPath,
                            LogTail = logTail,
                            CanStart = controller.Status == ServiceControllerStatus.Stopped,
                            CanStop = controller.Status == ServiceControllerStatus.Running,
                            CanRestart = controller.Status == ServiceControllerStatus.Running || controller.Status == ServiceControllerStatus.Stopped
                        };
                    }
                }).ConfigureAwait(false);

                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    _resolvedServiceName = data.ServiceName;
                    serviceStatusValueLabel.Text = data.StatusText;
                    installedServiceNameLabel.Text = data.InstalledAsText;
                    serviceLogPathValueLabel.Text = data.LogPath;
                    serviceLogTextBox.Text = data.LogTail;
                    serviceStartButton.Enabled = data.Installed && data.CanStart;
                    serviceStopButton.Enabled = data.Installed && data.CanStop;
                    serviceRestartButton.Enabled = data.Installed && data.CanRestart;
                    lastRefreshStatusLabel.Text = "Last refresh: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                }));
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    MessageBox.Show(
                        this,
                        "Failed to load the Services tab.\r\n\r\n" + ex.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }));
            }
            finally
            {
                _servicesRefreshInProgress = false;
            }
        }

        private async Task ExecuteServiceOperationAsync(ServiceOperation operation)
        {
            try
            {
                await Task.Run(() =>
                {
                    var serviceName = string.IsNullOrWhiteSpace(_resolvedServiceName)
                        ? TryResolveInstalledServiceName()
                        : _resolvedServiceName;

                    if (string.IsNullOrWhiteSpace(serviceName))
                    {
                        return;
                    }

                    using (var controller = new ServiceController(serviceName))
                    {
                        switch (operation)
                        {
                            case ServiceOperation.Start:
                                controller.Start();
                                controller.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));
                                break;
                            case ServiceOperation.Stop:
                                controller.Stop();
                                controller.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                                break;
                            case ServiceOperation.Restart:
                                if (controller.Status != ServiceControllerStatus.Stopped)
                                {
                                    controller.Stop();
                                    controller.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                                }
                                controller.Start();
                                controller.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));
                                break;
                        }
                    }
                }).ConfigureAwait(false);

                await RefreshServicesAsync();
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    var message = IsPermissionException(ex)
                        ? "This operation requires administrator privileges."
                        : ex.Message;

                    MessageBox.Show(
                        this,
                        message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }));
            }
        }

        private string ResolveServiceLogPath()
        {
            var path = string.IsNullOrWhiteSpace(_databasePath)
                ? Database.GetDefaultDatabasePath()
                : _databasePath;

            var dataDirectory = Path.GetDirectoryName(path);
            var baseDirectory = string.IsNullOrWhiteSpace(dataDirectory)
                ? AppDomain.CurrentDomain.BaseDirectory
                : Directory.GetParent(dataDirectory)?.FullName ?? AppDomain.CurrentDomain.BaseDirectory;

            return Path.Combine(baseDirectory, "logs", "printx-service.log");
        }

        private static string TryResolveInstalledServiceName()
        {
            foreach (var candidate in new[] { "PrintXService", "PrintXSvc" })
            {
                try
                {
                    using (var controller = new ServiceController(candidate))
                    {
                        var unused = controller.Status;
                        return candidate;
                    }
                }
                catch (InvalidOperationException)
                {
                }
            }

            return null;
        }

        private static string ReadLogTail(string logPath, int lineCount)
        {
            try
            {
                if (!File.Exists(logPath))
                {
                    return "Log file not found.";
                }

                var lines = File.ReadAllLines(logPath);
                var startIndex = Math.Max(0, lines.Length - Math.Max(1, lineCount));
                return string.Join(Environment.NewLine, lines, startIndex, lines.Length - startIndex);
            }
            catch (Exception ex)
            {
                return "Failed to read log: " + ex.Message;
            }
        }

        private static bool IsPermissionException(Exception exception)
        {
            if (exception is Win32Exception)
            {
                return true;
            }

            if (exception is InvalidOperationException invalidOperationException && invalidOperationException.InnerException is Win32Exception)
            {
                return true;
            }

            return exception.Message.IndexOf("access", StringComparison.OrdinalIgnoreCase) >= 0 &&
                   exception.Message.IndexOf("denied", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private async void ReportsTabPage_Enter(object sender, EventArgs e)
        {
            if (_reportsInitialized)
            {
                return;
            }

            _reportsInitialized = true;
            await RefreshReportsAsync(reportsFromDatePicker.Value.Date, reportsToDatePicker.Value.Date);
        }

        private async void generateReportButton_Click(object sender, EventArgs e)
        {
            await RefreshReportsAsync(reportsFromDatePicker.Value.Date, reportsToDatePicker.Value.Date);
        }

        private void exportReportButton_Click(object sender, EventArgs e)
        {
            if (_currentReportResult == null || _currentReportResult.ByPrinter == null || _currentReportResult.ByPrinter.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "There is no report data to export.",
                    "PrintX Admin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                dialog.FileName = "printx-report.csv";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (var writer = new StreamWriter(dialog.FileName, false))
                    {
                        writer.WriteLine("Printer Name,Jobs,Pages,Color Jobs,B&W Jobs,Total Revenue");
                        foreach (var row in _currentReportResult.ByPrinter)
                        {
                            writer.WriteLine(string.Format(
                                "\"{0}\",{1},{2},{3},{4},{5:0.00}",
                                (row.PrinterName ?? string.Empty).Replace("\"", "\"\""),
                                row.Jobs,
                                row.Pages,
                                row.ColorJobs,
                                row.BlackAndWhiteJobs,
                                row.TotalRevenue));
                        }
                    }

                    MessageBox.Show(
                        this,
                        "Report exported successfully.",
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        this,
                        "Failed to export the report.\r\n\r\n" + ex.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private async Task RefreshReportsAsync(DateTime from, DateTime to)
        {
            if (_reportRefreshInProgress || string.IsNullOrWhiteSpace(_databasePath))
            {
                return;
            }

            if (!File.Exists(_databasePath))
            {
                return;
            }

            _reportRefreshInProgress = true;
            try
            {
                var report = await Task.Run(() =>
                {
                    using (var database = CreateDatabase())
                    {
                        return database.GetReport(from, to);
                    }
                }).ConfigureAwait(false);

                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    _currentReportResult = report;
                    totalJobsReportValueLabel.Text = report.TotalJobs.ToString();
                    totalPagesReportValueLabel.Text = report.TotalPages.ToString();
                    totalColorJobsReportValueLabel.Text = report.TotalColorJobs.ToString();
                    totalBwJobsReportValueLabel.Text = report.TotalBlackAndWhiteJobs.ToString();
                    totalRevenueReportValueLabel.Text = report.TotalRevenue.ToString("0.00");
                    colorRevenueReportValueLabel.Text = report.RevenueFromColorJobs.ToString("0.00");
                    bwRevenueReportValueLabel.Text = report.RevenueFromBlackAndWhiteJobs.ToString("0.00");
                    reviewJobsReportValueLabel.Text = report.JobsFlaggedForReview.ToString();
                    printerBreakdownDataGridView.DataSource = report.ByPrinter;
                    lastRefreshStatusLabel.Text = "Last refresh: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                }));
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    MessageBox.Show(
                        this,
                        "Failed to generate the report.\r\n\r\n" + ex.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }));
            }
            finally
            {
                _reportRefreshInProgress = false;
            }
        }

        private async void SettingsTabPage_Enter(object sender, EventArgs e)
        {
            if (_settingsInitialized)
            {
                return;
            }

            _settingsInitialized = true;
            await LoadSettingsAsync();
        }

        private async void saveSettingsButton_Click(object sender, EventArgs e)
        {
            await SaveSettingsAsync();
        }

        private async Task LoadSettingsAsync()
        {
            if (_settingsLoadInProgress || string.IsNullOrWhiteSpace(_databasePath))
            {
                return;
            }

            if (!File.Exists(_databasePath))
            {
                return;
            }

            _settingsLoadInProgress = true;
            try
            {
                var settings = await Task.Run(() =>
                {
                    using (var database = CreateDatabase())
                    {
                        return database.GetSettings();
                    }
                }).ConfigureAwait(false);

                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    bwRateNumericUpDown.Value = ClampNumericValue(bwRateNumericUpDown, settings.BwPricePerPage);
                    colorRateNumericUpDown.Value = ClampNumericValue(colorRateNumericUpDown, settings.ColorPricePerPage);
                    shopNameTextBox.Text = settings.ShopName ?? string.Empty;
                    settingsSaveStatusLabel.Text = string.Empty;
                    lastRefreshStatusLabel.Text = "Last refresh: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                }));
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    MessageBox.Show(
                        this,
                        "Failed to load settings.\r\n\r\n" + ex.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }));
            }
            finally
            {
                _settingsLoadInProgress = false;
            }
        }

        private async Task SaveSettingsAsync()
        {
            if (string.IsNullOrWhiteSpace(_databasePath))
            {
                return;
            }

            var settings = new Settings
            {
                Id = 1,
                BwPricePerPage = bwRateNumericUpDown.Value,
                ColorPricePerPage = colorRateNumericUpDown.Value,
                Currency = "INR",
                ShopName = shopNameTextBox.Text.Trim()
            };

            try
            {
                var response = await Task.Run(() => _pipeClient.SaveSettings(settings)).ConfigureAwait(false);

                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    if (response.Success)
                    {
                        settingsSaveStatusLabel.Text = "Settings saved.";
                        lastRefreshStatusLabel.Text = "Last refresh: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        settingsSaveStatusLabel.Text = "Save failed: " + response.Message;
                        MessageBox.Show(
                            this,
                            "Failed to save settings.\r\n\r\n" + response.Message,
                            "PrintX Admin",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }));
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    settingsSaveStatusLabel.Text = "Save failed: " + ex.Message;
                    MessageBox.Show(
                        this,
                        "Failed to save settings.\r\n\r\n" + ex.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }));
            }
        }

        private static decimal ClampNumericValue(NumericUpDown control, decimal value)
        {
            if (value < control.Minimum)
            {
                return control.Minimum;
            }

            if (value > control.Maximum)
            {
                return control.Maximum;
            }

            return value;
        }

        // ─── Catalog Tab ─────────────────────────────────────────

        private async void CatalogTabPage_Enter(object sender, EventArgs e)
        {
            if (_catalogInitialized)
            {
                return;
            }

            _catalogInitialized = true;
            await RefreshCatalogAsync();
        }

        private async void catalogRefreshButton_Click(object sender, EventArgs e)
        {
            await RefreshCatalogAsync();
        }

        private async Task RefreshCatalogAsync()
        {
            if (_catalogRefreshInProgress || string.IsNullOrWhiteSpace(_databasePath))
            {
                return;
            }

            if (!File.Exists(_databasePath))
            {
                return;
            }

            _catalogRefreshInProgress = true;
            try
            {
                var data = await Task.Run(() =>
                {
                    using (var database = CreateDatabase())
                    {
                        return new CatalogViewData
                        {
                            ActiveServices = database.GetCatalogServices(),
                            AllServices = database.GetAllCatalogServices(),
                            RecentEntries = database.GetServiceEntriesForDate(DateTime.Today)
                        };
                    }
                }).ConfigureAwait(false);

                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    catalogManageDataGridView.DataSource = data.AllServices;
                    catalogRecentEntriesDataGridView.DataSource = data.RecentEntries;
                    RebuildQuickBillingButtons(data.ActiveServices);
                    lastRefreshStatusLabel.Text = "Last refresh: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                }));
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    MessageBox.Show(
                        this,
                        "Failed to load the Catalog tab.\r\n\r\n" + ex.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }));
            }
            finally
            {
                _catalogRefreshInProgress = false;
            }
        }

        private void RebuildQuickBillingButtons(List<CatalogService> activeServices)
        {
            catalogServiceButtonsFlowPanel.Controls.Clear();

            foreach (var svc in activeServices)
            {
                var button = new Button
                {
                    Text = string.Format("{0}\n({1:0.00})", svc.ServiceName, svc.DefaultPrice),
                    Width = 130,
                    Height = 60,
                    Tag = svc,
                    Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                    Margin = new Padding(4)
                };
                button.Click += QuickBillingButton_Click;
                catalogServiceButtonsFlowPanel.Controls.Add(button);
            }
        }

        private async void QuickBillingButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null)
            {
                return;
            }

            var service = button.Tag as CatalogService;
            if (service == null)
            {
                return;
            }

            var confirm = MessageBox.Show(
                this,
                string.Format("Record \"{0}\" for {1:0.00}?", service.ServiceName, service.DefaultPrice),
                "Confirm Service",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var entry = new ServiceEntry
                {
                    CatalogServiceId = service.Id,
                    ServiceName = service.ServiceName,
                    AmountCharged = service.DefaultPrice,
                    OperatorId = "OPERATOR",
                    Notes = string.Empty,
                    Timestamp = DateTime.Now
                };

                var response = await Task.Run(() => _pipeClient.RecordServiceEntry(entry)).ConfigureAwait(false);

                if (!response.Success)
                {
                    MessageBox.Show(
                        this,
                        "Failed to record service.\r\n\r\n" + response.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                await RefreshCatalogAsync();
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    MessageBox.Show(
                        this,
                        "Failed to record service.\r\n\r\n" + ex.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }));
            }
        }

        private async void catalogAddButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new CatalogServiceDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultService == null)
                {
                    return;
                }

                dialog.ResultService.IsActive = true;

                try
                {
                    var response = await Task.Run(() => _pipeClient.AddCatalogService(dialog.ResultService)).ConfigureAwait(false);

                    if (!response.Success)
                    {
                        MessageBox.Show(
                            this,
                            "Failed to add service.\r\n\r\n" + response.Message,
                            "PrintX Admin",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    await RefreshCatalogAsync();
                }
                catch (Exception ex)
                {
                    if (!IsHandleCreated)
                    {
                        return;
                    }

                    BeginInvoke((Action)(() =>
                    {
                        MessageBox.Show(
                            this,
                            "Failed to add service.\r\n\r\n" + ex.Message,
                            "PrintX Admin",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }));
                }
            }
        }

        private async void catalogEditButton_Click(object sender, EventArgs e)
        {
            if (catalogManageDataGridView.CurrentRow == null)
            {
                return;
            }

            var existing = catalogManageDataGridView.CurrentRow.DataBoundItem as CatalogService;
            if (existing == null)
            {
                return;
            }

            using (var dialog = new CatalogServiceDialog(existing))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultService == null)
                {
                    return;
                }

                try
                {
                    var response = await Task.Run(() => _pipeClient.UpdateCatalogService(dialog.ResultService)).ConfigureAwait(false);

                    if (!response.Success)
                    {
                        MessageBox.Show(
                            this,
                            "Failed to update service.\r\n\r\n" + response.Message,
                            "PrintX Admin",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    await RefreshCatalogAsync();
                }
                catch (Exception ex)
                {
                    if (!IsHandleCreated)
                    {
                        return;
                    }

                    BeginInvoke((Action)(() =>
                    {
                        MessageBox.Show(
                            this,
                            "Failed to update service.\r\n\r\n" + ex.Message,
                            "PrintX Admin",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }));
                }
            }
        }

        private async void catalogDeleteButton_Click(object sender, EventArgs e)
        {
            if (catalogManageDataGridView.CurrentRow == null)
            {
                return;
            }

            var existing = catalogManageDataGridView.CurrentRow.DataBoundItem as CatalogService;
            if (existing == null)
            {
                return;
            }

            var confirm = MessageBox.Show(
                this,
                string.Format("Deactivate \"{0}\"? It will no longer appear in Quick Billing.", existing.ServiceName),
                "Confirm Deactivate",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var response = await Task.Run(() => _pipeClient.DeleteCatalogService(existing.Id)).ConfigureAwait(false);

                if (!response.Success)
                {
                    MessageBox.Show(
                        this,
                        "Failed to deactivate service.\r\n\r\n" + response.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                await RefreshCatalogAsync();
            }
            catch (Exception ex)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                BeginInvoke((Action)(() =>
                {
                    MessageBox.Show(
                        this,
                        "Failed to deactivate service.\r\n\r\n" + ex.Message,
                        "PrintX Admin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }));
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _dashboardRefreshTimer.Stop();
            _dashboardRefreshTimer.Dispose();
            base.OnFormClosed(e);
        }

        private sealed class DashboardViewData
        {
            public DashboardSummary Summary { get; set; }
            public IReadOnlyList<PrintJob> RecentJobs { get; set; }
        }

        private sealed class CatalogViewData
        {
            public List<CatalogService> ActiveServices { get; set; }
            public List<CatalogService> AllServices { get; set; }
            public List<ServiceEntry> RecentEntries { get; set; }
        }

        private sealed class ServicesViewData
        {
            public bool Installed { get; set; }
            public string ServiceName { get; set; }
            public string StatusText { get; set; }
            public string InstalledAsText { get; set; }
            public string LogPath { get; set; }
            public string LogTail { get; set; }
            public bool CanStart { get; set; }
            public bool CanStop { get; set; }
            public bool CanRestart { get; set; }
        }

        private enum ServiceOperation
        {
            Start,
            Stop,
            Restart
        }
    }
}
