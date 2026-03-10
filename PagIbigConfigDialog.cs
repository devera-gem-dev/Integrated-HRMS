//using System;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class PagIbigConfigDialog : Form
//    {
//        private string connectionString;
//        private int? rateId = null;
//        private Panel headerPanel;
//        private ComboBox cboType;
//        private TextBox txtRate, txtSalaryCap, txtEmployee, txtEmployer, txtTotal;
//        private DateTimePicker dtpEffective;
//        private CheckBox chkActive;
//        private Button btnSave, btnCancel;

//        public PagIbigConfigDialog(string connString, int? editRateId = null)
//        {
//            connectionString = connString;
//            rateId = editRateId;
//            InitializeComponent();
//            SetupControls();
//            if (rateId.HasValue) LoadData();
//        }

//        private void InitializeComponent()
//        {
//            this.SuspendLayout();
//            this.ClientSize = new System.Drawing.Size(550, 480);
//            this.Text = rateId.HasValue ? "Edit Pag-IBIG Rate" : "Pag-IBIG Configuration";
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.FormBorderStyle = FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.MinimizeBox = false;
//            this.BackColor = Color.White;
//            this.ResumeLayout(false);
//        }

//        private void SetupControls()
//        {
//            // Header Panel (Orange)
//            headerPanel = new Panel
//            {
//                Dock = DockStyle.Top,
//                Height = 70,
//                BackColor = Color.FromArgb(255, 152, 0) // Orange
//            };
//            this.Controls.Add(headerPanel);

//            Label titleLabel = new Label
//            {
//                Text = "Pag-IBIG Contribution Configuration",
//                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
//                ForeColor = Color.White,
//                Location = new Point(20, 25),
//                AutoSize = true,
//                BackColor = Color.Transparent
//            };
//            headerPanel.Controls.Add(titleLabel);

//            int yPos = headerPanel.Bottom + 20;
//            int inputXPos = 250;

//            // Contribution Type
//            AddLabel("Contribution Type:", 20, yPos);
//            cboType = new ComboBox
//            {
//                Location = new Point(inputXPos, yPos),
//                Size = new Size(260, 25),
//                Font = new Font("Segoe UI", 10F),
//                DropDownStyle = ComboBoxStyle.DropDownList,
//                Enabled = false
//            };
//            cboType.Items.Add("Pag-IBIG");
//            cboType.SelectedIndex = 0;
//            this.Controls.Add(cboType);

//            yPos += 40;
//            AddLabel("Contribution Rate (%):", 20, yPos);
//            txtRate = AddReadOnlyTextBox(inputXPos, yPos, "2.0");

//            yPos += 40;
//            AddLabel("Salary Cap (₱):", 20, yPos);
//            txtSalaryCap = AddReadOnlyTextBox(inputXPos, yPos, "10,000.00");

//            yPos += 40;
//            AddLabel("Employee Contribution (₱):", 20, yPos);
//            txtEmployee = AddReadOnlyTextBox(inputXPos, yPos, "200.00");

//            yPos += 40;
//            AddLabel("Employer Contribution (₱):", 20, yPos);
//            txtEmployer = AddReadOnlyTextBox(inputXPos, yPos, "200.00");

//            yPos += 40;
//            AddLabel("Total Contribution (₱):", 20, yPos);
//            txtTotal = new TextBox
//            {
//                Location = new Point(inputXPos, yPos),
//                Size = new Size(260, 25),
//                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
//                ReadOnly = true,
//                BackColor = Color.FromArgb(255, 235, 205), // Light orange
//                Text = "400.00"
//            };
//            this.Controls.Add(txtTotal);

//            yPos += 40;
//            AddLabel("Effective Date:", 20, yPos);
//            dtpEffective = new DateTimePicker
//            {
//                Location = new Point(inputXPos, yPos),
//                Size = new Size(260, 25),
//                Font = new Font("Segoe UI", 10F),
//                Format = DateTimePickerFormat.Short,
//                Value = new DateTime(2025, 1, 1)
//            };
//            this.Controls.Add(dtpEffective);

//            yPos += 40;
//            chkActive = new CheckBox
//            {
//                Text = "Active",
//                Location = new Point(inputXPos, yPos),
//                Checked = true,
//                Font = new Font("Segoe UI", 10F)
//            };
//            this.Controls.Add(chkActive);

//            yPos += 50;
//            btnSave = new Button
//            {
//                Text = "Save",
//                Location = new Point(260, yPos),
//                Size = new Size(100, 36),
//                BackColor = Color.FromArgb(76, 175, 80), // Green
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnSave.FlatAppearance.BorderSize = 0;
//            btnSave.Click += BtnSave_Click;
//            this.Controls.Add(btnSave);

//            btnCancel = new Button
//            {
//                Text = "Cancel",
//                Location = new Point(370, yPos),
//                Size = new Size(100, 36),
//                BackColor = Color.FromArgb(158, 158, 158), // Gray
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnCancel.FlatAppearance.BorderSize = 0;
//            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
//            this.Controls.Add(btnCancel);
//        }

//        private void AddLabel(string text, int x, int y)
//        {
//            Label label = new Label
//            {
//                Text = text,
//                Location = new Point(x, y + 3),
//                AutoSize = true,
//                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
//            };
//            this.Controls.Add(label);
//        }

//        private TextBox AddReadOnlyTextBox(int x, int y, string defaultValue)
//        {
//            TextBox txt = new TextBox
//            {
//                Location = new Point(x, y),
//                Size = new Size(260, 25),
//                Font = new Font("Segoe UI", 10F),
//                ReadOnly = true,
//                BackColor = Color.FromArgb(240, 240, 240),
//                Text = defaultValue
//            };
//            this.Controls.Add(txt);
//            return txt;
//        }

//        private void LoadData()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    SqlCommand cmd = new SqlCommand("SELECT * FROM StatutoryRates WHERE RateID = @RateID", conn);
//                    cmd.Parameters.AddWithValue("@RateID", rateId);
//                    SqlDataReader reader = cmd.ExecuteReader();
//                    if (reader.Read())
//                    {
//                        txtRate.Text = reader["ContributionRatePercent"]?.ToString() ?? "2.0";
//                        txtSalaryCap.Text = reader["SalaryCap"] == DBNull.Value ? "10,000.00" : Convert.ToDecimal(reader["SalaryCap"]).ToString("N2");
//                        txtEmployee.Text = reader["EmployeeContribution"] == DBNull.Value ? "200.00" : Convert.ToDecimal(reader["EmployeeContribution"]).ToString("N2");
//                        txtEmployer.Text = reader["EmployerContribution"] == DBNull.Value ? "200.00" : Convert.ToDecimal(reader["EmployerContribution"]).ToString("N2");
//                        txtTotal.Text = reader["TotalContribution"] == DBNull.Value ? "400.00" : Convert.ToDecimal(reader["TotalContribution"]).ToString("N2");
//                        dtpEffective.Value = Convert.ToDateTime(reader["EffectiveDate"]);
//                        chkActive.Checked = Convert.ToBoolean(reader["IsActive"]);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error loading data: " + ex.Message, "Error",
//                              MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnSave_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    SqlCommand cmd;

//                    if (rateId.HasValue)
//                    {
//                        cmd = new SqlCommand(@"UPDATE StatutoryRates SET 
//                                             ContributionType = @Type, 
//                                             ContributionRatePercent = @Rate,
//                                             SalaryCap = @SalaryCap,
//                                             EmployeeContribution = @Employee, 
//                                             EmployerContribution = @Employer,
//                                             TotalContribution = @Total,
//                                             EffectiveDate = @Date, 
//                                             IsActive = @Active,
//                                             ModifiedDate = GETDATE()
//                                             WHERE RateID = @RateID", conn);
//                        cmd.Parameters.AddWithValue("@RateID", rateId);
//                    }
//                    else
//                    {
//                        cmd = new SqlCommand(@"INSERT INTO StatutoryRates 
//                                             (ContributionType, ContributionRatePercent, 
//                                              SalaryCap,
//                                              EmployeeContribution, EmployerContribution, 
//                                              TotalContribution, EffectiveDate, IsActive) 
//                                             VALUES (@Type, @Rate, @SalaryCap, 
//                                                     @Employee, @Employer, @Total, @Date, @Active)", conn);
//                    }

//                    cmd.Parameters.AddWithValue("@Type", "Pag-IBIG");
//                    cmd.Parameters.AddWithValue("@Rate", decimal.Parse(txtRate.Text));
//                    cmd.Parameters.AddWithValue("@SalaryCap", decimal.Parse(txtSalaryCap.Text.Replace(",", "")));
//                    cmd.Parameters.AddWithValue("@Employee", decimal.Parse(txtEmployee.Text.Replace(",", "")));
//                    cmd.Parameters.AddWithValue("@Employer", decimal.Parse(txtEmployer.Text.Replace(",", "")));
//                    cmd.Parameters.AddWithValue("@Total", decimal.Parse(txtTotal.Text.Replace(",", "")));
//                    cmd.Parameters.AddWithValue("@Date", dtpEffective.Value);
//                    cmd.Parameters.AddWithValue("@Active", chkActive.Checked);

//                    cmd.ExecuteNonQuery();
//                    MessageBox.Show("Pag-IBIG configuration saved successfully!", "Success",
//                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    this.DialogResult = DialogResult.OK;
//                    this.Close();
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error saving: " + ex.Message, "Error",
//                              MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }
//    }
//}






using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class PagIbigConfigDialog : Form
    {
        private string connectionString;
        private int? rateId = null;
        private Panel headerPanel;
        private ComboBox cboType;
        private TextBox txtEERate, txtERRate, txtSalaryCap;
        private DateTimePicker dtpEffective;
        private CheckBox chkActive;
        private Button btnSave, btnEdit;

        // Calculator fields
        private TextBox txtDailyRate, txtMonthlyComp;
        private TextBox txtEEContribution, txtERContribution, txtWeeklyEE, txtWeeklyER;
        private Label lblResult;
        private Button btnCalculate;

        public PagIbigConfigDialog(string connString)
        {
            connectionString = connString;
            InitializeComponent();
            SetupControls();
            LoadActiveRate();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(600, 720);
            this.Text = "Pag-IBIG Configuration & Calculator";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.ResumeLayout(false);
        }

        private void SetupControls()
        {
            // Header Panel (Orange)
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(255, 152, 0)
            };
            this.Controls.Add(headerPanel);

            Label titleLabel = new Label
            {
                Text = "Pag-IBIG Configuration & Calculator",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(titleLabel);

            // ===== CONFIGURATION SECTION =====
            int yPos = headerPanel.Bottom + 15;
            AddSectionLabel("CONFIGURATION SETTINGS", 20, yPos);
            yPos += 30;

            int labelX = 20;
            int inputX = 220;

            // Contribution Type
            AddLabel("Contribution Type:", labelX, yPos);
            cboType = new ComboBox
            {
                Location = new Point(inputX, yPos),
                Size = new Size(350, 23),
                Font = new Font("Segoe UI", 9F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Enabled = false
            };
            cboType.Items.Add("Pag-IBIG");
            cboType.SelectedIndex = 0;
            this.Controls.Add(cboType);

            yPos += 32;
            AddLabel("EE Contribution Rate (%):", labelX, yPos);
            txtEERate = AddTextBox(inputX, yPos, "2.0");
            txtEERate.ReadOnly = true;
            txtEERate.BackColor = Color.FromArgb(240, 240, 240);

            yPos += 32;
            AddLabel("ER Contribution Rate (%):", labelX, yPos);
            txtERRate = AddTextBox(inputX, yPos, "2.0");
            txtERRate.ReadOnly = true;
            txtERRate.BackColor = Color.FromArgb(240, 240, 240);

            yPos += 32;
            AddLabel("Salary Cap (₱):", labelX, yPos);
            txtSalaryCap = AddTextBox(inputX, yPos, "10000.00");
            txtSalaryCap.ReadOnly = true;
            txtSalaryCap.BackColor = Color.FromArgb(240, 240, 240);

            yPos += 32;
            AddLabel("Effective Date:", labelX, yPos);
            dtpEffective = new DateTimePicker
            {
                Location = new Point(inputX, yPos),
                Size = new Size(350, 23),
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            this.Controls.Add(dtpEffective);

            yPos += 32;
            chkActive = new CheckBox
            {
                Text = "Active Configuration",
                Location = new Point(inputX, yPos),
                Checked = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                AutoSize = true
            };
            this.Controls.Add(chkActive);

            // Configuration Buttons
            yPos += 40;
            btnEdit = new Button
            {
                Text = "Edit",
                Location = new Point(260, yPos),
                Size = new Size(90, 32),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += BtnEdit_Click;
            this.Controls.Add(btnEdit);

            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(360, yPos),
                Size = new Size(90, 32),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // ===== CALCULATOR SECTION =====
            yPos += 50;
            AddSectionLabel("CONTRIBUTION CALCULATOR", 20, yPos);
            yPos += 30;

            AddLabel("Daily Rate (₱):", labelX, yPos);
            txtDailyRate = AddTextBox(inputX, yPos, "");
            txtDailyRate.TextChanged += OnDailyRateChanged;
            txtDailyRate.BackColor = Color.FromArgb(255, 250, 205); // Light yellow for input

            yPos += 32;
            AddLabel("Monthly Compensation (₱):", labelX, yPos);
            txtMonthlyComp = new TextBox
            {
                Location = new Point(inputX, yPos),
                Size = new Size(350, 23),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ReadOnly = true,
                BackColor = Color.FromArgb(240, 240, 240),
                Text = "0.00"
            };
            this.Controls.Add(txtMonthlyComp);

            yPos += 40;
            AddLabel("EE Contribution (Monthly):", labelX, yPos);
            txtEEContribution = AddReadOnlyResultBox(inputX, yPos);

            yPos += 32;
            AddLabel("Weekly EE Contribution:", labelX, yPos);
            txtWeeklyEE = AddReadOnlyResultBox(inputX, yPos);

            yPos += 32;
            AddLabel("ER Contribution (Monthly):", labelX, yPos);
            txtERContribution = AddReadOnlyResultBox(inputX, yPos);

            yPos += 32;
            AddLabel("Weekly ER Contribution:", labelX, yPos);
            txtWeeklyER = AddReadOnlyResultBox(inputX, yPos);

            yPos += 40;
            btnCalculate = new Button
            {
                Text = "Calculate Contribution",
                Location = new Point(220, yPos),
                Size = new Size(200, 32),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.Click += BtnCalculate_Click;
            this.Controls.Add(btnCalculate);

            yPos += 40;
            lblResult = new Label
            {
                Location = new Point(20, yPos),
                Size = new Size(560, 25),
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 100, 100),
                Text = "Enter daily rate and click 'Calculate Contribution'",
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblResult);
        }

        private void AddSectionLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(560, 22),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 152, 0),
                BackColor = Color.FromArgb(250, 250, 250),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            this.Controls.Add(label);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y + 2),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            this.Controls.Add(label);
        }

        private TextBox AddTextBox(int x, int y, string defaultValue)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(350, 23),
                Font = new Font("Segoe UI", 9F),
                Text = defaultValue
            };
            this.Controls.Add(txt);
            return txt;
        }

        private TextBox AddReadOnlyResultBox(int x, int y)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(350, 23),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ReadOnly = true,
                BackColor = Color.FromArgb(255, 235, 205),
                Text = "₱ 0.00",
                TextAlign = HorizontalAlignment.Right
            };
            this.Controls.Add(txt);
            return txt;
        }

        private void LoadActiveRate()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT TOP 1 * FROM StatutoryRates 
                                                     WHERE ContributionType = 'Pag-IBIG' 
                                                     AND IsActive = 1 
                                                     ORDER BY EffectiveDate DESC", conn);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        rateId = Convert.ToInt32(reader["RateID"]);

                        // Load EE rate (default 1%)
                        if (reader["ContributionRatePercent"] != DBNull.Value)
                            txtEERate.Text = Convert.ToDecimal(reader["ContributionRatePercent"]).ToString("0.00");

                        // Load ER rate from ERContributionRate column
                        if (reader["ERContributionRate"] != DBNull.Value)
                            txtERRate.Text = Convert.ToDecimal(reader["ERContributionRate"]).ToString("0.00");
                        else
                            txtERRate.Text = "2.00"; // Default ER rate

                        if (reader["SalaryCap"] != DBNull.Value)
                            txtSalaryCap.Text = Convert.ToDecimal(reader["SalaryCap"]).ToString("0.00");

                        dtpEffective.Value = Convert.ToDateTime(reader["EffectiveDate"]);
                        chkActive.Checked = Convert.ToBoolean(reader["IsActive"]);

                        SetReadOnlyMode();
                    }
                    else
                    {
                        // No existing config, allow creation
                        SetEditMode();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading configuration: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetEditMode();
            }
        }

        private void OnDailyRateChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtDailyRate.Text, out decimal dailyRate) && dailyRate > 0)
            {
                // Monthly = Daily Rate × 26 days
                decimal monthlyComp = dailyRate * 26;
                txtMonthlyComp.Text = monthlyComp.ToString("N2");
            }
            else
            {
                txtMonthlyComp.Text = "0.00";
                ClearCalculations();
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            CalculateContributions(sender, e);
        }

        private void CalculateContributions(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtMonthlyComp.Text.Replace(",", ""), out decimal monthlyComp) || monthlyComp <= 0)
                {
                    ClearCalculations();
                    return;
                }

                if (!decimal.TryParse(txtEERate.Text, out decimal eeRate) ||
                    !decimal.TryParse(txtERRate.Text, out decimal erRate) ||
                    !decimal.TryParse(txtSalaryCap.Text.Replace(",", ""), out decimal salaryCap))
                {
                    return;
                }

                // Apply Pag-IBIG formula
                decimal pagibigBase = Math.Min(monthlyComp, salaryCap);

                decimal eeContribution = pagibigBase * (eeRate / 100);
                decimal erContribution = pagibigBase * (erRate / 100);

                // Weekly contributions (divide by 4)
                decimal weeklyEE = eeContribution / 4;
                decimal weeklyER = erContribution / 4;

                txtEEContribution.Text = "₱ " + eeContribution.ToString("N2");
                txtWeeklyEE.Text = "₱ " + weeklyEE.ToString("N2");
                txtERContribution.Text = "₱ " + erContribution.ToString("N2");
                txtWeeklyER.Text = "₱ " + weeklyER.ToString("N2");

                lblResult.Text = $"Based on ₱{monthlyComp:N2} monthly compensation (capped at ₱{pagibigBase:N2})";
                lblResult.ForeColor = Color.FromArgb(76, 175, 80);
            }
            catch (Exception ex)
            {
                lblResult.Text = "Error calculating: " + ex.Message;
                lblResult.ForeColor = Color.Red;
            }
        }

        private void ClearCalculations()
        {
            txtEEContribution.Text = "₱ 0.00";
            txtWeeklyEE.Text = "₱ 0.00";
            txtERContribution.Text = "₱ 0.00";
            txtWeeklyER.Text = "₱ 0.00";
            lblResult.Text = "Enter daily rate and click 'Calculate Contribution'";
            lblResult.ForeColor = Color.FromArgb(100, 100, 100);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            SetEditMode();
        }

        private void SetEditMode()
        {
            txtEERate.ReadOnly = false;
            txtERRate.ReadOnly = false;
            txtSalaryCap.ReadOnly = false;
            dtpEffective.Enabled = true;
            chkActive.Enabled = true;

            txtEERate.BackColor = Color.White;
            txtERRate.BackColor = Color.White;
            txtSalaryCap.BackColor = Color.White;

            btnEdit.Enabled = false;
            btnSave.Enabled = true;
        }

        private void SetReadOnlyMode()
        {
            txtEERate.ReadOnly = true;
            txtERRate.ReadOnly = true;
            txtSalaryCap.ReadOnly = true;
            dtpEffective.Enabled = false;
            chkActive.Enabled = false;

            txtEERate.BackColor = Color.FromArgb(240, 240, 240);
            txtERRate.BackColor = Color.FromArgb(240, 240, 240);
            txtSalaryCap.BackColor = Color.FromArgb(240, 240, 240);

            btnEdit.Enabled = true;
            btnSave.Enabled = false;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (!decimal.TryParse(txtEERate.Text, out decimal eeRate) || eeRate <= 0)
                {
                    MessageBox.Show("Please enter a valid EE Rate.", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEERate.Focus();
                    return;
                }

                if (!decimal.TryParse(txtERRate.Text, out decimal erRate) || erRate <= 0)
                {
                    MessageBox.Show("Please enter a valid ER Rate.", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtERRate.Focus();
                    return;
                }

                if (!decimal.TryParse(txtSalaryCap.Text.Replace(",", ""), out decimal salaryCap) || salaryCap <= 0)
                {
                    MessageBox.Show("Please enter a valid Salary Cap.", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSalaryCap.Focus();
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd;

                    if (rateId.HasValue)
                    {
                        // Update existing
                        cmd = new SqlCommand(@"UPDATE StatutoryRates SET 
                                             ContributionRatePercent = @EERate,
                                             ERContributionRate = @ERRate,
                                             SalaryCap = @SalaryCap,
                                             EmployeeContribution = @EEContribution,
                                             EmployerContribution = @ERContribution,
                                             EffectiveDate = @Date, 
                                             IsActive = @Active,
                                             ModifiedDate = GETDATE()
                                             WHERE RateID = @RateID", conn);
                        cmd.Parameters.AddWithValue("@RateID", rateId);
                    }
                    else
                    {
                        // Insert new
                        cmd = new SqlCommand(@"INSERT INTO StatutoryRates 
                                             (ContributionType, ContributionRatePercent, ERContributionRate,
                                              SalaryCap, EmployeeContribution, EmployerContribution,
                                              EffectiveDate, IsActive, CreatedDate) 
                                             VALUES (@Type, @EERate, @ERRate, @SalaryCap, @EEContribution, @ERContribution,
                                                     @Date, @Active, GETDATE())", conn);
                    }

                    cmd.Parameters.AddWithValue("@Type", "Pag-IBIG");
                    cmd.Parameters.AddWithValue("@EERate", eeRate);
                    cmd.Parameters.AddWithValue("@ERRate", erRate);
                    cmd.Parameters.AddWithValue("@SalaryCap", salaryCap);
                    cmd.Parameters.AddWithValue("@EEContribution", 0); // Default values for mandatory columns
                    cmd.Parameters.AddWithValue("@ERContribution", 0); // Default values for mandatory columns
                    cmd.Parameters.AddWithValue("@Date", dtpEffective.Value);
                    cmd.Parameters.AddWithValue("@Active", chkActive.Checked);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Pag-IBIG configuration saved successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (!rateId.HasValue)
                    {
                        // Reload to get the new ID
                        LoadActiveRate();
                    }
                    else
                    {
                        SetReadOnlyMode();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
