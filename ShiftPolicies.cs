//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;
//using Guna.UI2.WinForms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class ShiftPolicies : UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";

//        // UI Components
//        private Guna2Panel mainPanel;
//        private Guna2GradientPanel headerPanel;
//        private Label lblTitle, lblSubtitle;
//        private Guna2TabControl tabControl;
//        private TabPage tabShiftSettings, tabPolicies, tabDisciplinary;

//        // Shift Settings
//        private Guna2DateTimePicker dtpShiftStart, dtpShiftEnd, dtpLunchStart, dtpLunchEnd;
//        private Guna2CheckBox chkOvertimePay;
//        private Guna2NumericUpDown numGracePeriod;
//        private Guna2Button btnSaveShift;

//        // Policies
//        private RichTextBox rtbPolicies;
//        private Guna2Button btnEditPolicies, btnSavePolicies, btnResetPolicies;

//        // Disciplinary
//        private Guna2DataGridView dgvDisciplinary;
//        private Guna2Button btnAddViolation, btnEditViolation, btnDeleteViolation;

//        // Action
//        private Guna2Button btnBack;

//        public ShiftPolicies()
//        {

//            InitializeUI();
//            LoadSettings();
//            LoadPolicies();
//            LoadDisciplinaryActions();
//        }

//        private void InitializeUI()
//        {
//            // Main Panel
//            mainPanel = new Guna2Panel
//            {
//                Dock = DockStyle.Fill,
//                BackColor = Color.FromArgb(240, 242, 247)
//            };
//            this.Controls.Add(mainPanel);

//            // Header Panel
//            headerPanel = new Guna2GradientPanel
//            {
//                Dock = DockStyle.Top,
//                Height = 100,
//                FillColor = Color.FromArgb(94, 148, 255),
//                FillColor2 = Color.FromArgb(255, 77, 165),
//                GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
//            };
//            mainPanel.Controls.Add(headerPanel);

//            lblTitle = new Label
//            {
//                Text = "Shift & Policies Manager",
//                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
//                ForeColor = Color.White,
//                BackColor = Color.Transparent,
//                AutoSize = true,
//                Location = new Point(25, 20)
//            };
//            headerPanel.Controls.Add(lblTitle);

//            lblSubtitle = new Label
//            {
//                Text = "Configure work schedules, company policies, and disciplinary actions",
//                Font = new Font("Segoe UI", 11F),
//                ForeColor = Color.FromArgb(240, 240, 255),
//                BackColor = Color.Transparent,
//                AutoSize = true,
//                Location = new Point(30, 65)
//            };
//            headerPanel.Controls.Add(lblSubtitle);

//            // Tab Control
//            tabControl = new Guna2TabControl
//            {
//                Location = new Point(20, 115),
//                Size = new Size(1160, 520),
//                ItemSize = new Size(180, 45),
//                TabMenuBackColor = Color.White
//            };
//            mainPanel.Controls.Add(tabControl);

//            // Configure Tab Appearance
//            tabControl.TabButtonHoverState.FillColor = Color.FromArgb(231, 229, 255);
//            tabControl.TabButtonHoverState.ForeColor = Color.FromArgb(94, 148, 255);
//            tabControl.TabButtonIdleState.FillColor = Color.White;
//            tabControl.TabButtonIdleState.ForeColor = Color.FromArgb(64, 64, 64);
//            tabControl.TabButtonSelectedState.FillColor = Color.FromArgb(94, 148, 255);
//            tabControl.TabButtonSelectedState.ForeColor = Color.White;

//            // Initialize Tabs
//            InitializeShiftSettingsTab();
//            InitializePoliciesTab();
//            InitializeDisciplinaryTab();

//            //// Back Button
//            //btnBack = new Guna2Button
//            //{
//            //    Text = "← Back",
//            //    Size = new Size(150, 45),
//            //    Location = new Point(20, 645),
//            //    BorderRadius = 8,
//            //    FillColor = Color.FromArgb(108, 117, 125),
//            //    Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
//            //    ForeColor = Color.White
//            //};
//            //btnBack.Click += BtnBack_Click;
//            //mainPanel.Controls.Add(btnBack);
//        }

//        private void InitializeShiftSettingsTab()
//        {
//            tabShiftSettings = new TabPage("Shift Settings")
//            {
//                BackColor = Color.FromArgb(240, 242, 247),
//                Padding = new Padding(10)
//            };
//            tabControl.TabPages.Add(tabShiftSettings);

//            var shiftPanel = new Guna2Panel
//            {
//                Dock = DockStyle.Fill,
//                BackColor = Color.White,
//                BorderRadius = 10,
//                Padding = new Padding(20)
//            };
//            shiftPanel.ShadowDecoration.Enabled = true;
//            shiftPanel.ShadowDecoration.Depth = 15;
//            tabShiftSettings.Controls.Add(shiftPanel);

//            int yPos = 20;

//            // Work Schedule Card
//            var card1 = CreateCard(shiftPanel, yPos, "📅 Work Schedule");
//            dtpShiftStart = CreateTimePicker(card1, 18, 72, new DateTime(2025, 1, 1, 8, 0, 0));
//            CreateLabel(card1, 18, 50, "Shift Start:");
//            dtpShiftEnd = CreateTimePicker(card1, 258, 72, new DateTime(2025, 1, 1, 17, 0, 0));
//            CreateLabel(card1, 258, 50, "Shift End:");
//            yPos += 135;

//            // Lunch Break Card
//            var card2 = CreateCard(shiftPanel, yPos, "🍽️ Lunch Break (Unpaid)");
//            dtpLunchStart = CreateTimePicker(card2, 18, 72, new DateTime(2025, 1, 1, 12, 0, 0));
//            CreateLabel(card2, 18, 50, "Lunch Start:");
//            dtpLunchEnd = CreateTimePicker(card2, 258, 72, new DateTime(2025, 1, 1, 13, 0, 0));
//            CreateLabel(card2, 258, 50, "Lunch End:");
//            yPos += 135;

//            // Additional Settings Card
//            var card3 = CreateCard(shiftPanel, yPos, "⚙️ Additional Settings", 90);
//            chkOvertimePay = new Guna2CheckBox
//            {
//                Text = "Enable Overtime Pay",
//                Location = new Point(18, 50),
//                Font = new Font("Segoe UI", 10F),
//                CheckedState = { FillColor = Color.FromArgb(94, 148, 255) }
//            };
//            card3.Controls.Add(chkOvertimePay);

//            CreateLabel(card3, 270, 51, "Grace Period (minutes):");
//            numGracePeriod = new Guna2NumericUpDown
//            {
//                Location = new Point(456, 45),
//                Size = new Size(100, 36),
//                BorderRadius = 6,
//                Maximum = 60,
//                Value = 5,
//                Font = new Font("Segoe UI", 10F)
//            };
//            card3.Controls.Add(numGracePeriod);

//            // Save Button
//            btnSaveShift = new Guna2Button
//            {
//                Text = "💾 Save Changes",
//                Location = new Point(23, 400),
//                Size = new Size(200, 45),
//                BorderRadius = 8,
//                FillColor = Color.FromArgb(40, 167, 69),
//                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
//                ForeColor = Color.White
//            };
//            btnSaveShift.Click += BtnSaveShift_Click;
//            shiftPanel.Controls.Add(btnSaveShift);
//        }

//        private void InitializePoliciesTab()
//        {
//            tabPolicies = new TabPage("Company Policies")
//            {
//                BackColor = Color.FromArgb(240, 242, 247),
//                Padding = new Padding(10)
//            };
//            tabControl.TabPages.Add(tabPolicies);

//            var policiesPanel = new Guna2Panel
//            {
//                Dock = DockStyle.Fill,
//                BackColor = Color.White,
//                BorderRadius = 10,
//                Padding = new Padding(20)
//            };
//            policiesPanel.ShadowDecoration.Enabled = true;
//            policiesPanel.ShadowDecoration.Depth = 15;
//            tabPolicies.Controls.Add(policiesPanel);

//            rtbPolicies = new RichTextBox
//            {
//                Dock = DockStyle.Fill,
//                Font = new Font("Segoe UI", 10F),
//                BorderStyle = BorderStyle.None,
//                ReadOnly = true,
//                BackColor = Color.White
//            };
//            policiesPanel.Controls.Add(rtbPolicies);

//            var buttonPanel = new Panel
//            {
//                Dock = DockStyle.Bottom,
//                Height = 60,
//                Padding = new Padding(0, 10, 0, 0)
//            };
//            policiesPanel.Controls.Add(buttonPanel);

//            btnEditPolicies = new Guna2Button
//            {
//                Text = "✏️ Edit",
//                Location = new Point(0, 10),
//                Size = new Size(150, 45),
//                BorderRadius = 8,
//                FillColor = Color.FromArgb(94, 148, 255),
//                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold)
//            };
//            btnEditPolicies.Click += BtnEditPolicies_Click;
//            buttonPanel.Controls.Add(btnEditPolicies);

//            btnSavePolicies = new Guna2Button
//            {
//                Text = "💾 Save",
//                Location = new Point(160, 10),
//                Size = new Size(150, 45),
//                BorderRadius = 8,
//                FillColor = Color.FromArgb(40, 167, 69),
//                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
//                Enabled = false
//            };
//            btnSavePolicies.Click += BtnSavePolicies_Click;
//            buttonPanel.Controls.Add(btnSavePolicies);

//            btnResetPolicies = new Guna2Button
//            {
//                Text = "🔄 Reset to Default",
//                Location = new Point(320, 10),
//                Size = new Size(180, 45),
//                BorderRadius = 8,
//                FillColor = Color.FromArgb(255, 193, 7),
//                ForeColor = Color.FromArgb(64, 64, 64),
//                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold)
//            };
//            btnResetPolicies.Click += BtnResetPolicies_Click;
//            buttonPanel.Controls.Add(btnResetPolicies);
//        }

//        private void InitializeDisciplinaryTab()
//        {
//            tabDisciplinary = new TabPage("Disciplinary Actions")
//            {
//                BackColor = Color.FromArgb(240, 242, 247),
//                Padding = new Padding(10)
//            };
//            tabControl.TabPages.Add(tabDisciplinary);

//            var disciplinaryPanel = new Guna2Panel
//            {
//                Dock = DockStyle.Fill,
//                BackColor = Color.White,
//                BorderRadius = 10,
//                Padding = new Padding(20)
//            };
//            disciplinaryPanel.ShadowDecoration.Enabled = true;
//            disciplinaryPanel.ShadowDecoration.Depth = 15;
//            tabDisciplinary.Controls.Add(disciplinaryPanel);

//            dgvDisciplinary = new Guna2DataGridView
//            {
//                Dock = DockStyle.Fill,
//                ReadOnly = true,
//                AllowUserToAddRows = false,
//                RowHeadersVisible = false,
//                ColumnHeadersHeight = 40
//            };

//            dgvDisciplinary.Columns.Add("ViolationType", "Violation Type");
//            dgvDisciplinary.Columns.Add("Description", "Description");
//            dgvDisciplinary.Columns.Add("Action", "Disciplinary Action");
//            dgvDisciplinary.Columns.Add("Severity", "Severity");

//            dgvDisciplinary.Columns["ViolationType"].Width = 200;
//            dgvDisciplinary.Columns["Description"].Width = 400;
//            dgvDisciplinary.Columns["Action"].Width = 250;
//            dgvDisciplinary.Columns["Severity"].Width = 150;

//            disciplinaryPanel.Controls.Add(dgvDisciplinary);

//            var buttonPanel = new FlowLayoutPanel
//            {
//                Dock = DockStyle.Bottom,
//                Height = 60,
//                Padding = new Padding(0, 10, 0, 0)
//            };
//            disciplinaryPanel.Controls.Add(buttonPanel);

//            btnAddViolation = CreateButton("➕ Add Violation", Color.FromArgb(40, 167, 69));
//            btnAddViolation.Click += BtnAddViolation_Click;
//            buttonPanel.Controls.Add(btnAddViolation);

//            btnEditViolation = CreateButton("✏️ Edit", Color.FromArgb(94, 148, 255));
//            btnEditViolation.Click += BtnEditViolation_Click;
//            buttonPanel.Controls.Add(btnEditViolation);

//            btnDeleteViolation = CreateButton("🗑️ Delete", Color.FromArgb(220, 53, 69));
//            btnDeleteViolation.Click += BtnDeleteViolation_Click;
//            buttonPanel.Controls.Add(btnDeleteViolation);
//        }

//        private Guna2Panel CreateCard(Control parent, int y, string title, int height = 120)
//        {
//            var card = new Guna2Panel
//            {
//                BackColor = Color.FromArgb(247, 248, 250),
//                BorderRadius = 8,
//                Location = new Point(23, y),
//                Size = new Size(1080, height),
//                Padding = new Padding(15)
//            };
//            parent.Controls.Add(card);

//            var lblTitle = new Label
//            {
//                Text = title,
//                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
//                ForeColor = Color.FromArgb(94, 148, 255),
//                Location = new Point(15, 15),
//                AutoSize = true
//            };
//            card.Controls.Add(lblTitle);

//            return card;
//        }

//        private Label CreateLabel(Control parent, int x, int y, string text)
//        {
//            var label = new Label
//            {
//                Text = text,
//                Font = new Font("Segoe UI", 10F),
//                ForeColor = Color.FromArgb(64, 64, 64),
//                Location = new Point(x, y),
//                AutoSize = true
//            };
//            parent.Controls.Add(label);
//            return label;
//        }

//        private Guna2DateTimePicker CreateTimePicker(Control parent, int x, int y, DateTime value)
//        {
//            var picker = new Guna2DateTimePicker
//            {
//                Location = new Point(x, y),
//                Size = new Size(200, 36),
//                BorderRadius = 6,
//                FillColor = Color.FromArgb(94, 148, 255),
//                Font = new Font("Segoe UI", 10F),
//                Format = DateTimePickerFormat.Time,
//                ShowUpDown = true,
//                Value = value
//            };
//            parent.Controls.Add(picker);
//            return picker;
//        }

//        private Guna2Button CreateButton(string text, Color color)
//        {
//            return new Guna2Button
//            {
//                Text = text,
//                Size = new Size(180, 45),
//                BorderRadius = 8,
//                FillColor = color,
//                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
//                ForeColor = Color.White,
//                Margin = new Padding(3, 3, 3, 3)
//            };
//        }

//        private void LoadSettings()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = "SELECT * FROM ShiftSettings WHERE SettingID = 1";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        if (reader.Read())
//                        {
//                            dtpShiftStart.Value = DateTime.Today.Add((TimeSpan)reader["ShiftStart"]);
//                            dtpShiftEnd.Value = DateTime.Today.Add((TimeSpan)reader["ShiftEnd"]);
//                            dtpLunchStart.Value = DateTime.Today.Add((TimeSpan)reader["LunchStart"]);
//                            dtpLunchEnd.Value = DateTime.Today.Add((TimeSpan)reader["LunchEnd"]);
//                            chkOvertimePay.Checked = (bool)reader["OvertimeEnabled"];
//                            numGracePeriod.Value = (int)reader["GracePeriodMinutes"];
//                        }
//                    }
//                }
//            }
//            catch
//            {
//                // Use default values if table doesn't exist
//                CreateDefaultSettings();
//            }
//        }

//        private void CreateDefaultSettings()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string createTable = @"
//                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ShiftSettings')
//                        BEGIN
//                            CREATE TABLE ShiftSettings (
//                                SettingID INT PRIMARY KEY DEFAULT 1,
//                                ShiftStart TIME NOT NULL DEFAULT '08:00',
//                                ShiftEnd TIME NOT NULL DEFAULT '17:00',
//                                LunchStart TIME NOT NULL DEFAULT '12:00',
//                                LunchEnd TIME NOT NULL DEFAULT '13:00',
//                                OvertimeEnabled BIT DEFAULT 0,
//                                GracePeriodMinutes INT DEFAULT 5
//                            )
//                            INSERT INTO ShiftSettings VALUES (1, '08:00', '17:00', '12:00', '13:00', 0, 5)
//                        END";
//                    using (SqlCommand cmd = new SqlCommand(createTable, conn))
//                    {
//                        cmd.ExecuteNonQuery();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error creating settings: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void LoadPolicies()
//        {
//            rtbPolicies.Text = GetDefaultPolicies();
//        }

//        private void InitializeComponent()
//        {
//            this.SuspendLayout();
//            // 
//            // ShiftPolicies
//            // 
//            this.Name = "ShiftPolicies";
//            this.Size = new System.Drawing.Size(537, 418);
//            this.ResumeLayout(false);

//        }

//        private string GetDefaultPolicies()
//        {
//            return @"COMPANY SHIFT AND WORKPLACE POLICIES

//1. WORK SCHEDULE
//• The official working hours of the company are 8:00 AM to 5:00 PM, unless otherwise specified by management.
//• Employees are expected to report to work on time and complete their assigned duties within the prescribed working hours.

//2. LUNCH BREAK
//• The designated lunch break is from 12:00 PM to 1:00 PM.
//• Lunch breaks are unpaid and are excluded from total working hours.
//• Employees must ensure proper attendance logging before and after the lunch break, where applicable.

//3. OVERTIME POLICY
//• The company does not provide overtime pay.
//• Work performed beyond regular working hours does not automatically entitle the employee to additional compensation unless expressly authorized by management.

//4. ATTENDANCE AND TIMEKEEPING
//• All employees are required to record their Time In and Time Out using the company's facial recognition attendance system.
//• Missing, incomplete, or invalid time logs shall result in salary deductions based on payroll computation rules.
//• Employees are responsible for verifying that their attendance records are properly captured.

//5. FACIAL RECOGNITION ATTENDANCE GUIDELINES
//To ensure accurate facial recognition:
//• Employees must remove eyeglasses, face masks, caps, helmets, or any accessories that may obstruct facial features before logging their attendance.
//• Employees must face the camera clearly and follow system prompts during capture.
//• Failure to comply may result in unsuccessful attendance records, which may be treated as missing logs.

//6. ABSENCES, LATENESS, AND UNDERTIME
//• Excessive absences, tardiness, and undertime are strictly not tolerated.
//• Repeated violations may lead to disciplinary actions, subject to company rules and management discretion.
//• Unauthorized absences and habitual lateness may affect employment status.

//7. ATTENDANCE DISPUTE AND CORRECTION POLICY
//• Employees must immediately report any attendance discrepancies or system errors to management.
//• Requests for correction must be supported by valid justification and are subject to approval.
//• Approved corrections shall be recorded by authorized personnel only.

//8. DISCIPLINARY ACTION POLICY
//• Failure to comply with company policies may result in progressive disciplinary action, which may include:
//   - Verbal warning
//   - Written warning
//   - Suspension
//   - Termination of employment
//• The severity of the disciplinary action depends on the nature and frequency of the violation.

//9. CARE AND USE OF COMPANY PROPERTY
//• All company-owned hardware, tools, equipment, and materials must be used responsibly and handled with care.
//• Employees are accountable for any damage, loss, or misuse of company property resulting from negligence.
//• Hardware store properties must be used exclusively for company operations.

//10. DATA PRIVACY AND BIOMETRIC INFORMATION
//• The company complies with the Data Privacy Act of 2012 (RA 10173) in the collection and processing of employee information.
//• Biometric data collected through the facial recognition system is used solely for attendance monitoring.
//• Access to sensitive employee data is restricted to authorized personnel only, in accordance with company policy.";
//        }

//        private void LoadDisciplinaryActions()
//        {
//            dgvDisciplinary.Rows.Clear();
//            dgvDisciplinary.Rows.Add("Excessive Tardiness", "3+ late arrivals within a month", "Written Warning", "Medium");
//            dgvDisciplinary.Rows.Add("Unauthorized Absence", "Absence without prior notice/approval", "Suspension (1-3 days)", "High");
//            dgvDisciplinary.Rows.Add("Missing Time Logs", "Failure to record attendance", "Salary Deduction", "Medium");
//            dgvDisciplinary.Rows.Add("Property Damage", "Negligent damage to company property", "Written Warning + Compensation", "High");
//            dgvDisciplinary.Rows.Add("Habitual Undertime", "Consistent early departure without approval", "Written Warning", "Medium");
//            dgvDisciplinary.Rows.Add("Policy Violation", "Violation of company policies", "Verbal/Written Warning", "Variable");
//        }

//        private void BtnSaveShift_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = @"UPDATE ShiftSettings SET 
//                                   ShiftStart = @ShiftStart,
//                                   ShiftEnd = @ShiftEnd,
//                                   LunchStart = @LunchStart,
//                                   LunchEnd = @LunchEnd,
//                                   OvertimeEnabled = @OvertimeEnabled,
//                                   GracePeriodMinutes = @GracePeriod
//                                   WHERE SettingID = 1";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@ShiftStart", dtpShiftStart.Value.TimeOfDay);
//                        cmd.Parameters.AddWithValue("@ShiftEnd", dtpShiftEnd.Value.TimeOfDay);
//                        cmd.Parameters.AddWithValue("@LunchStart", dtpLunchStart.Value.TimeOfDay);
//                        cmd.Parameters.AddWithValue("@LunchEnd", dtpLunchEnd.Value.TimeOfDay);
//                        cmd.Parameters.AddWithValue("@OvertimeEnabled", chkOvertimePay.Checked);
//                        cmd.Parameters.AddWithValue("@GracePeriod", numGracePeriod.Value);

//                        cmd.ExecuteNonQuery();
//                        MessageBox.Show("Shift settings saved successfully!", "Success",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error saving settings: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnEditPolicies_Click(object sender, EventArgs e)
//        {
//            rtbPolicies.ReadOnly = false;
//            rtbPolicies.BackColor = Color.FromArgb(255, 255, 224);
//            btnSavePolicies.Enabled = true;
//            btnEditPolicies.Enabled = false;
//        }

//        private void BtnSavePolicies_Click(object sender, EventArgs e)
//        {
//            rtbPolicies.ReadOnly = true;
//            rtbPolicies.BackColor = Color.White;
//            btnSavePolicies.Enabled = false;
//            btnEditPolicies.Enabled = true;
//            MessageBox.Show("Policies updated successfully!", "Success",
//                MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }

//        private void BtnResetPolicies_Click(object sender, EventArgs e)
//        {
//            var result = MessageBox.Show("Reset policies to default?", "Confirm",
//                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
//            if (result == DialogResult.Yes)
//            {
//                LoadPolicies();
//                rtbPolicies.ReadOnly = true;
//                rtbPolicies.BackColor = Color.White;
//                btnEditPolicies.Enabled = true;
//                btnSavePolicies.Enabled = false;
//            }
//        }

//        private void BtnAddViolation_Click(object sender, EventArgs e)
//        {
//            MessageBox.Show("Add Violation feature - To be implemented", "Info",
//                MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }

//        private void BtnEditViolation_Click(object sender, EventArgs e)
//        {
//            if (dgvDisciplinary.SelectedRows.Count > 0)
//            {
//                MessageBox.Show("Edit Violation feature - To be implemented", "Info",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }

//        private void BtnDeleteViolation_Click(object sender, EventArgs e)
//        {
//            if (dgvDisciplinary.SelectedRows.Count > 0)
//            {
//                var result = MessageBox.Show("Delete this violation type?", "Confirm",
//                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
//                if (result == DialogResult.Yes)
//                {
//                    dgvDisciplinary.Rows.RemoveAt(dgvDisciplinary.SelectedRows[0].Index);
//                }
//            }
//        }

//        private void BtnBack_Click(object sender, EventArgs e)
//        {
//            this.Parent?.Controls.Remove(this);
//        }
//    }
//}


using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms.AppUserControl
{
    public partial class ShiftPolicies : UserControl
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";

        private Guna2Panel mainPanel;
        private Guna2GradientPanel headerPanel;
        private Label lblTitle, lblSubtitle;
        private Guna2TabControl tabControl;
        private TabPage tabShiftSettings, tabPolicies, tabDisciplinary;

        private Guna2DateTimePicker dtpShiftStart, dtpShiftEnd, dtpLunchStart, dtpLunchEnd;
        private Guna2CheckBox chkOvertimePay;
        private Guna2NumericUpDown numGracePeriod;
        private Guna2Button btnSaveShift;

        private RichTextBox rtbPolicies;
        private Guna2Button btnEditPolicies, btnSavePolicies, btnResetPolicies;

        private Guna2DataGridView dgvDisciplinary;
        private Guna2Button btnAddViolation, btnEditViolation, btnDeleteViolation;

        public ShiftPolicies()
        {
            InitializeUI();
            EnsureDisciplinaryTableExists();
            LoadSettings();
            LoadPolicies();
            LoadDisciplinaryActions();
        }

        private void InitializeUI()
        {
            mainPanel = new Guna2Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(240, 242, 247) };
            this.Controls.Add(mainPanel);

            headerPanel = new Guna2GradientPanel
            {
                Dock = DockStyle.Top,
                Height = 100,
                FillColor = Color.FromArgb(128, 128, 255),
                FillColor2 = Color.FromArgb(128, 128, 255),
                GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
            };
            mainPanel.Controls.Add(headerPanel);

            lblTitle = new Label { Text = "Shift & Policies Manager", Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, AutoSize = true, Location = new Point(25, 20) };
            headerPanel.Controls.Add(lblTitle);
            lblSubtitle = new Label { Text = "Configure work schedules, company policies, and disciplinary actions", Font = new Font("Segoe UI", 11F), ForeColor = Color.FromArgb(240, 240, 255), BackColor = Color.Transparent, AutoSize = true, Location = new Point(30, 65) };
            headerPanel.Controls.Add(lblSubtitle);

            tabControl = new Guna2TabControl { Location = new Point(20, 115), Size = new Size(1160, 520), ItemSize = new Size(180, 45), TabMenuBackColor = Color.White };
            mainPanel.Controls.Add(tabControl);
            tabControl.TabButtonHoverState.FillColor = Color.FromArgb(231, 229, 255);
            tabControl.TabButtonHoverState.ForeColor = Color.FromArgb(94, 148, 255);
            tabControl.TabButtonIdleState.FillColor = Color.White;
            tabControl.TabButtonIdleState.ForeColor = Color.FromArgb(64, 64, 64);
            tabControl.TabButtonSelectedState.FillColor = Color.FromArgb(94, 148, 255);
            tabControl.TabButtonSelectedState.ForeColor = Color.White;

            InitializeShiftSettingsTab();
            InitializePoliciesTab();
            InitializeDisciplinaryTab();
        }

        // ── SHIFT SETTINGS ────────────────────────────────────────────
        private void InitializeShiftSettingsTab()
        {
            tabShiftSettings = new TabPage("Shift Settings") { BackColor = Color.FromArgb(240, 242, 247), Padding = new Padding(10) };
            tabControl.TabPages.Add(tabShiftSettings);

            var shiftPanel = new Guna2Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderRadius = 10, Padding = new Padding(20) };
            shiftPanel.ShadowDecoration.Enabled = true; shiftPanel.ShadowDecoration.Depth = 15;
            tabShiftSettings.Controls.Add(shiftPanel);

            int y = 20;
            var card1 = CreateCard(shiftPanel, y, "📅 Work Schedule");
            CreateLabel(card1, 18, 50, "Shift Start:"); dtpShiftStart = CreateTimePicker(card1, 18, 72, new DateTime(2025, 1, 1, 8, 0, 0));
            CreateLabel(card1, 258, 50, "Shift End:"); dtpShiftEnd = CreateTimePicker(card1, 258, 72, new DateTime(2025, 1, 1, 17, 0, 0));
            y += 135;

            var card2 = CreateCard(shiftPanel, y, "🍽️ Lunch Break (Unpaid)");
            CreateLabel(card2, 18, 50, "Lunch Start:"); dtpLunchStart = CreateTimePicker(card2, 18, 72, new DateTime(2025, 1, 1, 12, 0, 0));
            CreateLabel(card2, 258, 50, "Lunch End:"); dtpLunchEnd = CreateTimePicker(card2, 258, 72, new DateTime(2025, 1, 1, 13, 0, 0));
            y += 135;

            var card3 = CreateCard(shiftPanel, y, "⚙️ Additional Settings", 90);
            chkOvertimePay = new Guna2CheckBox { Text = "Enable Overtime Pay", Location = new Point(18, 50), Font = new Font("Segoe UI", 10F), CheckedState = { FillColor = Color.FromArgb(94, 148, 255) } };
            card3.Controls.Add(chkOvertimePay);
            CreateLabel(card3, 270, 51, "Grace Period (minutes):");
            numGracePeriod = new Guna2NumericUpDown { Location = new Point(456, 45), Size = new Size(100, 36), BorderRadius = 6, Maximum = 60, Value = 5, Font = new Font("Segoe UI", 10F) };
            card3.Controls.Add(numGracePeriod);

            btnSaveShift = new Guna2Button { Text = "💾 Save Changes", Location = new Point(23, 400), Size = new Size(200, 45), BorderRadius = 8, FillColor = Color.FromArgb(40, 167, 69), Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold), ForeColor = Color.White };
            btnSaveShift.Click += BtnSaveShift_Click;
            shiftPanel.Controls.Add(btnSaveShift);
        }

        // ── COMPANY POLICIES — manual SetBounds layout (no DockStyle on children) ──
        private void InitializePoliciesTab()
        {
            tabPolicies = new TabPage("Company Policies") { BackColor = Color.FromArgb(240, 242, 247), Padding = new Padding(10) };
            tabControl.TabPages.Add(tabPolicies);

            // ✅ No Padding on policiesPanel — Guna2Panel padding shrinks ClientSize
            //    which causes SetBounds measurements to be wrong.
            var policiesPanel = new Guna2Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderRadius = 10 };
            policiesPanel.ShadowDecoration.Enabled = true;
            policiesPanel.ShadowDecoration.Depth = 15;
            tabPolicies.Controls.Add(policiesPanel);

            const int BTN_H = 65;
            const int MARGIN = 10;

            // Button strip — plain Panel, no Dock, positioned by Layout()
            var buttonPanel = new Panel { BackColor = Color.White };
            policiesPanel.Controls.Add(buttonPanel);

            btnEditPolicies = new Guna2Button { Text = "✏️ Edit", Location = new Point(MARGIN, 10), Size = new Size(150, 45), BorderRadius = 8, FillColor = Color.FromArgb(94, 148, 255), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold) };
            btnEditPolicies.Click += BtnEditPolicies_Click;
            buttonPanel.Controls.Add(btnEditPolicies);

            btnSavePolicies = new Guna2Button { Text = "💾 Save", Location = new Point(MARGIN + 160, 10), Size = new Size(150, 45), BorderRadius = 8, FillColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), Enabled = false };
            btnSavePolicies.Click += BtnSavePolicies_Click;
            buttonPanel.Controls.Add(btnSavePolicies);

            btnResetPolicies = new Guna2Button { Text = "🔄 Reset to Default", Location = new Point(MARGIN + 320, 10), Size = new Size(190, 45), BorderRadius = 8, FillColor = Color.FromArgb(255, 193, 7), ForeColor = Color.FromArgb(64, 64, 64), Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold) };
            btnResetPolicies.Click += BtnResetPolicies_Click;
            buttonPanel.Controls.Add(btnResetPolicies);

            // RichTextBox — no Dock, sized by Layout()
            rtbPolicies = new RichTextBox { Font = new Font("Segoe UI", 10.5F), BorderStyle = BorderStyle.None, ReadOnly = true, BackColor = Color.White, ScrollBars = RichTextBoxScrollBars.Vertical };
            policiesPanel.Controls.Add(rtbPolicies);

            // ✅ KEY FIX: explicit bounds so the RTB genuinely ends above the buttons
            void Layout()
            {
                int w = policiesPanel.ClientSize.Width;
                int h = policiesPanel.ClientSize.Height;
                if (w <= 0 || h <= 0) return;

                // Button strip pinned to bottom edge
                buttonPanel.SetBounds(0, h - BTN_H, w, BTN_H);

                // RichTextBox fills everything above the button strip
                rtbPolicies.SetBounds(MARGIN, MARGIN, w - MARGIN * 2, h - BTN_H - MARGIN * 2);
            }

            policiesPanel.Resize += (s, e) => Layout();
            policiesPanel.HandleCreated += (s, e) => Layout();
        }

        // ── DISCIPLINARY ──────────────────────────────────────────────
        private void InitializeDisciplinaryTab()
        {
            tabDisciplinary = new TabPage("Disciplinary Actions") { BackColor = Color.FromArgb(240, 242, 247), Padding = new Padding(10) };
            tabControl.TabPages.Add(tabDisciplinary);

            var disciplinaryPanel = new Guna2Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderRadius = 10 };
            disciplinaryPanel.ShadowDecoration.Enabled = true; disciplinaryPanel.ShadowDecoration.Depth = 15;
            tabDisciplinary.Controls.Add(disciplinaryPanel);

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 65, BackColor = Color.White, Padding = new Padding(10, 10, 10, 10) };
            disciplinaryPanel.Controls.Add(buttonPanel);

            btnAddViolation = CreateButton("➕ Add Violation", Color.FromArgb(40, 167, 69)); btnAddViolation.Click += BtnAddViolation_Click; buttonPanel.Controls.Add(btnAddViolation);
            btnEditViolation = CreateButton("✏️ Edit", Color.FromArgb(94, 148, 255)); btnEditViolation.Click += BtnEditViolation_Click; buttonPanel.Controls.Add(btnEditViolation);
            btnDeleteViolation = CreateButton("🗑️ Delete", Color.FromArgb(220, 53, 69)); btnDeleteViolation.Click += BtnDeleteViolation_Click; buttonPanel.Controls.Add(btnDeleteViolation);

            dgvDisciplinary = new Guna2DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, ColumnHeadersHeight = 45, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, Font = new Font("Segoe UI", 12F) };
            dgvDisciplinary.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            dgvDisciplinary.EnableHeadersVisualStyles = false;
            dgvDisciplinary.RowTemplate.Height = 40;

            dgvDisciplinary.Columns.Add("ID", "ID"); dgvDisciplinary.Columns["ID"].Visible = false;
            dgvDisciplinary.Columns.Add("ViolationType", "Violation Type");
            dgvDisciplinary.Columns.Add("Description", "Description");
            dgvDisciplinary.Columns.Add("Action", "Disciplinary Action");
            dgvDisciplinary.Columns.Add("Severity", "Severity");

            dgvDisciplinary.VisibleChanged += (s, ev) =>
            {
                if (!dgvDisciplinary.Visible || dgvDisciplinary.Width <= 0) return;
                int total = dgvDisciplinary.Width - 2;
                dgvDisciplinary.Columns["ViolationType"].Width = (int)(total * 0.20);
                dgvDisciplinary.Columns["Description"].Width = (int)(total * 0.38);
                dgvDisciplinary.Columns["Action"].Width = (int)(total * 0.27);
                dgvDisciplinary.Columns["Severity"].Width = total - dgvDisciplinary.Columns["ViolationType"].Width - dgvDisciplinary.Columns["Description"].Width - dgvDisciplinary.Columns["Action"].Width;
            };
            disciplinaryPanel.Controls.Add(dgvDisciplinary);
        }

        // ── HELPERS ───────────────────────────────────────────────────
        private Guna2Panel CreateCard(Control parent, int y, string title, int height = 120)
        {
            var card = new Guna2Panel { BackColor = Color.FromArgb(247, 248, 250), BorderRadius = 8, Location = new Point(23, y), Size = new Size(1080, height), Padding = new Padding(15) };
            parent.Controls.Add(card);
            card.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(94, 148, 255), Location = new Point(15, 15), AutoSize = true });
            return card;
        }

        private Label CreateLabel(Control parent, int x, int y, string text)
        {
            var lbl = new Label { Text = text, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(64, 64, 64), Location = new Point(x, y), AutoSize = true };
            parent.Controls.Add(lbl); return lbl;
        }

        private Guna2DateTimePicker CreateTimePicker(Control parent, int x, int y, DateTime value)
        {
            var p = new Guna2DateTimePicker { Location = new Point(x, y), Size = new Size(200, 36), BorderRadius = 6, FillColor = Color.FromArgb(94, 148, 255), Font = new Font("Segoe UI", 10F), Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = value };
            parent.Controls.Add(p); return p;
        }

        private Guna2Button CreateButton(string text, Color color) =>
            new Guna2Button { Text = text, Size = new Size(180, 45), BorderRadius = 8, FillColor = color, Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), ForeColor = Color.White, Margin = new Padding(3) };

        // ── SHIFT DB ──────────────────────────────────────────────────
        private void LoadSettings()
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT * FROM ShiftSettings WHERE SettingID=1", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            dtpShiftStart.Value = DateTime.Today.Add((TimeSpan)r["ShiftStart"]);
                            dtpShiftEnd.Value = DateTime.Today.Add((TimeSpan)r["ShiftEnd"]);
                            dtpLunchStart.Value = DateTime.Today.Add((TimeSpan)r["LunchStart"]);
                            dtpLunchEnd.Value = DateTime.Today.Add((TimeSpan)r["LunchEnd"]);
                            chkOvertimePay.Checked = (bool)r["OvertimeEnabled"];
                            numGracePeriod.Value = (int)r["GracePeriodMinutes"];
                        }
                    }
                }
            }
            catch { CreateDefaultSettings(); }
        }

        private void CreateDefaultSettings()
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    new SqlCommand(@"IF NOT EXISTS(SELECT * FROM sys.tables WHERE name='ShiftSettings') BEGIN
                        CREATE TABLE ShiftSettings(SettingID INT PRIMARY KEY DEFAULT 1,ShiftStart TIME NOT NULL DEFAULT '08:00',ShiftEnd TIME NOT NULL DEFAULT '17:00',LunchStart TIME NOT NULL DEFAULT '12:00',LunchEnd TIME NOT NULL DEFAULT '13:00',OvertimeEnabled BIT DEFAULT 0,GracePeriodMinutes INT DEFAULT 5)
                        INSERT INTO ShiftSettings VALUES(1,'08:00','17:00','12:00','13:00',0,5) END", conn).ExecuteNonQuery();
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSaveShift_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE ShiftSettings SET ShiftStart=@SS,ShiftEnd=@SE,LunchStart=@LS,LunchEnd=@LE,OvertimeEnabled=@OE,GracePeriodMinutes=@GP WHERE SettingID=1", conn))
                    {
                        cmd.Parameters.AddWithValue("@SS", dtpShiftStart.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@SE", dtpShiftEnd.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@LS", dtpLunchStart.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@LE", dtpLunchEnd.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@OE", chkOvertimePay.Checked);
                        cmd.Parameters.AddWithValue("@GP", numGracePeriod.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Shift settings saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ── DISCIPLINARY DB ───────────────────────────────────────────
        private void EnsureDisciplinaryTableExists()
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    new SqlCommand(@"IF NOT EXISTS(SELECT * FROM sys.tables WHERE name='DisciplinaryActions') BEGIN
                        CREATE TABLE DisciplinaryActions(ID INT IDENTITY(1,1) PRIMARY KEY,ViolationType NVARCHAR(200) NOT NULL,Description NVARCHAR(500) NOT NULL,Action NVARCHAR(300) NOT NULL,Severity NVARCHAR(50) NOT NULL);
                        INSERT INTO DisciplinaryActions(ViolationType,Description,Action,Severity) VALUES
                        ('Excessive Tardiness','3+ late arrivals within a month','Written Warning','Medium'),
                        ('Unauthorized Absence','Absence without prior notice/approval','Suspension (1-3 days)','High'),
                        ('Missing Time Logs','Failure to record attendance','Salary Deduction','Medium'),
                        ('Property Damage','Negligent damage to company property','Written Warning + Compensation','High'),
                        ('Habitual Undertime','Consistent early departure without approval','Written Warning','Medium'),
                        ('Policy Violation','Violation of company policies','Verbal/Written Warning','Variable'); END", conn).ExecuteNonQuery();
                }
            }
            catch (Exception ex) { MessageBox.Show($"DB init error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void LoadDisciplinaryActions()
        {
            dgvDisciplinary.Rows.Clear();
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT ID,ViolationType,Description,Action,Severity FROM DisciplinaryActions ORDER BY ID", conn))
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            dgvDisciplinary.Rows.Add(r["ID"].ToString(), r["ViolationType"].ToString(), r["Description"].ToString(), r["Action"].ToString(), r["Severity"].ToString());
                }
            }
            catch (Exception ex) { MessageBox.Show($"Load error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnAddViolation_Click(object sender, EventArgs e)
        {
            string vt = "", desc = "", act = "", sev = "Medium";
            if (!ShowViolationDialog("Add Violation", ref vt, ref desc, ref act, ref sev)) return;
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("INSERT INTO DisciplinaryActions(ViolationType,Description,Action,Severity) VALUES(@VT,@D,@A,@S); SELECT SCOPE_IDENTITY();", conn))
                    {
                        cmd.Parameters.AddWithValue("@VT", vt); cmd.Parameters.AddWithValue("@D", desc);
                        cmd.Parameters.AddWithValue("@A", act); cmd.Parameters.AddWithValue("@S", sev);
                        int id = Convert.ToInt32(cmd.ExecuteScalar());
                        dgvDisciplinary.Rows.Add(id.ToString(), vt, desc, act, sev);
                    }
                }
                MessageBox.Show("Violation added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnEditViolation_Click(object sender, EventArgs e)
        {
            if (dgvDisciplinary.SelectedRows.Count == 0) { MessageBox.Show("Select a violation first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var row = dgvDisciplinary.SelectedRows[0];
            string id = row.Cells["ID"].Value?.ToString() ?? "0", vt = row.Cells["ViolationType"].Value?.ToString() ?? "", desc = row.Cells["Description"].Value?.ToString() ?? "", act = row.Cells["Action"].Value?.ToString() ?? "", sev = row.Cells["Severity"].Value?.ToString() ?? "Medium";
            if (!ShowViolationDialog("Edit Violation", ref vt, ref desc, ref act, ref sev)) return;
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE DisciplinaryActions SET ViolationType=@VT,Description=@D,Action=@A,Severity=@S WHERE ID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@VT", vt); cmd.Parameters.AddWithValue("@D", desc);
                        cmd.Parameters.AddWithValue("@A", act); cmd.Parameters.AddWithValue("@S", sev);
                        cmd.Parameters.AddWithValue("@ID", int.Parse(id));
                        cmd.ExecuteNonQuery();
                    }
                }
                row.Cells["ViolationType"].Value = vt; row.Cells["Description"].Value = desc; row.Cells["Action"].Value = act; row.Cells["Severity"].Value = sev;
                MessageBox.Show("Violation updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnDeleteViolation_Click(object sender, EventArgs e)
        {
            if (dgvDisciplinary.SelectedRows.Count == 0) { MessageBox.Show("Select a violation first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var row = dgvDisciplinary.SelectedRows[0];
            string id = row.Cells["ID"].Value?.ToString() ?? "0", name = row.Cells["ViolationType"].Value?.ToString() ?? "this violation";
            if (MessageBox.Show($"Delete \"{name}\"?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("DELETE FROM DisciplinaryActions WHERE ID=@ID", conn))
                    { cmd.Parameters.AddWithValue("@ID", int.Parse(id)); cmd.ExecuteNonQuery(); }
                }
                dgvDisciplinary.Rows.RemoveAt(row.Index);
                MessageBox.Show("Violation deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ── POLICIES EVENTS ───────────────────────────────────────────
        private void LoadPolicies() => rtbPolicies.Text = GetDefaultPolicies();

        private void BtnEditPolicies_Click(object sender, EventArgs e)
        { rtbPolicies.ReadOnly = false; rtbPolicies.BackColor = Color.FromArgb(255, 255, 224); btnSavePolicies.Enabled = true; btnEditPolicies.Enabled = false; }

        private void BtnSavePolicies_Click(object sender, EventArgs e)
        { rtbPolicies.ReadOnly = true; rtbPolicies.BackColor = Color.White; btnSavePolicies.Enabled = false; btnEditPolicies.Enabled = true; MessageBox.Show("Policies updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); }

        private void BtnResetPolicies_Click(object sender, EventArgs e)
        { if (MessageBox.Show("Reset to default?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) { LoadPolicies(); rtbPolicies.ReadOnly = true; rtbPolicies.BackColor = Color.White; btnEditPolicies.Enabled = true; btnSavePolicies.Enabled = false; } }

        // ── VIOLATION DIALOG ──────────────────────────────────────────
        private bool ShowViolationDialog(string titleText, ref string violationType, ref string description, ref string action, ref string severity)
        {
            using (var dlg = new Form())
            {
                dlg.Text = titleText; dlg.Size = new Size(520, 360); dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog; dlg.MaximizeBox = false; dlg.MinimizeBox = false; dlg.BackColor = Color.FromArgb(240, 242, 247);
                int lx = 20, cx = 195, w = 290, ly = 20;
                var lblVT = new Label { Text = "Violation Type:", Location = new Point(lx, ly + 4), AutoSize = true, Font = new Font("Segoe UI", 9.5F) }; var txtVT = new TextBox { Location = new Point(cx, ly), Size = new Size(w, 28), Text = violationType, Font = new Font("Segoe UI", 9.5F) }; ly += 45;
                var lblDesc = new Label { Text = "Description:", Location = new Point(lx, ly + 4), AutoSize = true, Font = new Font("Segoe UI", 9.5F) }; var txtDesc = new TextBox { Location = new Point(cx, ly), Size = new Size(w, 28), Text = description, Font = new Font("Segoe UI", 9.5F) }; ly += 45;
                var lblAct = new Label { Text = "Disciplinary Action:", Location = new Point(lx, ly + 4), AutoSize = true, Font = new Font("Segoe UI", 9.5F) }; var txtAct = new TextBox { Location = new Point(cx, ly), Size = new Size(w, 28), Text = action, Font = new Font("Segoe UI", 9.5F) }; ly += 45;
                var lblSev = new Label { Text = "Severity:", Location = new Point(lx, ly + 4), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
                var cmbSev = new ComboBox { Location = new Point(cx, ly), Size = new Size(w, 28), Font = new Font("Segoe UI", 9.5F), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbSev.Items.AddRange(new object[] { "Low", "Medium", "High", "Variable", "Critical" });
                cmbSev.SelectedItem = string.IsNullOrEmpty(severity) ? "Medium" : severity; ly += 55;
                var btnOk = new Button { Text = "Save", Location = new Point(cx, ly), Size = new Size(135, 36), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), DialogResult = DialogResult.OK };
                var btnCancel = new Button { Text = "Cancel", Location = new Point(cx + 145, ly), Size = new Size(135, 36), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), DialogResult = DialogResult.Cancel };
                btnOk.FlatAppearance.BorderSize = btnCancel.FlatAppearance.BorderSize = 0;
                btnOk.Click += (s, ev) => { if (string.IsNullOrWhiteSpace(txtVT.Text) || string.IsNullOrWhiteSpace(txtDesc.Text) || string.IsNullOrWhiteSpace(txtAct.Text)) { MessageBox.Show("Please fill all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); dlg.DialogResult = DialogResult.None; } };
                dlg.Controls.AddRange(new Control[] { lblVT, txtVT, lblDesc, txtDesc, lblAct, txtAct, lblSev, cmbSev, btnOk, btnCancel });
                dlg.AcceptButton = btnOk; dlg.CancelButton = btnCancel;
                if (dlg.ShowDialog() != DialogResult.OK) return false;
                violationType = txtVT.Text.Trim(); description = txtDesc.Text.Trim(); action = txtAct.Text.Trim(); severity = cmbSev.SelectedItem?.ToString() ?? "Medium"; return true;
            }
        }

        private void InitializeComponent()
        { this.SuspendLayout(); this.Name = "ShiftPolicies"; this.Size = new System.Drawing.Size(537, 418); this.ResumeLayout(false); }

        private string GetDefaultPolicies() => @"COMPANY SHIFT AND WORKPLACE POLICIES

1. WORK SCHEDULE
• The official working hours of the company are 8:00 AM to 5:00 PM, unless otherwise specified by management.
• Employees are expected to report to work on time and complete their assigned duties within the prescribed working hours.

2. LUNCH BREAK
• The designated lunch break is from 12:00 PM to 1:00 PM.
• Lunch breaks are unpaid and are excluded from total working hours.
• Employees must ensure proper attendance logging before and after the lunch break, where applicable.

3. OVERTIME POLICY
• The company does not provide overtime pay.
• Work performed beyond regular working hours does not automatically entitle the employee to additional compensation unless expressly authorized by management.

4. ATTENDANCE AND TIMEKEEPING
• All employees are required to record their Time In and Time Out using the company's facial recognition attendance system.
• Missing, incomplete, or invalid time logs shall result in salary deductions based on payroll computation rules.
• Employees are responsible for verifying that their attendance records are properly captured.

5. FACIAL RECOGNITION ATTENDANCE GUIDELINES
To ensure accurate facial recognition:
• Employees must remove eyeglasses, face masks, caps, helmets, or any accessories that may obstruct facial features before logging their attendance.
• Employees must face the camera clearly and follow system prompts during capture.
• Failure to comply may result in unsuccessful attendance records, which may be treated as missing logs.

6. ABSENCES, LATENESS, AND UNDERTIME
• Excessive absences, tardiness, and undertime are strictly not tolerated.
• Repeated violations may lead to disciplinary actions, subject to company rules and management discretion.
• Unauthorized absences and habitual lateness may affect employment status.

7. ATTENDANCE DISPUTE AND CORRECTION POLICY
• Employees must immediately report any attendance discrepancies or system errors to management.
• Requests for correction must be supported by valid justification and are subject to approval.
• Approved corrections shall be recorded by authorized personnel only.

8. DISCIPLINARY ACTION POLICY
• Failure to comply with company policies may result in progressive disciplinary action, which may include:
   - Verbal warning
   - Written warning
   - Suspension
   - Termination of employment
• The severity of the disciplinary action depends on the nature and frequency of the violation.

9. CARE AND USE OF COMPANY PROPERTY
• All company-owned hardware, tools, equipment, and materials must be used responsibly and handled with care.
• Employees are accountable for any damage, loss, or misuse of company property resulting from negligence.
• Hardware store properties must be used exclusively for company operations.

10. DATA PRIVACY AND BIOMETRIC INFORMATION
• The company complies with the Data Privacy Act of 2012 (RA 10173) in the collection and processing of employee information.
• Biometric data collected through the facial recognition system is used solely for attendance monitoring.
• Access to sensitive employee data is restricted to authorized personnel only, in accordance with company policy.";
    }
}
