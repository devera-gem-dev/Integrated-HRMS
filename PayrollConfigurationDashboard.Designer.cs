
//using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class PayrollConfigurationDashboard : UserControl
//    {
//        public PayrollConfigurationDashboard()
//        {
//            InitializeComponent();
//        }

//        private void PayrollConfigurationDashboard_Load(object sender, EventArgs e)
//        {
//            // Add shadow effect to cards
//            AddCardShadowEffect(panelCard1);
//            AddCardShadowEffect(panelCard2);
//            AddCardShadowEffect(panelCard3);
//            AddCardShadowEffect(panelCard4);
//        }

//        private void AddCardShadowEffect(Panel panel)
//        {
//            // Simple shadow effect by adding a border
//            panel.Paint += (s, e) =>
//            {
//                ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle,
//                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
//                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
//                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
//                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid);
//            };
//        }

//        // Button hover effects
//        private void Button_MouseEnter(object sender, EventArgs e)
//        {
//            Button btn = sender as Button;
//            if (btn != null)
//            {
//                btn.Cursor = Cursors.Hand;
//                // Lighten the button color
//                Color originalColor = btn.BackColor;
//                btn.BackColor = ControlPaint.Light(originalColor, 0.2f);
//            }
//        }

//        private void Button_MouseLeave(object sender, EventArgs e)
//        {
//            Button btn = sender as Button;
//            if (btn != null)
//            {
//                // Restore original colors
//                if (btn == btnJobRoles)
//                    btn.BackColor = Color.FromArgb(52, 152, 219);
//                else if (btn == btnStatutory)
//                    btn.BackColor = Color.FromArgb(46, 204, 113);
//                else if (btn == btnPayrollRules)
//                    btn.BackColor = Color.FromArgb(155, 89, 182);
//                else if (btn == btnAllowances)
//                    btn.BackColor = Color.FromArgb(231, 76, 60);
//            }
//        }

//        // Button click event handlers
//        private void btnJobRoles_Click(object sender, EventArgs e)
//        {
//            ShowConfigurationDialog("Job Roles & Salary Setup",
//                "Configure job positions, roles, and salary structures.\n\n" +
//                "Features:\n" +
//                "• Define job titles and descriptions\n" +
//                "• Set base salary ranges\n" +
//                "• Configure salary grades\n" +
//                "• Assign roles to departments");
//        }

//        private void btnStatutory_Click(object sender, EventArgs e)
//        {
//            ShowConfigurationDialog("Statutory Deduction Tables",
//                "Configure tax and statutory deduction tables.\n\n" +
//                "Features:\n" +
//                "• Income tax tables\n" +
//                "• Social security contributions\n" +
//                "• Healthcare deductions\n" +
//                "• Pension fund contributions\n" +
//                "• Regional tax variations");
//        }

//        private void btnPayrollRules_Click(object sender, EventArgs e)
//        {
//            ShowConfigurationDialog("Payroll Rules",
//                "Set up payroll calculation rules and parameters.\n\n" +
//                "Features:\n" +
//                "• Overtime calculation rules\n" +
//                "• Pay frequency settings\n" +
//                "• Rounding rules\n" +
//                "• Holiday pay rules\n" +
//                "• Leave encashment policies");
//        }

//        private void btnAllowances_Click(object sender, EventArgs e)
//        {
//            ShowConfigurationDialog("Allowances & Deductions",
//                "Manage custom allowances and deductions.\n\n" +
//                "Features:\n" +
//                "• Transportation allowance\n" +
//                "• Housing allowance\n" +
//                "• Meal allowance\n" +
//                "• Performance bonuses\n" +
//                "• Loan deductions\n" +
//                "• Custom deductions");
//        }

//        // Modal dialog for configuration screens
//        private void ShowConfigurationDialog(string title, string content)
//        {
//            // Create modal dialog
//            Form dialog = new Form();
//            dialog.Text = title;
//            dialog.Size = new Size(600, 500);
//            dialog.StartPosition = FormStartPosition.CenterParent;
//            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
//            dialog.MaximizeBox = false;
//            dialog.MinimizeBox = false;
//            dialog.BackColor = Color.White;

//            // Header panel
//            Panel headerPanel = new Panel();
//            headerPanel.BackColor = Color.FromArgb(52, 73, 94);
//            headerPanel.Dock = DockStyle.Top;
//            headerPanel.Height = 80;
//            dialog.Controls.Add(headerPanel);

//            Label titleLabel = new Label();
//            titleLabel.Text = title;
//            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
//            titleLabel.ForeColor = Color.White;
//            titleLabel.AutoSize = true;
//            titleLabel.Location = new Point(20, 25);
//            headerPanel.Controls.Add(titleLabel);

//            // Content panel
//            Panel contentPanel = new Panel();
//            contentPanel.Location = new Point(20, 100);
//            contentPanel.Size = new Size(540, 280);
//            contentPanel.AutoScroll = true;
//            dialog.Controls.Add(contentPanel);

//            Label contentLabel = new Label();
//            contentLabel.Text = content;
//            contentLabel.Font = new Font("Segoe UI", 11F);
//            contentLabel.ForeColor = Color.FromArgb(44, 62, 80);
//            contentLabel.AutoSize = true;
//            contentLabel.MaximumSize = new Size(520, 0);
//            contentLabel.Location = new Point(10, 10);
//            contentPanel.Controls.Add(contentLabel);

//            // Sample data grid placeholder
//            Label gridLabel = new Label();
//            gridLabel.Text = "📊 Configuration Grid\n\n[Configuration interface will be displayed here]\n\n" +
//                           "This is where you would add:\n" +
//                           "• Data grid for viewing/editing entries\n" +
//                           "• Add/Edit/Delete buttons\n" +
//                           "• Search and filter options\n" +
//                           "• Import/Export functionality";
//            gridLabel.Font = new Font("Segoe UI", 10F);
//            gridLabel.ForeColor = Color.FromArgb(127, 140, 141);
//            gridLabel.AutoSize = true;
//            gridLabel.MaximumSize = new Size(520, 0);
//            gridLabel.Location = new Point(10, 180);
//            contentPanel.Controls.Add(gridLabel);

//            // Button panel
//            Panel buttonPanel = new Panel();
//            buttonPanel.Dock = DockStyle.Bottom;
//            buttonPanel.Height = 60;
//            buttonPanel.BackColor = Color.FromArgb(236, 240, 241);
//            dialog.Controls.Add(buttonPanel);

//            Button btnSave = new Button();
//            btnSave.Text = "Save Changes";
//            btnSave.Size = new Size(120, 35);
//            btnSave.Location = new Point(350, 12);
//            btnSave.BackColor = Color.FromArgb(39, 174, 96);
//            btnSave.ForeColor = Color.White;
//            btnSave.FlatStyle = FlatStyle.Flat;
//            btnSave.FlatAppearance.BorderSize = 0;
//            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
//            btnSave.Cursor = Cursors.Hand;
//            btnSave.Click += (s, ev) =>
//            {
//                MessageBox.Show("Configuration saved successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                dialog.Close();
//            };
//            buttonPanel.Controls.Add(btnSave);

//            Button btnClose = new Button();
//            btnClose.Text = "Close";
//            btnClose.Size = new Size(100, 35);
//            btnClose.Location = new Point(480, 12);
//            btnClose.BackColor = Color.FromArgb(149, 165, 166);
//            btnClose.ForeColor = Color.White;
//            btnClose.FlatStyle = FlatStyle.Flat;
//            btnClose.FlatAppearance.BorderSize = 0;
//            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
//            btnClose.Cursor = Cursors.Hand;
//            btnClose.Click += (s, ev) => dialog.Close();
//            buttonPanel.Controls.Add(btnClose);

//            // Show dialog - Find the parent form
//            Form parentForm = this.FindForm();
//            if (parentForm != null)
//            {
//                dialog.ShowDialog(parentForm);
//            }
//            else
//            {
//                dialog.ShowDialog();
//            }
//        }
//    }
//}




namespace Siticone_hrms.AppUserControl
{
    partial class PayrollConfigurationDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelCard1 = new System.Windows.Forms.Panel();
            this.btnJobRoles = new System.Windows.Forms.Button();
            this.lblCard1Title = new System.Windows.Forms.Label();
            this.lblCard1Desc = new System.Windows.Forms.Label();
            this.panelCard2 = new System.Windows.Forms.Panel();
            this.btnPagibig = new System.Windows.Forms.Button();
            this.btnStatutory = new System.Windows.Forms.Button();
            this.btnPhilhealth = new System.Windows.Forms.Button();
            this.lblCard2Title = new System.Windows.Forms.Label();
            this.lblCard2Desc = new System.Windows.Forms.Label();
            this.panelCard3 = new System.Windows.Forms.Panel();
            this.btnPayrollRules = new System.Windows.Forms.Button();
            this.lblCard3Title = new System.Windows.Forms.Label();
            this.lblCard3Desc = new System.Windows.Forms.Label();
            this.panelCard4 = new System.Windows.Forms.Panel();
            this.btnAllowances = new System.Windows.Forms.Button();
            this.lblCard4Title = new System.Windows.Forms.Label();
            this.lblCard4Desc = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lblAdminNote = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.headerPanel = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.panelMain.SuspendLayout();
            this.panelCard1.SuspendLayout();
            this.panelCard2.SuspendLayout();
            this.panelCard3.SuspendLayout();
            this.panelCard4.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.AutoScroll = true;
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelMain.Controls.Add(this.panelCard1);
            this.panelMain.Controls.Add(this.panelCard2);
            this.panelMain.Controls.Add(this.panelCard3);
            this.panelMain.Controls.Add(this.panelCard4);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 80);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(40, 40, 40, 20);
            this.panelMain.Size = new System.Drawing.Size(1000, 570);
            this.panelMain.TabIndex = 1;
            // 
            // panelCard1
            // 
            this.panelCard1.BackColor = System.Drawing.Color.White;
            this.panelCard1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCard1.Controls.Add(this.btnJobRoles);
            this.panelCard1.Controls.Add(this.lblCard1Title);
            this.panelCard1.Controls.Add(this.lblCard1Desc);
            this.panelCard1.Location = new System.Drawing.Point(50, 50);
            this.panelCard1.Name = "panelCard1";
            this.panelCard1.Size = new System.Drawing.Size(420, 200);
            this.panelCard1.TabIndex = 0;
            // 
            // btnJobRoles
            // 
            this.btnJobRoles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnJobRoles.FlatAppearance.BorderSize = 0;
            this.btnJobRoles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJobRoles.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnJobRoles.ForeColor = System.Drawing.Color.White;
            this.btnJobRoles.Location = new System.Drawing.Point(25, 140);
            this.btnJobRoles.Name = "btnJobRoles";
            this.btnJobRoles.Size = new System.Drawing.Size(150, 40);
            this.btnJobRoles.TabIndex = 2;
            this.btnJobRoles.Text = "Configure";
            this.btnJobRoles.UseVisualStyleBackColor = false;
            this.btnJobRoles.Click += new System.EventHandler(this.btnJobRoles_Click);
            this.btnJobRoles.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            this.btnJobRoles.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // lblCard1Title
            // 
            this.lblCard1Title.AutoSize = true;
            this.lblCard1Title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCard1Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCard1Title.Location = new System.Drawing.Point(20, 20);
            this.lblCard1Title.Name = "lblCard1Title";
            this.lblCard1Title.Size = new System.Drawing.Size(296, 30);
            this.lblCard1Title.TabIndex = 0;
            this.lblCard1Title.Text = "1. Job Roles && Salary Setup";
            // 
            // lblCard1Desc
            // 
            this.lblCard1Desc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCard1Desc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblCard1Desc.Location = new System.Drawing.Point(25, 60);
            this.lblCard1Desc.Name = "lblCard1Desc";
            this.lblCard1Desc.Size = new System.Drawing.Size(370, 60);
            this.lblCard1Desc.TabIndex = 1;
            this.lblCard1Desc.Text = "Define job positions, roles, and associated salary structures for your organizati" +
    "on.";
            // 
            // panelCard2
            // 
            this.panelCard2.BackColor = System.Drawing.Color.White;
            this.panelCard2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCard2.Controls.Add(this.btnPagibig);
            this.panelCard2.Controls.Add(this.btnStatutory);
            this.panelCard2.Controls.Add(this.btnPhilhealth);
            this.panelCard2.Controls.Add(this.lblCard2Title);
            this.panelCard2.Controls.Add(this.lblCard2Desc);
            this.panelCard2.Location = new System.Drawing.Point(500, 50);
            this.panelCard2.Name = "panelCard2";
            this.panelCard2.Size = new System.Drawing.Size(420, 200);
            this.panelCard2.TabIndex = 1;
            // 
            // btnPagibig
            // 
            this.btnPagibig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnPagibig.FlatAppearance.BorderSize = 0;
            this.btnPagibig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPagibig.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPagibig.ForeColor = System.Drawing.Color.White;
            this.btnPagibig.Location = new System.Drawing.Point(270, 144);
            this.btnPagibig.Name = "btnPagibig";
            this.btnPagibig.Size = new System.Drawing.Size(84, 36);
            this.btnPagibig.TabIndex = 3;
            this.btnPagibig.Text = "Pag-IBIG";
            this.btnPagibig.UseVisualStyleBackColor = false;
            this.btnPagibig.Click += new System.EventHandler(this.btnPagibig_Click);
            // 
            // btnStatutory
            // 
            this.btnStatutory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnStatutory.FlatAppearance.BorderSize = 0;
            this.btnStatutory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatutory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStatutory.ForeColor = System.Drawing.Color.White;
            this.btnStatutory.Location = new System.Drawing.Point(66, 144);
            this.btnStatutory.Name = "btnStatutory";
            this.btnStatutory.Size = new System.Drawing.Size(84, 36);
            this.btnStatutory.TabIndex = 3;
            this.btnStatutory.Text = "SSS";
            this.btnStatutory.UseVisualStyleBackColor = false;
            this.btnStatutory.Click += new System.EventHandler(this.btnStatutory_Click);
            // 
            // btnPhilhealth
            // 
            this.btnPhilhealth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnPhilhealth.FlatAppearance.BorderSize = 0;
            this.btnPhilhealth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhilhealth.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPhilhealth.ForeColor = System.Drawing.Color.Black;
            this.btnPhilhealth.Location = new System.Drawing.Point(167, 144);
            this.btnPhilhealth.Name = "btnPhilhealth";
            this.btnPhilhealth.Size = new System.Drawing.Size(84, 36);
            this.btnPhilhealth.TabIndex = 3;
            this.btnPhilhealth.Text = "Philhealth";
            this.btnPhilhealth.UseVisualStyleBackColor = false;
            this.btnPhilhealth.Click += new System.EventHandler(this.btnPhilhealth_Click);
            // 
            // lblCard2Title
            // 
            this.lblCard2Title.AutoSize = true;
            this.lblCard2Title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCard2Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCard2Title.Location = new System.Drawing.Point(20, 20);
            this.lblCard2Title.Name = "lblCard2Title";
            this.lblCard2Title.Size = new System.Drawing.Size(320, 30);
            this.lblCard2Title.TabIndex = 0;
            this.lblCard2Title.Text = "2. Statutory Deduction Tables";
            // 
            // lblCard2Desc
            // 
            this.lblCard2Desc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCard2Desc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblCard2Desc.Location = new System.Drawing.Point(25, 60);
            this.lblCard2Desc.Name = "lblCard2Desc";
            this.lblCard2Desc.Size = new System.Drawing.Size(370, 60);
            this.lblCard2Desc.TabIndex = 1;
            this.lblCard2Desc.Text = "Configure tax tables, social security, and other mandatory deductions as per regu" +
    "lations.";
            // 
            // panelCard3
            // 
            this.panelCard3.BackColor = System.Drawing.Color.White;
            this.panelCard3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCard3.Controls.Add(this.btnPayrollRules);
            this.panelCard3.Controls.Add(this.lblCard3Title);
            this.panelCard3.Controls.Add(this.lblCard3Desc);
            this.panelCard3.Location = new System.Drawing.Point(50, 270);
            this.panelCard3.Name = "panelCard3";
            this.panelCard3.Size = new System.Drawing.Size(420, 200);
            this.panelCard3.TabIndex = 2;
            // 
            // btnPayrollRules
            // 
            this.btnPayrollRules.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnPayrollRules.FlatAppearance.BorderSize = 0;
            this.btnPayrollRules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayrollRules.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPayrollRules.ForeColor = System.Drawing.Color.White;
            this.btnPayrollRules.Location = new System.Drawing.Point(25, 140);
            this.btnPayrollRules.Name = "btnPayrollRules";
            this.btnPayrollRules.Size = new System.Drawing.Size(150, 40);
            this.btnPayrollRules.TabIndex = 2;
            this.btnPayrollRules.Text = "Configure";
            this.btnPayrollRules.UseVisualStyleBackColor = false;
            this.btnPayrollRules.Click += new System.EventHandler(this.btnPayrollRules_Click);
            this.btnPayrollRules.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            this.btnPayrollRules.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // lblCard3Title
            // 
            this.lblCard3Title.AutoSize = true;
            this.lblCard3Title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCard3Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCard3Title.Location = new System.Drawing.Point(20, 20);
            this.lblCard3Title.Name = "lblCard3Title";
            this.lblCard3Title.Size = new System.Drawing.Size(342, 30);
            this.lblCard3Title.TabIndex = 0;
            this.lblCard3Title.Text = "3. Missing Time Log Deductions";
            // 
            // lblCard3Desc
            // 
            this.lblCard3Desc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCard3Desc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblCard3Desc.Location = new System.Drawing.Point(25, 60);
            this.lblCard3Desc.Name = "lblCard3Desc";
            this.lblCard3Desc.Size = new System.Drawing.Size(370, 60);
            this.lblCard3Desc.TabIndex = 1;
            this.lblCard3Desc.Text = "Set up Missed TimeIn/TimeOut deduction and corresponding amount deduction paramet" +
    "ers.";
            // 
            // panelCard4
            // 
            this.panelCard4.BackColor = System.Drawing.Color.White;
            this.panelCard4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCard4.Controls.Add(this.btnAllowances);
            this.panelCard4.Controls.Add(this.lblCard4Title);
            this.panelCard4.Controls.Add(this.lblCard4Desc);
            this.panelCard4.Location = new System.Drawing.Point(500, 270);
            this.panelCard4.Name = "panelCard4";
            this.panelCard4.Size = new System.Drawing.Size(420, 200);
            this.panelCard4.TabIndex = 3;
            // 
            // btnAllowances
            // 
            this.btnAllowances.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnAllowances.FlatAppearance.BorderSize = 0;
            this.btnAllowances.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllowances.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAllowances.ForeColor = System.Drawing.Color.White;
            this.btnAllowances.Location = new System.Drawing.Point(25, 140);
            this.btnAllowances.Name = "btnAllowances";
            this.btnAllowances.Size = new System.Drawing.Size(150, 40);
            this.btnAllowances.TabIndex = 2;
            this.btnAllowances.Text = "Configure";
            this.btnAllowances.UseVisualStyleBackColor = false;
            this.btnAllowances.Click += new System.EventHandler(this.btnAllowances_Click);
            this.btnAllowances.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            this.btnAllowances.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // lblCard4Title
            // 
            this.lblCard4Title.AutoSize = true;
            this.lblCard4Title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCard4Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCard4Title.Location = new System.Drawing.Point(20, 20);
            this.lblCard4Title.Name = "lblCard4Title";
            this.lblCard4Title.Size = new System.Drawing.Size(302, 30);
            this.lblCard4Title.TabIndex = 0;
            this.lblCard4Title.Text = "4. Allowances && Deductions";
            // 
            // lblCard4Desc
            // 
            this.lblCard4Desc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCard4Desc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblCard4Desc.Location = new System.Drawing.Point(25, 60);
            this.lblCard4Desc.Name = "lblCard4Desc";
            this.lblCard4Desc.Size = new System.Drawing.Size(370, 60);
            this.lblCard4Desc.TabIndex = 1;
            this.lblCard4Desc.Text = "Manage custom allowances, bonuses, and additional deductions for employees.";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelFooter.Controls.Add(this.lblAdminNote);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 650);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1000, 50);
            this.panelFooter.TabIndex = 2;
            // 
            // lblAdminNote
            // 
            this.lblAdminNote.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblAdminNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.lblAdminNote.Location = new System.Drawing.Point(0, 0);
            this.lblAdminNote.Name = "lblAdminNote";
            this.lblAdminNote.Size = new System.Drawing.Size(1000, 50);
            this.lblAdminNote.TabIndex = 0;
            this.lblAdminNote.Text = "⚠ Admin-only Configuration Screens • Access Restricted";
            this.lblAdminNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.White;
            this.lblSubtitle.Location = new System.Drawing.Point(16, 45);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(344, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Manage payroll settings and configuration options";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(11, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(440, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Payroll Configuration Dashboard";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelHeader.Controls.Add(this.headerPanel);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1000, 80);
            this.panelHeader.TabIndex = 0;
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
            this.headerPanel.Size = new System.Drawing.Size(1000, 81);
            this.headerPanel.TabIndex = 1;
            // 
            // PayrollConfigurationDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.Name = "PayrollConfigurationDashboard";
            this.Size = new System.Drawing.Size(1000, 700);
            this.Load += new System.EventHandler(this.PayrollConfigurationDashboard_Load);
            this.panelMain.ResumeLayout(false);
            this.panelCard1.ResumeLayout(false);
            this.panelCard1.PerformLayout();
            this.panelCard2.ResumeLayout(false);
            this.panelCard2.PerformLayout();
            this.panelCard3.ResumeLayout(false);
            this.panelCard3.PerformLayout();
            this.panelCard4.ResumeLayout(false);
            this.panelCard4.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelCard1;
        private System.Windows.Forms.Button btnJobRoles;
        private System.Windows.Forms.Label lblCard1Title;
        private System.Windows.Forms.Label lblCard1Desc;
        private System.Windows.Forms.Panel panelCard2;
        private System.Windows.Forms.Label lblCard2Title;
        private System.Windows.Forms.Label lblCard2Desc;
        private System.Windows.Forms.Panel panelCard3;
        private System.Windows.Forms.Button btnPayrollRules;
        private System.Windows.Forms.Label lblCard3Title;
        private System.Windows.Forms.Label lblCard3Desc;
        private System.Windows.Forms.Panel panelCard4;
        private System.Windows.Forms.Button btnAllowances;
        private System.Windows.Forms.Label lblCard4Title;
        private System.Windows.Forms.Label lblCard4Desc;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lblAdminNote;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel panelHeader;
        private Guna.UI2.WinForms.Guna2GradientPanel headerPanel;
        private System.Windows.Forms.Button btnPagibig;
        private System.Windows.Forms.Button btnStatutory;
        private System.Windows.Forms.Button btnPhilhealth;
    }
}
