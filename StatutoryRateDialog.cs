//using System;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class StatutoryRateDialog : Form
//    {
//        private string connectionString;
//        private int? rateId = null;
//        private ComboBox cboType;
//        private TextBox txtMinSalary, txtMaxSalary, txtEmployee, txtEmployer;
//        private DateTimePicker dtpEffective;
//        private CheckBox chkActive;
//        private Button btnSave, btnCancel;

//        public StatutoryRateDialog(string connString, int? editRateId = null)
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
//            this.ClientSize = new System.Drawing.Size(500, 450);
//            this.Text = rateId.HasValue ? "Edit Statutory Rate" : "Add Statutory Rate";
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.FormBorderStyle = FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.MinimizeBox = false;
//            this.BackColor = Color.White;
//            this.ResumeLayout(false);
//        }

//        private void SetupControls()
//        {
//            int yPos = 20;

//            AddLabel("Contribution Type:", 20, yPos);
//            cboType = new ComboBox { Location = new Point(180, yPos), Size = new Size(280, 25), Font = new Font("Segoe UI", 10F) };
//            cboType.Items.AddRange(new object[] { "SSS", "PhilHealth", "PagIBIG" });
//            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
//            this.Controls.Add(cboType);

//            yPos += 40;
//            AddLabel("Min Salary:", 20, yPos);
//            txtMinSalary = AddTextBox(180, yPos);

//            yPos += 40;
//            AddLabel("Max Salary:", 20, yPos);
//            txtMaxSalary = AddTextBox(180, yPos);

//            yPos += 40;
//            AddLabel("Employee Contribution:", 20, yPos);
//            txtEmployee = AddTextBox(180, yPos);

//            yPos += 40;
//            AddLabel("Employer Contribution:", 20, yPos);
//            txtEmployer = AddTextBox(180, yPos);

//            yPos += 40;
//            AddLabel("Effective Date:", 20, yPos);
//            dtpEffective = new DateTimePicker { Location = new Point(180, yPos), Size = new Size(280, 25), Font = new Font("Segoe UI", 10F) };
//            this.Controls.Add(dtpEffective);

//            yPos += 40;
//            chkActive = new CheckBox
//            {
//                Text = "Active",
//                Location = new Point(180, yPos),
//                Checked = true,
//                Font = new Font("Segoe UI", 10F)
//            };
//            this.Controls.Add(chkActive);

//            yPos += 50;
//            btnSave = new Button
//            {
//                Text = "Save",
//                Location = new Point(250, yPos),
//                Size = new Size(100, 36),
//                BackColor = Color.FromArgb(39, 174, 96),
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
//                Location = new Point(360, yPos),
//                Size = new Size(100, 36),
//                BackColor = Color.FromArgb(149, 165, 166),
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

//        private TextBox AddTextBox(int x, int y)
//        {
//            TextBox txt = new TextBox
//            {
//                Location = new Point(x, y),
//                Size = new Size(280, 25),
//                Font = new Font("Segoe UI", 10F)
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
//                        cboType.Text = reader["ContributionType"].ToString();
//                        txtMinSalary.Text = reader["MinSalary"].ToString();
//                        txtMaxSalary.Text = reader["MaxSalary"] == DBNull.Value ? "" : reader["MaxSalary"].ToString();
//                        txtEmployee.Text = reader["EmployeeContribution"].ToString();
//                        txtEmployer.Text = reader["EmployerContribution"].ToString();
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
//            if (string.IsNullOrWhiteSpace(cboType.Text) ||
//                string.IsNullOrWhiteSpace(txtMinSalary.Text) ||
//                string.IsNullOrWhiteSpace(txtEmployee.Text) ||
//                string.IsNullOrWhiteSpace(txtEmployer.Text))
//            {
//                MessageBox.Show("Please fill in all required fields.", "Validation",
//                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    SqlCommand cmd;

//                    if (rateId.HasValue)
//                    {
//                        cmd = new SqlCommand(@"UPDATE StatutoryRates SET 
//                                             ContributionType = @Type, MinSalary = @Min, 
//                                             MaxSalary = @Max, EmployeeContribution = @Employee, 
//                                             EmployerContribution = @Employer, EffectiveDate = @Date, 
//                                             IsActive = @Active WHERE RateID = @RateID", conn);
//                        cmd.Parameters.AddWithValue("@RateID", rateId);
//                    }
//                    else
//                    {
//                        cmd = new SqlCommand(@"INSERT INTO StatutoryRates 
//                                             (ContributionType, MinSalary, MaxSalary, 
//                                              EmployeeContribution, EmployerContribution, 
//                                              EffectiveDate, IsActive) 
//                                             VALUES (@Type, @Min, @Max, @Employee, @Employer, @Date, @Active)", conn);
//                    }

//                    cmd.Parameters.AddWithValue("@Type", cboType.Text);
//                    cmd.Parameters.AddWithValue("@Min", decimal.Parse(txtMinSalary.Text));
//                    cmd.Parameters.AddWithValue("@Max", string.IsNullOrWhiteSpace(txtMaxSalary.Text) ?
//                                               (object)DBNull.Value : decimal.Parse(txtMaxSalary.Text));
//                    cmd.Parameters.AddWithValue("@Employee", decimal.Parse(txtEmployee.Text));
//                    cmd.Parameters.AddWithValue("@Employer", decimal.Parse(txtEmployer.Text));
//                    cmd.Parameters.AddWithValue("@Date", dtpEffective.Value);
//                    cmd.Parameters.AddWithValue("@Active", chkActive.Checked);

//                    cmd.ExecuteNonQuery();
//                    MessageBox.Show("Record saved successfully!", "Success",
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
    public partial class StatutoryRateDialog : Form
    {
        private string connectionString;
        private int? rateId = null;
        private ComboBox cboType;
        private TextBox txtMinSalary, txtMaxSalary, txtEmployee, txtEmployer, txtMSC, txtEC;
        private DateTimePicker dtpEffective;
        private CheckBox chkActive;
        private Button btnSave, btnCancel;

        public StatutoryRateDialog(string connString, int? editRateId = null)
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
            this.Text = rateId.HasValue ? "Edit Statutory Rate" : "Add Statutory Rate";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.ResumeLayout(false);
        }

        private void SetupControls()
        {
            int yPos = 20;
            int inputXPos = 250; // Moved 40 pixels to the right (from 180 to 220)

            AddLabel("Contribution Type:", 20, yPos);
            cboType = new ComboBox { Location = new Point(inputXPos, yPos), Size = new Size(260, 25), Font = new Font("Segoe UI", 10F) };
            cboType.Items.AddRange(new object[] { "SSS", "PhilHealth", "PagIBIG" });
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(cboType);

            yPos += 40;
            AddLabel("Min Salary:", 20, yPos);
            txtMinSalary = AddNumericTextBox(inputXPos, yPos);

            yPos += 40;
            AddLabel("Max Salary:", 20, yPos);
            txtMaxSalary = AddNumericTextBox(inputXPos, yPos);

            yPos += 40;
            AddLabel("Monthly Salary Credit (MSC):", 20, yPos);
            txtMSC = AddNumericTextBox(inputXPos, yPos);

            yPos += 40;
            AddLabel("Employer Contribution (ER):", 20, yPos);
            txtEmployer = AddNumericTextBox(inputXPos, yPos);

            yPos += 40;
            AddLabel("Employment Compensation (EC):", 20, yPos);
            txtEC = AddNumericTextBox(inputXPos, yPos);

            yPos += 40;
            AddLabel("Employee Contribution (EE):", 20, yPos);
            txtEmployee = AddNumericTextBox(inputXPos, yPos);

            yPos += 40;
            AddLabel("Effective Date:", 20, yPos);
            dtpEffective = new DateTimePicker { Location = new Point(inputXPos, yPos), Size = new Size(260, 25), Font = new Font("Segoe UI", 10F) };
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
                BackColor = Color.FromArgb(39, 174, 96),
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
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);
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

        private TextBox AddNumericTextBox(int x, int y)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 10F)
            };

            // Restrict to numeric input only (allows decimal point and digits)
            txt.KeyPress += (sender, e) =>
            {
                // Allow control keys (backspace, delete, etc.)
                if (char.IsControl(e.KeyChar))
                {
                    return;
                }

                // Allow digits
                if (char.IsDigit(e.KeyChar))
                {
                    return;
                }

                // Allow decimal point only if there isn't one already
                if (e.KeyChar == '.' && !txt.Text.Contains("."))
                {
                    return;
                }

                // Block all other characters
                e.Handled = true;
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
                        cboType.Text = reader["ContributionType"].ToString();
                        txtMinSalary.Text = reader["MinSalary"].ToString();
                        txtMaxSalary.Text = reader["MaxSalary"] == DBNull.Value ? "" : reader["MaxSalary"].ToString();
                        txtEmployee.Text = reader["EmployeeContribution"].ToString();
                        txtEmployer.Text = reader["EmployerContribution"].ToString();
                        txtMSC.Text = reader["MSC"] == DBNull.Value ? "" : reader["MSC"].ToString();
                        txtEC.Text = reader["EC"] == DBNull.Value ? "" : reader["EC"].ToString();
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
            if (string.IsNullOrWhiteSpace(cboType.Text) ||
                string.IsNullOrWhiteSpace(txtMinSalary.Text) ||
                string.IsNullOrWhiteSpace(txtEmployee.Text) ||
                string.IsNullOrWhiteSpace(txtEmployer.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd;

                    if (rateId.HasValue)
                    {
                        cmd = new SqlCommand(@"UPDATE StatutoryRates SET 
                                             ContributionType = @Type, MinSalary = @Min, 
                                             MaxSalary = @Max, EmployeeContribution = @Employee, 
                                             EmployerContribution = @Employer, MSC = @MSC, EC = @EC,
                                             EffectiveDate = @Date, IsActive = @Active 
                                             WHERE RateID = @RateID", conn);
                        cmd.Parameters.AddWithValue("@RateID", rateId);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"INSERT INTO StatutoryRates 
                                             (ContributionType, MinSalary, MaxSalary, 
                                              EmployeeContribution, EmployerContribution, MSC, EC,
                                              EffectiveDate, IsActive) 
                                             VALUES (@Type, @Min, @Max, @Employee, @Employer, @MSC, @EC, @Date, @Active)", conn);
                    }

                    cmd.Parameters.AddWithValue("@Type", cboType.Text);
                    cmd.Parameters.AddWithValue("@Min", decimal.Parse(txtMinSalary.Text));
                    cmd.Parameters.AddWithValue("@Max", string.IsNullOrWhiteSpace(txtMaxSalary.Text) ?
                                               (object)DBNull.Value : decimal.Parse(txtMaxSalary.Text));
                    cmd.Parameters.AddWithValue("@Employee", decimal.Parse(txtEmployee.Text));
                    cmd.Parameters.AddWithValue("@Employer", decimal.Parse(txtEmployer.Text));
                    cmd.Parameters.AddWithValue("@MSC", string.IsNullOrWhiteSpace(txtMSC.Text) ?
                                               (object)DBNull.Value : decimal.Parse(txtMSC.Text));
                    cmd.Parameters.AddWithValue("@EC", string.IsNullOrWhiteSpace(txtEC.Text) ?
                                               (object)DBNull.Value : decimal.Parse(txtEC.Text));
                    cmd.Parameters.AddWithValue("@Date", dtpEffective.Value);
                    cmd.Parameters.AddWithValue("@Active", chkActive.Checked);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record saved successfully!", "Success",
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