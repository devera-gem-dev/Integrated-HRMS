//using System.Windows.Forms;

//namespace Siticone_hrms
//{
//    partial class AttendanceEditForm
//    {
//        private System.ComponentModel.IContainer components = null;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        private void InitializeComponent()
//        {
//            this.txtEmployeeID = new System.Windows.Forms.TextBox();
//            this.txtEmployeeName = new System.Windows.Forms.TextBox();
//            this.txtDate = new System.Windows.Forms.TextBox();
//            this.cmbStatus = new System.Windows.Forms.ComboBox();
//            this.txtRemarks = new System.Windows.Forms.TextBox();
//            this.txtEditReason = new System.Windows.Forms.TextBox();
//            this.lblEditReason = new System.Windows.Forms.Label();
//            this.btnSave = new System.Windows.Forms.Button();
//            this.btnCancel = new System.Windows.Forms.Button();
//            this.label1 = new System.Windows.Forms.Label();
//            this.label2 = new System.Windows.Forms.Label();
//            this.dtTimeOut = new SiticoneNetFrameworkUI.SiticoneTimePicker();
//            this.dtTimeIn = new SiticoneNetFrameworkUI.SiticoneTimePicker();
//            this.label3 = new System.Windows.Forms.Label();
//            this.label4 = new System.Windows.Forms.Label();
//            this.label5 = new System.Windows.Forms.Label();
//            this.txtHoursWorked = new SiticoneNetFrameworkUI.SiticoneTextBox();
//            this.SuspendLayout();
//            // 
//            // txtEmployeeID
//            // 
//            this.txtEmployeeID.Location = new System.Drawing.Point(81, 21);
//            this.txtEmployeeID.Name = "txtEmployeeID";
//            this.txtEmployeeID.ReadOnly = true;
//            this.txtEmployeeID.Size = new System.Drawing.Size(322, 20);
//            this.txtEmployeeID.TabIndex = 0;
//            // 
//            // txtEmployeeName
//            // 
//            this.txtEmployeeName.Location = new System.Drawing.Point(81, 52);
//            this.txtEmployeeName.Name = "txtEmployeeName";
//            this.txtEmployeeName.ReadOnly = true;
//            this.txtEmployeeName.Size = new System.Drawing.Size(322, 20);
//            this.txtEmployeeName.TabIndex = 1;
//            // 
//            // txtDate
//            // 
//            this.txtDate.Location = new System.Drawing.Point(81, 81);
//            this.txtDate.Name = "txtDate";
//            this.txtDate.ReadOnly = true;
//            this.txtDate.Size = new System.Drawing.Size(322, 20);
//            this.txtDate.TabIndex = 2;
//            // 
//            // cmbStatus
//            // 
//            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
//            this.cmbStatus.Items.AddRange(new object[] {
//            "Present",
//            "Absent",
//            "Late",
//            "Undertime",
//            "Late and Undertime",
//            ""});
//            this.cmbStatus.Location = new System.Drawing.Point(81, 305);
//            this.cmbStatus.Name = "cmbStatus";
//            this.cmbStatus.Size = new System.Drawing.Size(200, 21);
//            this.cmbStatus.TabIndex = 5;
//            // 
//            // txtRemarks
//            // 
//            this.txtRemarks.Location = new System.Drawing.Point(81, 345);
//            this.txtRemarks.Multiline = true;
//            this.txtRemarks.Name = "txtRemarks";
//            this.txtRemarks.Size = new System.Drawing.Size(322, 34);
//            this.txtRemarks.TabIndex = 6;
//            // 
//            // txtEditReason
//            // 
//            this.txtEditReason.Location = new System.Drawing.Point(81, 398);
//            this.txtEditReason.Multiline = true;
//            this.txtEditReason.Name = "txtEditReason";
//            this.txtEditReason.Size = new System.Drawing.Size(322, 45);
//            this.txtEditReason.TabIndex = 8;
//            // 
//            // lblEditReason
//            // 
//            this.lblEditReason.AutoSize = true;
//            this.lblEditReason.Location = new System.Drawing.Point(82, 382);
//            this.lblEditReason.Name = "lblEditReason";
//            this.lblEditReason.Size = new System.Drawing.Size(115, 13);
//            this.lblEditReason.TabIndex = 7;
//            this.lblEditReason.Text = "Edit Reason (required):";
//            // 
//            // btnSave
//            // 
//            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
//            this.btnSave.Location = new System.Drawing.Point(120, 445);
//            this.btnSave.Name = "btnSave";
//            this.btnSave.Size = new System.Drawing.Size(108, 42);
//            this.btnSave.TabIndex = 9;
//            this.btnSave.Text = "Save";
//            this.btnSave.UseVisualStyleBackColor = false;
//            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
//            // 
//            // btnCancel
//            // 
//            this.btnCancel.BackColor = System.Drawing.Color.Yellow;
//            this.btnCancel.Location = new System.Drawing.Point(242, 445);
//            this.btnCancel.Name = "btnCancel";
//            this.btnCancel.Size = new System.Drawing.Size(108, 42);
//            this.btnCancel.TabIndex = 10;
//            this.btnCancel.Text = "Cancel";
//            this.btnCancel.UseVisualStyleBackColor = false;
//            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
//            // 
//            // label1
//            // 
//            this.label1.AutoSize = true;
//            this.label1.Location = new System.Drawing.Point(81, 329);
//            this.label1.Name = "label1";
//            this.label1.Size = new System.Drawing.Size(52, 13);
//            this.label1.TabIndex = 11;
//            this.label1.Text = "Remarks:";
//            // 
//            // label2
//            // 
//            this.label2.AutoSize = true;
//            this.label2.Location = new System.Drawing.Point(78, 287);
//            this.label2.Name = "label2";
//            this.label2.Size = new System.Drawing.Size(40, 13);
//            this.label2.TabIndex = 12;
//            this.label2.Text = "Status:";
//            // 
//            // dtTimeOut
//            // 
//            this.dtTimeOut.ActiveComponent = SiticoneNetFrameworkUI.SiticoneTimePicker.TimeComponent.Hour;
//            this.dtTimeOut.ActiveComponentColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
//            this.dtTimeOut.ArrowSpacing = 10;
//            this.dtTimeOut.AutoCloseOnSelection = true;
//            this.dtTimeOut.BackColor = System.Drawing.Color.Transparent;
//            this.dtTimeOut.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(150)))), ((int)(((byte)(200)))));
//            this.dtTimeOut.BorderThickness = 2;
//            this.dtTimeOut.ChevronColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(200)))));
//            this.dtTimeOut.ChevronSize = 8;
//            this.dtTimeOut.CornerRadiusBottomLeft = 8;
//            this.dtTimeOut.CornerRadiusBottomRight = 8;
//            this.dtTimeOut.CornerRadiusTopLeft = 8;
//            this.dtTimeOut.CornerRadiusTopRight = 8;
//            this.dtTimeOut.DropdownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(250)))), ((int)(((byte)(255)))));
//            this.dtTimeOut.DropdownBackgroundImage = null;
//            this.dtTimeOut.DropdownPadding = 8;
//            this.dtTimeOut.DropdownTopAligned = false;
//            this.dtTimeOut.DropdownTransparent = false;
//            this.dtTimeOut.Hour = 12;
//            this.dtTimeOut.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
//            this.dtTimeOut.IsAM = true;
//            this.dtTimeOut.ItemCornerRadius = 4;
//            this.dtTimeOut.ItemDividerColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
//            this.dtTimeOut.ItemHeight = 32;
//            this.dtTimeOut.ItemPadding = new System.Windows.Forms.Padding(8, 2, 8, 2);
//            this.dtTimeOut.KeyboardNavigationEnabled = true;
//            this.dtTimeOut.Location = new System.Drawing.Point(81, 192);
//            this.dtTimeOut.Minute = 0;
//            this.dtTimeOut.Name = "dtTimeOut";
//            this.dtTimeOut.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(100)))), ((int)(((byte)(150)))), ((int)(((byte)(200)))));
//            this.dtTimeOut.RippleDuration = 300;
//            this.dtTimeOut.RippleEnabled = true;
//            this.dtTimeOut.RippleOpacity = 64;
//            this.dtTimeOut.RippleSpeed = 15;
//            this.dtTimeOut.ScrollbarColor = System.Drawing.SystemColors.ScrollBar;
//            this.dtTimeOut.ScrollbarHoverColor = System.Drawing.SystemColors.ControlDark;
//            this.dtTimeOut.ScrollbarThumbColor = System.Drawing.SystemColors.ControlDark;
//            this.dtTimeOut.ScrollbarThumbHoverColor = System.Drawing.SystemColors.ControlDarkDark;
//            this.dtTimeOut.Second = 0;
//            this.dtTimeOut.SelectedItemBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
//            this.dtTimeOut.SelectedTextColor = System.Drawing.Color.White;
//            this.dtTimeOut.SeparatorColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(150)))), ((int)(((byte)(180)))));
//            this.dtTimeOut.ShowBorder = false;
//            this.dtTimeOut.ShowItemDividers = true;
//            this.dtTimeOut.Size = new System.Drawing.Size(150, 40);
//            this.dtTimeOut.TabIndex = 13;
//            this.dtTimeOut.Text = "siticoneTimePicker1";
//            this.dtTimeOut.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
//            this.dtTimeOut.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
//            this.dtTimeOut.TimeFont = new System.Drawing.Font("Segoe UI", 9F);
//            this.dtTimeOut.TimeFormat = "h:mm tt";
//            this.dtTimeOut.TimePickerBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
//            this.dtTimeOut.ToggleDropdownKey = System.Windows.Forms.Keys.Space;
//            this.dtTimeOut.TransparentBackground = false;
//            // 
//            // dtTimeIn
//            // 
//            this.dtTimeIn.ActiveComponent = SiticoneNetFrameworkUI.SiticoneTimePicker.TimeComponent.Hour;
//            this.dtTimeIn.ActiveComponentColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
//            this.dtTimeIn.ArrowSpacing = 10;
//            this.dtTimeIn.AutoCloseOnSelection = true;
//            this.dtTimeIn.BackColor = System.Drawing.Color.Transparent;
//            this.dtTimeIn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(150)))), ((int)(((byte)(200)))));
//            this.dtTimeIn.BorderThickness = 2;
//            this.dtTimeIn.ChevronColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(200)))));
//            this.dtTimeIn.ChevronSize = 8;
//            this.dtTimeIn.CornerRadiusBottomLeft = 8;
//            this.dtTimeIn.CornerRadiusBottomRight = 8;
//            this.dtTimeIn.CornerRadiusTopLeft = 8;
//            this.dtTimeIn.CornerRadiusTopRight = 8;
//            this.dtTimeIn.DropdownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(250)))), ((int)(((byte)(255)))));
//            this.dtTimeIn.DropdownBackgroundImage = null;
//            this.dtTimeIn.DropdownPadding = 8;
//            this.dtTimeIn.DropdownTopAligned = false;
//            this.dtTimeIn.DropdownTransparent = false;
//            this.dtTimeIn.Hour = 12;
//            this.dtTimeIn.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
//            this.dtTimeIn.IsAM = true;
//            this.dtTimeIn.ItemCornerRadius = 4;
//            this.dtTimeIn.ItemDividerColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
//            this.dtTimeIn.ItemHeight = 32;
//            this.dtTimeIn.ItemPadding = new System.Windows.Forms.Padding(8, 2, 8, 2);
//            this.dtTimeIn.KeyboardNavigationEnabled = true;
//            this.dtTimeIn.Location = new System.Drawing.Point(81, 126);
//            this.dtTimeIn.Minute = 0;
//            this.dtTimeIn.Name = "dtTimeIn";
//            this.dtTimeIn.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(100)))), ((int)(((byte)(150)))), ((int)(((byte)(200)))));
//            this.dtTimeIn.RippleDuration = 300;
//            this.dtTimeIn.RippleEnabled = true;
//            this.dtTimeIn.RippleOpacity = 64;
//            this.dtTimeIn.RippleSpeed = 15;
//            this.dtTimeIn.ScrollbarColor = System.Drawing.SystemColors.ScrollBar;
//            this.dtTimeIn.ScrollbarHoverColor = System.Drawing.SystemColors.ControlDark;
//            this.dtTimeIn.ScrollbarThumbColor = System.Drawing.SystemColors.ControlDark;
//            this.dtTimeIn.ScrollbarThumbHoverColor = System.Drawing.SystemColors.ControlDarkDark;
//            this.dtTimeIn.Second = 0;
//            this.dtTimeIn.SelectedItemBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
//            this.dtTimeIn.SelectedTextColor = System.Drawing.Color.White;
//            this.dtTimeIn.SeparatorColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(150)))), ((int)(((byte)(180)))));
//            this.dtTimeIn.ShowBorder = false;
//            this.dtTimeIn.ShowItemDividers = true;
//            this.dtTimeIn.Size = new System.Drawing.Size(150, 40);
//            this.dtTimeIn.TabIndex = 14;
//            this.dtTimeIn.Text = "siticoneTimePicker1";
//            this.dtTimeIn.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
//            this.dtTimeIn.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
//            this.dtTimeIn.TimeFont = new System.Drawing.Font("Segoe UI", 9F);
//            this.dtTimeIn.TimeFormat = "h:mm tt";
//            this.dtTimeIn.TimePickerBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
//            this.dtTimeIn.ToggleDropdownKey = System.Windows.Forms.Keys.Space;
//            this.dtTimeIn.TransparentBackground = false;
//            // 
//            // label3
//            // 
//            this.label3.AutoSize = true;
//            this.label3.Location = new System.Drawing.Point(81, 173);
//            this.label3.Name = "label3";
//            this.label3.Size = new System.Drawing.Size(53, 13);
//            this.label3.TabIndex = 15;
//            this.label3.Text = "Time Out:";
//            // 
//            // label4
//            // 
//            this.label4.AutoSize = true;
//            this.label4.Location = new System.Drawing.Point(81, 108);
//            this.label4.Name = "label4";
//            this.label4.Size = new System.Drawing.Size(45, 13);
//            this.label4.TabIndex = 16;
//            this.label4.Text = "Time In:";
//            // 
//            // label5
//            // 
//            this.label5.AutoSize = true;
//            this.label5.Location = new System.Drawing.Point(78, 237);
//            this.label5.Name = "label5";
//            this.label5.Size = new System.Drawing.Size(106, 13);
//            this.label5.TabIndex = 18;
//            this.label5.Text = "Total Hours Worked:";
//            // 
//            // txtHoursWorked
//            // 
//            // Guna2TextBox rendering fix
//            this.txtHoursWorked.FillColor1 = System.Drawing.Color.White;
//            this.txtHoursWorked.FillColor2 = System.Drawing.Color.White;
//            this.txtHoursWorked.SolidFillColor = System.Drawing.Color.White;
//            this.txtHoursWorked.BorderColor1 = System.Drawing.Color.LightSlateGray;
//            this.txtHoursWorked.BorderColor2 = System.Drawing.Color.LightSlateGray;
//            this.txtHoursWorked.SolidBorderColor = System.Drawing.Color.LightSlateGray;
//            this.txtHoursWorked.AccessibleDescription = "A customizable text input field.";
//            this.txtHoursWorked.AccessibleName = "Text Box";
//            this.txtHoursWorked.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
//            this.txtHoursWorked.BackColor = System.Drawing.Color.Transparent;
//            this.txtHoursWorked.BlinkCount = 3;
//            this.txtHoursWorked.BlinkShadow = false;
//            this.txtHoursWorked.BorderColor1 = System.Drawing.Color.LightSlateGray;
//            this.txtHoursWorked.BorderColor2 = System.Drawing.Color.LightSlateGray;
//            this.txtHoursWorked.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
//            this.txtHoursWorked.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
//            this.txtHoursWorked.CanShake = true;
//            this.txtHoursWorked.ContinuousBlink = false;
//            this.txtHoursWorked.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtHoursWorked.CursorBlinkRate = 500;
//            this.txtHoursWorked.CursorColor = System.Drawing.Color.Black;
//            this.txtHoursWorked.CursorHeight = 26;
//            this.txtHoursWorked.CursorOffset = 0;
//            this.txtHoursWorked.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
//            this.txtHoursWorked.CursorWidth = 1;
//            this.txtHoursWorked.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
//            this.txtHoursWorked.DisabledBorderColor = System.Drawing.Color.LightGray;
//            this.txtHoursWorked.DisabledTextColor = System.Drawing.Color.Gray;
//            this.txtHoursWorked.EnableDropShadow = false;
//            this.txtHoursWorked.FillColor1 = System.Drawing.Color.White;
//            this.txtHoursWorked.FillColor2 = System.Drawing.Color.White;
//            this.txtHoursWorked.Font = new System.Drawing.Font("Segoe UI", 9.5F);
//            this.txtHoursWorked.ForeColor = System.Drawing.Color.DimGray;
//            this.txtHoursWorked.HoverBorderColor1 = System.Drawing.Color.Gray;
//            this.txtHoursWorked.HoverBorderColor2 = System.Drawing.Color.Gray;
//            this.txtHoursWorked.IsEnabled = true;
//            this.txtHoursWorked.Location = new System.Drawing.Point(81, 254);
//            this.txtHoursWorked.Name = "txtHoursWorked";
//            this.txtHoursWorked.PlaceholderColor = System.Drawing.Color.Gray;
//            this.txtHoursWorked.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
//            this.txtHoursWorked.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
//            this.txtHoursWorked.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
//            this.txtHoursWorked.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
//            this.txtHoursWorked.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
//            this.txtHoursWorked.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
//            this.txtHoursWorked.ShadowAnimationDuration = 1;
//            this.txtHoursWorked.ShadowBlur = 10;
//            this.txtHoursWorked.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
//            this.txtHoursWorked.Size = new System.Drawing.Size(227, 30);
//            this.txtHoursWorked.SolidBorderColor = System.Drawing.Color.LightSlateGray;
//            this.txtHoursWorked.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
//            this.txtHoursWorked.SolidBorderHoverColor = System.Drawing.Color.Gray;
//            this.txtHoursWorked.SolidFillColor = System.Drawing.Color.White;
//            this.txtHoursWorked.TabIndex = 19;
//            this.txtHoursWorked.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
//            this.txtHoursWorked.ValidationErrorMessage = "Invalid input.";
//            this.txtHoursWorked.ValidationFunction = null;
//            // 
//            // AttendanceEditForm
//            // 
//            this.ClientSize = new System.Drawing.Size(496, 491);
//            this.Controls.Add(this.txtHoursWorked);
//            this.Controls.Add(this.label5);
//            this.Controls.Add(this.label4);
//            this.Controls.Add(this.label3);
//            this.Controls.Add(this.dtTimeIn);
//            this.Controls.Add(this.dtTimeOut);
//            this.Controls.Add(this.label2);
//            this.Controls.Add(this.label1);
//            this.Controls.Add(this.txtEmployeeID);
//            this.Controls.Add(this.txtEmployeeName);
//            this.Controls.Add(this.txtDate);
//            this.Controls.Add(this.cmbStatus);
//            this.Controls.Add(this.txtRemarks);
//            this.Controls.Add(this.lblEditReason);
//            this.Controls.Add(this.txtEditReason);
//            this.Controls.Add(this.btnSave);
//            this.Controls.Add(this.btnCancel);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.Name = "AttendanceEditForm";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
//            this.Text = "Edit Attendance";
//            this.Load += new System.EventHandler(this.AttendanceEditForm_Load);
//            this.ResumeLayout(false);
//            this.PerformLayout();

//        }

//        #endregion

//        private System.Windows.Forms.TextBox txtEmployeeID;
//        private System.Windows.Forms.TextBox txtEmployeeName;
//        private System.Windows.Forms.TextBox txtDate;
//        private System.Windows.Forms.ComboBox cmbStatus;
//        private System.Windows.Forms.TextBox txtRemarks;

//        // ✅ NEW
//        private System.Windows.Forms.TextBox txtEditReason;
//        private System.Windows.Forms.Label lblEditReason;

//        private System.Windows.Forms.Button btnSave;
//        private System.Windows.Forms.Button btnCancel;
//        private System.Windows.Forms.Label label1;
//        private System.Windows.Forms.Label label2;
//        private SiticoneNetFrameworkUI.SiticoneTimePicker dtTimeOut;
//        private SiticoneNetFrameworkUI.SiticoneTimePicker dtTimeIn;
//        private System.Windows.Forms.Label label3;
//        private System.Windows.Forms.Label label4;
//        private System.Windows.Forms.Label label5;
//        private SiticoneNetFrameworkUI.SiticoneTextBox txtHoursWorked;
//    }
//}



//gumagana kapartner ni claude bago edit and dtTimeIn and Out time picker

//using System;
//using System.Windows.Forms;
//using SiticoneNetFrameworkUI;

//namespace Siticone_hrms
//{
//    partial class AttendanceEditForm
//    {
//        private System.ComponentModel.IContainer components = null;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null)) components.Dispose();
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        private void InitializeComponent()
//        {
//            this.txtEmployeeID = new System.Windows.Forms.TextBox();
//            this.txtEmployeeName = new System.Windows.Forms.TextBox();
//            this.txtDate = new System.Windows.Forms.TextBox();
//            this.cmbStatus = new System.Windows.Forms.ComboBox();
//            this.txtRemarks = new System.Windows.Forms.TextBox();
//            this.txtEditReason = new System.Windows.Forms.TextBox();
//            this.lblEditReason = new System.Windows.Forms.Label();
//            this.btnSave = new System.Windows.Forms.Button();
//            this.btnCancel = new System.Windows.Forms.Button();
//            this.label1 = new System.Windows.Forms.Label();
//            this.label2 = new System.Windows.Forms.Label();
//            this.dtTimeOut = new SiticoneNetFrameworkUI.SiticoneTimePicker();
//            this.dtTimeIn = new SiticoneNetFrameworkUI.SiticoneTimePicker();
//            this.label3 = new System.Windows.Forms.Label();
//            this.label4 = new System.Windows.Forms.Label();
//            this.txtHoursWorked = new System.Windows.Forms.TextBox();
//            this.label5 = new System.Windows.Forms.Label();
//            this.SuspendLayout();
//            // 
//            // txtEmployeeID
//            // 
//            this.txtEmployeeID.Location = new System.Drawing.Point(81, 21);
//            this.txtEmployeeID.Name = "txtEmployeeID";
//            this.txtEmployeeID.ReadOnly = true;
//            this.txtEmployeeID.Size = new System.Drawing.Size(322, 20);
//            this.txtEmployeeID.TabIndex = 0;
//            // 
//            // txtEmployeeName
//            // 
//            this.txtEmployeeName.Location = new System.Drawing.Point(81, 60);
//            this.txtEmployeeName.Name = "txtEmployeeName";
//            this.txtEmployeeName.ReadOnly = true;
//            this.txtEmployeeName.Size = new System.Drawing.Size(322, 20);
//            this.txtEmployeeName.TabIndex = 1;
//            // 
//            // txtDate
//            // 
//            this.txtDate.Location = new System.Drawing.Point(81, 98);
//            this.txtDate.Name = "txtDate";
//            this.txtDate.ReadOnly = true;
//            this.txtDate.Size = new System.Drawing.Size(322, 20);
//            this.txtDate.TabIndex = 2;
//            // 
//            // cmbStatus
//            // 
//            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
//            this.cmbStatus.Items.AddRange(new object[] {
//            "Present",
//            "Absent",
//            "Late",
//            "Undertime",
//            "Late and Undertime",
//            ""});
//            this.cmbStatus.Location = new System.Drawing.Point(81, 362);
//            this.cmbStatus.Name = "cmbStatus";
//            this.cmbStatus.Size = new System.Drawing.Size(200, 21);
//            this.cmbStatus.TabIndex = 3;
//            // 
//            // txtRemarks
//            // 
//            this.txtRemarks.Location = new System.Drawing.Point(81, 422);
//            this.txtRemarks.Multiline = true;
//            this.txtRemarks.Name = "txtRemarks";
//            this.txtRemarks.Size = new System.Drawing.Size(322, 34);
//            this.txtRemarks.TabIndex = 4;
//            // 
//            // txtEditReason
//            // 
//            this.txtEditReason.Location = new System.Drawing.Point(81, 499);
//            this.txtEditReason.Multiline = true;
//            this.txtEditReason.Name = "txtEditReason";
//            this.txtEditReason.Size = new System.Drawing.Size(322, 45);
//            this.txtEditReason.TabIndex = 6;
//            // 
//            // lblEditReason
//            // 
//            this.lblEditReason.AutoSize = true;
//            this.lblEditReason.Location = new System.Drawing.Point(78, 472);
//            this.lblEditReason.Name = "lblEditReason";
//            this.lblEditReason.Size = new System.Drawing.Size(115, 13);
//            this.lblEditReason.TabIndex = 5;
//            this.lblEditReason.Text = "Edit Reason (required):";
//            // 
//            // btnSave
//            // 
//            this.btnSave.BackColor = System.Drawing.Color.Green;
//            this.btnSave.Location = new System.Drawing.Point(136, 563);
//            this.btnSave.Name = "btnSave";
//            this.btnSave.Size = new System.Drawing.Size(108, 42);
//            this.btnSave.TabIndex = 7;
//            this.btnSave.Text = "Save";
//            this.btnSave.UseVisualStyleBackColor = false;
//            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
//            // 
//            // btnCancel
//            // 
//            this.btnCancel.BackColor = System.Drawing.Color.Yellow;
//            this.btnCancel.Location = new System.Drawing.Point(277, 563);
//            this.btnCancel.Name = "btnCancel";
//            this.btnCancel.Size = new System.Drawing.Size(108, 42);
//            this.btnCancel.TabIndex = 8;
//            this.btnCancel.Text = "Cancel";
//            this.btnCancel.UseVisualStyleBackColor = false;
//            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
//            // 
//            // label1
//            // 
//            this.label1.AutoSize = true;
//            this.label1.Location = new System.Drawing.Point(78, 396);
//            this.label1.Name = "label1";
//            this.label1.Size = new System.Drawing.Size(52, 13);
//            this.label1.TabIndex = 9;
//            this.label1.Text = "Remarks:";
//            // 
//            // label2
//            // 
//            this.label2.AutoSize = true;
//            this.label2.Location = new System.Drawing.Point(78, 337);
//            this.label2.Name = "label2";
//            this.label2.Size = new System.Drawing.Size(40, 13);
//            this.label2.TabIndex = 10;
//            this.label2.Text = "Status:";
//            // 
//            // dtTimeOut
//            // 
//            this.dtTimeOut.ActiveComponent = SiticoneNetFrameworkUI.SiticoneTimePicker.TimeComponent.Hour;
//            this.dtTimeOut.ActiveComponentColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
//            this.dtTimeOut.ArrowSpacing = 10;
//            this.dtTimeOut.AutoCloseOnSelection = true;
//            this.dtTimeOut.BackColor = System.Drawing.Color.Transparent;
//            this.dtTimeOut.BorderColor = System.Drawing.Color.Gray;
//            this.dtTimeOut.BorderThickness = 2;
//            this.dtTimeOut.ChevronColor = System.Drawing.Color.Black;
//            this.dtTimeOut.ChevronSize = 8;
//            this.dtTimeOut.CornerRadiusBottomLeft = 8;
//            this.dtTimeOut.CornerRadiusBottomRight = 8;
//            this.dtTimeOut.CornerRadiusTopLeft = 8;
//            this.dtTimeOut.CornerRadiusTopRight = 8;
//            this.dtTimeOut.DropdownBackColor = System.Drawing.Color.White;
//            this.dtTimeOut.DropdownBackgroundImage = null;
//            this.dtTimeOut.DropdownPadding = 8;
//            this.dtTimeOut.DropdownTopAligned = false;
//            this.dtTimeOut.DropdownTransparent = false;
//            this.dtTimeOut.Hour = 12;
//            this.dtTimeOut.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
//            this.dtTimeOut.IsAM = true;
//            this.dtTimeOut.ItemCornerRadius = 4;
//            this.dtTimeOut.ItemDividerColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
//            this.dtTimeOut.ItemHeight = 32;
//            this.dtTimeOut.ItemPadding = new System.Windows.Forms.Padding(8, 2, 8, 2);
//            this.dtTimeOut.KeyboardNavigationEnabled = true;
//            this.dtTimeOut.Location = new System.Drawing.Point(81, 221);
//            this.dtTimeOut.Minute = 0;
//            this.dtTimeOut.Name = "dtTimeOut";
//            this.dtTimeOut.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
//            this.dtTimeOut.RippleDuration = 300;
//            this.dtTimeOut.RippleEnabled = true;
//            this.dtTimeOut.RippleOpacity = 64;
//            this.dtTimeOut.RippleSpeed = 15;
//            this.dtTimeOut.ScrollbarColor = System.Drawing.SystemColors.ScrollBar;
//            this.dtTimeOut.ScrollbarHoverColor = System.Drawing.SystemColors.ControlDark;
//            this.dtTimeOut.ScrollbarThumbColor = System.Drawing.SystemColors.ControlDark;
//            this.dtTimeOut.ScrollbarThumbHoverColor = System.Drawing.SystemColors.ControlDarkDark;
//            this.dtTimeOut.Second = 0;
//            this.dtTimeOut.SelectedItemBackColor = System.Drawing.Color.Black;
//            this.dtTimeOut.SelectedTextColor = System.Drawing.Color.White;
//            this.dtTimeOut.SeparatorColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
//            this.dtTimeOut.ShowBorder = true;
//            this.dtTimeOut.ShowItemDividers = true;
//            this.dtTimeOut.Size = new System.Drawing.Size(150, 40);
//            this.dtTimeOut.TabIndex = 12;
//            this.dtTimeOut.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
//            this.dtTimeOut.TextColor = System.Drawing.Color.Black;
//            this.dtTimeOut.TimeFont = new System.Drawing.Font("Segoe UI", 9F);
//            this.dtTimeOut.TimeFormat = "h:mm tt";
//            this.dtTimeOut.TimePickerBackColor = System.Drawing.Color.White;
//            this.dtTimeOut.ToggleDropdownKey = System.Windows.Forms.Keys.Space;
//            this.dtTimeOut.TransparentBackground = false;
//            // 
//            // dtTimeIn
//            // 
//            this.dtTimeIn.ActiveComponent = SiticoneNetFrameworkUI.SiticoneTimePicker.TimeComponent.Hour;
//            this.dtTimeIn.ActiveComponentColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
//            this.dtTimeIn.ArrowSpacing = 10;
//            this.dtTimeIn.AutoCloseOnSelection = true;
//            this.dtTimeIn.BackColor = System.Drawing.Color.Transparent;
//            this.dtTimeIn.BorderColor = System.Drawing.Color.Gray;
//            this.dtTimeIn.BorderThickness = 2;
//            this.dtTimeIn.ChevronColor = System.Drawing.Color.Black;
//            this.dtTimeIn.ChevronSize = 8;
//            this.dtTimeIn.CornerRadiusBottomLeft = 8;
//            this.dtTimeIn.CornerRadiusBottomRight = 8;
//            this.dtTimeIn.CornerRadiusTopLeft = 8;
//            this.dtTimeIn.CornerRadiusTopRight = 8;
//            this.dtTimeIn.DropdownBackColor = System.Drawing.Color.White;
//            this.dtTimeIn.DropdownBackgroundImage = null;
//            this.dtTimeIn.DropdownPadding = 8;
//            this.dtTimeIn.DropdownTopAligned = false;
//            this.dtTimeIn.DropdownTransparent = false;
//            this.dtTimeIn.Hour = 12;
//            this.dtTimeIn.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
//            this.dtTimeIn.IsAM = true;
//            this.dtTimeIn.ItemCornerRadius = 4;
//            this.dtTimeIn.ItemDividerColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
//            this.dtTimeIn.ItemHeight = 32;
//            this.dtTimeIn.ItemPadding = new System.Windows.Forms.Padding(8, 2, 8, 2);
//            this.dtTimeIn.KeyboardNavigationEnabled = true;
//            this.dtTimeIn.Location = new System.Drawing.Point(81, 153);
//            this.dtTimeIn.Minute = 0;
//            this.dtTimeIn.Name = "dtTimeIn";
//            this.dtTimeIn.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
//            this.dtTimeIn.RippleDuration = 300;
//            this.dtTimeIn.RippleEnabled = true;
//            this.dtTimeIn.RippleOpacity = 64;
//            this.dtTimeIn.RippleSpeed = 15;
//            this.dtTimeIn.ScrollbarColor = System.Drawing.SystemColors.ScrollBar;
//            this.dtTimeIn.ScrollbarHoverColor = System.Drawing.SystemColors.ControlDark;
//            this.dtTimeIn.ScrollbarThumbColor = System.Drawing.SystemColors.ControlDark;
//            this.dtTimeIn.ScrollbarThumbHoverColor = System.Drawing.SystemColors.ControlDarkDark;
//            this.dtTimeIn.Second = 0;
//            this.dtTimeIn.SelectedItemBackColor = System.Drawing.Color.Black;
//            this.dtTimeIn.SelectedTextColor = System.Drawing.Color.White;
//            this.dtTimeIn.SeparatorColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
//            this.dtTimeIn.ShowBorder = true;
//            this.dtTimeIn.ShowItemDividers = true;
//            this.dtTimeIn.Size = new System.Drawing.Size(150, 40);
//            this.dtTimeIn.TabIndex = 11;
//            this.dtTimeIn.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
//            this.dtTimeIn.TextColor = System.Drawing.Color.Black;
//            this.dtTimeIn.TimeFont = new System.Drawing.Font("Segoe UI", 9F);
//            this.dtTimeIn.TimeFormat = "h:mm tt";
//            this.dtTimeIn.TimePickerBackColor = System.Drawing.Color.White;
//            this.dtTimeIn.ToggleDropdownKey = System.Windows.Forms.Keys.Space;
//            this.dtTimeIn.TransparentBackground = false;
//            // 
//            // label3
//            // 
//            this.label3.AutoSize = true;
//            this.label3.Location = new System.Drawing.Point(82, 198);
//            this.label3.Name = "label3";
//            this.label3.Size = new System.Drawing.Size(53, 13);
//            this.label3.TabIndex = 13;
//            this.label3.Text = "Time Out:";
//            // 
//            // label4
//            // 
//            this.label4.AutoSize = true;
//            this.label4.Location = new System.Drawing.Point(82, 128);
//            this.label4.Name = "label4";
//            this.label4.Size = new System.Drawing.Size(45, 13);
//            this.label4.TabIndex = 14;
//            this.label4.Text = "Time In:";
//            // 
//            // txtHoursWorked
//            // 
//            this.txtHoursWorked.Location = new System.Drawing.Point(81, 298);
//            this.txtHoursWorked.Name = "txtHoursWorked";
//            this.txtHoursWorked.Size = new System.Drawing.Size(196, 20);
//            this.txtHoursWorked.TabIndex = 15;
//            // 
//            // label5
//            // 
//            this.label5.AutoSize = true;
//            this.label5.Location = new System.Drawing.Point(78, 277);
//            this.label5.Name = "label5";
//            this.label5.Size = new System.Drawing.Size(106, 13);
//            this.label5.TabIndex = 16;
//            this.label5.Text = "Total Hours Worked:";
//            // 
//            // AttendanceEditForm
//            // 
//            this.ClientSize = new System.Drawing.Size(564, 661);
//            this.Controls.Add(this.label5);
//            this.Controls.Add(this.txtHoursWorked);
//            this.Controls.Add(this.txtEmployeeID);
//            this.Controls.Add(this.txtEmployeeName);
//            this.Controls.Add(this.txtDate);
//            this.Controls.Add(this.cmbStatus);
//            this.Controls.Add(this.txtRemarks);
//            this.Controls.Add(this.lblEditReason);
//            this.Controls.Add(this.txtEditReason);
//            this.Controls.Add(this.btnSave);
//            this.Controls.Add(this.btnCancel);
//            this.Controls.Add(this.label1);
//            this.Controls.Add(this.label2);
//            this.Controls.Add(this.dtTimeIn);
//            this.Controls.Add(this.dtTimeOut);
//            this.Controls.Add(this.label3);
//            this.Controls.Add(this.label4);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.Name = "AttendanceEditForm";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
//            this.Text = "Edit Attendance";
//            this.Load += new System.EventHandler(this.AttendanceEditForm_Load);
//            this.ResumeLayout(false);
//            this.PerformLayout();

//        }

//        #endregion

//        private TextBox txtEmployeeID;
//        private TextBox txtEmployeeName;
//        private TextBox txtDate;
//        private ComboBox cmbStatus;
//        private TextBox txtRemarks;
//        private TextBox txtEditReason;
//        private Label lblEditReason;
//        private Button btnSave;
//        private Button btnCancel;
//        private Label label1;
//        private Label label2;
//        private Label label3;
//        private Label label4;
//        private SiticoneTimePicker dtTimeIn;
//        private SiticoneTimePicker dtTimeOut;
//        private TextBox txtHoursWorked;
//        private Label label5;
//        //private SiticoneTextBox txtHoursWorked;
//    }
//}


using System;
using System.Windows.Forms;
using SiticoneNetFrameworkUI;

namespace Siticone_hrms
{
    partial class AttendanceEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtEmployeeID = new System.Windows.Forms.TextBox();
            this.txtEmployeeName = new System.Windows.Forms.TextBox();
            this.txtDate = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.txtEditReason = new System.Windows.Forms.TextBox();
            this.lblEditReason = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtTimeIn = new System.Windows.Forms.DateTimePicker();
            this.dtTimeOut = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtHoursWorked = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.LateCheckBox = new System.Windows.Forms.CheckBox();
            this.UndertimeCheckBox = new System.Windows.Forms.CheckBox();
            this.MTICheckBox = new System.Windows.Forms.CheckBox();
            this.MTOCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // txtEmployeeID
            // 
            this.txtEmployeeID.Location = new System.Drawing.Point(81, 21);
            this.txtEmployeeID.Name = "txtEmployeeID";
            this.txtEmployeeID.ReadOnly = true;
            this.txtEmployeeID.Size = new System.Drawing.Size(322, 20);
            this.txtEmployeeID.TabIndex = 0;
            // 
            // txtEmployeeName
            // 
            this.txtEmployeeName.Location = new System.Drawing.Point(81, 60);
            this.txtEmployeeName.Name = "txtEmployeeName";
            this.txtEmployeeName.ReadOnly = true;
            this.txtEmployeeName.Size = new System.Drawing.Size(322, 20);
            this.txtEmployeeName.TabIndex = 1;
            // 
            // txtDate
            // 
            this.txtDate.Location = new System.Drawing.Point(81, 98);
            this.txtDate.Name = "txtDate";
            this.txtDate.ReadOnly = true;
            this.txtDate.Size = new System.Drawing.Size(322, 20);
            this.txtDate.TabIndex = 2;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] {
            "Present",
            "Absent",
            "Late",
            "Undertime",
            "Late and Undertime",
            "Admin Verification Required"});
            this.cmbStatus.Location = new System.Drawing.Point(81, 362);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(200, 21);
            this.cmbStatus.TabIndex = 3;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(81, 422);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(322, 34);
            this.txtRemarks.TabIndex = 4;
            // 
            // txtEditReason
            // 
            this.txtEditReason.Location = new System.Drawing.Point(81, 499);
            this.txtEditReason.Multiline = true;
            this.txtEditReason.Name = "txtEditReason";
            this.txtEditReason.Size = new System.Drawing.Size(322, 45);
            this.txtEditReason.TabIndex = 6;
            // 
            // lblEditReason
            // 
            this.lblEditReason.AutoSize = true;
            this.lblEditReason.Location = new System.Drawing.Point(78, 472);
            this.lblEditReason.Name = "lblEditReason";
            this.lblEditReason.Size = new System.Drawing.Size(115, 13);
            this.lblEditReason.TabIndex = 5;
            this.lblEditReason.Text = "Edit Reason (required):";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Green;
            this.btnSave.Location = new System.Drawing.Point(136, 563);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(108, 42);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Yellow;
            this.btnCancel.Location = new System.Drawing.Point(277, 563);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(108, 42);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(78, 396);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Remarks:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(78, 337);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Status:";
            // 
            // dtTimeIn
            // 
            this.dtTimeIn.CustomFormat = "HH:mm";
            this.dtTimeIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtTimeIn.Location = new System.Drawing.Point(81, 153);
            this.dtTimeIn.Name = "dtTimeIn";
            this.dtTimeIn.ShowCheckBox = true;
            this.dtTimeIn.ShowUpDown = true;
            this.dtTimeIn.Size = new System.Drawing.Size(150, 20);
            this.dtTimeIn.TabIndex = 11;
            // 
            // dtTimeOut
            // 
            this.dtTimeOut.CustomFormat = "HH:mm";
            this.dtTimeOut.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtTimeOut.Location = new System.Drawing.Point(81, 221);
            this.dtTimeOut.Name = "dtTimeOut";
            this.dtTimeOut.ShowCheckBox = true;
            this.dtTimeOut.ShowUpDown = true;
            this.dtTimeOut.Size = new System.Drawing.Size(150, 20);
            this.dtTimeOut.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(82, 198);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Time Out:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(82, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Time In:";
            // 
            // txtHoursWorked
            // 
            this.txtHoursWorked.Location = new System.Drawing.Point(81, 298);
            this.txtHoursWorked.Name = "txtHoursWorked";
            this.txtHoursWorked.Size = new System.Drawing.Size(196, 20);
            this.txtHoursWorked.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(78, 277);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(106, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Total Hours Worked:";
            // 
            // LateCheckBox
            // 
            this.LateCheckBox.AutoSize = true;
            this.LateCheckBox.Location = new System.Drawing.Point(254, 153);
            this.LateCheckBox.Name = "LateCheckBox";
            this.LateCheckBox.Size = new System.Drawing.Size(47, 17);
            this.LateCheckBox.TabIndex = 17;
            this.LateCheckBox.Text = "Late";
            this.LateCheckBox.UseVisualStyleBackColor = true;
            // 
            // UndertimeCheckBox
            // 
            this.UndertimeCheckBox.AutoSize = true;
            this.UndertimeCheckBox.Location = new System.Drawing.Point(254, 221);
            this.UndertimeCheckBox.Name = "UndertimeCheckBox";
            this.UndertimeCheckBox.Size = new System.Drawing.Size(74, 17);
            this.UndertimeCheckBox.TabIndex = 18;
            this.UndertimeCheckBox.Text = "Undertime";
            this.UndertimeCheckBox.UseVisualStyleBackColor = true;
            // 
            // MTICheckBox
            // 
            this.MTICheckBox.AutoSize = true;
            this.MTICheckBox.Location = new System.Drawing.Point(333, 153);
            this.MTICheckBox.Name = "MTICheckBox";
            this.MTICheckBox.Size = new System.Drawing.Size(99, 17);
            this.MTICheckBox.TabIndex = 19;
            this.MTICheckBox.Text = "Missing Time In";
            this.MTICheckBox.UseVisualStyleBackColor = true;
            // 
            // MTOCheckBox
            // 
            this.MTOCheckBox.AutoSize = true;
            this.MTOCheckBox.Location = new System.Drawing.Point(333, 221);
            this.MTOCheckBox.Name = "MTOCheckBox";
            this.MTOCheckBox.Size = new System.Drawing.Size(107, 17);
            this.MTOCheckBox.TabIndex = 20;
            this.MTOCheckBox.Text = "Missing Time Out";
            this.MTOCheckBox.UseVisualStyleBackColor = true;
            // 
            // AttendanceEditForm
            // 
            this.ClientSize = new System.Drawing.Size(564, 661);
            this.Controls.Add(this.MTOCheckBox);
            this.Controls.Add(this.MTICheckBox);
            this.Controls.Add(this.UndertimeCheckBox);
            this.Controls.Add(this.LateCheckBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtHoursWorked);
            this.Controls.Add(this.txtEmployeeID);
            this.Controls.Add(this.txtEmployeeName);
            this.Controls.Add(this.txtDate);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.txtRemarks);
            this.Controls.Add(this.lblEditReason);
            this.Controls.Add(this.txtEditReason);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtTimeIn);
            this.Controls.Add(this.dtTimeOut);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AttendanceEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Attendance";
            this.Load += new System.EventHandler(this.AttendanceEditForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TextBox txtEmployeeID;
        private TextBox txtEmployeeName;
        private TextBox txtDate;
        private ComboBox cmbStatus;
        private TextBox txtRemarks;
        private TextBox txtEditReason;
        private Label lblEditReason;
        private Button btnSave;
        private Button btnCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DateTimePicker dtTimeIn;
        private DateTimePicker dtTimeOut;
        private TextBox txtHoursWorked;
        private Label label5;
        private CheckBox LateCheckBox;
        private CheckBox UndertimeCheckBox;
        private CheckBox MTICheckBox;
        private CheckBox MTOCheckBox;
        //private SiticoneTextBox txtHoursWorked;
    }
}