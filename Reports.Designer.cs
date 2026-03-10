using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms.AppUserControl
{
    partial class Reports
    {
        private System.ComponentModel.IContainer components = null;
        private Guna2Panel mainPanel;
        private Guna2GradientPanel headerPanel;
        private Guna2Panel filterPanel;
        private Guna2Panel contentPanel;
        private Guna2Panel summaryPanel;
        private FlowLayoutPanel actionPanel;
        private Label lblTitle, lblSubtitle, lblDateRange, lblTo, lblEmployee, lblReportType;
        private Label lblSummaryTitle, lblSummaryDetails;
        private Guna2DateTimePicker dtpFrom, dtpTo;
        private SiticoneNetFrameworkUI.SiticoneDropdown cmbReportType;
        private SiticoneNetFrameworkUI.SiticoneDropdown cmbEmployee;
        private Guna2Button btnGenerate, btnExport, btnPrint;
        private Guna2DataGridView dgvReport;
        private Guna2Panel summaryCardPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.mainPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.actionPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExport = new Guna.UI2.WinForms.Guna2Button();
            this.btnPrint = new Guna.UI2.WinForms.Guna2Button();
            this.summaryPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.summaryCardPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSummaryDetails = new System.Windows.Forms.Label();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.contentPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvReport = new Guna.UI2.WinForms.Guna2DataGridView();
            this.filterPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.cmbEmployee = new SiticoneNetFrameworkUI.SiticoneDropdown();
            this.btnGenerate = new Guna.UI2.WinForms.Guna2Button();
            this.cmbReportType = new SiticoneNetFrameworkUI.SiticoneDropdown();
            this.lblReportType = new System.Windows.Forms.Label();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.dtpTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblDateRange = new System.Windows.Forms.Label();
            this.headerPanel = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.actionPanel.SuspendLayout();
            this.summaryPanel.SuspendLayout();
            this.summaryCardPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.filterPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.mainPanel.Controls.Add(this.actionPanel);
            this.mainPanel.Controls.Add(this.summaryPanel);
            this.mainPanel.Controls.Add(this.contentPanel);
            this.mainPanel.Controls.Add(this.filterPanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1200, 700);
            this.mainPanel.TabIndex = 0;
            // 
            // actionPanel
            // 
            this.actionPanel.Controls.Add(this.btnExport);
            this.actionPanel.Controls.Add(this.btnPrint);
            this.actionPanel.Location = new System.Drawing.Point(20, 635);
            this.actionPanel.Name = "actionPanel";
            this.actionPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.actionPanel.Size = new System.Drawing.Size(1160, 55);
            this.actionPanel.TabIndex = 4;
            // 
            // btnExport
            // 
            this.btnExport.BorderRadius = 8;
            this.btnExport.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnExport.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(3, 3);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(180, 45);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "📊 Export CSV";
            // 
            // btnPrint
            // 
            this.btnPrint.BorderRadius = 8;
            this.btnPrint.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(189, 3);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(180, 45);
            this.btnPrint.TabIndex = 1;
            this.btnPrint.Text = "🖨️ Print PDF";
            // 
            // summaryPanel
            // 
            this.summaryPanel.BackColor = System.Drawing.Color.Transparent;
            this.summaryPanel.Controls.Add(this.summaryCardPanel);
            this.summaryPanel.Location = new System.Drawing.Point(20, 565);
            this.summaryPanel.Name = "summaryPanel";
            this.summaryPanel.Size = new System.Drawing.Size(1160, 60);
            this.summaryPanel.TabIndex = 3;
            // 
            // summaryCardPanel
            // 
            this.summaryCardPanel.BackColor = System.Drawing.Color.Transparent;
            this.summaryCardPanel.BorderRadius = 10;
            this.summaryCardPanel.Controls.Add(this.lblSummaryDetails);
            this.summaryCardPanel.Controls.Add(this.lblSummaryTitle);
            this.summaryCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.summaryCardPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.summaryCardPanel.Location = new System.Drawing.Point(0, 0);
            this.summaryCardPanel.Name = "summaryCardPanel";
            this.summaryCardPanel.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.summaryCardPanel.ShadowDecoration.BorderRadius = 10;
            this.summaryCardPanel.ShadowDecoration.Depth = 10;
            this.summaryCardPanel.ShadowDecoration.Enabled = true;
            this.summaryCardPanel.Size = new System.Drawing.Size(1160, 60);
            this.summaryCardPanel.TabIndex = 0;
            // 
            // lblSummaryDetails
            // 
            this.lblSummaryDetails.AutoSize = true;
            this.lblSummaryDetails.BackColor = System.Drawing.Color.Transparent;
            this.lblSummaryDetails.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSummaryDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSummaryDetails.Location = new System.Drawing.Point(5, 28);
            this.lblSummaryDetails.Name = "lblSummaryDetails";
            this.lblSummaryDetails.Size = new System.Drawing.Size(159, 20);
            this.lblSummaryDetails.TabIndex = 1;
            this.lblSummaryDetails.Text = "No data generated yet";
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.lblSummaryTitle.Location = new System.Drawing.Point(5, 8);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(112, 15);
            this.lblSummaryTitle.TabIndex = 0;
            this.lblSummaryTitle.Text = "REPORT SUMMARY";
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.Transparent;
            this.contentPanel.BorderRadius = 10;
            this.contentPanel.Controls.Add(this.dgvReport);
            this.contentPanel.Location = new System.Drawing.Point(20, 250);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(15);
            this.contentPanel.ShadowDecoration.BorderRadius = 10;
            this.contentPanel.ShadowDecoration.Depth = 15;
            this.contentPanel.ShadowDecoration.Enabled = true;
            this.contentPanel.Size = new System.Drawing.Size(1160, 300);
            this.contentPanel.TabIndex = 2;
            // 
            // dgvReport
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.dgvReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvReport.ColumnHeadersHeight = 40;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReport.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReport.Location = new System.Drawing.Point(15, 15);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.RowTemplate.Height = 35;
            this.dgvReport.Size = new System.Drawing.Size(1130, 270);
            this.dgvReport.TabIndex = 0;
            this.dgvReport.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvReport.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvReport.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvReport.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvReport.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvReport.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvReport.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReport.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvReport.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvReport.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReport.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvReport.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReport.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvReport.ThemeStyle.ReadOnly = true;
            this.dgvReport.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvReport.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReport.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReport.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvReport.ThemeStyle.RowsStyle.Height = 35;
            this.dgvReport.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReport.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // filterPanel
            // 
            this.filterPanel.BackColor = System.Drawing.Color.Transparent;
            this.filterPanel.BorderRadius = 10;
            this.filterPanel.Controls.Add(this.cmbEmployee);
            this.filterPanel.Controls.Add(this.btnGenerate);
            this.filterPanel.Controls.Add(this.cmbReportType);
            this.filterPanel.Controls.Add(this.lblReportType);
            this.filterPanel.Controls.Add(this.lblEmployee);
            this.filterPanel.Controls.Add(this.dtpTo);
            this.filterPanel.Controls.Add(this.lblTo);
            this.filterPanel.Controls.Add(this.dtpFrom);
            this.filterPanel.Controls.Add(this.lblDateRange);
            this.filterPanel.Location = new System.Drawing.Point(20, 115);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Padding = new System.Windows.Forms.Padding(20);
            this.filterPanel.ShadowDecoration.BorderRadius = 10;
            this.filterPanel.ShadowDecoration.Depth = 15;
            this.filterPanel.ShadowDecoration.Enabled = true;
            this.filterPanel.Size = new System.Drawing.Size(1160, 120);
            this.filterPanel.TabIndex = 1;
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.AllowMultipleSelection = false;
            this.cmbEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.cmbEmployee.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(150)))), ((int)(((byte)(220)))));
            this.cmbEmployee.CanBeep = false;
            this.cmbEmployee.CanShake = true;
            this.cmbEmployee.Cursor = System.Windows.Forms.Cursors.Default;
            this.cmbEmployee.DataSource = null;
            this.cmbEmployee.DisplayMember = null;
            this.cmbEmployee.DropdownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(250)))), ((int)(((byte)(255)))));
            this.cmbEmployee.DropdownWidth = 0;
            this.cmbEmployee.DropShadowEnabled = true;
            this.cmbEmployee.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbEmployee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(100)))));
            this.cmbEmployee.HoveredItemBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.cmbEmployee.HoveredItemTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(100)))));
            this.cmbEmployee.IsReadonly = false;
            this.cmbEmployee.ItemHeight = 30;
            this.cmbEmployee.Items.AddRange(new string[] {
            "Jonathan Reyes",
            "Kevin Dela Cruz",
            "Allan Morales",
            "Angelica Hallig ",
            "Mark Anthony Marasigan",
            "Ryan Mabilangan",
            "Michelle Navarro",
            "Pricilla Ortis",
            "Angel Maladiona"});
            this.cmbEmployee.Location = new System.Drawing.Point(498, 45);
            this.cmbEmployee.MaxDropDownItems = 8;
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(170)))), ((int)(((byte)(200)))));
            this.cmbEmployee.PlaceholderDisappearsOnFocus = true;
            this.cmbEmployee.PlaceholderText = "Select Employee";
            this.cmbEmployee.SelectedIndex = -1;
            this.cmbEmployee.SelectedItem = null;
            this.cmbEmployee.SelectedItemBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(220)))));
            this.cmbEmployee.SelectedItemTextColor = System.Drawing.Color.White;
            this.cmbEmployee.SelectedValue = null;
            this.cmbEmployee.Size = new System.Drawing.Size(220, 40);
            this.cmbEmployee.TabIndex = 2;
            this.cmbEmployee.Text = "siticoneDropdown1";
            this.cmbEmployee.UltraFastPerformance = true;
            this.cmbEmployee.UnselectedItemTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(100)))));
            this.cmbEmployee.ValueMember = null;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BorderRadius = 8;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(994, 40);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(150, 45);
            this.btnGenerate.TabIndex = 8;
            this.btnGenerate.Text = "Generate";
            // 
            // cmbReportType
            // 
            this.cmbReportType.AllowMultipleSelection = false;
            this.cmbReportType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.cmbReportType.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(150)))), ((int)(((byte)(220)))));
            this.cmbReportType.CanBeep = false;
            this.cmbReportType.CanShake = true;
            this.cmbReportType.Cursor = System.Windows.Forms.Cursors.Default;
            this.cmbReportType.DataSource = null;
            this.cmbReportType.DisplayMember = null;
            this.cmbReportType.DropdownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(250)))), ((int)(((byte)(255)))));
            this.cmbReportType.DropdownWidth = 0;
            this.cmbReportType.DropShadowEnabled = false;
            this.cmbReportType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReportType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(100)))));
            this.cmbReportType.HoveredItemBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.cmbReportType.HoveredItemTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(100)))));
            this.cmbReportType.IsReadonly = false;
            this.cmbReportType.ItemHeight = 30;
            this.cmbReportType.Location = new System.Drawing.Point(768, 45);
            this.cmbReportType.MaxDropDownItems = 8;
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(170)))), ((int)(((byte)(200)))));
            this.cmbReportType.PlaceholderDisappearsOnFocus = false;
            this.cmbReportType.PlaceholderText = "Select Report Type";
            this.cmbReportType.SelectedIndex = -1;
            this.cmbReportType.SelectedItem = null;
            this.cmbReportType.SelectedItemBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(220)))));
            this.cmbReportType.SelectedItemTextColor = System.Drawing.Color.White;
            this.cmbReportType.SelectedValue = null;
            this.cmbReportType.Size = new System.Drawing.Size(200, 40);
            this.cmbReportType.TabIndex = 7;
            this.cmbReportType.Text = "siticoneDropdown2";
            this.cmbReportType.UltraFastPerformance = true;
            this.cmbReportType.UnselectedItemTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(100)))));
            this.cmbReportType.ValueMember = null;
            // 
            // lblReportType
            // 
            this.lblReportType.AutoSize = true;
            this.lblReportType.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblReportType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblReportType.Location = new System.Drawing.Point(764, 20);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(87, 19);
            this.lblReportType.TabIndex = 6;
            this.lblReportType.Text = "Report Type:";
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmployee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblEmployee.Location = new System.Drawing.Point(494, 20);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(72, 19);
            this.lblEmployee.TabIndex = 4;
            this.lblEmployee.Text = "Employee:";
            // 
            // dtpTo
            // 
            this.dtpTo.BorderRadius = 8;
            this.dtpTo.Checked = true;
            this.dtpTo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.ForeColor = System.Drawing.Color.White;
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(268, 45);
            this.dtpTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(200, 36);
            this.dtpTo.TabIndex = 3;
            this.dtpTo.Value = new System.DateTime(2026, 1, 11, 9, 51, 37, 582);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTo.Location = new System.Drawing.Point(237, 53);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(22, 19);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "to";
            // 
            // dtpFrom
            // 
            this.dtpFrom.BorderRadius = 8;
            this.dtpFrom.Checked = true;
            this.dtpFrom.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.ForeColor = System.Drawing.Color.White;
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(27, 45);
            this.dtpFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(200, 36);
            this.dtpFrom.TabIndex = 1;
            this.dtpFrom.Value = new System.DateTime(2026, 1, 4, 9, 51, 37, 726);
            // 
            // lblDateRange
            // 
            this.lblDateRange.AutoSize = true;
            this.lblDateRange.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblDateRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDateRange.Location = new System.Drawing.Point(23, 20);
            this.lblDateRange.Name = "lblDateRange";
            this.lblDateRange.Size = new System.Drawing.Size(84, 19);
            this.lblDateRange.TabIndex = 0;
            this.lblDateRange.Text = "Date Range:";
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.headerPanel.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.headerPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1200, 86);
            this.headerPanel.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.lblSubtitle.Location = new System.Drawing.Point(30, 54);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(404, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Generate comprehensive reports for payroll and attendance";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(438, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Attendance & Payroll Reports";
            // 
            // Reports
            // 
            this.Controls.Add(this.mainPanel);
            this.Name = "Reports";
            this.Size = new System.Drawing.Size(1200, 700);
            this.mainPanel.ResumeLayout(false);
            this.actionPanel.ResumeLayout(false);
            this.summaryPanel.ResumeLayout(false);
            this.summaryCardPanel.ResumeLayout(false);
            this.summaryCardPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.filterPanel.ResumeLayout(false);
            this.filterPanel.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}