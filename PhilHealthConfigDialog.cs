using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class PhilHealthConfigDialog : Form
    {
        private string connectionString;
        private int? rateId = null;
        private Panel headerPanel;
        private ComboBox cboType;
        private TextBox txtMonthlyComp, txtRate, txtFloor, txtCeiling, txtEmployee, txtEmployer, txtTotal;
        private DateTimePicker dtpEffective;
        private CheckBox chkActive;
        private Button btnSave, btnCancel, btnCalculate;

        public PhilHealthConfigDialog(string connString, int? editRateId = null)
        {
            connectionString = connString;
            rateId = editRateId;
            InitializeComponent();
            SetupControls();
            if (rateId.HasValue) LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(550, 600);
            this.Text = rateId.HasValue ? "Edit PhilHealth Rate" : "Add PhilHealth Configuration";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.ResumeLayout(false);
        }

        private void SetupControls()
        {
            // Header Panel (Yellow)
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(255, 193, 7) // Yellow
            };
            this.Controls.Add(headerPanel);

            Label titleLabel = new Label
            {
                Text = "PhilHealth Contribution Configuration",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(20, 25),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(titleLabel);

            int yPos = headerPanel.Bottom + 20;
            int inputXPos = 250;

            // Contribution Type
            AddLabel("Contribution Type:", 20, yPos);
            cboType = new ComboBox
            {
                Location = new Point(inputXPos, yPos),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Enabled = false
            };
            cboType.Items.Add("PhilHealth");
            cboType.SelectedIndex = 0;
            this.Controls.Add(cboType);

            // Monthly Compensation (EDITABLE)
            yPos += 40;
            AddLabel("Monthly Compensation (₱):", 20, yPos);
            txtMonthlyComp = new TextBox
            {
                Location = new Point(inputXPos, yPos),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 10F),
                Text = "10000.00"
            };
            txtMonthlyComp.KeyPress += NumericTextBox_KeyPress;
            txtMonthlyComp.Leave += TxtMonthlyComp_Leave;
            this.Controls.Add(txtMonthlyComp);

            yPos += 40;
            AddLabel("Contribution Rate (%):", 20, yPos);
            txtRate = new TextBox
            {
                Location = new Point(inputXPos, yPos),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 10F),
                Text = "5.0"
            };
            txtRate.KeyPress += NumericTextBox_KeyPress;
            this.Controls.Add(txtRate);

            yPos += 40;
            AddLabel("Salary Floor (₱):", 20, yPos);
            txtFloor = new TextBox
            {
                Location = new Point(inputXPos, yPos),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 10F),
                Text = "10000.00"
            };
            txtFloor.KeyPress += NumericTextBox_KeyPress;
            this.Controls.Add(txtFloor);

            yPos += 40;
            AddLabel("Salary Ceiling (₱):", 20, yPos);
            txtCeiling = new TextBox
            {
                Location = new Point(inputXPos, yPos),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 10F),
                Text = "100000.00"
            };
            txtCeiling.KeyPress += NumericTextBox_KeyPress;
            this.Controls.Add(txtCeiling);

            yPos += 50;
            btnCalculate = new Button
            {
                Text = "Calculate Contributions",
                Location = new Point(inputXPos, yPos),
                Size = new Size(260, 36),
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.FromArgb(33, 33, 33),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.Click += BtnCalculate_Click;
            this.Controls.Add(btnCalculate);

            yPos += 50;
            AddLabel("Employee Contribution (₱):", 20, yPos);
            txtEmployee = AddReadOnlyTextBox(inputXPos, yPos, "0.00");

            yPos += 40;
            AddLabel("Employer Contribution (₱):", 20, yPos);
            txtEmployer = AddReadOnlyTextBox(inputXPos, yPos, "0.00");

            yPos += 40;
            AddLabel("Total Contribution (₱):", 20, yPos);
            txtTotal = new TextBox
            {
                Location = new Point(inputXPos, yPos),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ReadOnly = true,
                BackColor = Color.FromArgb(255, 249, 196), // Light yellow
                Text = "0.00"
            };
            this.Controls.Add(txtTotal);

            yPos += 40;
            AddLabel("Effective Date:", 20, yPos);
            dtpEffective = new DateTimePicker
            {
                Location = new Point(inputXPos, yPos),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 10F),
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(2025, 1, 1)
            };
            this.Controls.Add(dtpEffective);

            yPos += 40;
            chkActive = new CheckBox
            {
                Text = "Active",
                Location = new Point(inputXPos, yPos),
                Checked = true,
                Font = new Font("Segoe UI", 10F)
            };
            this.Controls.Add(chkActive);

            yPos += 50;
            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(260, yPos),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(76, 175, 80), // Green
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(370, yPos),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(158, 158, 158), // Gray
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);
        }

        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits, one decimal point, backspace, and control keys
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Allow only one decimal point
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void TxtMonthlyComp_Leave(object sender, EventArgs e)
        {
            // Auto-format with thousand separators when leaving the field
            if (decimal.TryParse(txtMonthlyComp.Text.Replace(",", ""), out decimal value))
            {
                txtMonthlyComp.Text = value.ToString("N2");
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Get values
                decimal monthlyComp = decimal.Parse(txtMonthlyComp.Text.Replace(",", ""));
                decimal rate = decimal.Parse(txtRate.Text);
                decimal floor = decimal.Parse(txtFloor.Text.Replace(",", ""));
                decimal ceiling = decimal.Parse(txtCeiling.Text.Replace(",", ""));

                // Apply floor and ceiling
                decimal baseSalary = monthlyComp;
                if (baseSalary < floor)
                    baseSalary = floor;
                if (baseSalary > ceiling)
                    baseSalary = ceiling;

                // Calculate contributions
                // PhilHealth Formula: (Base Salary * Rate%) / 2 for each party
                decimal totalContribution = baseSalary * (rate / 100);
                decimal employeeContribution = totalContribution / 2;
                decimal employerContribution = totalContribution / 2;

                // Update fields
                txtEmployee.Text = employeeContribution.ToString("N2");
                txtEmployer.Text = employerContribution.ToString("N2");
                txtTotal.Text = totalContribution.ToString("N2");

                MessageBox.Show("Contributions calculated successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating contributions: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y + 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            this.Controls.Add(label);
        }

        private TextBox AddReadOnlyTextBox(int x, int y, string defaultValue)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 10F),
                ReadOnly = true,
                BackColor = Color.FromArgb(240, 240, 240),
                Text = defaultValue
            };
            this.Controls.Add(txt);
            return txt;
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM StatutoryRates WHERE RateID = @RateID", conn);
                    cmd.Parameters.AddWithValue("@RateID", rateId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtMonthlyComp.Text = reader["MSC"] == DBNull.Value ? "10000.00" : Convert.ToDecimal(reader["MSC"]).ToString("N2");
                        txtRate.Text = reader["ContributionRatePercent"]?.ToString() ?? "5.0";
                        txtFloor.Text = reader["SalaryFloor"] == DBNull.Value ? "10000.00" : Convert.ToDecimal(reader["SalaryFloor"]).ToString("N2");
                        txtCeiling.Text = reader["SalaryCeiling"] == DBNull.Value ? "100000.00" : Convert.ToDecimal(reader["SalaryCeiling"]).ToString("N2");
                        txtEmployee.Text = reader["EmployeeContribution"] == DBNull.Value ? "0.00" : Convert.ToDecimal(reader["EmployeeContribution"]).ToString("N2");
                        txtEmployer.Text = reader["EmployerContribution"] == DBNull.Value ? "0.00" : Convert.ToDecimal(reader["EmployerContribution"]).ToString("N2");
                        txtTotal.Text = reader["TotalContribution"] == DBNull.Value ? "0.00" : Convert.ToDecimal(reader["TotalContribution"]).ToString("N2");
                        dtpEffective.Value = Convert.ToDateTime(reader["EffectiveDate"]);
                        chkActive.Checked = Convert.ToBoolean(reader["IsActive"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtMonthlyComp.Text) ||
                    string.IsNullOrWhiteSpace(txtRate.Text) ||
                    string.IsNullOrWhiteSpace(txtFloor.Text) ||
                    string.IsNullOrWhiteSpace(txtCeiling.Text))
                {
                    MessageBox.Show("Please fill in all required fields.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if contributions are calculated
                if (txtEmployee.Text == "0.00" || txtTotal.Text == "0.00")
                {
                    MessageBox.Show("Please calculate contributions before saving.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd;

                    if (rateId.HasValue)
                    {
                        cmd = new SqlCommand(@"UPDATE StatutoryRates SET 
                                             ContributionType = @Type,
                                             MSC = @MSC,
                                             ContributionRatePercent = @Rate,
                                             SalaryFloor = @Floor,
                                             SalaryCeiling = @Ceiling,
                                             EmployeeContribution = @Employee, 
                                             EmployerContribution = @Employer,
                                             TotalContribution = @Total,
                                             EffectiveDate = @Date, 
                                             IsActive = @Active,
                                             ModifiedDate = GETDATE()
                                             WHERE RateID = @RateID", conn);
                        cmd.Parameters.AddWithValue("@RateID", rateId);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"INSERT INTO StatutoryRates 
                                             (ContributionType, MSC, ContributionRatePercent, 
                                              SalaryFloor, SalaryCeiling,
                                              EmployeeContribution, EmployerContribution, 
                                              TotalContribution, EffectiveDate, IsActive) 
                                             VALUES (@Type, @MSC, @Rate, @Floor, @Ceiling, 
                                                     @Employee, @Employer, @Total, @Date, @Active)", conn);
                    }

                    cmd.Parameters.AddWithValue("@Type", "PhilHealth");
                    cmd.Parameters.AddWithValue("@MSC", decimal.Parse(txtMonthlyComp.Text.Replace(",", "")));
                    cmd.Parameters.AddWithValue("@Rate", decimal.Parse(txtRate.Text));
                    cmd.Parameters.AddWithValue("@Floor", decimal.Parse(txtFloor.Text.Replace(",", "")));
                    cmd.Parameters.AddWithValue("@Ceiling", decimal.Parse(txtCeiling.Text.Replace(",", "")));
                    cmd.Parameters.AddWithValue("@Employee", decimal.Parse(txtEmployee.Text.Replace(",", "")));
                    cmd.Parameters.AddWithValue("@Employer", decimal.Parse(txtEmployer.Text.Replace(",", "")));
                    cmd.Parameters.AddWithValue("@Total", decimal.Parse(txtTotal.Text.Replace(",", "")));
                    cmd.Parameters.AddWithValue("@Date", dtpEffective.Value);
                    cmd.Parameters.AddWithValue("@Active", chkActive.Checked);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("PhilHealth configuration saved successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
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