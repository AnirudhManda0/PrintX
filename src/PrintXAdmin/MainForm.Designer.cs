using System.Drawing;
using System.Windows.Forms;

namespace PrintXAdmin
{
    public sealed partial class MainForm
    {
        private TabControl mainTabControl;
        private TabPage dashboardTabPage;
        private TabPage printLogTabPage;
        private TabPage servicesTabPage;
        private TabPage reportsTabPage;
        private TabPage settingsTabPage;
        private StatusStrip mainStatusStrip;
        private ToolStripStatusLabel databasePathStatusLabel;
        private ToolStripStatusLabel lastRefreshStatusLabel;
        private TableLayoutPanel servicesTableLayoutPanel;
        private Label serviceStatusValueLabel;
        private Button serviceStartButton;
        private Button serviceStopButton;
        private Button serviceRestartButton;
        private Label serviceLogPathCaptionLabel;
        private Label serviceLogPathValueLabel;
        private TextBox serviceLogTextBox;
        private Button refreshServiceStatusButton;
        private Label installedServiceNameLabel;
        private TableLayoutPanel reportsTableLayoutPanel;
        private FlowLayoutPanel reportsFilterFlowLayoutPanel;
        private Label reportsFromLabel;
        private DateTimePicker reportsFromDatePicker;
        private Label reportsToLabel;
        private DateTimePicker reportsToDatePicker;
        private Button generateReportButton;
        private Button exportReportButton;
        private TableLayoutPanel reportsSummaryTableLayoutPanel;
        private Label totalJobsReportCaptionLabel;
        private Label totalJobsReportValueLabel;
        private Label totalPagesReportCaptionLabel;
        private Label totalPagesReportValueLabel;
        private Label totalColorJobsReportCaptionLabel;
        private Label totalColorJobsReportValueLabel;
        private Label totalBwJobsReportCaptionLabel;
        private Label totalBwJobsReportValueLabel;
        private Label totalRevenueReportCaptionLabel;
        private Label totalRevenueReportValueLabel;
        private Label colorRevenueReportCaptionLabel;
        private Label colorRevenueReportValueLabel;
        private Label bwRevenueReportCaptionLabel;
        private Label bwRevenueReportValueLabel;
        private Label reviewJobsReportCaptionLabel;
        private Label reviewJobsReportValueLabel;
        private DataGridView printerBreakdownDataGridView;
        private DataGridViewTextBoxColumn reportPrinterNameColumn;
        private DataGridViewTextBoxColumn reportJobsColumn;
        private DataGridViewTextBoxColumn reportPagesColumn;
        private DataGridViewTextBoxColumn reportColorJobsColumn;
        private DataGridViewTextBoxColumn reportBwJobsColumn;
        private DataGridViewTextBoxColumn reportRevenueColumn;
        private TableLayoutPanel settingsTableLayoutPanel;
        private Label bwRateLabel;
        private NumericUpDown bwRateNumericUpDown;
        private Label colorRateLabel;
        private NumericUpDown colorRateNumericUpDown;
        private Label shopNameLabel;
        private TextBox shopNameTextBox;
        private Button saveSettingsButton;
        private Label settingsSaveStatusLabel;
        private TableLayoutPanel dashboardTableLayoutPanel;
        private GroupBox jobsTodayGroupBox;
        private GroupBox pagesTodayGroupBox;
        private GroupBox revenueTodayGroupBox;
        private GroupBox jobsThisMonthGroupBox;
        private GroupBox revenueThisMonthGroupBox;
        private Label jobsTodayValueLabel;
        private Label pagesTodayValueLabel;
        private Label revenueTodayValueLabel;
        private Label jobsThisMonthValueLabel;
        private Label revenueThisMonthValueLabel;
        private GroupBox recentJobsGroupBox;
        private DataGridView recentJobsDataGridView;
        private DataGridViewTextBoxColumn recentTimestampColumn;
        private DataGridViewTextBoxColumn recentPrinterColumn;
        private DataGridViewTextBoxColumn recentDocumentColumn;
        private DataGridViewTextBoxColumn recentPagesColumn;
        private DataGridViewTextBoxColumn recentTypeColumn;
        private DataGridViewTextBoxColumn recentCostColumn;
        private DataGridViewCheckBoxColumn recentNeedsReviewColumn;
        private TableLayoutPanel printLogTableLayoutPanel;
        private FlowLayoutPanel printLogFilterFlowLayoutPanel;
        private Label printLogFromLabel;
        private DateTimePicker printLogFromDatePicker;
        private Label printLogToLabel;
        private DateTimePicker printLogToDatePicker;
        private Label printerFilterLabel;
        private TextBox printerFilterTextBox;
        private Label printTypeFilterLabel;
        private ComboBox printTypeFilterComboBox;
        private CheckBox needsReviewOnlyCheckBox;
        private Button applyPrintLogFilterButton;
        private Button clearPrintLogFilterButton;
        private DataGridView printLogDataGridView;
        private Label printLogRowCountLabel;
        private DataGridViewTextBoxColumn printLogIdColumn;
        private DataGridViewTextBoxColumn printLogTimestampColumn;
        private DataGridViewTextBoxColumn printLogOperatorColumn;
        private DataGridViewTextBoxColumn printLogComputerColumn;
        private DataGridViewTextBoxColumn printLogPrinterColumn;
        private DataGridViewTextBoxColumn printLogDocumentColumn;
        private DataGridViewTextBoxColumn printLogPagesColumn;
        private DataGridViewTextBoxColumn printLogTypeColumn;
        private DataGridViewTextBoxColumn printLogPaperSizeColumn;
        private DataGridViewTextBoxColumn printLogCostColumn;
        private DataGridViewCheckBoxColumn printLogNeedsReviewColumn;
        private DataGridViewTextBoxColumn printLogDetectionLayerColumn;

        private TabPage catalogTabPage;
        private TableLayoutPanel catalogTableLayoutPanel;
        private FlowLayoutPanel catalogServiceButtonsFlowPanel;
        private Label catalogServiceButtonsLabel;
        private GroupBox catalogManageGroupBox;
        private TableLayoutPanel catalogManageTableLayoutPanel;
        private DataGridView catalogManageDataGridView;
        private DataGridViewTextBoxColumn catalogIdColumn;
        private DataGridViewTextBoxColumn catalogNameColumn;
        private DataGridViewTextBoxColumn catalogPriceColumn;
        private DataGridViewCheckBoxColumn catalogActiveColumn;
        private DataGridViewTextBoxColumn catalogNotesColumn;
        private FlowLayoutPanel catalogManageButtonsFlowPanel;
        private Button catalogAddButton;
        private Button catalogEditButton;
        private Button catalogDeleteButton;
        private Button catalogRefreshButton;
        private GroupBox catalogRecentGroupBox;
        private DataGridView catalogRecentEntriesDataGridView;
        private DataGridViewTextBoxColumn catalogEntryTimestampColumn;
        private DataGridViewTextBoxColumn catalogEntryServiceColumn;
        private DataGridViewTextBoxColumn catalogEntryAmountColumn;
        private DataGridViewTextBoxColumn catalogEntryOperatorColumn;
        private DataGridViewTextBoxColumn catalogEntryNotesColumn;
        private Label catalogServiceRevenueTodayLabel;
        private GroupBox serviceRevenueTodayGroupBox;
        private Label serviceRevenueTodayValueLabel;
        private GroupBox serviceRevenueThisMonthGroupBox;
        private Label serviceRevenueThisMonthValueLabel;

        private void InitializeComponent()
        {
            this.mainTabControl = new TabControl();
            this.dashboardTabPage = new TabPage();
            this.printLogTabPage = new TabPage();
            this.servicesTabPage = new TabPage();
            this.reportsTabPage = new TabPage();
            this.settingsTabPage = new TabPage();
            this.catalogTabPage = new TabPage();
            this.catalogTableLayoutPanel = new TableLayoutPanel();
            this.catalogServiceButtonsFlowPanel = new FlowLayoutPanel();
            this.catalogServiceButtonsLabel = new Label();
            this.catalogManageGroupBox = new GroupBox();
            this.catalogManageTableLayoutPanel = new TableLayoutPanel();
            this.catalogManageDataGridView = new DataGridView();
            this.catalogIdColumn = new DataGridViewTextBoxColumn();
            this.catalogNameColumn = new DataGridViewTextBoxColumn();
            this.catalogPriceColumn = new DataGridViewTextBoxColumn();
            this.catalogActiveColumn = new DataGridViewCheckBoxColumn();
            this.catalogNotesColumn = new DataGridViewTextBoxColumn();
            this.catalogManageButtonsFlowPanel = new FlowLayoutPanel();
            this.catalogAddButton = new Button();
            this.catalogEditButton = new Button();
            this.catalogDeleteButton = new Button();
            this.catalogRefreshButton = new Button();
            this.catalogRecentGroupBox = new GroupBox();
            this.catalogRecentEntriesDataGridView = new DataGridView();
            this.catalogEntryTimestampColumn = new DataGridViewTextBoxColumn();
            this.catalogEntryServiceColumn = new DataGridViewTextBoxColumn();
            this.catalogEntryAmountColumn = new DataGridViewTextBoxColumn();
            this.catalogEntryOperatorColumn = new DataGridViewTextBoxColumn();
            this.catalogEntryNotesColumn = new DataGridViewTextBoxColumn();
            this.catalogServiceRevenueTodayLabel = new Label();
            this.serviceRevenueTodayGroupBox = new GroupBox();
            this.serviceRevenueTodayValueLabel = new Label();
            this.serviceRevenueThisMonthGroupBox = new GroupBox();
            this.serviceRevenueThisMonthValueLabel = new Label();
            this.dashboardTableLayoutPanel = new TableLayoutPanel();
            this.jobsTodayGroupBox = new GroupBox();
            this.jobsTodayValueLabel = new Label();
            this.pagesTodayGroupBox = new GroupBox();
            this.pagesTodayValueLabel = new Label();
            this.revenueTodayGroupBox = new GroupBox();
            this.revenueTodayValueLabel = new Label();
            this.jobsThisMonthGroupBox = new GroupBox();
            this.jobsThisMonthValueLabel = new Label();
            this.revenueThisMonthGroupBox = new GroupBox();
            this.revenueThisMonthValueLabel = new Label();
            this.recentJobsGroupBox = new GroupBox();
            this.recentJobsDataGridView = new DataGridView();
            this.recentTimestampColumn = new DataGridViewTextBoxColumn();
            this.recentPrinterColumn = new DataGridViewTextBoxColumn();
            this.recentDocumentColumn = new DataGridViewTextBoxColumn();
            this.recentPagesColumn = new DataGridViewTextBoxColumn();
            this.recentTypeColumn = new DataGridViewTextBoxColumn();
            this.recentCostColumn = new DataGridViewTextBoxColumn();
            this.recentNeedsReviewColumn = new DataGridViewCheckBoxColumn();
            this.printLogTableLayoutPanel = new TableLayoutPanel();
            this.printLogFilterFlowLayoutPanel = new FlowLayoutPanel();
            this.printLogFromLabel = new Label();
            this.printLogFromDatePicker = new DateTimePicker();
            this.printLogToLabel = new Label();
            this.printLogToDatePicker = new DateTimePicker();
            this.printerFilterLabel = new Label();
            this.printerFilterTextBox = new TextBox();
            this.printTypeFilterLabel = new Label();
            this.printTypeFilterComboBox = new ComboBox();
            this.needsReviewOnlyCheckBox = new CheckBox();
            this.applyPrintLogFilterButton = new Button();
            this.clearPrintLogFilterButton = new Button();
            this.printLogDataGridView = new DataGridView();
            this.printLogIdColumn = new DataGridViewTextBoxColumn();
            this.printLogTimestampColumn = new DataGridViewTextBoxColumn();
            this.printLogOperatorColumn = new DataGridViewTextBoxColumn();
            this.printLogComputerColumn = new DataGridViewTextBoxColumn();
            this.printLogPrinterColumn = new DataGridViewTextBoxColumn();
            this.printLogDocumentColumn = new DataGridViewTextBoxColumn();
            this.printLogPagesColumn = new DataGridViewTextBoxColumn();
            this.printLogTypeColumn = new DataGridViewTextBoxColumn();
            this.printLogPaperSizeColumn = new DataGridViewTextBoxColumn();
            this.printLogCostColumn = new DataGridViewTextBoxColumn();
            this.printLogNeedsReviewColumn = new DataGridViewCheckBoxColumn();
            this.printLogDetectionLayerColumn = new DataGridViewTextBoxColumn();
            this.printLogRowCountLabel = new Label();
            this.servicesTableLayoutPanel = new TableLayoutPanel();
            this.serviceStatusValueLabel = new Label();
            this.serviceStartButton = new Button();
            this.serviceStopButton = new Button();
            this.serviceRestartButton = new Button();
            this.serviceLogPathCaptionLabel = new Label();
            this.serviceLogPathValueLabel = new Label();
            this.serviceLogTextBox = new TextBox();
            this.refreshServiceStatusButton = new Button();
            this.installedServiceNameLabel = new Label();
            this.reportsTableLayoutPanel = new TableLayoutPanel();
            this.reportsFilterFlowLayoutPanel = new FlowLayoutPanel();
            this.reportsFromLabel = new Label();
            this.reportsFromDatePicker = new DateTimePicker();
            this.reportsToLabel = new Label();
            this.reportsToDatePicker = new DateTimePicker();
            this.generateReportButton = new Button();
            this.exportReportButton = new Button();
            this.reportsSummaryTableLayoutPanel = new TableLayoutPanel();
            this.totalJobsReportCaptionLabel = new Label();
            this.totalJobsReportValueLabel = new Label();
            this.totalPagesReportCaptionLabel = new Label();
            this.totalPagesReportValueLabel = new Label();
            this.totalColorJobsReportCaptionLabel = new Label();
            this.totalColorJobsReportValueLabel = new Label();
            this.totalBwJobsReportCaptionLabel = new Label();
            this.totalBwJobsReportValueLabel = new Label();
            this.totalRevenueReportCaptionLabel = new Label();
            this.totalRevenueReportValueLabel = new Label();
            this.colorRevenueReportCaptionLabel = new Label();
            this.colorRevenueReportValueLabel = new Label();
            this.bwRevenueReportCaptionLabel = new Label();
            this.bwRevenueReportValueLabel = new Label();
            this.reviewJobsReportCaptionLabel = new Label();
            this.reviewJobsReportValueLabel = new Label();
            this.printerBreakdownDataGridView = new DataGridView();
            this.reportPrinterNameColumn = new DataGridViewTextBoxColumn();
            this.reportJobsColumn = new DataGridViewTextBoxColumn();
            this.reportPagesColumn = new DataGridViewTextBoxColumn();
            this.reportColorJobsColumn = new DataGridViewTextBoxColumn();
            this.reportBwJobsColumn = new DataGridViewTextBoxColumn();
            this.reportRevenueColumn = new DataGridViewTextBoxColumn();
            this.settingsTableLayoutPanel = new TableLayoutPanel();
            this.bwRateLabel = new Label();
            this.bwRateNumericUpDown = new NumericUpDown();
            this.colorRateLabel = new Label();
            this.colorRateNumericUpDown = new NumericUpDown();
            this.shopNameLabel = new Label();
            this.shopNameTextBox = new TextBox();
            this.saveSettingsButton = new Button();
            this.settingsSaveStatusLabel = new Label();
            this.mainStatusStrip = new StatusStrip();
            this.databasePathStatusLabel = new ToolStripStatusLabel();
            this.lastRefreshStatusLabel = new ToolStripStatusLabel();
            this.mainTabControl.SuspendLayout();
            this.dashboardTabPage.SuspendLayout();
            this.printLogTabPage.SuspendLayout();
            this.servicesTabPage.SuspendLayout();
            this.reportsTabPage.SuspendLayout();
            this.settingsTabPage.SuspendLayout();
            this.dashboardTableLayoutPanel.SuspendLayout();
            this.jobsTodayGroupBox.SuspendLayout();
            this.pagesTodayGroupBox.SuspendLayout();
            this.revenueTodayGroupBox.SuspendLayout();
            this.jobsThisMonthGroupBox.SuspendLayout();
            this.revenueThisMonthGroupBox.SuspendLayout();
            this.recentJobsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.recentJobsDataGridView)).BeginInit();
            this.printLogTableLayoutPanel.SuspendLayout();
            this.printLogFilterFlowLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.printLogDataGridView)).BeginInit();
            this.servicesTableLayoutPanel.SuspendLayout();
            this.reportsTableLayoutPanel.SuspendLayout();
            this.reportsFilterFlowLayoutPanel.SuspendLayout();
            this.reportsSummaryTableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.printerBreakdownDataGridView)).BeginInit();
            this.settingsTableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bwRateNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colorRateNumericUpDown)).BeginInit();
            this.mainStatusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainTabControl
            // 
            this.mainTabControl.Controls.Add(this.dashboardTabPage);
            this.mainTabControl.Controls.Add(this.printLogTabPage);
            this.mainTabControl.Controls.Add(this.catalogTabPage);
            this.mainTabControl.Controls.Add(this.servicesTabPage);
            this.mainTabControl.Controls.Add(this.reportsTabPage);
            this.mainTabControl.Controls.Add(this.settingsTabPage);
            this.mainTabControl.Dock = DockStyle.Fill;
            this.mainTabControl.Location = new Point(0, 0);
            this.mainTabControl.Name = "mainTabControl";
            this.mainTabControl.SelectedIndex = 0;
            this.mainTabControl.Size = new Size(1184, 706);
            this.mainTabControl.TabIndex = 0;
            // 
            // dashboardTabPage
            // 
            this.dashboardTabPage.Controls.Add(this.dashboardTableLayoutPanel);
            this.dashboardTabPage.Location = new Point(4, 24);
            this.dashboardTabPage.Name = "dashboardTabPage";
            this.dashboardTabPage.Padding = new Padding(12);
            this.dashboardTabPage.Size = new Size(1176, 678);
            this.dashboardTabPage.TabIndex = 0;
            this.dashboardTabPage.Text = "Dashboard";
            this.dashboardTabPage.UseVisualStyleBackColor = true;
            // 
            // printLogTabPage
            // 
            this.printLogTabPage.Controls.Add(this.printLogTableLayoutPanel);
            this.printLogTabPage.Location = new Point(4, 24);
            this.printLogTabPage.Name = "printLogTabPage";
            this.printLogTabPage.Padding = new Padding(12);
            this.printLogTabPage.Size = new Size(1176, 678);
            this.printLogTabPage.TabIndex = 1;
            this.printLogTabPage.Text = "Print Log";
            this.printLogTabPage.UseVisualStyleBackColor = true;
            this.printLogTabPage.Enter += new System.EventHandler(this.PrintLogTabPage_Enter);
            // 
            // servicesTabPage
            // 
            this.servicesTabPage.Controls.Add(this.servicesTableLayoutPanel);
            this.servicesTabPage.Location = new Point(4, 24);
            this.servicesTabPage.Name = "servicesTabPage";
            this.servicesTabPage.Padding = new Padding(12);
            this.servicesTabPage.Size = new Size(1176, 678);
            this.servicesTabPage.TabIndex = 2;
            this.servicesTabPage.Text = "Services";
            this.servicesTabPage.UseVisualStyleBackColor = true;
            this.servicesTabPage.Enter += new System.EventHandler(this.ServicesTabPage_Enter);
            // 
            // reportsTabPage
            // 
            this.reportsTabPage.Controls.Add(this.reportsTableLayoutPanel);
            this.reportsTabPage.Location = new Point(4, 24);
            this.reportsTabPage.Name = "reportsTabPage";
            this.reportsTabPage.Padding = new Padding(12);
            this.reportsTabPage.Size = new Size(1176, 678);
            this.reportsTabPage.TabIndex = 3;
            this.reportsTabPage.Text = "Reports";
            this.reportsTabPage.UseVisualStyleBackColor = true;
            this.reportsTabPage.Enter += new System.EventHandler(this.ReportsTabPage_Enter);
            // 
            // settingsTabPage
            // 
            this.settingsTabPage.Controls.Add(this.settingsTableLayoutPanel);
            this.settingsTabPage.Location = new Point(4, 24);
            this.settingsTabPage.Name = "settingsTabPage";
            this.settingsTabPage.Padding = new Padding(12);
            this.settingsTabPage.Size = new Size(1176, 678);
            this.settingsTabPage.TabIndex = 4;
            this.settingsTabPage.Text = "Settings";
            this.settingsTabPage.UseVisualStyleBackColor = true;
            this.settingsTabPage.Enter += new System.EventHandler(this.SettingsTabPage_Enter);
            // 
            // catalogTabPage
            // 
            this.catalogTabPage.Controls.Add(this.catalogTableLayoutPanel);
            this.catalogTabPage.Location = new Point(4, 24);
            this.catalogTabPage.Name = "catalogTabPage";
            this.catalogTabPage.Padding = new Padding(12);
            this.catalogTabPage.Size = new Size(1176, 678);
            this.catalogTabPage.TabIndex = 5;
            this.catalogTabPage.Text = "Catalog";
            this.catalogTabPage.UseVisualStyleBackColor = true;
            this.catalogTabPage.Enter += new System.EventHandler(this.CatalogTabPage_Enter);
            // 
            // catalogTableLayoutPanel
            // 
            this.catalogTableLayoutPanel.ColumnCount = 2;
            this.catalogTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            this.catalogTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            this.catalogTableLayoutPanel.Controls.Add(this.catalogServiceButtonsLabel, 0, 0);
            this.catalogTableLayoutPanel.Controls.Add(this.catalogServiceButtonsFlowPanel, 0, 1);
            this.catalogTableLayoutPanel.Controls.Add(this.catalogManageGroupBox, 1, 0);
            this.catalogTableLayoutPanel.Controls.Add(this.catalogRecentGroupBox, 0, 2);
            this.catalogTableLayoutPanel.Dock = DockStyle.Fill;
            this.catalogTableLayoutPanel.Location = new Point(12, 12);
            this.catalogTableLayoutPanel.Name = "catalogTableLayoutPanel";
            this.catalogTableLayoutPanel.RowCount = 3;
            this.catalogTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.catalogTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            this.catalogTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            this.catalogTableLayoutPanel.Size = new Size(1152, 654);
            this.catalogTableLayoutPanel.TabIndex = 0;
            // 
            // catalogServiceButtonsLabel
            // 
            this.catalogServiceButtonsLabel.Anchor = AnchorStyles.Left;
            this.catalogServiceButtonsLabel.AutoSize = true;
            this.catalogServiceButtonsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.catalogServiceButtonsLabel.Text = "Quick Billing";
            // 
            // catalogServiceButtonsFlowPanel
            // 
            this.catalogServiceButtonsFlowPanel.AutoScroll = true;
            this.catalogServiceButtonsFlowPanel.Dock = DockStyle.Fill;
            this.catalogServiceButtonsFlowPanel.Location = new Point(3, 35);
            this.catalogServiceButtonsFlowPanel.Name = "catalogServiceButtonsFlowPanel";
            this.catalogServiceButtonsFlowPanel.Padding = new Padding(4);
            this.catalogServiceButtonsFlowPanel.Size = new Size(454, 241);
            this.catalogServiceButtonsFlowPanel.TabIndex = 1;
            // 
            // catalogManageGroupBox
            // 
            this.catalogTableLayoutPanel.SetRowSpan(this.catalogManageGroupBox, 2);
            this.catalogManageGroupBox.Controls.Add(this.catalogManageTableLayoutPanel);
            this.catalogManageGroupBox.Dock = DockStyle.Fill;
            this.catalogManageGroupBox.Location = new Point(463, 3);
            this.catalogManageGroupBox.Name = "catalogManageGroupBox";
            this.catalogManageGroupBox.Size = new Size(686, 570);
            this.catalogManageGroupBox.TabIndex = 2;
            this.catalogManageGroupBox.TabStop = false;
            this.catalogManageGroupBox.Text = "Manage Services";
            // 
            // catalogManageTableLayoutPanel
            // 
            this.catalogManageTableLayoutPanel.ColumnCount = 1;
            this.catalogManageTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.catalogManageTableLayoutPanel.Controls.Add(this.catalogManageButtonsFlowPanel, 0, 0);
            this.catalogManageTableLayoutPanel.Controls.Add(this.catalogManageDataGridView, 0, 1);
            this.catalogManageTableLayoutPanel.Dock = DockStyle.Fill;
            this.catalogManageTableLayoutPanel.Location = new Point(3, 19);
            this.catalogManageTableLayoutPanel.Name = "catalogManageTableLayoutPanel";
            this.catalogManageTableLayoutPanel.RowCount = 2;
            this.catalogManageTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            this.catalogManageTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.catalogManageTableLayoutPanel.Size = new Size(680, 548);
            this.catalogManageTableLayoutPanel.TabIndex = 0;
            // 
            // catalogManageButtonsFlowPanel
            // 
            this.catalogManageButtonsFlowPanel.Controls.Add(this.catalogAddButton);
            this.catalogManageButtonsFlowPanel.Controls.Add(this.catalogEditButton);
            this.catalogManageButtonsFlowPanel.Controls.Add(this.catalogDeleteButton);
            this.catalogManageButtonsFlowPanel.Controls.Add(this.catalogRefreshButton);
            this.catalogManageButtonsFlowPanel.Dock = DockStyle.Fill;
            this.catalogManageButtonsFlowPanel.Location = new Point(3, 3);
            this.catalogManageButtonsFlowPanel.Name = "catalogManageButtonsFlowPanel";
            this.catalogManageButtonsFlowPanel.Size = new Size(674, 34);
            this.catalogManageButtonsFlowPanel.TabIndex = 0;
            // 
            // catalogAddButton
            // 
            this.catalogAddButton.Location = new Point(3, 3);
            this.catalogAddButton.Name = "catalogAddButton";
            this.catalogAddButton.Size = new Size(90, 28);
            this.catalogAddButton.TabIndex = 0;
            this.catalogAddButton.Text = "Add Service";
            this.catalogAddButton.UseVisualStyleBackColor = true;
            this.catalogAddButton.Click += new System.EventHandler(this.catalogAddButton_Click);
            // 
            // catalogEditButton
            // 
            this.catalogEditButton.Location = new Point(99, 3);
            this.catalogEditButton.Name = "catalogEditButton";
            this.catalogEditButton.Size = new Size(90, 28);
            this.catalogEditButton.TabIndex = 1;
            this.catalogEditButton.Text = "Edit Service";
            this.catalogEditButton.UseVisualStyleBackColor = true;
            this.catalogEditButton.Click += new System.EventHandler(this.catalogEditButton_Click);
            // 
            // catalogDeleteButton
            // 
            this.catalogDeleteButton.Location = new Point(195, 3);
            this.catalogDeleteButton.Name = "catalogDeleteButton";
            this.catalogDeleteButton.Size = new Size(100, 28);
            this.catalogDeleteButton.TabIndex = 2;
            this.catalogDeleteButton.Text = "Deactivate";
            this.catalogDeleteButton.UseVisualStyleBackColor = true;
            this.catalogDeleteButton.Click += new System.EventHandler(this.catalogDeleteButton_Click);
            // 
            // catalogRefreshButton
            // 
            this.catalogRefreshButton.Location = new Point(301, 3);
            this.catalogRefreshButton.Name = "catalogRefreshButton";
            this.catalogRefreshButton.Size = new Size(75, 28);
            this.catalogRefreshButton.TabIndex = 3;
            this.catalogRefreshButton.Text = "Refresh";
            this.catalogRefreshButton.UseVisualStyleBackColor = true;
            this.catalogRefreshButton.Click += new System.EventHandler(this.catalogRefreshButton_Click);
            // 
            // catalogManageDataGridView
            // 
            this.catalogManageDataGridView.AllowUserToAddRows = false;
            this.catalogManageDataGridView.AllowUserToDeleteRows = false;
            this.catalogManageDataGridView.AutoGenerateColumns = false;
            this.catalogManageDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.catalogManageDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.catalogManageDataGridView.Columns.AddRange(new DataGridViewColumn[] {
            this.catalogIdColumn,
            this.catalogNameColumn,
            this.catalogPriceColumn,
            this.catalogActiveColumn,
            this.catalogNotesColumn});
            this.catalogManageDataGridView.Dock = DockStyle.Fill;
            this.catalogManageDataGridView.Location = new Point(3, 43);
            this.catalogManageDataGridView.MultiSelect = false;
            this.catalogManageDataGridView.Name = "catalogManageDataGridView";
            this.catalogManageDataGridView.ReadOnly = true;
            this.catalogManageDataGridView.RowHeadersVisible = false;
            this.catalogManageDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.catalogManageDataGridView.Size = new Size(674, 502);
            this.catalogManageDataGridView.TabIndex = 1;
            // 
            // catalogIdColumn
            // 
            this.catalogIdColumn.DataPropertyName = "Id";
            this.catalogIdColumn.FillWeight = 40F;
            this.catalogIdColumn.HeaderText = "ID";
            this.catalogIdColumn.Name = "catalogIdColumn";
            this.catalogIdColumn.ReadOnly = true;
            // 
            // catalogNameColumn
            // 
            this.catalogNameColumn.DataPropertyName = "ServiceName";
            this.catalogNameColumn.FillWeight = 160F;
            this.catalogNameColumn.HeaderText = "Service Name";
            this.catalogNameColumn.Name = "catalogNameColumn";
            this.catalogNameColumn.ReadOnly = true;
            // 
            // catalogPriceColumn
            // 
            this.catalogPriceColumn.DataPropertyName = "DefaultPrice";
            this.catalogPriceColumn.DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" };
            this.catalogPriceColumn.FillWeight = 80F;
            this.catalogPriceColumn.HeaderText = "Default Price";
            this.catalogPriceColumn.Name = "catalogPriceColumn";
            this.catalogPriceColumn.ReadOnly = true;
            // 
            // catalogActiveColumn
            // 
            this.catalogActiveColumn.DataPropertyName = "IsActive";
            this.catalogActiveColumn.FillWeight = 60F;
            this.catalogActiveColumn.HeaderText = "Active";
            this.catalogActiveColumn.Name = "catalogActiveColumn";
            this.catalogActiveColumn.ReadOnly = true;
            // 
            // catalogNotesColumn
            // 
            this.catalogNotesColumn.DataPropertyName = "Notes";
            this.catalogNotesColumn.FillWeight = 120F;
            this.catalogNotesColumn.HeaderText = "Notes";
            this.catalogNotesColumn.Name = "catalogNotesColumn";
            this.catalogNotesColumn.ReadOnly = true;
            // 
            // catalogRecentGroupBox
            // 
            this.catalogRecentGroupBox.Controls.Add(this.catalogRecentEntriesDataGridView);
            this.catalogRecentGroupBox.Dock = DockStyle.Fill;
            this.catalogRecentGroupBox.Location = new Point(3, 579);
            this.catalogRecentGroupBox.Name = "catalogRecentGroupBox";
            this.catalogRecentGroupBox.Size = new Size(454, 72);
            this.catalogRecentGroupBox.TabIndex = 3;
            this.catalogRecentGroupBox.TabStop = false;
            this.catalogRecentGroupBox.Text = "Recent Service Entries (Today)";
            // 
            // catalogRecentEntriesDataGridView
            // 
            this.catalogRecentEntriesDataGridView.AllowUserToAddRows = false;
            this.catalogRecentEntriesDataGridView.AllowUserToDeleteRows = false;
            this.catalogRecentEntriesDataGridView.AutoGenerateColumns = false;
            this.catalogRecentEntriesDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.catalogRecentEntriesDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.catalogRecentEntriesDataGridView.Columns.AddRange(new DataGridViewColumn[] {
            this.catalogEntryTimestampColumn,
            this.catalogEntryServiceColumn,
            this.catalogEntryAmountColumn,
            this.catalogEntryOperatorColumn,
            this.catalogEntryNotesColumn});
            this.catalogRecentEntriesDataGridView.Dock = DockStyle.Fill;
            this.catalogRecentEntriesDataGridView.Location = new Point(3, 19);
            this.catalogRecentEntriesDataGridView.MultiSelect = false;
            this.catalogRecentEntriesDataGridView.Name = "catalogRecentEntriesDataGridView";
            this.catalogRecentEntriesDataGridView.ReadOnly = true;
            this.catalogRecentEntriesDataGridView.RowHeadersVisible = false;
            this.catalogRecentEntriesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.catalogRecentEntriesDataGridView.Size = new Size(448, 50);
            this.catalogRecentEntriesDataGridView.TabIndex = 0;
            // 
            // catalogEntryTimestampColumn
            // 
            this.catalogEntryTimestampColumn.DataPropertyName = "Timestamp";
            this.catalogEntryTimestampColumn.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" };
            this.catalogEntryTimestampColumn.FillWeight = 120F;
            this.catalogEntryTimestampColumn.HeaderText = "Time";
            this.catalogEntryTimestampColumn.Name = "catalogEntryTimestampColumn";
            this.catalogEntryTimestampColumn.ReadOnly = true;
            // 
            // catalogEntryServiceColumn
            // 
            this.catalogEntryServiceColumn.DataPropertyName = "ServiceName";
            this.catalogEntryServiceColumn.FillWeight = 130F;
            this.catalogEntryServiceColumn.HeaderText = "Service";
            this.catalogEntryServiceColumn.Name = "catalogEntryServiceColumn";
            this.catalogEntryServiceColumn.ReadOnly = true;
            // 
            // catalogEntryAmountColumn
            // 
            this.catalogEntryAmountColumn.DataPropertyName = "AmountCharged";
            this.catalogEntryAmountColumn.DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" };
            this.catalogEntryAmountColumn.FillWeight = 80F;
            this.catalogEntryAmountColumn.HeaderText = "Amount";
            this.catalogEntryAmountColumn.Name = "catalogEntryAmountColumn";
            this.catalogEntryAmountColumn.ReadOnly = true;
            // 
            // catalogEntryOperatorColumn
            // 
            this.catalogEntryOperatorColumn.DataPropertyName = "OperatorId";
            this.catalogEntryOperatorColumn.FillWeight = 80F;
            this.catalogEntryOperatorColumn.HeaderText = "Operator";
            this.catalogEntryOperatorColumn.Name = "catalogEntryOperatorColumn";
            this.catalogEntryOperatorColumn.ReadOnly = true;
            // 
            // catalogEntryNotesColumn
            // 
            this.catalogEntryNotesColumn.DataPropertyName = "Notes";
            this.catalogEntryNotesColumn.FillWeight = 100F;
            this.catalogEntryNotesColumn.HeaderText = "Notes";
            this.catalogEntryNotesColumn.Name = "catalogEntryNotesColumn";
            this.catalogEntryNotesColumn.ReadOnly = true;
            // 
            // dashboardTableLayoutPanel
            // 
            this.dashboardTableLayoutPanel.ColumnCount = 7;
            this.dashboardTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            this.dashboardTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            this.dashboardTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            this.dashboardTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            this.dashboardTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            this.dashboardTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            this.dashboardTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.32F));
            this.dashboardTableLayoutPanel.Controls.Add(this.jobsTodayGroupBox, 0, 0);
            this.dashboardTableLayoutPanel.Controls.Add(this.pagesTodayGroupBox, 1, 0);
            this.dashboardTableLayoutPanel.Controls.Add(this.revenueTodayGroupBox, 2, 0);
            this.dashboardTableLayoutPanel.Controls.Add(this.jobsThisMonthGroupBox, 3, 0);
            this.dashboardTableLayoutPanel.Controls.Add(this.revenueThisMonthGroupBox, 4, 0);
            this.dashboardTableLayoutPanel.Controls.Add(this.serviceRevenueTodayGroupBox, 5, 0);
            this.dashboardTableLayoutPanel.Controls.Add(this.serviceRevenueThisMonthGroupBox, 6, 0);
            this.dashboardTableLayoutPanel.Controls.Add(this.recentJobsGroupBox, 0, 1);
            this.dashboardTableLayoutPanel.Dock = DockStyle.Fill;
            this.dashboardTableLayoutPanel.Location = new Point(12, 12);
            this.dashboardTableLayoutPanel.Name = "dashboardTableLayoutPanel";
            this.dashboardTableLayoutPanel.RowCount = 2;
            this.dashboardTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            this.dashboardTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.dashboardTableLayoutPanel.Size = new Size(1152, 654);
            this.dashboardTableLayoutPanel.TabIndex = 0;
            // 
            // jobsTodayGroupBox
            // 
            this.jobsTodayGroupBox.Controls.Add(this.jobsTodayValueLabel);
            this.jobsTodayGroupBox.Dock = DockStyle.Fill;
            this.jobsTodayGroupBox.Location = new Point(6, 6);
            this.jobsTodayGroupBox.Margin = new Padding(6);
            this.jobsTodayGroupBox.Name = "jobsTodayGroupBox";
            this.jobsTodayGroupBox.Size = new Size(218, 108);
            this.jobsTodayGroupBox.TabIndex = 0;
            this.jobsTodayGroupBox.TabStop = false;
            this.jobsTodayGroupBox.Text = "Total Jobs Today";
            // 
            // jobsTodayValueLabel
            // 
            this.jobsTodayValueLabel.Dock = DockStyle.Fill;
            this.jobsTodayValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.jobsTodayValueLabel.Location = new Point(3, 19);
            this.jobsTodayValueLabel.Name = "jobsTodayValueLabel";
            this.jobsTodayValueLabel.Size = new Size(212, 86);
            this.jobsTodayValueLabel.TabIndex = 0;
            this.jobsTodayValueLabel.Text = "0";
            this.jobsTodayValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pagesTodayGroupBox
            // 
            this.pagesTodayGroupBox.Controls.Add(this.pagesTodayValueLabel);
            this.pagesTodayGroupBox.Dock = DockStyle.Fill;
            this.pagesTodayGroupBox.Location = new Point(236, 6);
            this.pagesTodayGroupBox.Margin = new Padding(6);
            this.pagesTodayGroupBox.Name = "pagesTodayGroupBox";
            this.pagesTodayGroupBox.Size = new Size(218, 108);
            this.pagesTodayGroupBox.TabIndex = 1;
            this.pagesTodayGroupBox.TabStop = false;
            this.pagesTodayGroupBox.Text = "Total Pages Today";
            // 
            // pagesTodayValueLabel
            // 
            this.pagesTodayValueLabel.Dock = DockStyle.Fill;
            this.pagesTodayValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.pagesTodayValueLabel.Location = new Point(3, 19);
            this.pagesTodayValueLabel.Name = "pagesTodayValueLabel";
            this.pagesTodayValueLabel.Size = new Size(212, 86);
            this.pagesTodayValueLabel.TabIndex = 0;
            this.pagesTodayValueLabel.Text = "0";
            this.pagesTodayValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // revenueTodayGroupBox
            // 
            this.revenueTodayGroupBox.Controls.Add(this.revenueTodayValueLabel);
            this.revenueTodayGroupBox.Dock = DockStyle.Fill;
            this.revenueTodayGroupBox.Location = new Point(466, 6);
            this.revenueTodayGroupBox.Margin = new Padding(6);
            this.revenueTodayGroupBox.Name = "revenueTodayGroupBox";
            this.revenueTodayGroupBox.Size = new Size(218, 108);
            this.revenueTodayGroupBox.TabIndex = 2;
            this.revenueTodayGroupBox.TabStop = false;
            this.revenueTodayGroupBox.Text = "Total Revenue Today";
            // 
            // revenueTodayValueLabel
            // 
            this.revenueTodayValueLabel.Dock = DockStyle.Fill;
            this.revenueTodayValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.revenueTodayValueLabel.Location = new Point(3, 19);
            this.revenueTodayValueLabel.Name = "revenueTodayValueLabel";
            this.revenueTodayValueLabel.Size = new Size(212, 86);
            this.revenueTodayValueLabel.TabIndex = 0;
            this.revenueTodayValueLabel.Text = "0.00";
            this.revenueTodayValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // jobsThisMonthGroupBox
            // 
            this.jobsThisMonthGroupBox.Controls.Add(this.jobsThisMonthValueLabel);
            this.jobsThisMonthGroupBox.Dock = DockStyle.Fill;
            this.jobsThisMonthGroupBox.Location = new Point(696, 6);
            this.jobsThisMonthGroupBox.Margin = new Padding(6);
            this.jobsThisMonthGroupBox.Name = "jobsThisMonthGroupBox";
            this.jobsThisMonthGroupBox.Size = new Size(218, 108);
            this.jobsThisMonthGroupBox.TabIndex = 3;
            this.jobsThisMonthGroupBox.TabStop = false;
            this.jobsThisMonthGroupBox.Text = "Total Jobs This Month";
            // 
            // jobsThisMonthValueLabel
            // 
            this.jobsThisMonthValueLabel.Dock = DockStyle.Fill;
            this.jobsThisMonthValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.jobsThisMonthValueLabel.Location = new Point(3, 19);
            this.jobsThisMonthValueLabel.Name = "jobsThisMonthValueLabel";
            this.jobsThisMonthValueLabel.Size = new Size(212, 86);
            this.jobsThisMonthValueLabel.TabIndex = 0;
            this.jobsThisMonthValueLabel.Text = "0";
            this.jobsThisMonthValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // revenueThisMonthGroupBox
            // 
            this.revenueThisMonthGroupBox.Controls.Add(this.revenueThisMonthValueLabel);
            this.revenueThisMonthGroupBox.Dock = DockStyle.Fill;
            this.revenueThisMonthGroupBox.Location = new Point(926, 6);
            this.revenueThisMonthGroupBox.Margin = new Padding(6);
            this.revenueThisMonthGroupBox.Name = "revenueThisMonthGroupBox";
            this.revenueThisMonthGroupBox.Size = new Size(220, 108);
            this.revenueThisMonthGroupBox.TabIndex = 4;
            this.revenueThisMonthGroupBox.TabStop = false;
            this.revenueThisMonthGroupBox.Text = "Total Revenue This Month";
            // 
            // revenueThisMonthValueLabel
            // 
            this.revenueThisMonthValueLabel.Dock = DockStyle.Fill;
            this.revenueThisMonthValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.revenueThisMonthValueLabel.Location = new Point(3, 19);
            this.revenueThisMonthValueLabel.Name = "revenueThisMonthValueLabel";
            this.revenueThisMonthValueLabel.Size = new Size(214, 86);
            this.revenueThisMonthValueLabel.TabIndex = 0;
            this.revenueThisMonthValueLabel.Text = "0.00";
            this.revenueThisMonthValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // serviceRevenueTodayGroupBox
            // 
            this.serviceRevenueTodayGroupBox.Controls.Add(this.serviceRevenueTodayValueLabel);
            this.serviceRevenueTodayGroupBox.Dock = DockStyle.Fill;
            this.serviceRevenueTodayGroupBox.Location = new Point(826, 6);
            this.serviceRevenueTodayGroupBox.Margin = new Padding(6);
            this.serviceRevenueTodayGroupBox.Name = "serviceRevenueTodayGroupBox";
            this.serviceRevenueTodayGroupBox.Size = new Size(148, 108);
            this.serviceRevenueTodayGroupBox.TabIndex = 5;
            this.serviceRevenueTodayGroupBox.TabStop = false;
            this.serviceRevenueTodayGroupBox.Text = "Service Rev Today";
            // 
            // serviceRevenueTodayValueLabel
            // 
            this.serviceRevenueTodayValueLabel.Dock = DockStyle.Fill;
            this.serviceRevenueTodayValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.serviceRevenueTodayValueLabel.Location = new Point(3, 19);
            this.serviceRevenueTodayValueLabel.Name = "serviceRevenueTodayValueLabel";
            this.serviceRevenueTodayValueLabel.Size = new Size(142, 86);
            this.serviceRevenueTodayValueLabel.TabIndex = 0;
            this.serviceRevenueTodayValueLabel.Text = "0.00";
            this.serviceRevenueTodayValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // serviceRevenueThisMonthGroupBox
            // 
            this.serviceRevenueThisMonthGroupBox.Controls.Add(this.serviceRevenueThisMonthValueLabel);
            this.serviceRevenueThisMonthGroupBox.Dock = DockStyle.Fill;
            this.serviceRevenueThisMonthGroupBox.Location = new Point(992, 6);
            this.serviceRevenueThisMonthGroupBox.Margin = new Padding(6);
            this.serviceRevenueThisMonthGroupBox.Name = "serviceRevenueThisMonthGroupBox";
            this.serviceRevenueThisMonthGroupBox.Size = new Size(154, 108);
            this.serviceRevenueThisMonthGroupBox.TabIndex = 6;
            this.serviceRevenueThisMonthGroupBox.TabStop = false;
            this.serviceRevenueThisMonthGroupBox.Text = "Service Rev Month";
            // 
            // serviceRevenueThisMonthValueLabel
            // 
            this.serviceRevenueThisMonthValueLabel.Dock = DockStyle.Fill;
            this.serviceRevenueThisMonthValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.serviceRevenueThisMonthValueLabel.Location = new Point(3, 19);
            this.serviceRevenueThisMonthValueLabel.Name = "serviceRevenueThisMonthValueLabel";
            this.serviceRevenueThisMonthValueLabel.Size = new Size(148, 86);
            this.serviceRevenueThisMonthValueLabel.TabIndex = 0;
            this.serviceRevenueThisMonthValueLabel.Text = "0.00";
            this.serviceRevenueThisMonthValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // recentJobsGroupBox
            // 
            this.dashboardTableLayoutPanel.SetColumnSpan(this.recentJobsGroupBox, 7);
            this.recentJobsGroupBox.Controls.Add(this.recentJobsDataGridView);
            this.recentJobsGroupBox.Dock = DockStyle.Fill;
            this.recentJobsGroupBox.Location = new Point(6, 126);
            this.recentJobsGroupBox.Margin = new Padding(6);
            this.recentJobsGroupBox.Name = "recentJobsGroupBox";
            this.recentJobsGroupBox.Size = new Size(1140, 522);
            this.recentJobsGroupBox.TabIndex = 7;
            this.recentJobsGroupBox.TabStop = false;
            this.recentJobsGroupBox.Text = "Recent Print Jobs";
            // 
            // recentJobsDataGridView
            // 
            this.recentJobsDataGridView.AllowUserToAddRows = false;
            this.recentJobsDataGridView.AllowUserToDeleteRows = false;
            this.recentJobsDataGridView.AutoGenerateColumns = false;
            this.recentJobsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.recentJobsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.recentJobsDataGridView.Columns.AddRange(new DataGridViewColumn[] {
            this.recentTimestampColumn,
            this.recentPrinterColumn,
            this.recentDocumentColumn,
            this.recentPagesColumn,
            this.recentTypeColumn,
            this.recentCostColumn,
            this.recentNeedsReviewColumn});
            this.recentJobsDataGridView.Dock = DockStyle.Fill;
            this.recentJobsDataGridView.Location = new Point(3, 19);
            this.recentJobsDataGridView.MultiSelect = false;
            this.recentJobsDataGridView.Name = "recentJobsDataGridView";
            this.recentJobsDataGridView.ReadOnly = true;
            this.recentJobsDataGridView.RowHeadersVisible = false;
            this.recentJobsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.recentJobsDataGridView.Size = new Size(1134, 500);
            this.recentJobsDataGridView.TabIndex = 0;
            // 
            // recentTimestampColumn
            // 
            this.recentTimestampColumn.DataPropertyName = "Timestamp";
            this.recentTimestampColumn.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" };
            this.recentTimestampColumn.FillWeight = 130F;
            this.recentTimestampColumn.HeaderText = "Timestamp";
            this.recentTimestampColumn.Name = "recentTimestampColumn";
            this.recentTimestampColumn.ReadOnly = true;
            // 
            // recentPrinterColumn
            // 
            this.recentPrinterColumn.DataPropertyName = "PrinterName";
            this.recentPrinterColumn.FillWeight = 130F;
            this.recentPrinterColumn.HeaderText = "Printer";
            this.recentPrinterColumn.Name = "recentPrinterColumn";
            this.recentPrinterColumn.ReadOnly = true;
            // 
            // recentDocumentColumn
            // 
            this.recentDocumentColumn.DataPropertyName = "DocumentName";
            this.recentDocumentColumn.FillWeight = 170F;
            this.recentDocumentColumn.HeaderText = "Document";
            this.recentDocumentColumn.Name = "recentDocumentColumn";
            this.recentDocumentColumn.ReadOnly = true;
            // 
            // recentPagesColumn
            // 
            this.recentPagesColumn.DataPropertyName = "Pages";
            this.recentPagesColumn.FillWeight = 70F;
            this.recentPagesColumn.HeaderText = "Pages";
            this.recentPagesColumn.Name = "recentPagesColumn";
            this.recentPagesColumn.ReadOnly = true;
            // 
            // recentTypeColumn
            // 
            this.recentTypeColumn.DataPropertyName = "PrintType";
            this.recentTypeColumn.FillWeight = 90F;
            this.recentTypeColumn.HeaderText = "Type";
            this.recentTypeColumn.Name = "recentTypeColumn";
            this.recentTypeColumn.ReadOnly = true;
            // 
            // recentCostColumn
            // 
            this.recentCostColumn.DataPropertyName = "TotalCost";
            this.recentCostColumn.DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" };
            this.recentCostColumn.FillWeight = 80F;
            this.recentCostColumn.HeaderText = "Cost";
            this.recentCostColumn.Name = "recentCostColumn";
            this.recentCostColumn.ReadOnly = true;
            // 
            // recentNeedsReviewColumn
            // 
            this.recentNeedsReviewColumn.DataPropertyName = "NeedsReview";
            this.recentNeedsReviewColumn.FillWeight = 80F;
            this.recentNeedsReviewColumn.HeaderText = "Needs Review";
            this.recentNeedsReviewColumn.Name = "recentNeedsReviewColumn";
            this.recentNeedsReviewColumn.ReadOnly = true;
            // 
            // printLogTableLayoutPanel
            // 
            this.printLogTableLayoutPanel.ColumnCount = 1;
            this.printLogTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.printLogTableLayoutPanel.Controls.Add(this.printLogFilterFlowLayoutPanel, 0, 0);
            this.printLogTableLayoutPanel.Controls.Add(this.printLogDataGridView, 0, 1);
            this.printLogTableLayoutPanel.Controls.Add(this.printLogRowCountLabel, 0, 2);
            this.printLogTableLayoutPanel.Dock = DockStyle.Fill;
            this.printLogTableLayoutPanel.Location = new Point(12, 12);
            this.printLogTableLayoutPanel.Name = "printLogTableLayoutPanel";
            this.printLogTableLayoutPanel.RowCount = 3;
            this.printLogTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.printLogTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.printLogTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            this.printLogTableLayoutPanel.Size = new Size(1152, 654);
            this.printLogTableLayoutPanel.TabIndex = 0;
            // 
            // printLogFilterFlowLayoutPanel
            // 
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.printLogFromLabel);
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.printLogFromDatePicker);
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.printLogToLabel);
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.printLogToDatePicker);
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.printerFilterLabel);
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.printerFilterTextBox);
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.printTypeFilterLabel);
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.printTypeFilterComboBox);
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.needsReviewOnlyCheckBox);
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.applyPrintLogFilterButton);
            this.printLogFilterFlowLayoutPanel.Controls.Add(this.clearPrintLogFilterButton);
            this.printLogFilterFlowLayoutPanel.Dock = DockStyle.Fill;
            this.printLogFilterFlowLayoutPanel.Location = new Point(3, 3);
            this.printLogFilterFlowLayoutPanel.Name = "printLogFilterFlowLayoutPanel";
            this.printLogFilterFlowLayoutPanel.Size = new Size(1146, 38);
            this.printLogFilterFlowLayoutPanel.TabIndex = 0;
            this.printLogFilterFlowLayoutPanel.WrapContents = false;
            // 
            // printLogFromLabel
            // 
            this.printLogFromLabel.Anchor = AnchorStyles.Left;
            this.printLogFromLabel.AutoSize = true;
            this.printLogFromLabel.Location = new Point(3, 10);
            this.printLogFromLabel.Margin = new Padding(3, 10, 6, 0);
            this.printLogFromLabel.Name = "printLogFromLabel";
            this.printLogFromLabel.Size = new Size(36, 15);
            this.printLogFromLabel.TabIndex = 0;
            this.printLogFromLabel.Text = "From";
            // 
            // printLogFromDatePicker
            // 
            this.printLogFromDatePicker.Checked = false;
            this.printLogFromDatePicker.Format = DateTimePickerFormat.Short;
            this.printLogFromDatePicker.Location = new Point(48, 6);
            this.printLogFromDatePicker.Name = "printLogFromDatePicker";
            this.printLogFromDatePicker.ShowCheckBox = true;
            this.printLogFromDatePicker.Size = new Size(120, 23);
            this.printLogFromDatePicker.TabIndex = 1;
            // 
            // printLogToLabel
            // 
            this.printLogToLabel.Anchor = AnchorStyles.Left;
            this.printLogToLabel.AutoSize = true;
            this.printLogToLabel.Location = new Point(177, 10);
            this.printLogToLabel.Margin = new Padding(6, 10, 6, 0);
            this.printLogToLabel.Name = "printLogToLabel";
            this.printLogToLabel.Size = new Size(19, 15);
            this.printLogToLabel.TabIndex = 2;
            this.printLogToLabel.Text = "To";
            // 
            // printLogToDatePicker
            // 
            this.printLogToDatePicker.Checked = false;
            this.printLogToDatePicker.Format = DateTimePickerFormat.Short;
            this.printLogToDatePicker.Location = new Point(205, 6);
            this.printLogToDatePicker.Name = "printLogToDatePicker";
            this.printLogToDatePicker.ShowCheckBox = true;
            this.printLogToDatePicker.Size = new Size(120, 23);
            this.printLogToDatePicker.TabIndex = 3;
            // 
            // printerFilterLabel
            // 
            this.printerFilterLabel.Anchor = AnchorStyles.Left;
            this.printerFilterLabel.AutoSize = true;
            this.printerFilterLabel.Location = new Point(334, 10);
            this.printerFilterLabel.Margin = new Padding(6, 10, 6, 0);
            this.printerFilterLabel.Name = "printerFilterLabel";
            this.printerFilterLabel.Size = new Size(43, 15);
            this.printerFilterLabel.TabIndex = 4;
            this.printerFilterLabel.Text = "Printer";
            // 
            // printerFilterTextBox
            // 
            this.printerFilterTextBox.Location = new Point(386, 6);
            this.printerFilterTextBox.Name = "printerFilterTextBox";
            this.printerFilterTextBox.Size = new Size(150, 23);
            this.printerFilterTextBox.TabIndex = 5;
            // 
            // printTypeFilterLabel
            // 
            this.printTypeFilterLabel.Anchor = AnchorStyles.Left;
            this.printTypeFilterLabel.AutoSize = true;
            this.printTypeFilterLabel.Location = new Point(545, 10);
            this.printTypeFilterLabel.Margin = new Padding(6, 10, 6, 0);
            this.printTypeFilterLabel.Name = "printTypeFilterLabel";
            this.printTypeFilterLabel.Size = new Size(31, 15);
            this.printTypeFilterLabel.TabIndex = 6;
            this.printTypeFilterLabel.Text = "Type";
            // 
            // printTypeFilterComboBox
            // 
            this.printTypeFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.printTypeFilterComboBox.FormattingEnabled = true;
            this.printTypeFilterComboBox.Items.AddRange(new object[] {
            "All",
            "color",
            "black_and_white"});
            this.printTypeFilterComboBox.Location = new Point(585, 6);
            this.printTypeFilterComboBox.Name = "printTypeFilterComboBox";
            this.printTypeFilterComboBox.Size = new Size(130, 23);
            this.printTypeFilterComboBox.TabIndex = 7;
            // 
            // needsReviewOnlyCheckBox
            // 
            this.needsReviewOnlyCheckBox.Anchor = AnchorStyles.Left;
            this.needsReviewOnlyCheckBox.AutoSize = true;
            this.needsReviewOnlyCheckBox.Location = new Point(724, 8);
            this.needsReviewOnlyCheckBox.Name = "needsReviewOnlyCheckBox";
            this.needsReviewOnlyCheckBox.Size = new Size(129, 19);
            this.needsReviewOnlyCheckBox.TabIndex = 8;
            this.needsReviewOnlyCheckBox.Text = "Needs Review Only";
            this.needsReviewOnlyCheckBox.UseVisualStyleBackColor = true;
            // 
            // applyPrintLogFilterButton
            // 
            this.applyPrintLogFilterButton.Location = new Point(859, 3);
            this.applyPrintLogFilterButton.Name = "applyPrintLogFilterButton";
            this.applyPrintLogFilterButton.Size = new Size(92, 28);
            this.applyPrintLogFilterButton.TabIndex = 9;
            this.applyPrintLogFilterButton.Text = "Apply Filter";
            this.applyPrintLogFilterButton.UseVisualStyleBackColor = true;
            this.applyPrintLogFilterButton.Click += new System.EventHandler(this.applyPrintLogFilterButton_Click);
            // 
            // clearPrintLogFilterButton
            // 
            this.clearPrintLogFilterButton.Location = new Point(957, 3);
            this.clearPrintLogFilterButton.Name = "clearPrintLogFilterButton";
            this.clearPrintLogFilterButton.Size = new Size(92, 28);
            this.clearPrintLogFilterButton.TabIndex = 10;
            this.clearPrintLogFilterButton.Text = "Clear Filter";
            this.clearPrintLogFilterButton.UseVisualStyleBackColor = true;
            this.clearPrintLogFilterButton.Click += new System.EventHandler(this.clearPrintLogFilterButton_Click);
            // 
            // printLogDataGridView
            // 
            this.printLogDataGridView.AllowUserToAddRows = false;
            this.printLogDataGridView.AllowUserToDeleteRows = false;
            this.printLogDataGridView.AutoGenerateColumns = false;
            this.printLogDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.printLogDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.printLogDataGridView.Columns.AddRange(new DataGridViewColumn[] {
            this.printLogIdColumn,
            this.printLogTimestampColumn,
            this.printLogOperatorColumn,
            this.printLogComputerColumn,
            this.printLogPrinterColumn,
            this.printLogDocumentColumn,
            this.printLogPagesColumn,
            this.printLogTypeColumn,
            this.printLogPaperSizeColumn,
            this.printLogCostColumn,
            this.printLogNeedsReviewColumn,
            this.printLogDetectionLayerColumn});
            this.printLogDataGridView.Dock = DockStyle.Fill;
            this.printLogDataGridView.Location = new Point(3, 47);
            this.printLogDataGridView.MultiSelect = false;
            this.printLogDataGridView.Name = "printLogDataGridView";
            this.printLogDataGridView.ReadOnly = true;
            this.printLogDataGridView.RowHeadersVisible = false;
            this.printLogDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.printLogDataGridView.Size = new Size(1146, 576);
            this.printLogDataGridView.TabIndex = 1;
            // 
            // printLogIdColumn
            // 
            this.printLogIdColumn.DataPropertyName = "Id";
            this.printLogIdColumn.FillWeight = 50F;
            this.printLogIdColumn.HeaderText = "ID";
            this.printLogIdColumn.Name = "printLogIdColumn";
            this.printLogIdColumn.ReadOnly = true;
            // 
            // printLogTimestampColumn
            // 
            this.printLogTimestampColumn.DataPropertyName = "Timestamp";
            this.printLogTimestampColumn.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" };
            this.printLogTimestampColumn.FillWeight = 120F;
            this.printLogTimestampColumn.HeaderText = "Timestamp";
            this.printLogTimestampColumn.Name = "printLogTimestampColumn";
            this.printLogTimestampColumn.ReadOnly = true;
            // 
            // printLogOperatorColumn
            // 
            this.printLogOperatorColumn.DataPropertyName = "OperatorId";
            this.printLogOperatorColumn.FillWeight = 90F;
            this.printLogOperatorColumn.HeaderText = "Operator";
            this.printLogOperatorColumn.Name = "printLogOperatorColumn";
            this.printLogOperatorColumn.ReadOnly = true;
            // 
            // printLogComputerColumn
            // 
            this.printLogComputerColumn.DataPropertyName = "ComputerName";
            this.printLogComputerColumn.FillWeight = 100F;
            this.printLogComputerColumn.HeaderText = "Computer";
            this.printLogComputerColumn.Name = "printLogComputerColumn";
            this.printLogComputerColumn.ReadOnly = true;
            // 
            // printLogPrinterColumn
            // 
            this.printLogPrinterColumn.DataPropertyName = "PrinterName";
            this.printLogPrinterColumn.FillWeight = 120F;
            this.printLogPrinterColumn.HeaderText = "Printer";
            this.printLogPrinterColumn.Name = "printLogPrinterColumn";
            this.printLogPrinterColumn.ReadOnly = true;
            // 
            // printLogDocumentColumn
            // 
            this.printLogDocumentColumn.DataPropertyName = "DocumentName";
            this.printLogDocumentColumn.FillWeight = 140F;
            this.printLogDocumentColumn.HeaderText = "Document";
            this.printLogDocumentColumn.Name = "printLogDocumentColumn";
            this.printLogDocumentColumn.ReadOnly = true;
            // 
            // printLogPagesColumn
            // 
            this.printLogPagesColumn.DataPropertyName = "Pages";
            this.printLogPagesColumn.FillWeight = 60F;
            this.printLogPagesColumn.HeaderText = "Pages";
            this.printLogPagesColumn.Name = "printLogPagesColumn";
            this.printLogPagesColumn.ReadOnly = true;
            // 
            // printLogTypeColumn
            // 
            this.printLogTypeColumn.DataPropertyName = "PrintType";
            this.printLogTypeColumn.FillWeight = 80F;
            this.printLogTypeColumn.HeaderText = "Type";
            this.printLogTypeColumn.Name = "printLogTypeColumn";
            this.printLogTypeColumn.ReadOnly = true;
            // 
            // printLogPaperSizeColumn
            // 
            this.printLogPaperSizeColumn.DataPropertyName = "PaperSize";
            this.printLogPaperSizeColumn.FillWeight = 80F;
            this.printLogPaperSizeColumn.HeaderText = "Paper Size";
            this.printLogPaperSizeColumn.Name = "printLogPaperSizeColumn";
            this.printLogPaperSizeColumn.ReadOnly = true;
            // 
            // printLogCostColumn
            // 
            this.printLogCostColumn.DataPropertyName = "TotalCost";
            this.printLogCostColumn.DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" };
            this.printLogCostColumn.FillWeight = 70F;
            this.printLogCostColumn.HeaderText = "Cost";
            this.printLogCostColumn.Name = "printLogCostColumn";
            this.printLogCostColumn.ReadOnly = true;
            // 
            // printLogNeedsReviewColumn
            // 
            this.printLogNeedsReviewColumn.DataPropertyName = "NeedsReview";
            this.printLogNeedsReviewColumn.FillWeight = 70F;
            this.printLogNeedsReviewColumn.HeaderText = "Needs Review";
            this.printLogNeedsReviewColumn.Name = "printLogNeedsReviewColumn";
            this.printLogNeedsReviewColumn.ReadOnly = true;
            // 
            // printLogDetectionLayerColumn
            // 
            this.printLogDetectionLayerColumn.DataPropertyName = "DetectionLayer";
            this.printLogDetectionLayerColumn.FillWeight = 70F;
            this.printLogDetectionLayerColumn.HeaderText = "Detection Layer";
            this.printLogDetectionLayerColumn.Name = "printLogDetectionLayerColumn";
            this.printLogDetectionLayerColumn.ReadOnly = true;
            // 
            // printLogRowCountLabel
            // 
            this.printLogRowCountLabel.Anchor = AnchorStyles.Left;
            this.printLogRowCountLabel.AutoSize = true;
            this.printLogRowCountLabel.Location = new Point(3, 632);
            this.printLogRowCountLabel.Name = "printLogRowCountLabel";
            this.printLogRowCountLabel.Size = new Size(95, 15);
            this.printLogRowCountLabel.TabIndex = 2;
            this.printLogRowCountLabel.Text = "Showing 0 jobs";
            // 
            // servicesTableLayoutPanel
            // 
            this.servicesTableLayoutPanel.ColumnCount = 4;
            this.servicesTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.servicesTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.servicesTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.servicesTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.servicesTableLayoutPanel.Controls.Add(this.serviceStatusValueLabel, 0, 0);
            this.servicesTableLayoutPanel.Controls.Add(this.installedServiceNameLabel, 1, 0);
            this.servicesTableLayoutPanel.Controls.Add(this.refreshServiceStatusButton, 3, 0);
            this.servicesTableLayoutPanel.Controls.Add(this.serviceStartButton, 0, 1);
            this.servicesTableLayoutPanel.Controls.Add(this.serviceStopButton, 1, 1);
            this.servicesTableLayoutPanel.Controls.Add(this.serviceRestartButton, 2, 1);
            this.servicesTableLayoutPanel.Controls.Add(this.serviceLogPathCaptionLabel, 0, 2);
            this.servicesTableLayoutPanel.Controls.Add(this.serviceLogPathValueLabel, 1, 2);
            this.servicesTableLayoutPanel.Controls.Add(this.serviceLogTextBox, 0, 3);
            this.servicesTableLayoutPanel.Dock = DockStyle.Fill;
            this.servicesTableLayoutPanel.Location = new Point(12, 12);
            this.servicesTableLayoutPanel.Name = "servicesTableLayoutPanel";
            this.servicesTableLayoutPanel.RowCount = 4;
            this.servicesTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            this.servicesTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.servicesTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.servicesTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.servicesTableLayoutPanel.Size = new Size(1152, 654);
            this.servicesTableLayoutPanel.TabIndex = 0;
            // 
            // serviceStatusValueLabel
            // 
            this.serviceStatusValueLabel.Anchor = AnchorStyles.Left;
            this.serviceStatusValueLabel.AutoSize = true;
            this.serviceStatusValueLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.serviceStatusValueLabel.Location = new Point(3, 10);
            this.serviceStatusValueLabel.Name = "serviceStatusValueLabel";
            this.serviceStatusValueLabel.Size = new Size(136, 19);
            this.serviceStatusValueLabel.TabIndex = 0;
            this.serviceStatusValueLabel.Text = "PrintX Service: n/a";
            // 
            // installedServiceNameLabel
            // 
            this.installedServiceNameLabel.Anchor = AnchorStyles.Left;
            this.installedServiceNameLabel.AutoSize = true;
            this.servicesTableLayoutPanel.SetColumnSpan(this.installedServiceNameLabel, 2);
            this.installedServiceNameLabel.Location = new Point(291, 12);
            this.installedServiceNameLabel.Name = "installedServiceNameLabel";
            this.installedServiceNameLabel.Size = new Size(161, 15);
            this.installedServiceNameLabel.TabIndex = 1;
            this.installedServiceNameLabel.Text = "Service installed as: PrintXService";
            // 
            // refreshServiceStatusButton
            // 
            this.refreshServiceStatusButton.Anchor = AnchorStyles.Right;
            this.refreshServiceStatusButton.Location = new Point(1065, 6);
            this.refreshServiceStatusButton.Name = "refreshServiceStatusButton";
            this.refreshServiceStatusButton.Size = new Size(84, 28);
            this.refreshServiceStatusButton.TabIndex = 2;
            this.refreshServiceStatusButton.Text = "Refresh";
            this.refreshServiceStatusButton.UseVisualStyleBackColor = true;
            this.refreshServiceStatusButton.Click += new System.EventHandler(this.refreshServiceStatusButton_Click);
            // 
            // serviceStartButton
            // 
            this.serviceStartButton.Location = new Point(3, 43);
            this.serviceStartButton.Name = "serviceStartButton";
            this.serviceStartButton.Size = new Size(100, 28);
            this.serviceStartButton.TabIndex = 3;
            this.serviceStartButton.Text = "Start Service";
            this.serviceStartButton.UseVisualStyleBackColor = true;
            this.serviceStartButton.Click += new System.EventHandler(this.serviceStartButton_Click);
            // 
            // serviceStopButton
            // 
            this.serviceStopButton.Location = new Point(291, 43);
            this.serviceStopButton.Name = "serviceStopButton";
            this.serviceStopButton.Size = new Size(100, 28);
            this.serviceStopButton.TabIndex = 4;
            this.serviceStopButton.Text = "Stop Service";
            this.serviceStopButton.UseVisualStyleBackColor = true;
            this.serviceStopButton.Click += new System.EventHandler(this.serviceStopButton_Click);
            // 
            // serviceRestartButton
            // 
            this.serviceRestartButton.Location = new Point(579, 43);
            this.serviceRestartButton.Name = "serviceRestartButton";
            this.serviceRestartButton.Size = new Size(112, 28);
            this.serviceRestartButton.TabIndex = 5;
            this.serviceRestartButton.Text = "Restart Service";
            this.serviceRestartButton.UseVisualStyleBackColor = true;
            this.serviceRestartButton.Click += new System.EventHandler(this.serviceRestartButton_Click);
            // 
            // serviceLogPathCaptionLabel
            // 
            this.serviceLogPathCaptionLabel.Anchor = AnchorStyles.Left;
            this.serviceLogPathCaptionLabel.AutoSize = true;
            this.serviceLogPathCaptionLabel.Location = new Point(3, 91);
            this.serviceLogPathCaptionLabel.Name = "serviceLogPathCaptionLabel";
            this.serviceLogPathCaptionLabel.Size = new Size(85, 15);
            this.serviceLogPathCaptionLabel.TabIndex = 6;
            this.serviceLogPathCaptionLabel.Text = "Service log file:";
            // 
            // serviceLogPathValueLabel
            // 
            this.serviceLogPathValueLabel.Anchor = AnchorStyles.Left;
            this.serviceLogPathValueLabel.AutoEllipsis = true;
            this.serviceLogPathValueLabel.AutoSize = true;
            this.servicesTableLayoutPanel.SetColumnSpan(this.serviceLogPathValueLabel, 3);
            this.serviceLogPathValueLabel.Location = new Point(291, 91);
            this.serviceLogPathValueLabel.Name = "serviceLogPathValueLabel";
            this.serviceLogPathValueLabel.Size = new Size(11, 15);
            this.serviceLogPathValueLabel.TabIndex = 7;
            this.serviceLogPathValueLabel.Text = "-";
            // 
            // serviceLogTextBox
            // 
            this.servicesTableLayoutPanel.SetColumnSpan(this.serviceLogTextBox, 4);
            this.serviceLogTextBox.Dock = DockStyle.Fill;
            this.serviceLogTextBox.Location = new Point(3, 117);
            this.serviceLogTextBox.Multiline = true;
            this.serviceLogTextBox.Name = "serviceLogTextBox";
            this.serviceLogTextBox.ReadOnly = true;
            this.serviceLogTextBox.ScrollBars = ScrollBars.Vertical;
            this.serviceLogTextBox.Size = new Size(1146, 534);
            this.serviceLogTextBox.TabIndex = 8;
            this.serviceLogTextBox.Text = "Service log output will appear here.";
            // 
            // reportsTableLayoutPanel
            // 
            this.reportsTableLayoutPanel.ColumnCount = 1;
            this.reportsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.reportsTableLayoutPanel.Controls.Add(this.reportsFilterFlowLayoutPanel, 0, 0);
            this.reportsTableLayoutPanel.Controls.Add(this.reportsSummaryTableLayoutPanel, 0, 1);
            this.reportsTableLayoutPanel.Controls.Add(this.printerBreakdownDataGridView, 0, 2);
            this.reportsTableLayoutPanel.Dock = DockStyle.Fill;
            this.reportsTableLayoutPanel.Location = new Point(12, 12);
            this.reportsTableLayoutPanel.Name = "reportsTableLayoutPanel";
            this.reportsTableLayoutPanel.RowCount = 3;
            this.reportsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.reportsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            this.reportsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.reportsTableLayoutPanel.Size = new Size(1152, 654);
            this.reportsTableLayoutPanel.TabIndex = 0;
            // 
            // reportsFilterFlowLayoutPanel
            // 
            this.reportsFilterFlowLayoutPanel.Controls.Add(this.reportsFromLabel);
            this.reportsFilterFlowLayoutPanel.Controls.Add(this.reportsFromDatePicker);
            this.reportsFilterFlowLayoutPanel.Controls.Add(this.reportsToLabel);
            this.reportsFilterFlowLayoutPanel.Controls.Add(this.reportsToDatePicker);
            this.reportsFilterFlowLayoutPanel.Controls.Add(this.generateReportButton);
            this.reportsFilterFlowLayoutPanel.Controls.Add(this.exportReportButton);
            this.reportsFilterFlowLayoutPanel.Dock = DockStyle.Fill;
            this.reportsFilterFlowLayoutPanel.Location = new Point(3, 3);
            this.reportsFilterFlowLayoutPanel.Name = "reportsFilterFlowLayoutPanel";
            this.reportsFilterFlowLayoutPanel.Size = new Size(1146, 36);
            this.reportsFilterFlowLayoutPanel.TabIndex = 0;
            this.reportsFilterFlowLayoutPanel.WrapContents = false;
            // 
            // reportsFromLabel
            // 
            this.reportsFromLabel.Anchor = AnchorStyles.Left;
            this.reportsFromLabel.AutoSize = true;
            this.reportsFromLabel.Location = new Point(3, 10);
            this.reportsFromLabel.Margin = new Padding(3, 10, 6, 0);
            this.reportsFromLabel.Name = "reportsFromLabel";
            this.reportsFromLabel.Size = new Size(36, 15);
            this.reportsFromLabel.TabIndex = 0;
            this.reportsFromLabel.Text = "From";
            // 
            // reportsFromDatePicker
            // 
            this.reportsFromDatePicker.Format = DateTimePickerFormat.Short;
            this.reportsFromDatePicker.Location = new Point(48, 6);
            this.reportsFromDatePicker.Name = "reportsFromDatePicker";
            this.reportsFromDatePicker.Size = new Size(120, 23);
            this.reportsFromDatePicker.TabIndex = 1;
            // 
            // reportsToLabel
            // 
            this.reportsToLabel.Anchor = AnchorStyles.Left;
            this.reportsToLabel.AutoSize = true;
            this.reportsToLabel.Location = new Point(177, 10);
            this.reportsToLabel.Margin = new Padding(6, 10, 6, 0);
            this.reportsToLabel.Name = "reportsToLabel";
            this.reportsToLabel.Size = new Size(19, 15);
            this.reportsToLabel.TabIndex = 2;
            this.reportsToLabel.Text = "To";
            // 
            // reportsToDatePicker
            // 
            this.reportsToDatePicker.Format = DateTimePickerFormat.Short;
            this.reportsToDatePicker.Location = new Point(205, 6);
            this.reportsToDatePicker.Name = "reportsToDatePicker";
            this.reportsToDatePicker.Size = new Size(120, 23);
            this.reportsToDatePicker.TabIndex = 3;
            // 
            // generateReportButton
            // 
            this.generateReportButton.Location = new Point(334, 3);
            this.generateReportButton.Name = "generateReportButton";
            this.generateReportButton.Size = new Size(114, 28);
            this.generateReportButton.TabIndex = 4;
            this.generateReportButton.Text = "Generate Report";
            this.generateReportButton.UseVisualStyleBackColor = true;
            this.generateReportButton.Click += new System.EventHandler(this.generateReportButton_Click);
            // 
            // exportReportButton
            // 
            this.exportReportButton.Location = new Point(454, 3);
            this.exportReportButton.Name = "exportReportButton";
            this.exportReportButton.Size = new Size(96, 28);
            this.exportReportButton.TabIndex = 5;
            this.exportReportButton.Text = "Export to CSV";
            this.exportReportButton.UseVisualStyleBackColor = true;
            this.exportReportButton.Click += new System.EventHandler(this.exportReportButton_Click);
            // 
            // reportsSummaryTableLayoutPanel
            // 
            this.reportsSummaryTableLayoutPanel.ColumnCount = 4;
            this.reportsSummaryTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.reportsSummaryTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.reportsSummaryTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.reportsSummaryTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.totalJobsReportCaptionLabel, 0, 0);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.totalJobsReportValueLabel, 1, 0);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.totalPagesReportCaptionLabel, 2, 0);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.totalPagesReportValueLabel, 3, 0);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.totalColorJobsReportCaptionLabel, 0, 1);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.totalColorJobsReportValueLabel, 1, 1);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.totalBwJobsReportCaptionLabel, 2, 1);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.totalBwJobsReportValueLabel, 3, 1);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.totalRevenueReportCaptionLabel, 0, 2);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.totalRevenueReportValueLabel, 1, 2);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.colorRevenueReportCaptionLabel, 2, 2);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.colorRevenueReportValueLabel, 3, 2);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.bwRevenueReportCaptionLabel, 0, 3);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.bwRevenueReportValueLabel, 1, 3);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.reviewJobsReportCaptionLabel, 2, 3);
            this.reportsSummaryTableLayoutPanel.Controls.Add(this.reviewJobsReportValueLabel, 3, 3);
            this.reportsSummaryTableLayoutPanel.Dock = DockStyle.Fill;
            this.reportsSummaryTableLayoutPanel.Location = new Point(3, 45);
            this.reportsSummaryTableLayoutPanel.Name = "reportsSummaryTableLayoutPanel";
            this.reportsSummaryTableLayoutPanel.RowCount = 4;
            this.reportsSummaryTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            this.reportsSummaryTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            this.reportsSummaryTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            this.reportsSummaryTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            this.reportsSummaryTableLayoutPanel.Size = new Size(1146, 114);
            this.reportsSummaryTableLayoutPanel.TabIndex = 1;
            // 
            // totalJobsReportCaptionLabel
            // 
            this.totalJobsReportCaptionLabel.Anchor = AnchorStyles.Left;
            this.totalJobsReportCaptionLabel.AutoSize = true;
            this.totalJobsReportCaptionLabel.Text = "Total jobs in range";
            // 
            // totalJobsReportValueLabel
            // 
            this.totalJobsReportValueLabel.Anchor = AnchorStyles.Left;
            this.totalJobsReportValueLabel.AutoSize = true;
            this.totalJobsReportValueLabel.Text = "0";
            // 
            // totalPagesReportCaptionLabel
            // 
            this.totalPagesReportCaptionLabel.Anchor = AnchorStyles.Left;
            this.totalPagesReportCaptionLabel.AutoSize = true;
            this.totalPagesReportCaptionLabel.Text = "Total pages in range";
            // 
            // totalPagesReportValueLabel
            // 
            this.totalPagesReportValueLabel.Anchor = AnchorStyles.Left;
            this.totalPagesReportValueLabel.AutoSize = true;
            this.totalPagesReportValueLabel.Text = "0";
            // 
            // totalColorJobsReportCaptionLabel
            // 
            this.totalColorJobsReportCaptionLabel.Anchor = AnchorStyles.Left;
            this.totalColorJobsReportCaptionLabel.AutoSize = true;
            this.totalColorJobsReportCaptionLabel.Text = "Total color jobs";
            // 
            // totalColorJobsReportValueLabel
            // 
            this.totalColorJobsReportValueLabel.Anchor = AnchorStyles.Left;
            this.totalColorJobsReportValueLabel.AutoSize = true;
            this.totalColorJobsReportValueLabel.Text = "0";
            // 
            // totalBwJobsReportCaptionLabel
            // 
            this.totalBwJobsReportCaptionLabel.Anchor = AnchorStyles.Left;
            this.totalBwJobsReportCaptionLabel.AutoSize = true;
            this.totalBwJobsReportCaptionLabel.Text = "Total black and white jobs";
            // 
            // totalBwJobsReportValueLabel
            // 
            this.totalBwJobsReportValueLabel.Anchor = AnchorStyles.Left;
            this.totalBwJobsReportValueLabel.AutoSize = true;
            this.totalBwJobsReportValueLabel.Text = "0";
            // 
            // totalRevenueReportCaptionLabel
            // 
            this.totalRevenueReportCaptionLabel.Anchor = AnchorStyles.Left;
            this.totalRevenueReportCaptionLabel.AutoSize = true;
            this.totalRevenueReportCaptionLabel.Text = "Total revenue";
            // 
            // totalRevenueReportValueLabel
            // 
            this.totalRevenueReportValueLabel.Anchor = AnchorStyles.Left;
            this.totalRevenueReportValueLabel.AutoSize = true;
            this.totalRevenueReportValueLabel.Text = "0.00";
            // 
            // colorRevenueReportCaptionLabel
            // 
            this.colorRevenueReportCaptionLabel.Anchor = AnchorStyles.Left;
            this.colorRevenueReportCaptionLabel.AutoSize = true;
            this.colorRevenueReportCaptionLabel.Text = "Revenue from color jobs";
            // 
            // colorRevenueReportValueLabel
            // 
            this.colorRevenueReportValueLabel.Anchor = AnchorStyles.Left;
            this.colorRevenueReportValueLabel.AutoSize = true;
            this.colorRevenueReportValueLabel.Text = "0.00";
            // 
            // bwRevenueReportCaptionLabel
            // 
            this.bwRevenueReportCaptionLabel.Anchor = AnchorStyles.Left;
            this.bwRevenueReportCaptionLabel.AutoSize = true;
            this.bwRevenueReportCaptionLabel.Text = "Revenue from B&W jobs";
            // 
            // bwRevenueReportValueLabel
            // 
            this.bwRevenueReportValueLabel.Anchor = AnchorStyles.Left;
            this.bwRevenueReportValueLabel.AutoSize = true;
            this.bwRevenueReportValueLabel.Text = "0.00";
            // 
            // reviewJobsReportCaptionLabel
            // 
            this.reviewJobsReportCaptionLabel.Anchor = AnchorStyles.Left;
            this.reviewJobsReportCaptionLabel.AutoSize = true;
            this.reviewJobsReportCaptionLabel.Text = "Jobs flagged for review";
            // 
            // reviewJobsReportValueLabel
            // 
            this.reviewJobsReportValueLabel.Anchor = AnchorStyles.Left;
            this.reviewJobsReportValueLabel.AutoSize = true;
            this.reviewJobsReportValueLabel.Text = "0";
            // 
            // printerBreakdownDataGridView
            // 
            this.printerBreakdownDataGridView.AllowUserToAddRows = false;
            this.printerBreakdownDataGridView.AllowUserToDeleteRows = false;
            this.printerBreakdownDataGridView.AutoGenerateColumns = false;
            this.printerBreakdownDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.printerBreakdownDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.printerBreakdownDataGridView.Columns.AddRange(new DataGridViewColumn[] {
            this.reportPrinterNameColumn,
            this.reportJobsColumn,
            this.reportPagesColumn,
            this.reportColorJobsColumn,
            this.reportBwJobsColumn,
            this.reportRevenueColumn});
            this.printerBreakdownDataGridView.Dock = DockStyle.Fill;
            this.printerBreakdownDataGridView.Location = new Point(3, 165);
            this.printerBreakdownDataGridView.MultiSelect = false;
            this.printerBreakdownDataGridView.Name = "printerBreakdownDataGridView";
            this.printerBreakdownDataGridView.ReadOnly = true;
            this.printerBreakdownDataGridView.RowHeadersVisible = false;
            this.printerBreakdownDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.printerBreakdownDataGridView.Size = new Size(1146, 486);
            this.printerBreakdownDataGridView.TabIndex = 2;
            // 
            // reportPrinterNameColumn
            // 
            this.reportPrinterNameColumn.DataPropertyName = "PrinterName";
            this.reportPrinterNameColumn.FillWeight = 160F;
            this.reportPrinterNameColumn.HeaderText = "Printer Name";
            this.reportPrinterNameColumn.Name = "reportPrinterNameColumn";
            this.reportPrinterNameColumn.ReadOnly = true;
            // 
            // reportJobsColumn
            // 
            this.reportJobsColumn.DataPropertyName = "Jobs";
            this.reportJobsColumn.FillWeight = 60F;
            this.reportJobsColumn.HeaderText = "Jobs";
            this.reportJobsColumn.Name = "reportJobsColumn";
            this.reportJobsColumn.ReadOnly = true;
            // 
            // reportPagesColumn
            // 
            this.reportPagesColumn.DataPropertyName = "Pages";
            this.reportPagesColumn.FillWeight = 60F;
            this.reportPagesColumn.HeaderText = "Pages";
            this.reportPagesColumn.Name = "reportPagesColumn";
            this.reportPagesColumn.ReadOnly = true;
            // 
            // reportColorJobsColumn
            // 
            this.reportColorJobsColumn.DataPropertyName = "ColorJobs";
            this.reportColorJobsColumn.FillWeight = 80F;
            this.reportColorJobsColumn.HeaderText = "Color Jobs";
            this.reportColorJobsColumn.Name = "reportColorJobsColumn";
            this.reportColorJobsColumn.ReadOnly = true;
            // 
            // reportBwJobsColumn
            // 
            this.reportBwJobsColumn.DataPropertyName = "BlackAndWhiteJobs";
            this.reportBwJobsColumn.FillWeight = 90F;
            this.reportBwJobsColumn.HeaderText = "B&W Jobs";
            this.reportBwJobsColumn.Name = "reportBwJobsColumn";
            this.reportBwJobsColumn.ReadOnly = true;
            // 
            // reportRevenueColumn
            // 
            this.reportRevenueColumn.DataPropertyName = "TotalRevenue";
            this.reportRevenueColumn.DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" };
            this.reportRevenueColumn.FillWeight = 90F;
            this.reportRevenueColumn.HeaderText = "Total Revenue";
            this.reportRevenueColumn.Name = "reportRevenueColumn";
            this.reportRevenueColumn.ReadOnly = true;
            // 
            // settingsTableLayoutPanel
            // 
            this.settingsTableLayoutPanel.ColumnCount = 2;
            this.settingsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            this.settingsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.settingsTableLayoutPanel.Controls.Add(this.bwRateLabel, 0, 0);
            this.settingsTableLayoutPanel.Controls.Add(this.bwRateNumericUpDown, 1, 0);
            this.settingsTableLayoutPanel.Controls.Add(this.colorRateLabel, 0, 1);
            this.settingsTableLayoutPanel.Controls.Add(this.colorRateNumericUpDown, 1, 1);
            this.settingsTableLayoutPanel.Controls.Add(this.shopNameLabel, 0, 2);
            this.settingsTableLayoutPanel.Controls.Add(this.shopNameTextBox, 1, 2);
            this.settingsTableLayoutPanel.Controls.Add(this.saveSettingsButton, 1, 3);
            this.settingsTableLayoutPanel.Controls.Add(this.settingsSaveStatusLabel, 1, 4);
            this.settingsTableLayoutPanel.Dock = DockStyle.Top;
            this.settingsTableLayoutPanel.Location = new Point(12, 12);
            this.settingsTableLayoutPanel.Name = "settingsTableLayoutPanel";
            this.settingsTableLayoutPanel.RowCount = 5;
            this.settingsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.settingsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.settingsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.settingsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.settingsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.settingsTableLayoutPanel.Size = new Size(1152, 186);
            this.settingsTableLayoutPanel.TabIndex = 0;
            // 
            // bwRateLabel
            // 
            this.bwRateLabel.Anchor = AnchorStyles.Left;
            this.bwRateLabel.AutoSize = true;
            this.bwRateLabel.Location = new Point(3, 11);
            this.bwRateLabel.Name = "bwRateLabel";
            this.bwRateLabel.Size = new Size(151, 15);
            this.bwRateLabel.TabIndex = 0;
            this.bwRateLabel.Text = "Black and white rate / page";
            // 
            // bwRateNumericUpDown
            // 
            this.bwRateNumericUpDown.DecimalPlaces = 2;
            this.bwRateNumericUpDown.Location = new Point(223, 7);
            this.bwRateNumericUpDown.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            131072});
            this.bwRateNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.bwRateNumericUpDown.Name = "bwRateNumericUpDown";
            this.bwRateNumericUpDown.Size = new Size(140, 23);
            this.bwRateNumericUpDown.TabIndex = 1;
            this.bwRateNumericUpDown.Value = new decimal(new int[] {
            200,
            0,
            0,
            131072});
            // 
            // colorRateLabel
            // 
            this.colorRateLabel.Anchor = AnchorStyles.Left;
            this.colorRateLabel.AutoSize = true;
            this.colorRateLabel.Location = new Point(3, 49);
            this.colorRateLabel.Name = "colorRateLabel";
            this.colorRateLabel.Size = new Size(106, 15);
            this.colorRateLabel.TabIndex = 2;
            this.colorRateLabel.Text = "Color rate / page";
            // 
            // colorRateNumericUpDown
            // 
            this.colorRateNumericUpDown.DecimalPlaces = 2;
            this.colorRateNumericUpDown.Location = new Point(223, 45);
            this.colorRateNumericUpDown.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            131072});
            this.colorRateNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.colorRateNumericUpDown.Name = "colorRateNumericUpDown";
            this.colorRateNumericUpDown.Size = new Size(140, 23);
            this.colorRateNumericUpDown.TabIndex = 3;
            this.colorRateNumericUpDown.Value = new decimal(new int[] {
            1000,
            0,
            0,
            131072});
            // 
            // shopNameLabel
            // 
            this.shopNameLabel.Anchor = AnchorStyles.Left;
            this.shopNameLabel.AutoSize = true;
            this.shopNameLabel.Location = new Point(3, 87);
            this.shopNameLabel.Name = "shopNameLabel";
            this.shopNameLabel.Size = new Size(65, 15);
            this.shopNameLabel.TabIndex = 4;
            this.shopNameLabel.Text = "Shop name";
            // 
            // shopNameTextBox
            // 
            this.shopNameTextBox.Location = new Point(223, 83);
            this.shopNameTextBox.Name = "shopNameTextBox";
            this.shopNameTextBox.Size = new Size(320, 23);
            this.shopNameTextBox.TabIndex = 5;
            // 
            // saveSettingsButton
            // 
            this.saveSettingsButton.Location = new Point(223, 117);
            this.saveSettingsButton.Name = "saveSettingsButton";
            this.saveSettingsButton.Size = new Size(110, 30);
            this.saveSettingsButton.TabIndex = 6;
            this.saveSettingsButton.Text = "Save Settings";
            this.saveSettingsButton.UseVisualStyleBackColor = true;
            this.saveSettingsButton.Click += new System.EventHandler(this.saveSettingsButton_Click);
            // 
            // settingsSaveStatusLabel
            // 
            this.settingsSaveStatusLabel.Anchor = AnchorStyles.Left;
            this.settingsSaveStatusLabel.AutoSize = true;
            this.settingsSaveStatusLabel.Location = new Point(223, 159);
            this.settingsSaveStatusLabel.Name = "settingsSaveStatusLabel";
            this.settingsSaveStatusLabel.Size = new Size(0, 15);
            this.settingsSaveStatusLabel.TabIndex = 7;
            // 
            // mainStatusStrip
            // 
            this.mainStatusStrip.Items.AddRange(new ToolStripItem[] {
            this.databasePathStatusLabel,
            this.lastRefreshStatusLabel});
            this.mainStatusStrip.Location = new Point(0, 706);
            this.mainStatusStrip.Name = "mainStatusStrip";
            this.mainStatusStrip.Size = new Size(1184, 22);
            this.mainStatusStrip.TabIndex = 1;
            this.mainStatusStrip.Text = "mainStatusStrip";
            // 
            // databasePathStatusLabel
            // 
            this.databasePathStatusLabel.Name = "databasePathStatusLabel";
            this.databasePathStatusLabel.Size = new Size(140, 17);
            this.databasePathStatusLabel.Text = "Database: not connected";
            // 
            // lastRefreshStatusLabel
            // 
            this.lastRefreshStatusLabel.Name = "lastRefreshStatusLabel";
            this.lastRefreshStatusLabel.Size = new Size(114, 17);
            this.lastRefreshStatusLabel.Text = "Last refresh: never";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1184, 728);
            this.Controls.Add(this.mainTabControl);
            this.Controls.Add(this.mainStatusStrip);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "PrintX Admin";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.mainTabControl.ResumeLayout(false);
            this.dashboardTabPage.ResumeLayout(false);
            this.printLogTabPage.ResumeLayout(false);
            this.catalogTabPage.ResumeLayout(false);
            this.servicesTabPage.ResumeLayout(false);
            this.reportsTabPage.ResumeLayout(false);
            this.settingsTabPage.ResumeLayout(false);
            this.dashboardTableLayoutPanel.ResumeLayout(false);
            this.jobsTodayGroupBox.ResumeLayout(false);
            this.pagesTodayGroupBox.ResumeLayout(false);
            this.revenueTodayGroupBox.ResumeLayout(false);
            this.jobsThisMonthGroupBox.ResumeLayout(false);
            this.revenueThisMonthGroupBox.ResumeLayout(false);
            this.serviceRevenueTodayGroupBox.ResumeLayout(false);
            this.serviceRevenueThisMonthGroupBox.ResumeLayout(false);
            this.recentJobsGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.recentJobsDataGridView)).EndInit();
            this.printLogTableLayoutPanel.ResumeLayout(false);
            this.printLogTableLayoutPanel.PerformLayout();
            this.printLogFilterFlowLayoutPanel.ResumeLayout(false);
            this.printLogFilterFlowLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.printLogDataGridView)).EndInit();
            this.catalogTableLayoutPanel.ResumeLayout(false);
            this.catalogTableLayoutPanel.PerformLayout();
            this.catalogManageGroupBox.ResumeLayout(false);
            this.catalogManageTableLayoutPanel.ResumeLayout(false);
            this.catalogManageButtonsFlowPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.catalogManageDataGridView)).EndInit();
            this.catalogRecentGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.catalogRecentEntriesDataGridView)).EndInit();
            this.servicesTableLayoutPanel.ResumeLayout(false);
            this.servicesTableLayoutPanel.PerformLayout();
            this.reportsTableLayoutPanel.ResumeLayout(false);
            this.reportsFilterFlowLayoutPanel.ResumeLayout(false);
            this.reportsFilterFlowLayoutPanel.PerformLayout();
            this.reportsSummaryTableLayoutPanel.ResumeLayout(false);
            this.reportsSummaryTableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.printerBreakdownDataGridView)).EndInit();
            this.settingsTableLayoutPanel.ResumeLayout(false);
            this.settingsTableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bwRateNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colorRateNumericUpDown)).EndInit();
            this.mainStatusStrip.ResumeLayout(false);
            this.mainStatusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
