//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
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

//            // Header panel with gradient
//            Panel headerPanel = new Panel();
//            headerPanel.Dock = DockStyle.Top;
//            headerPanel.Height = 80;

//            // Paint event for gradient background
//            headerPanel.Paint += (sender, e) =>
//            {
//                using (LinearGradientBrush brush = new LinearGradientBrush(
//                    headerPanel.ClientRectangle,
//                    Color.FromArgb(94, 148, 255),   // Fill Color 1 (Blue)
//                    Color.FromArgb(255, 77, 165),   // Fill Color 2 (Pink)
//                    LinearGradientMode.Horizontal))
//                {
//                    e.Graphics.FillRectangle(brush, headerPanel.ClientRectangle);
//                }
//            };

//            dialog.Controls.Add(headerPanel);

//            Label titleLabel = new Label();
//            titleLabel.Text = title;
//            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
//            titleLabel.ForeColor = Color.White;
//            titleLabel.AutoSize = true;
//            titleLabel.Location = new Point(20, 25);
//            titleLabel.BackColor = Color.Transparent; // Make label background transparent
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



//using System;
//using System.ComponentModel;
//using System.Drawing;
//using System.Drawing.Drawing2D;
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

//        private void Button_MouseEnter(object sender, EventArgs e)
//        {
//            Button btn = sender as Button;
//            if (btn != null)
//            {
//                btn.Cursor = Cursors.Hand;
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

//        private void ShowConfigurationDialog(string title, string content)
//        {
//            Form dialog = new Form();
//            dialog.Text = title;
//            dialog.Size = new Size(600, 500);
//            dialog.StartPosition = FormStartPosition.CenterParent;
//            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
//            dialog.MaximizeBox = false;
//            dialog.MinimizeBox = false;
//            dialog.BackColor = Color.White;

//            // Header panel with gradient
//            Panel headerPanel = new Panel();
//            headerPanel.Dock = DockStyle.Top;
//            headerPanel.Height = 80;

//            // Paint event for gradient
//            headerPanel.Paint += (s, e) =>
//            {
//                using (LinearGradientBrush brush = new LinearGradientBrush(
//                    headerPanel.ClientRectangle,
//                    Color.FromArgb(94, 148, 255),
//                    Color.FromArgb(255, 77, 165),
//                    LinearGradientMode.Horizontal))
//                {
//                    e.Graphics.FillRectangle(brush, headerPanel.ClientRectangle);
//                }
//            };

//            dialog.Controls.Add(headerPanel);

//            Label titleLabel = new Label();
//            titleLabel.Text = title;
//            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
//            titleLabel.ForeColor = Color.White;
//            titleLabel.AutoSize = true;
//            titleLabel.Location = new Point(20, 25);
//            titleLabel.BackColor = Color.Transparent;
//            headerPanel.Controls.Add(titleLabel);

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



using System;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class PayrollConfigurationDashboard : UserControl
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
      Integrated Security=True;";

        public PayrollConfigurationDashboard()
        {
            InitializeComponent();
        }

        private void PayrollConfigurationDashboard_Load(object sender, EventArgs e)
        {
            AddCardShadowEffect(panelCard1);
            AddCardShadowEffect(panelCard2);
            AddCardShadowEffect(panelCard3);
            AddCardShadowEffect(panelCard4);
        }

        private void AddCardShadowEffect(Panel panel)
        {
            panel.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid);
            };
        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                btn.Cursor = Cursors.Hand;
                btn.BackColor = ControlPaint.Light(btn.BackColor, 0.2f);
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                if (btn == btnJobRoles)
                    btn.BackColor = Color.FromArgb(52, 152, 219);
                else if (btn == btnStatutory)
                    btn.BackColor = Color.FromArgb(46, 204, 113);
                else if (btn == btnPayrollRules)
                    btn.BackColor = Color.FromArgb(155, 89, 182);
                else if (btn == btnAllowances)
                    btn.BackColor = Color.FromArgb(231, 76, 60);
            }
        }

        private void btnJobRoles_Click(object sender, EventArgs e)
        {
            JobRolesForm form = new JobRolesForm(connectionString);
            form.ShowDialog();
        }

        private void btnStatutory_Click(object sender, EventArgs e)
        {
            StatutoryRatesForm form = new StatutoryRatesForm(connectionString);
            form.ShowDialog();
        }

        private void btnPayrollRules_Click(object sender, EventArgs e)
        {
            ViolationPenaltiesForm form = new ViolationPenaltiesForm(connectionString);
            form.ShowDialog();
        }

        private void btnAllowances_Click(object sender, EventArgs e)
        {
            MessageBox.Show("No allowances are configured for this company.",
                          "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Fixed: Removed LoadData() calls since they don't exist in this dashboard
        private void btnPhilhealth_Click(object sender, EventArgs e)
        {
            PhilHealthConfigForm dialog = new PhilHealthConfigForm(connectionString);
            dialog.ShowDialog();
           
        }

        private void btnPagibig_Click(object sender, EventArgs e)
        {
            PagIbigConfigDialog dialog = new PagIbigConfigDialog(connectionString);
            dialog.ShowDialog();
        }
    }
}