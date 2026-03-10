//using Guna.UI2.WinForms;
//using System.ComponentModel;
//using System.Drawing;
//using System.Windows.Forms;
//using System;


//namespace Siticone_hrms.AppUserControl
//{
//    partial class Payroll
//    {
//        private IContainer components = null;

//        private Guna2Panel mainPanel;
//        private Guna2GradientPanel headerPanel;
//        private Guna2HtmlLabel lblTitle;
//        private Guna2DateTimePicker dtpFrom;
//        private Guna2DateTimePicker dtpTo;
//        private Guna2Button btnLoadData;
//        private Guna2Button btnGenerate;
//        private Guna2Button btnViewPast;
//        private Guna2DataGridView dgvPayroll;
//        private Guna2HtmlLabel lblTotal;
//        private Guna2HtmlLabel lblStatus;
//        private Guna2Button btnPrint;
//        private Guna2Button btnExport;
//        private Guna2Button btnRelease;
//        private Guna2TextBox txtSearch;
//        private Guna2ComboBox cmbFilter;
//        private Guna2HtmlLabel lblSearch;

//        private void InitializeComponent()
//        {
//            this.SuspendLayout();
//            // 
//            // Payroll
//            // 
//            this.Name = "Payroll";
//            this.Size = new System.Drawing.Size(865, 461);
//            this.ResumeLayout(false);

//        }


//    }
//}


//SOlid and ui

//using Guna.UI2.WinForms;
//using System.ComponentModel;
//using System.Drawing;
//using System.Windows.Forms;
//using System;

//namespace Siticone_hrms.AppUserControl
//{
//    partial class Payroll
//    {
//        private IContainer components = null;
//        private Guna2Panel mainPanel;
//        private Guna2GradientPanel headerPanel;
//        private Guna2HtmlLabel lblTitle;
//        private Guna2DateTimePicker dtpFrom;
//        private Guna2DateTimePicker dtpTo;
//        private Guna2Button btnLoadData;
//        private Guna2Button btnGenerate;
//        private Guna2Button btnViewPast;
//        private Guna2DataGridView dgvPayroll;
//        private Guna2HtmlLabel lblTotal;
//        private Guna2HtmlLabel lblStatus;
//        private Guna2Button btnPrint;
//        private Guna2Button btnExport;
//        private Guna2Button btnRelease;
//        private Guna2TextBox txtSearch;
//        private Guna2ComboBox cmbFilter;
//        private Guna2HtmlLabel lblSearch;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        private void InitializeComponent()
//        {
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();

//            this.mainPanel = new Guna.UI2.WinForms.Guna2Panel();
//            this.headerPanel = new Guna.UI2.WinForms.Guna2GradientPanel();
//            this.lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.dtpFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
//            this.dtpTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
//            this.btnLoadData = new Guna.UI2.WinForms.Guna2Button();
//            this.btnGenerate = new Guna.UI2.WinForms.Guna2Button();
//            this.btnViewPast = new Guna.UI2.WinForms.Guna2Button();
//            this.dgvPayroll = new Guna.UI2.WinForms.Guna2DataGridView();
//            this.lblTotal = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.lblStatus = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.btnPrint = new Guna.UI2.WinForms.Guna2Button();
//            this.btnExport = new Guna.UI2.WinForms.Guna2Button();
//            this.btnRelease = new Guna.UI2.WinForms.Guna2Button();
//            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
//            this.cmbFilter = new Guna.UI2.WinForms.Guna2ComboBox();
//            this.lblSearch = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.mainPanel.SuspendLayout();
//            this.headerPanel.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // mainPanel
//            // 
//            this.mainPanel.BackColor = System.Drawing.Color.White;
//            this.mainPanel.Controls.Add(this.lblStatus);
//            this.mainPanel.Controls.Add(this.lblTotal);
//            this.mainPanel.Controls.Add(this.dgvPayroll);
//            this.mainPanel.Controls.Add(this.btnRelease);
//            this.mainPanel.Controls.Add(this.btnExport);
//            this.mainPanel.Controls.Add(this.btnPrint);
//            this.mainPanel.Controls.Add(this.lblSearch);
//            this.mainPanel.Controls.Add(this.txtSearch);
//            this.mainPanel.Controls.Add(this.cmbFilter);
//            this.mainPanel.Controls.Add(this.btnViewPast);
//            this.mainPanel.Controls.Add(this.btnGenerate);
//            this.mainPanel.Controls.Add(this.btnLoadData);
//            this.mainPanel.Controls.Add(this.dtpTo);
//            this.mainPanel.Controls.Add(this.dtpFrom);
//            this.mainPanel.Controls.Add(this.headerPanel);
//            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.mainPanel.Location = new System.Drawing.Point(0, 0);
//            this.mainPanel.Name = "mainPanel";
//            this.mainPanel.Size = new System.Drawing.Size(900, 600);
//            this.mainPanel.TabIndex = 0;
//            // 
//            // headerPanel
//            // 
//            this.headerPanel.Controls.Add(this.lblTitle);
//            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
//            this.headerPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.headerPanel.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(77)))), ((int)(((byte)(165)))));
//            this.headerPanel.Location = new System.Drawing.Point(0, 0);
//            this.headerPanel.Name = "headerPanel";
//            this.headerPanel.Size = new System.Drawing.Size(900, 60);
//            this.headerPanel.TabIndex = 0;
//            // 
//            // lblTitle
//            // 
//            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
//            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
//            this.lblTitle.ForeColor = System.Drawing.Color.White;
//            this.lblTitle.Location = new System.Drawing.Point(20, 15);
//            this.lblTitle.Name = "lblTitle";
//            this.lblTitle.Size = new System.Drawing.Size(229, 34);
//            this.lblTitle.TabIndex = 0;
//            this.lblTitle.Text = "Payroll Management";
//            // 
//            // dtpFrom
//            // 
//            this.dtpFrom.BorderRadius = 5;
//            this.dtpFrom.Checked = true;
//            this.dtpFrom.FillColor = System.Drawing.Color.White;
//            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
//            this.dtpFrom.Location = new System.Drawing.Point(20, 80);
//            this.dtpFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
//            this.dtpFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
//            this.dtpFrom.Name = "dtpFrom";
//            this.dtpFrom.Size = new System.Drawing.Size(150, 36);
//            this.dtpFrom.TabIndex = 1;
//            this.dtpFrom.Value = new System.DateTime(2025, 12, 26, 0, 0, 0, 0);
//            // 
//            // dtpTo
//            // 
//            this.dtpTo.BorderRadius = 5;
//            this.dtpTo.Checked = true;
//            this.dtpTo.FillColor = System.Drawing.Color.White;
//            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
//            this.dtpTo.Location = new System.Drawing.Point(180, 80);
//            this.dtpTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
//            this.dtpTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
//            this.dtpTo.Name = "dtpTo";
//            this.dtpTo.Size = new System.Drawing.Size(150, 36);
//            this.dtpTo.TabIndex = 2;
//            this.dtpTo.Value = new System.DateTime(2025, 12, 26, 0, 0, 0, 0);
//            // 
//            // btnLoadData
//            // 
//            this.btnLoadData.BorderRadius = 5;
//            this.btnLoadData.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnLoadData.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnLoadData.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnLoadData.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnLoadData.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.btnLoadData.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnLoadData.ForeColor = System.Drawing.Color.White;
//            this.btnLoadData.Location = new System.Drawing.Point(350, 80);
//            this.btnLoadData.Name = "btnLoadData";
//            this.btnLoadData.Size = new System.Drawing.Size(100, 36);
//            this.btnLoadData.TabIndex = 3;
//            this.btnLoadData.Text = "Load Data";
//            // 
//            // btnGenerate
//            // 
//            this.btnGenerate.BorderRadius = 5;
//            this.btnGenerate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnGenerate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnGenerate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnGenerate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnGenerate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
//            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnGenerate.ForeColor = System.Drawing.Color.White;
//            this.btnGenerate.Location = new System.Drawing.Point(460, 80);
//            this.btnGenerate.Name = "btnGenerate";
//            this.btnGenerate.Size = new System.Drawing.Size(100, 36);
//            this.btnGenerate.TabIndex = 4;
//            this.btnGenerate.Text = "Generate";
//            // 
//            // btnViewPast
//            // 
//            this.btnViewPast.BorderRadius = 5;
//            this.btnViewPast.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewPast.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewPast.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnViewPast.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnViewPast.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
//            this.btnViewPast.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnViewPast.ForeColor = System.Drawing.Color.White;
//            this.btnViewPast.Location = new System.Drawing.Point(570, 80);
//            this.btnViewPast.Name = "btnViewPast";
//            this.btnViewPast.Size = new System.Drawing.Size(100, 36);
//            this.btnViewPast.TabIndex = 5;
//            this.btnViewPast.Text = "View Past";
//            // 
//            // cmbFilter
//            // 
//            this.cmbFilter.BackColor = System.Drawing.Color.Transparent;
//            this.cmbFilter.BorderRadius = 5;
//            this.cmbFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
//            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
//            this.cmbFilter.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.cmbFilter.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.cmbFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.cmbFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
//            this.cmbFilter.ItemHeight = 30;
//            this.cmbFilter.Items.AddRange(new object[] {
//            "All Employees",
//            "By Department",
//            "By Position"});
//            this.cmbFilter.Location = new System.Drawing.Point(20, 130);
//            this.cmbFilter.Name = "cmbFilter";
//            this.cmbFilter.Size = new System.Drawing.Size(200, 36);
//            this.cmbFilter.StartIndex = 0;
//            this.cmbFilter.TabIndex = 6;
//            // 
//            // txtSearch
//            // 
//            this.txtSearch.BorderRadius = 5;
//            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtSearch.DefaultText = "";
//            this.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
//            this.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
//            this.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
//            this.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
//            this.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.txtSearch.Location = new System.Drawing.Point(300, 130);
//            this.txtSearch.Name = "txtSearch";
//            this.txtSearch.PasswordChar = '\0';
//            this.txtSearch.PlaceholderText = "Search employee...";
//            this.txtSearch.SelectedText = "";
//            this.txtSearch.Size = new System.Drawing.Size(250, 36);
//            this.txtSearch.TabIndex = 7;
//            // 
//            // lblSearch
//            // 
//            this.lblSearch.BackColor = System.Drawing.Color.Transparent;
//            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblSearch.Location = new System.Drawing.Point(240, 140);
//            this.lblSearch.Name = "lblSearch";
//            this.lblSearch.Size = new System.Drawing.Size(44, 17);
//            this.lblSearch.TabIndex = 8;
//            this.lblSearch.Text = "Search:";
//            // 
//            // btnPrint
//            // 
//            this.btnPrint.BorderRadius = 5;
//            this.btnPrint.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrint.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrint.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnPrint.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnPrint.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
//            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnPrint.ForeColor = System.Drawing.Color.White;
//            this.btnPrint.Location = new System.Drawing.Point(570, 130);
//            this.btnPrint.Name = "btnPrint";
//            this.btnPrint.Size = new System.Drawing.Size(80, 36);
//            this.btnPrint.TabIndex = 9;
//            this.btnPrint.Text = "Print";
//            // 
//            // btnExport
//            // 
//            this.btnExport.BorderRadius = 5;
//            this.btnExport.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnExport.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnExport.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnExport.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnExport.FillColor = System.Drawing.Color.Teal;
//            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnExport.ForeColor = System.Drawing.Color.White;
//            this.btnExport.Location = new System.Drawing.Point(660, 130);
//            this.btnExport.Name = "btnExport";
//            this.btnExport.Size = new System.Drawing.Size(80, 36);
//            this.btnExport.TabIndex = 10;
//            this.btnExport.Text = "Export";
//            // 
//            // btnRelease
//            // 
//            this.btnRelease.BorderRadius = 5;
//            this.btnRelease.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnRelease.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnRelease.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnRelease.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnRelease.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
//            this.btnRelease.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnRelease.ForeColor = System.Drawing.Color.White;
//            this.btnRelease.Location = new System.Drawing.Point(750, 130);
//            this.btnRelease.Name = "btnRelease";
//            this.btnRelease.Size = new System.Drawing.Size(80, 36);
//            this.btnRelease.TabIndex = 11;
//            this.btnRelease.Text = "Release";
//            // 
//            // dgvPayroll
//            // 
//            this.dgvPayroll.AllowUserToAddRows = false;
//            this.dgvPayroll.AllowUserToDeleteRows = false;
//            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
//            this.dgvPayroll.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
//            this.dgvPayroll.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
//            | System.Windows.Forms.AnchorStyles.Left)
//            | System.Windows.Forms.AnchorStyles.Right)));
//            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
//            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
//            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
//            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
//            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
//            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
//            this.dgvPayroll.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
//            this.dgvPayroll.ColumnHeadersHeight = 30;
//            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
//            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
//            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
//            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
//            this.dgvPayroll.DefaultCellStyle = dataGridViewCellStyle3;
//            this.dgvPayroll.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
//            this.dgvPayroll.Location = new System.Drawing.Point(20, 180);
//            this.dgvPayroll.Name = "dgvPayroll";
//            this.dgvPayroll.ReadOnly = true;
//            this.dgvPayroll.RowHeadersVisible = false;
//            this.dgvPayroll.Size = new System.Drawing.Size(860, 360);
//            this.dgvPayroll.TabIndex = 12;
//            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
//            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.Font = null;
//            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
//            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
//            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
//            this.dgvPayroll.ThemeStyle.BackColor = System.Drawing.Color.White;
//            this.dgvPayroll.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
//            this.dgvPayroll.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
//            this.dgvPayroll.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
//            this.dgvPayroll.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.dgvPayroll.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
//            this.dgvPayroll.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
//            this.dgvPayroll.ThemeStyle.HeaderStyle.Height = 30;
//            this.dgvPayroll.ThemeStyle.ReadOnly = true;
//            this.dgvPayroll.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
//            this.dgvPayroll.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
//            this.dgvPayroll.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.dgvPayroll.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            this.dgvPayroll.ThemeStyle.RowsStyle.Height = 22;
//            this.dgvPayroll.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
//            this.dgvPayroll.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            // 
//            // lblTotal
//            // 
//            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
//            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
//            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
//            this.lblTotal.Location = new System.Drawing.Point(20, 555);
//            this.lblTotal.Name = "lblTotal";
//            this.lblTotal.Size = new System.Drawing.Size(231, 19);
//            this.lblTotal.TabIndex = 13;
//            this.lblTotal.Text = "Total Employees: 0 | Total: ₱0.00";
//            // 
//            // lblStatus
//            // 
//            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
//            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
//            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
//            this.lblStatus.Location = new System.Drawing.Point(680, 557);
//            this.lblStatus.Name = "lblStatus";
//            this.lblStatus.Size = new System.Drawing.Size(95, 17);
//            this.lblStatus.TabIndex = 14;
//            this.lblStatus.Text = "Status: Waiting...";
//            // 
//            // Payroll
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.Controls.Add(this.mainPanel);
//            this.Name = "Payroll";
//            this.Size = new System.Drawing.Size(900, 600);
//            this.mainPanel.ResumeLayout(false);
//            this.mainPanel.PerformLayout();
//            this.headerPanel.ResumeLayout(false);
//            this.headerPanel.PerformLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).EndInit();
//            this.ResumeLayout(false);
//        }
//    }
//}





//Ito ug ayos

//using Guna.UI2.WinForms;
//using System.ComponentModel;
//using System.Drawing;
//using System.Windows.Forms;
//using System;

//namespace Siticone_hrms.AppUserControl
//{
//    partial class Payroll
//    {
//        private IContainer components = null;
//        private Guna2Panel mainPanel;
//        private Guna2GradientPanel headerPanel;
//        private Guna2HtmlLabel lblTitle;
//        private Guna2DateTimePicker dtpFrom;
//        private Guna2DateTimePicker dtpTo;
//        private Guna2Button btnLoadData;
//        private Guna2Button btnGenerate;
//        private Guna2Button btnViewPast;
//        private Guna2DataGridView dgvPayroll;
//        private Guna2HtmlLabel lblTotal;
//        private Guna2HtmlLabel lblStatus;
//        private Guna2Button btnPrint;
//        private Guna2Button btnExport;
//        private Guna2Button btnRelease;
//        private Guna2TextBox txtSearch;
//        private Guna2ComboBox cmbFilter;
//        private Guna2HtmlLabel lblSearch;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        private void InitializeComponent()
//        {
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();

//            this.mainPanel = new Guna.UI2.WinForms.Guna2Panel();
//            this.headerPanel = new Guna.UI2.WinForms.Guna2GradientPanel();
//            this.lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.dtpFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
//            this.dtpTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
//            this.btnLoadData = new Guna.UI2.WinForms.Guna2Button();
//            this.btnGenerate = new Guna.UI2.WinForms.Guna2Button();
//            this.btnViewPast = new Guna.UI2.WinForms.Guna2Button();
//            this.dgvPayroll = new Guna.UI2.WinForms.Guna2DataGridView();
//            this.lblTotal = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.lblStatus = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.btnPrint = new Guna.UI2.WinForms.Guna2Button();
//            this.btnExport = new Guna.UI2.WinForms.Guna2Button();
//            this.btnRelease = new Guna.UI2.WinForms.Guna2Button();
//            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
//            this.cmbFilter = new Guna.UI2.WinForms.Guna2ComboBox();
//            this.lblSearch = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.mainPanel.SuspendLayout();
//            this.headerPanel.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // mainPanel
//            // 
//            this.mainPanel.BackColor = System.Drawing.Color.White;
//            this.mainPanel.Controls.Add(this.lblStatus);
//            this.mainPanel.Controls.Add(this.lblTotal);
//            this.mainPanel.Controls.Add(this.dgvPayroll);
//            this.mainPanel.Controls.Add(this.btnRelease);
//            this.mainPanel.Controls.Add(this.btnExport);
//            this.mainPanel.Controls.Add(this.btnPrint);
//            this.mainPanel.Controls.Add(this.lblSearch);
//            this.mainPanel.Controls.Add(this.txtSearch);
//            this.mainPanel.Controls.Add(this.cmbFilter);
//            this.mainPanel.Controls.Add(this.btnViewPast);
//            this.mainPanel.Controls.Add(this.btnGenerate);
//            this.mainPanel.Controls.Add(this.btnLoadData);
//            this.mainPanel.Controls.Add(this.dtpTo);
//            this.mainPanel.Controls.Add(this.dtpFrom);
//            this.mainPanel.Controls.Add(this.headerPanel);
//            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.mainPanel.Location = new System.Drawing.Point(0, 0);
//            this.mainPanel.Name = "mainPanel";
//            this.mainPanel.Size = new System.Drawing.Size(900, 600);
//            this.mainPanel.TabIndex = 0;
//            // 
//            // headerPanel
//            // 
//            this.headerPanel.Controls.Add(this.lblTitle);
//            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
//            this.headerPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.headerPanel.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(77)))), ((int)(((byte)(165)))));
//            this.headerPanel.Location = new System.Drawing.Point(0, 0);
//            this.headerPanel.Name = "headerPanel";
//            this.headerPanel.Size = new System.Drawing.Size(900, 60);
//            this.headerPanel.TabIndex = 0;
//            // 
//            // lblTitle
//            // 
//            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
//            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
//            this.lblTitle.ForeColor = System.Drawing.Color.White;
//            this.lblTitle.Location = new System.Drawing.Point(20, 15);
//            this.lblTitle.Name = "lblTitle";
//            this.lblTitle.Size = new System.Drawing.Size(229, 34);
//            this.lblTitle.TabIndex = 0;
//            this.lblTitle.Text = "Payroll Management";
//            // 
//            // dtpFrom
//            // 
//            this.dtpFrom.BorderRadius = 5;
//            this.dtpFrom.Checked = true;
//            this.dtpFrom.FillColor = System.Drawing.Color.White;
//            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
//            this.dtpFrom.Location = new System.Drawing.Point(20, 80);
//            this.dtpFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
//            this.dtpFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
//            this.dtpFrom.Name = "dtpFrom";
//            this.dtpFrom.Size = new System.Drawing.Size(150, 36);
//            this.dtpFrom.TabIndex = 1;
//            this.dtpFrom.Value = new System.DateTime(2025, 12, 26, 0, 0, 0, 0);
//            // 
//            // dtpTo
//            // 
//            this.dtpTo.BorderRadius = 5;
//            this.dtpTo.Checked = true;
//            this.dtpTo.FillColor = System.Drawing.Color.White;
//            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
//            this.dtpTo.Location = new System.Drawing.Point(180, 80);
//            this.dtpTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
//            this.dtpTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
//            this.dtpTo.Name = "dtpTo";
//            this.dtpTo.Size = new System.Drawing.Size(150, 36);
//            this.dtpTo.TabIndex = 2;
//            this.dtpTo.Value = new System.DateTime(2025, 12, 26, 0, 0, 0, 0);
//            // 
//            // btnLoadData
//            // 
//            this.btnLoadData.BorderRadius = 5;
//            this.btnLoadData.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnLoadData.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnLoadData.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnLoadData.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnLoadData.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.btnLoadData.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnLoadData.ForeColor = System.Drawing.Color.White;
//            this.btnLoadData.Location = new System.Drawing.Point(350, 80);
//            this.btnLoadData.Name = "btnLoadData";
//            this.btnLoadData.Size = new System.Drawing.Size(100, 36);
//            this.btnLoadData.TabIndex = 3;
//            this.btnLoadData.Text = "Load Data";
//            // 
//            // btnGenerate
//            // 
//            this.btnGenerate.BorderRadius = 5;
//            this.btnGenerate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnGenerate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnGenerate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnGenerate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnGenerate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
//            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnGenerate.ForeColor = System.Drawing.Color.White;
//            this.btnGenerate.Location = new System.Drawing.Point(460, 80);
//            this.btnGenerate.Name = "btnGenerate";
//            this.btnGenerate.Size = new System.Drawing.Size(100, 36);
//            this.btnGenerate.TabIndex = 4;
//            this.btnGenerate.Text = "Generate";
//            // 
//            // btnViewPast
//            // 
//            this.btnViewPast.BorderRadius = 5;
//            this.btnViewPast.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewPast.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewPast.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnViewPast.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnViewPast.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
//            this.btnViewPast.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnViewPast.ForeColor = System.Drawing.Color.White;
//            this.btnViewPast.Location = new System.Drawing.Point(570, 80);
//            this.btnViewPast.Name = "btnViewPast";
//            this.btnViewPast.Size = new System.Drawing.Size(100, 36);
//            this.btnViewPast.TabIndex = 5;
//            this.btnViewPast.Text = "View Past";
//            // 
//            // cmbFilter
//            // 
//            this.cmbFilter.BackColor = System.Drawing.Color.Transparent;
//            this.cmbFilter.BorderRadius = 5;
//            this.cmbFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
//            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
//            this.cmbFilter.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.cmbFilter.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.cmbFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.cmbFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
//            this.cmbFilter.ItemHeight = 30;
//            this.cmbFilter.Items.AddRange(new object[] {
//            "All Employees",
//            "By Department",
//            "By Position"});
//            this.cmbFilter.Location = new System.Drawing.Point(20, 130);
//            this.cmbFilter.Name = "cmbFilter";
//            this.cmbFilter.Size = new System.Drawing.Size(200, 36);
//            this.cmbFilter.StartIndex = 0;
//            this.cmbFilter.TabIndex = 6;
//            // 
//            // txtSearch
//            // 
//            this.txtSearch.BorderRadius = 5;
//            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtSearch.DefaultText = "";
//            this.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
//            this.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
//            this.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
//            this.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
//            this.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.txtSearch.Location = new System.Drawing.Point(300, 130);
//            this.txtSearch.Name = "txtSearch";
//            this.txtSearch.PasswordChar = '\0';
//            this.txtSearch.PlaceholderText = "Search employee...";
//            this.txtSearch.SelectedText = "";
//            this.txtSearch.Size = new System.Drawing.Size(250, 36);
//            this.txtSearch.TabIndex = 7;
//            // 
//            // lblSearch
//            // 
//            this.lblSearch.BackColor = System.Drawing.Color.Transparent;
//            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblSearch.Location = new System.Drawing.Point(240, 140);
//            this.lblSearch.Name = "lblSearch";
//            this.lblSearch.Size = new System.Drawing.Size(44, 17);
//            this.lblSearch.TabIndex = 8;
//            this.lblSearch.Text = "Search:";
//            // 
//            // btnPrint
//            // 
//            this.btnPrint.BorderRadius = 5;
//            this.btnPrint.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrint.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrint.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnPrint.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnPrint.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
//            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnPrint.ForeColor = System.Drawing.Color.White;
//            this.btnPrint.Location = new System.Drawing.Point(570, 130);
//            this.btnPrint.Name = "btnPrint";
//            this.btnPrint.Size = new System.Drawing.Size(80, 36);
//            this.btnPrint.TabIndex = 9;
//            this.btnPrint.Text = "Print";
//            // 
//            // btnExport
//            // 
//            this.btnExport.BorderRadius = 5;
//            this.btnExport.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnExport.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnExport.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnExport.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnExport.FillColor = System.Drawing.Color.Teal;
//            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnExport.ForeColor = System.Drawing.Color.White;
//            this.btnExport.Location = new System.Drawing.Point(660, 130);
//            this.btnExport.Name = "btnExport";
//            this.btnExport.Size = new System.Drawing.Size(80, 36);
//            this.btnExport.TabIndex = 10;
//            this.btnExport.Text = "Export";
//            // 
//            // btnRelease
//            // 
//            this.btnRelease.BorderRadius = 5;
//            this.btnRelease.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnRelease.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnRelease.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnRelease.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnRelease.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
//            this.btnRelease.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnRelease.ForeColor = System.Drawing.Color.White;
//            this.btnRelease.Location = new System.Drawing.Point(750, 130);
//            this.btnRelease.Name = "btnRelease";
//            this.btnRelease.Size = new System.Drawing.Size(80, 36);
//            this.btnRelease.TabIndex = 11;
//            this.btnRelease.Text = "Release";
//            // 
//            // dgvPayroll
//            // 
//            this.dgvPayroll.AllowUserToAddRows = false;
//            this.dgvPayroll.AllowUserToDeleteRows = false;
//            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
//            this.dgvPayroll.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
//            this.dgvPayroll.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
//            | System.Windows.Forms.AnchorStyles.Left)
//            | System.Windows.Forms.AnchorStyles.Right)));
//            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
//            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
//            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
//            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
//            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
//            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
//            this.dgvPayroll.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
//            this.dgvPayroll.ColumnHeadersHeight = 30;
//            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
//            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
//            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
//            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
//            this.dgvPayroll.DefaultCellStyle = dataGridViewCellStyle3;
//            this.dgvPayroll.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
//            this.dgvPayroll.Location = new System.Drawing.Point(20, 180);
//            this.dgvPayroll.Name = "dgvPayroll";
//            this.dgvPayroll.ReadOnly = true;
//            this.dgvPayroll.RowHeadersVisible = false;
//            this.dgvPayroll.Size = new System.Drawing.Size(860, 360);
//            this.dgvPayroll.TabIndex = 12;
//            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
//            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.Font = null;
//            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
//            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
//            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
//            this.dgvPayroll.ThemeStyle.BackColor = System.Drawing.Color.White;
//            this.dgvPayroll.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
//            this.dgvPayroll.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
//            this.dgvPayroll.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
//            this.dgvPayroll.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.dgvPayroll.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
//            this.dgvPayroll.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
//            this.dgvPayroll.ThemeStyle.HeaderStyle.Height = 30;
//            this.dgvPayroll.ThemeStyle.ReadOnly = true;
//            this.dgvPayroll.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
//            this.dgvPayroll.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
//            this.dgvPayroll.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.dgvPayroll.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            this.dgvPayroll.ThemeStyle.RowsStyle.Height = 22;
//            this.dgvPayroll.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
//            this.dgvPayroll.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            // 
//            // lblTotal
//            // 
//            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
//            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
//            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
//            this.lblTotal.Location = new System.Drawing.Point(20, 555);
//            this.lblTotal.Name = "lblTotal";
//            this.lblTotal.Size = new System.Drawing.Size(231, 19);
//            this.lblTotal.TabIndex = 13;
//            this.lblTotal.Text = "Total Employees: 0 | Total: ₱0.00";
//            // 
//            // lblStatus
//            // 
//            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
//            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
//            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
//            this.lblStatus.Location = new System.Drawing.Point(680, 557);
//            this.lblStatus.Name = "lblStatus";
//            this.lblStatus.Size = new System.Drawing.Size(95, 17);
//            this.lblStatus.TabIndex = 14;
//            this.lblStatus.Text = "Status: Waiting...";
//            // 
//            // Payroll
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.Controls.Add(this.mainPanel);
//            this.Name = "Payroll";
//            this.Size = new System.Drawing.Size(900, 600);
//            this.mainPanel.ResumeLayout(false);
//            this.mainPanel.PerformLayout();
//            this.headerPanel.ResumeLayout(false);
//            this.headerPanel.PerformLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).EndInit();
//            this.ResumeLayout(false);
//        }
//    }
//}



using Guna.UI2.WinForms;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System;

namespace Siticone_hrms.AppUserControl
{
    partial class Payroll
    {
        private IContainer components = null;
        private Guna2Panel mainPanel;
        private Guna2GradientPanel headerPanel;
        private Guna2HtmlLabel lblTitle;
        private Guna2DateTimePicker dtpFrom;
        private Guna2DateTimePicker dtpTo;
        private Guna2Button btnLoadData;
        private Guna2Button btnGenerate;
        private Guna2Button btnViewPast;
        private Guna2DataGridView dgvPayroll;
        private Guna2HtmlLabel lblTotal;
        private Guna2HtmlLabel lblStatus;
        private Guna2Button btnExport;
        private Guna2Button btnRelease;
        private Guna2TextBox txtSearch;
        private Guna2ComboBox cmbFilter;
        private Guna2HtmlLabel lblSearch;
        private Guna2Button btnViewContributions;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.mainPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.btnViewContribution = new Guna.UI2.WinForms.Guna2Button();
            this.btnPrint = new Guna.UI2.WinForms.Guna2Button();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblStatus = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTotal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dgvPayroll = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnRelease = new Guna.UI2.WinForms.Guna2Button();
            this.btnExport = new Guna.UI2.WinForms.Guna2Button();
            this.lblSearch = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbFilter = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnViewPast = new Guna.UI2.WinForms.Guna2Button();
            this.btnGenerate = new Guna.UI2.WinForms.Guna2Button();
            this.btnLoadData = new Guna.UI2.WinForms.Guna2Button();
            this.dtpTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dtpFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.headerPanel = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnViewContributions = new Guna.UI2.WinForms.Guna2Button();
            this.mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.Controls.Add(this.btnViewContribution);
            this.mainPanel.Controls.Add(this.btnPrint);
            this.mainPanel.Controls.Add(this.guna2HtmlLabel2);
            this.mainPanel.Controls.Add(this.guna2HtmlLabel1);
            this.mainPanel.Controls.Add(this.lblStatus);
            this.mainPanel.Controls.Add(this.lblTotal);
            this.mainPanel.Controls.Add(this.dgvPayroll);
            this.mainPanel.Controls.Add(this.btnRelease);
            this.mainPanel.Controls.Add(this.btnExport);
            this.mainPanel.Controls.Add(this.lblSearch);
            this.mainPanel.Controls.Add(this.txtSearch);
            this.mainPanel.Controls.Add(this.cmbFilter);
            this.mainPanel.Controls.Add(this.btnViewPast);
            this.mainPanel.Controls.Add(this.btnGenerate);
            this.mainPanel.Controls.Add(this.btnLoadData);
            this.mainPanel.Controls.Add(this.dtpTo);
            this.mainPanel.Controls.Add(this.dtpFrom);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Controls.Add(this.btnViewContributions);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(900, 600);
            this.mainPanel.TabIndex = 0;
            // 
            // btnViewContribution
            // 
            this.btnViewContribution.BorderColor = System.Drawing.Color.Transparent;
            this.btnViewContribution.BorderRadius = 5;
            this.btnViewContribution.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnViewContribution.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnViewContribution.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnViewContribution.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnViewContribution.FillColor = System.Drawing.Color.Blue;
            this.btnViewContribution.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnViewContribution.ForeColor = System.Drawing.Color.White;
            this.btnViewContribution.Location = new System.Drawing.Point(757, 91);
            this.btnViewContribution.Name = "btnViewContribution";
            this.btnViewContribution.Size = new System.Drawing.Size(134, 36);
            this.btnViewContribution.TabIndex = 18;
            this.btnViewContribution.Text = "View Contributions";
            this.btnViewContribution.Click += new System.EventHandler(this.BtnViewContribution_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BorderColor = System.Drawing.Color.Transparent;
            this.btnPrint.BorderRadius = 5;
            this.btnPrint.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPrint.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPrint.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPrint.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPrint.FillColor = System.Drawing.Color.Blue;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(518, 91);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(117, 36);
            this.btnPrint.TabIndex = 17;
            this.btnPrint.Text = "Print All Payslips";
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(208, 96);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(23, 23);
            this.guna2HtmlLabel2.TabIndex = 16;
            this.guna2HtmlLabel2.Text = "To:";
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(6, 96);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(43, 23);
            this.guna2HtmlLabel1.TabIndex = 15;
            this.guna2HtmlLabel1.Text = "From:";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStatus.Location = new System.Drawing.Point(556, 557);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(91, 17);
            this.lblStatus.TabIndex = 14;
            this.lblStatus.Text = "Status: Waiting...";
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(20, 555);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(205, 19);
            this.lblTotal.TabIndex = 13;
            this.lblTotal.Text = "Total Employees: 0 | Total: ₱0.00";
            // 
            // dgvPayroll
            // 
            this.dgvPayroll.AllowUserToAddRows = false;
            this.dgvPayroll.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvPayroll.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPayroll.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPayroll.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPayroll.ColumnHeadersHeight = 30;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPayroll.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPayroll.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvPayroll.Location = new System.Drawing.Point(20, 180);
            this.dgvPayroll.Name = "dgvPayroll";
            this.dgvPayroll.ReadOnly = true;
            this.dgvPayroll.RowHeadersVisible = false;
            this.dgvPayroll.Size = new System.Drawing.Size(860, 360);
            this.dgvPayroll.TabIndex = 12;
            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvPayroll.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvPayroll.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvPayroll.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvPayroll.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPayroll.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPayroll.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPayroll.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPayroll.ThemeStyle.HeaderStyle.Height = 30;
            this.dgvPayroll.ThemeStyle.ReadOnly = true;
            this.dgvPayroll.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvPayroll.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPayroll.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPayroll.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvPayroll.ThemeStyle.RowsStyle.Height = 22;
            this.dgvPayroll.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvPayroll.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // btnRelease
            // 
            this.btnRelease.BorderColor = System.Drawing.Color.Transparent;
            this.btnRelease.BorderRadius = 17;
            this.btnRelease.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRelease.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRelease.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRelease.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRelease.FillColor = System.Drawing.Color.Blue;
            this.btnRelease.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRelease.ForeColor = System.Drawing.Color.White;
            this.btnRelease.Location = new System.Drawing.Point(652, 138);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(100, 36);
            this.btnRelease.TabIndex = 11;
            this.btnRelease.Text = "Release";
            // 
            // btnExport
            // 
            this.btnExport.BorderColor = System.Drawing.Color.Transparent;
            this.btnExport.BorderRadius = 5;
            this.btnExport.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnExport.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnExport.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnExport.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnExport.FillColor = System.Drawing.Color.Blue;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(645, 91);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 36);
            this.btnExport.TabIndex = 10;
            this.btnExport.Text = "Export";
            // 
            // lblSearch
            // 
            this.lblSearch.BackColor = System.Drawing.Color.Transparent;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.Location = new System.Drawing.Point(226, 146);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(41, 17);
            this.lblSearch.TabIndex = 8;
            this.lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderRadius = 5;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "";
            this.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearch.Location = new System.Drawing.Point(273, 138);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search employee...";
            this.txtSearch.SelectedText = "";
            this.txtSearch.Size = new System.Drawing.Size(250, 36);
            this.txtSearch.TabIndex = 7;
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);
            // 
            // cmbFilter
            // 
            this.cmbFilter.BackColor = System.Drawing.Color.Transparent;
            this.cmbFilter.BorderRadius = 5;
            this.cmbFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbFilter.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbFilter.ItemHeight = 30;
            this.cmbFilter.Items.AddRange(new object[] {
            "All Employees"});
            this.cmbFilter.Location = new System.Drawing.Point(20, 136);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(200, 36);
            this.cmbFilter.StartIndex = 0;
            this.cmbFilter.TabIndex = 6;
            // 
            // btnViewPast
            // 
            this.btnViewPast.BorderColor = System.Drawing.Color.Transparent;
            this.btnViewPast.BorderRadius = 5;
            this.btnViewPast.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnViewPast.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnViewPast.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnViewPast.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnViewPast.FillColor = System.Drawing.Color.Blue;
            this.btnViewPast.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnViewPast.ForeColor = System.Drawing.Color.White;
            this.btnViewPast.Location = new System.Drawing.Point(763, 138);
            this.btnViewPast.Name = "btnViewPast";
            this.btnViewPast.Size = new System.Drawing.Size(100, 36);
            this.btnViewPast.TabIndex = 5;
            this.btnViewPast.Text = "View Past";
            // 
            // btnGenerate
            // 
            this.btnGenerate.BorderColor = System.Drawing.Color.Transparent;
            this.btnGenerate.BorderRadius = 5;
            this.btnGenerate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGenerate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGenerate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGenerate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGenerate.FillColor = System.Drawing.Color.Blue;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(539, 138);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(100, 36);
            this.btnGenerate.TabIndex = 4;
            this.btnGenerate.Text = "Generate";
            // 
            // btnLoadData
            // 
            this.btnLoadData.BorderColor = System.Drawing.Color.Transparent;
            this.btnLoadData.BorderRadius = 5;
            this.btnLoadData.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLoadData.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLoadData.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLoadData.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLoadData.FillColor = System.Drawing.Color.Blue;
            this.btnLoadData.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLoadData.ForeColor = System.Drawing.Color.White;
            this.btnLoadData.Location = new System.Drawing.Point(403, 91);
            this.btnLoadData.Name = "btnLoadData";
            this.btnLoadData.Size = new System.Drawing.Size(100, 36);
            this.btnLoadData.TabIndex = 3;
            this.btnLoadData.Text = "Load Data";
            // 
            // dtpTo
            // 
            this.dtpTo.BorderRadius = 5;
            this.dtpTo.Checked = true;
            this.dtpTo.FillColor = System.Drawing.Color.Aqua;
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(237, 91);
            this.dtpTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(150, 36);
            this.dtpTo.TabIndex = 2;
            this.dtpTo.Value = new System.DateTime(2025, 12, 26, 0, 0, 0, 0);
            // 
            // dtpFrom
            // 
            this.dtpFrom.BorderRadius = 5;
            this.dtpFrom.Checked = true;
            this.dtpFrom.FillColor = System.Drawing.Color.Aqua;
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(52, 91);
            this.dtpFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(150, 36);
            this.dtpFrom.TabIndex = 1;
            this.dtpFrom.Value = new System.DateTime(2025, 12, 26, 0, 0, 0, 0);
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.headerPanel.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(900, 69);
            this.headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(241, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Payroll Management";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.White;
            this.lblSubtitle.Location = new System.Drawing.Point(18, 40);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(376, 20);
            this.lblSubtitle.TabIndex = 5;
            this.lblSubtitle.Text = "Monitor payroll calculations, deductions, and pay status";
            // 
            // btnViewContributions
            // 
            this.btnViewContributions.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnViewContributions.ForeColor = System.Drawing.Color.White;
            this.btnViewContributions.Location = new System.Drawing.Point(0, 0);
            this.btnViewContributions.Name = "btnViewContributions";
            this.btnViewContributions.Size = new System.Drawing.Size(180, 45);
            this.btnViewContributions.TabIndex = 0;
            // 
            // Payroll
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.mainPanel);
            this.Name = "Payroll";
            this.Size = new System.Drawing.Size(900, 600);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        private Guna2HtmlLabel guna2HtmlLabel1;
        private Guna2HtmlLabel guna2HtmlLabel2;
        private Label lblSubtitle;
        private Guna2Button btnPrint;
        private Guna2Button btnViewContribution;
    }
}




