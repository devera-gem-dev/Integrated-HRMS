//using System;
//using System.ComponentModel;
//using System.Drawing;
//using System.Windows.Forms;
//using Guna.UI2.WinForms;

//namespace Siticone_hrms.AppUserControl
//{
//    partial class AttendanceRecord
//    {
//        private IContainer components = null;

//        private Guna2Panel headerPanel;
//        private Guna2Panel contentPanel;
//        private Guna2HtmlLabel lblTitle;
//        private Guna2DateTimePicker datePicker;
//        private Guna2Button btnRefresh;
//        private Guna2Button btnExport;
//        private Guna2DataGridView dgvAttendance;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//                components.Dispose();
//            base.Dispose(disposing);
//        }

//        private void InitializeComponent()
//        {
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
//            this.headerPanel = new Guna.UI2.WinForms.Guna2Panel();
//            this.lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.datePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
//            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
//            this.btnExport = new Guna.UI2.WinForms.Guna2Button();
//            this.contentPanel = new Guna.UI2.WinForms.Guna2Panel();
//            this.dgvAttendance = new Guna.UI2.WinForms.Guna2DataGridView();
//            this.ToolTip1 = new Guna.UI2.WinForms.Guna2HtmlToolTip();
//            this.headerPanel.SuspendLayout();
//            this.contentPanel.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // headerPanel
//            // 
//            this.headerPanel.BackColor = System.Drawing.Color.Crimson;
//            this.headerPanel.Controls.Add(this.lblTitle);
//            this.headerPanel.Controls.Add(this.datePicker);
//            this.headerPanel.Controls.Add(this.btnRefresh);
//            this.headerPanel.Controls.Add(this.btnExport);
//            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
//            this.headerPanel.Location = new System.Drawing.Point(0, 0);
//            this.headerPanel.Name = "headerPanel";
//            this.headerPanel.Size = new System.Drawing.Size(900, 80);
//            this.headerPanel.TabIndex = 1;
//            // 
//            // lblTitle
//            // 
//            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
//            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
//            this.lblTitle.ForeColor = System.Drawing.Color.White;
//            this.lblTitle.Location = new System.Drawing.Point(20, 25);
//            this.lblTitle.Name = "lblTitle";
//            this.lblTitle.Size = new System.Drawing.Size(200, 32);
//            this.lblTitle.TabIndex = 0;
//            this.lblTitle.Text = "Attendance Records";
//            // 
//            // datePicker
//            // 
//            this.datePicker.BorderRadius = 8;
//            this.datePicker.Checked = true;
//            this.datePicker.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.datePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
//            this.datePicker.Location = new System.Drawing.Point(320, 25);
//            this.datePicker.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
//            this.datePicker.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
//            this.datePicker.Name = "datePicker";
//            this.datePicker.Size = new System.Drawing.Size(150, 36);
//            this.datePicker.TabIndex = 1;
//            this.datePicker.Value = new System.DateTime(2025, 12, 20, 18, 29, 36, 99);
//            // 
//            // btnRefresh
//            // 
//            this.btnRefresh.BorderRadius = 8;
//            this.btnRefresh.FillColor = System.Drawing.Color.White;
//            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnRefresh.ForeColor = System.Drawing.Color.Crimson;
//            this.btnRefresh.Location = new System.Drawing.Point(490, 25);
//            this.btnRefresh.Name = "btnRefresh";
//            this.btnRefresh.Size = new System.Drawing.Size(90, 36);
//            this.btnRefresh.TabIndex = 2;
//            this.btnRefresh.Text = "Refresh";
//            // 
//            // btnExport
//            // 
//            this.btnExport.BorderRadius = 8;
//            this.btnExport.FillColor = System.Drawing.Color.White;
//            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnExport.ForeColor = System.Drawing.Color.Crimson;
//            this.btnExport.Location = new System.Drawing.Point(590, 25);
//            this.btnExport.Name = "btnExport";
//            this.btnExport.Size = new System.Drawing.Size(90, 36);
//            this.btnExport.TabIndex = 3;
//            this.btnExport.Text = "Export";
//            // 
//            // contentPanel
//            // 
//            this.contentPanel.BackColor = System.Drawing.Color.WhiteSmoke;
//            this.contentPanel.Controls.Add(this.dgvAttendance);
//            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.contentPanel.Location = new System.Drawing.Point(0, 80);
//            this.contentPanel.Name = "contentPanel";
//            this.contentPanel.Padding = new System.Windows.Forms.Padding(20);
//            this.contentPanel.Size = new System.Drawing.Size(900, 460);
//            this.contentPanel.TabIndex = 0;
//            // 
//            // dgvAttendance
//            // 
//            this.dgvAttendance.AllowUserToAddRows = false;
//            this.dgvAttendance.AllowUserToDeleteRows = false;
//            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
//            this.dgvAttendance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
//            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
//            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Crimson;
//            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
//            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
//            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
//            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
//            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
//            this.dgvAttendance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
//            this.dgvAttendance.ColumnHeadersHeight = 40;
//            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
//            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
//            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
//            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
//            this.dgvAttendance.DefaultCellStyle = dataGridViewCellStyle3;
//            this.dgvAttendance.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.dgvAttendance.GridColor = System.Drawing.Color.LightGray;
//            this.dgvAttendance.Location = new System.Drawing.Point(20, 20);
//            this.dgvAttendance.Name = "dgvAttendance";
//            this.dgvAttendance.RowHeadersVisible = false;
//            this.dgvAttendance.RowTemplate.Height = 36;
//            this.dgvAttendance.Size = new System.Drawing.Size(860, 420);
//            this.dgvAttendance.TabIndex = 0;
//            this.dgvAttendance.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
//            this.dgvAttendance.ThemeStyle.AlternatingRowsStyle.Font = null;
//            this.dgvAttendance.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
//            this.dgvAttendance.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
//            this.dgvAttendance.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
//            this.dgvAttendance.ThemeStyle.BackColor = System.Drawing.Color.White;
//            this.dgvAttendance.ThemeStyle.GridColor = System.Drawing.Color.LightGray;
//            this.dgvAttendance.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.Crimson;
//            this.dgvAttendance.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
//            this.dgvAttendance.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
//            this.dgvAttendance.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
//            this.dgvAttendance.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
//            this.dgvAttendance.ThemeStyle.HeaderStyle.Height = 40;
//            this.dgvAttendance.ThemeStyle.ReadOnly = false;
//            this.dgvAttendance.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
//            this.dgvAttendance.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
//            this.dgvAttendance.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.dgvAttendance.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            this.dgvAttendance.ThemeStyle.RowsStyle.Height = 36;
//            this.dgvAttendance.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
//            this.dgvAttendance.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
//            // 
//            // ToolTip1
//            // 
//            this.ToolTip1.AllowLinksHandling = true;
//            this.ToolTip1.MaximumSize = new System.Drawing.Size(0, 0);
//            // 
//            // AttendanceRecord
//            // 
//            this.Controls.Add(this.contentPanel);
//            this.Controls.Add(this.headerPanel);
//            this.Name = "AttendanceRecord";
//            this.Size = new System.Drawing.Size(900, 540);
//            this.headerPanel.ResumeLayout(false);
//            this.headerPanel.PerformLayout();
//            this.contentPanel.ResumeLayout(false);
//            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).EndInit();
//            this.ResumeLayout(false);

//        }

//        private Guna2HtmlToolTip ToolTip1;
//    }
//}




using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms.AppUserControl
{
    partial class AttendanceRecord
    {
        private IContainer components = null;
        private Guna2Panel headerPanel;
        private Guna2DateTimePicker datePicker;
        private Guna2Button btnRefresh;
        private Guna2Button btnExport;
        private Guna2Panel contentPanel;
        private Guna2DataGridView dgvAttendance;
        private Guna2HtmlToolTip ToolTip1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.headerPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2GradientPanel1 = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.datePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.btnExport = new Guna.UI2.WinForms.Guna2Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.contentPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvAttendance = new Guna.UI2.WinForms.Guna2DataGridView();
            this.ToolTip1 = new Guna.UI2.WinForms.Guna2HtmlToolTip();
            this.headerPanel.SuspendLayout();
            this.guna2GradientPanel1.SuspendLayout();
            this.contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).BeginInit();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.Crimson;
            this.headerPanel.Controls.Add(this.guna2GradientPanel1);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(900, 80);
            this.headerPanel.TabIndex = 1;
            // 
            // guna2GradientPanel1
            // 
            this.guna2GradientPanel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2GradientPanel1.Controls.Add(this.datePicker);
            this.guna2GradientPanel1.Controls.Add(this.label1);
            this.guna2GradientPanel1.Controls.Add(this.btnRefresh);
            this.guna2GradientPanel1.Controls.Add(this.btnExport);
            this.guna2GradientPanel1.Controls.Add(this.lblSubtitle);
            this.guna2GradientPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2GradientPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.guna2GradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.guna2GradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2GradientPanel1.Name = "guna2GradientPanel1";
            this.guna2GradientPanel1.Size = new System.Drawing.Size(900, 81);
            this.guna2GradientPanel1.TabIndex = 4;
            // 
            // datePicker
            // 
            this.datePicker.BackColor = System.Drawing.Color.Transparent;
            this.datePicker.BorderRadius = 8;
            this.datePicker.Checked = true;
            this.datePicker.FillColor = System.Drawing.Color.Aqua;
            this.datePicker.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.datePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datePicker.Location = new System.Drawing.Point(481, 26);
            this.datePicker.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.datePicker.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.datePicker.Name = "datePicker";
            this.datePicker.Size = new System.Drawing.Size(122, 39);
            this.datePicker.TabIndex = 1;
            this.datePicker.Value = new System.DateTime(2025, 12, 21, 15, 15, 41, 27);
            this.datePicker.ValueChanged += new System.EventHandler(this.datePicker_ValueChanged_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(11, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Attendance Records";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.Transparent;
            this.btnRefresh.BorderRadius = 8;
            this.btnRefresh.FillColor = System.Drawing.Color.Blue;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(634, 26);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(116, 39);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click_1);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.Transparent;
            this.btnExport.BorderRadius = 8;
            this.btnExport.FillColor = System.Drawing.Color.Blue;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(764, 26);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(116, 39);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "Export";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click_1);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.White;
            this.lblSubtitle.Location = new System.Drawing.Point(16, 45);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(384, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Track employee attendance, time entries, and work hours";
            // 
            // contentPanel
            // 
            this.contentPanel.Controls.Add(this.dgvAttendance);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 80);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(20);
            this.contentPanel.Size = new System.Drawing.Size(900, 460);
            this.contentPanel.TabIndex = 0;
            // 
            // dgvAttendance
            // 
            this.dgvAttendance.AllowUserToAddRows = false;
            this.dgvAttendance.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            this.dgvAttendance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAttendance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAttendance.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvAttendance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAttendance.GridColor = System.Drawing.Color.LightGray;
            this.dgvAttendance.Location = new System.Drawing.Point(20, 20);
            this.dgvAttendance.Name = "dgvAttendance";
            this.dgvAttendance.RowHeadersVisible = false;
            this.dgvAttendance.RowTemplate.Height = 36;
            this.dgvAttendance.Size = new System.Drawing.Size(860, 420);
            this.dgvAttendance.TabIndex = 0;
            this.dgvAttendance.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAttendance.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvAttendance.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvAttendance.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvAttendance.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvAttendance.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvAttendance.ThemeStyle.GridColor = System.Drawing.Color.LightGray;
            this.dgvAttendance.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvAttendance.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvAttendance.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAttendance.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAttendance.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAttendance.ThemeStyle.HeaderStyle.Height = 23;
            this.dgvAttendance.ThemeStyle.ReadOnly = false;
            this.dgvAttendance.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAttendance.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAttendance.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAttendance.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvAttendance.ThemeStyle.RowsStyle.Height = 36;
            this.dgvAttendance.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAttendance.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // ToolTip1
            // 
            this.ToolTip1.AllowLinksHandling = true;
            this.ToolTip1.MaximumSize = new System.Drawing.Size(0, 0);
            // 
            // AttendanceRecord
            // 
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.headerPanel);
            this.Name = "AttendanceRecord";
            this.Size = new System.Drawing.Size(900, 540);
            this.headerPanel.ResumeLayout(false);
            this.guna2GradientPanel1.ResumeLayout(false);
            this.guna2GradientPanel1.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).EndInit();
            this.ResumeLayout(false);

        }

        private Guna2GradientPanel guna2GradientPanel1;
        private Label label1;
        private Label lblSubtitle;
    }
}



