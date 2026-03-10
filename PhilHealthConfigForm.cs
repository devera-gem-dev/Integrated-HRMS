//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class PhilHealthConfigForm : Form
//    {
//        private string connectionString;
//        private Panel headerPanel;
//        private DataGridView dgvRates;
//        private Button btnAdd, btnEdit, btnDelete, btnClose;

//        public PhilHealthConfigForm(string connString)
//        {
//            connectionString = connString;
//            InitializeComponent();
//            SetupControls();
//            LoadData();
//        }

//        private void InitializeComponent()
//        {
//            this.SuspendLayout();
//            this.ClientSize = new System.Drawing.Size(1000, 600);
//            this.Text = "PhilHealth Configuration Management";
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.FormBorderStyle = FormBorderStyle.Sizable;
//            this.BackColor = Color.White;
//            this.ResumeLayout(false);
//        }

//        private void SetupControls()
//        {
//            // Header Panel (Yellow)
//            headerPanel = new Panel
//            {
//                Dock = DockStyle.Top,
//                Height = 70,
//                BackColor = Color.FromArgb(255, 193, 7) // Yellow for PhilHealth
//            };
//            this.Controls.Add(headerPanel);

//            Label titleLabel = new Label
//            {
//                Text = "PhilHealth Contribution Rates",
//                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
//                ForeColor = Color.FromArgb(33, 33, 33),
//                Location = new Point(20, 25),
//                AutoSize = true,
//                BackColor = Color.Transparent
//            };
//            headerPanel.Controls.Add(titleLabel);

//            // DataGridView
//            dgvRates = new DataGridView
//            {
//                Location = new Point(20, headerPanel.Bottom + 20),
//                Size = new Size(960, 420),
//                BackgroundColor = Color.White,
//                BorderStyle = BorderStyle.Fixed3D,
//                AllowUserToAddRows = false,
//                AllowUserToDeleteRows = false,
//                ReadOnly = true,
//                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
//                MultiSelect = false,
//                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                RowHeadersVisible = false,
//                Font = new Font("Segoe UI", 9F),
//                EnableHeadersVisualStyles = false
//            };

//            dgvRates.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 193, 7);
//            dgvRates.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(33, 33, 33);
//            dgvRates.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
//            dgvRates.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            dgvRates.ColumnHeadersHeight = 40;

//            dgvRates.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
//            dgvRates.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 235, 59);
//            dgvRates.DefaultCellStyle.SelectionForeColor = Color.Black;

//            this.Controls.Add(dgvRates);

//            // Buttons Panel
//            int btnY = dgvRates.Bottom + 20;
//            int btnX = 20;

//            btnAdd = CreateButton("Add New", btnX, btnY, Color.FromArgb(76, 175, 80));
//            btnAdd.Click += BtnAdd_Click;
//            this.Controls.Add(btnAdd);

//            btnEdit = CreateButton("Edit", btnX + 120, btnY, Color.FromArgb(33, 150, 243));
//            btnEdit.Click += BtnEdit_Click;
//            this.Controls.Add(btnEdit);

//            btnDelete = CreateButton("Delete", btnX + 240, btnY, Color.FromArgb(244, 67, 54));
//            btnDelete.Click += BtnDelete_Click;
//            this.Controls.Add(btnDelete);

//            btnClose = CreateButton("Close", btnX + 360, btnY, Color.FromArgb(158, 158, 158));
//            btnClose.Click += (s, e) => this.Close();
//            this.Controls.Add(btnClose);
//        }

//        private Button CreateButton(string text, int x, int y, Color backColor)
//        {
//            Button btn = new Button
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(100, 36),
//                BackColor = backColor,
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btn.FlatAppearance.BorderSize = 0;
//            return btn;
//        }

//        private void LoadData()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    SqlCommand cmd = new SqlCommand(@"SELECT RateID, ContributionType, 
//                                                     ContributionRatePercent, 
//                                                     SalaryFloor, SalaryCeiling,
//                                                     EmployeeContribution, EmployerContribution, 
//                                                     TotalContribution, EffectiveDate, IsActive
//                                                     FROM StatutoryRates 
//                                                     WHERE ContributionType = 'PhilHealth'
//                                                     ORDER BY EffectiveDate DESC", conn);

//                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
//                    DataTable dt = new DataTable();
//                    adapter.Fill(dt);

//                    dgvRates.DataSource = dt;

//                    // Format columns
//                    if (dgvRates.Columns.Count > 0)
//                    {
//                        dgvRates.Columns["RateID"].Visible = false;
//                        dgvRates.Columns["ContributionType"].HeaderText = "Type";
//                        dgvRates.Columns["ContributionType"].Width = 100;

//                        dgvRates.Columns["ContributionRatePercent"].HeaderText = "Rate (%)";
//                        dgvRates.Columns["ContributionRatePercent"].DefaultCellStyle.Format = "N2";
//                        dgvRates.Columns["ContributionRatePercent"].Width = 80;

//                        dgvRates.Columns["SalaryFloor"].HeaderText = "Floor (₱)";
//                        dgvRates.Columns["SalaryFloor"].DefaultCellStyle.Format = "N2";
//                        dgvRates.Columns["SalaryFloor"].Width = 110;

//                        dgvRates.Columns["SalaryCeiling"].HeaderText = "Ceiling (₱)";
//                        dgvRates.Columns["SalaryCeiling"].DefaultCellStyle.Format = "N2";
//                        dgvRates.Columns["SalaryCeiling"].Width = 110;

//                        dgvRates.Columns["EmployeeContribution"].HeaderText = "Employee (₱)";
//                        dgvRates.Columns["EmployeeContribution"].DefaultCellStyle.Format = "N2";
//                        dgvRates.Columns["EmployeeContribution"].Width = 120;

//                        dgvRates.Columns["EmployerContribution"].HeaderText = "Employer (₱)";
//                        dgvRates.Columns["EmployerContribution"].DefaultCellStyle.Format = "N2";
//                        dgvRates.Columns["EmployerContribution"].Width = 120;

//                        dgvRates.Columns["TotalContribution"].HeaderText = "Total (₱)";
//                        dgvRates.Columns["TotalContribution"].DefaultCellStyle.Format = "N2";
//                        dgvRates.Columns["TotalContribution"].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
//                        dgvRates.Columns["TotalContribution"].Width = 100;

//                        dgvRates.Columns["EffectiveDate"].HeaderText = "Effective Date";
//                        dgvRates.Columns["EffectiveDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
//                        dgvRates.Columns["EffectiveDate"].Width = 120;

//                        dgvRates.Columns["IsActive"].HeaderText = "Active";
//                        dgvRates.Columns["IsActive"].Width = 70;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error loading data: " + ex.Message, "Error",
//                              MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnAdd_Click(object sender, EventArgs e)
//        {
//            PhilHealthConfigDialog dialog = new PhilHealthConfigDialog(connectionString);
//            if (dialog.ShowDialog() == DialogResult.OK)
//            {
//                LoadData();
//            }
//        }

//        private void BtnEdit_Click(object sender, EventArgs e)
//        {
//            if (dgvRates.SelectedRows.Count == 0)
//            {
//                MessageBox.Show("Please select a PhilHealth record to edit.", "Info",
//                              MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            int rateId = Convert.ToInt32(dgvRates.SelectedRows[0].Cells["RateID"].Value);
//            PhilHealthConfigDialog dialog = new PhilHealthConfigDialog(connectionString, rateId);
//            if (dialog.ShowDialog() == DialogResult.OK)
//            {
//                LoadData();
//            }
//        }

//        private void BtnDelete_Click(object sender, EventArgs e)
//        {
//            if (dgvRates.SelectedRows.Count == 0)
//            {
//                MessageBox.Show("Please select a PhilHealth record to delete.", "Info",
//                              MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            DialogResult result = MessageBox.Show("Are you sure you want to delete this PhilHealth rate configuration?",
//                                                 "Confirm Delete",
//                                                 MessageBoxButtons.YesNo,
//                                                 MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    int rateId = Convert.ToInt32(dgvRates.SelectedRows[0].Cells["RateID"].Value);
//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        conn.Open();
//                        SqlCommand cmd = new SqlCommand("DELETE FROM StatutoryRates WHERE RateID = @RateID", conn);
//                        cmd.Parameters.AddWithValue("@RateID", rateId);
//                        cmd.ExecuteNonQuery();

//                        MessageBox.Show("PhilHealth rate deleted successfully!", "Success",
//                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
//                        LoadData();
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("Error deleting record: " + ex.Message, "Error",
//                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }
//    }
//}




using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class PhilHealthConfigForm : Form
    {
        private string connectionString;
        private Panel headerPanel;
        private DataGridView dgvRates;
        private Button btnAdd, btnEdit, btnDelete, btnClose;

        public PhilHealthConfigForm(string connString)
        {
            connectionString = connString;
            InitializeComponent();
            SetupControls();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Text = "PhilHealth Configuration Management";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.Sizable;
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
                BackColor = Color.FromArgb(255, 193, 7) // Yellow for PhilHealth
            };
            this.Controls.Add(headerPanel);

            Label titleLabel = new Label
            {
                Text = "PhilHealth Contribution Rates",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(20, 25),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(titleLabel);

            // DataGridView
            dgvRates = new DataGridView
            {
                Location = new Point(20, headerPanel.Bottom + 20),
                Size = new Size(1060, 420),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9F),
                EnableHeadersVisualStyles = false
            };

            dgvRates.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 193, 7);
            dgvRates.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(33, 33, 33);
            dgvRates.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvRates.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRates.ColumnHeadersHeight = 40;

            dgvRates.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvRates.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 235, 59);
            dgvRates.DefaultCellStyle.SelectionForeColor = Color.Black;

            this.Controls.Add(dgvRates);

            // Buttons Panel
            int btnY = dgvRates.Bottom + 20;
            int btnX = 20;

            btnAdd = CreateButton("Add New", btnX, btnY, Color.FromArgb(76, 175, 80));
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            btnEdit = CreateButton("Edit", btnX + 120, btnY, Color.FromArgb(33, 150, 243));
            btnEdit.Click += BtnEdit_Click;
            this.Controls.Add(btnEdit);

            btnDelete = CreateButton("Delete", btnX + 240, btnY, Color.FromArgb(244, 67, 54));
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            btnClose = CreateButton("Close", btnX + 360, btnY, Color.FromArgb(158, 158, 158));
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        private Button CreateButton(string text, int x, int y, Color backColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(100, 36),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT RateID, ContributionType, 
                                                     MSC AS MonthlyCompensation,
                                                     ContributionRatePercent, 
                                                     SalaryFloor, SalaryCeiling,
                                                     EmployeeContribution, EmployerContribution, 
                                                     TotalContribution, EffectiveDate, IsActive
                                                     FROM StatutoryRates 
                                                     WHERE ContributionType = 'PhilHealth'
                                                     ORDER BY EffectiveDate DESC, MSC ASC", conn);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvRates.DataSource = dt;

                    // Format columns
                    if (dgvRates.Columns.Count > 0)
                    {
                        dgvRates.Columns["RateID"].Visible = false;
                        dgvRates.Columns["ContributionType"].HeaderText = "Type";
                        dgvRates.Columns["ContributionType"].Width = 90;

                        dgvRates.Columns["MonthlyCompensation"].HeaderText = "Monthly Comp (₱)";
                        dgvRates.Columns["MonthlyCompensation"].DefaultCellStyle.Format = "N2";
                        dgvRates.Columns["MonthlyCompensation"].Width = 130;

                        dgvRates.Columns["ContributionRatePercent"].HeaderText = "Rate (%)";
                        dgvRates.Columns["ContributionRatePercent"].DefaultCellStyle.Format = "N2";
                        dgvRates.Columns["ContributionRatePercent"].Width = 80;

                        dgvRates.Columns["SalaryFloor"].HeaderText = "Floor (₱)";
                        dgvRates.Columns["SalaryFloor"].DefaultCellStyle.Format = "N2";
                        dgvRates.Columns["SalaryFloor"].Width = 100;

                        dgvRates.Columns["SalaryCeiling"].HeaderText = "Ceiling (₱)";
                        dgvRates.Columns["SalaryCeiling"].DefaultCellStyle.Format = "N2";
                        dgvRates.Columns["SalaryCeiling"].Width = 100;

                        dgvRates.Columns["EmployeeContribution"].HeaderText = "Employee (₱)";
                        dgvRates.Columns["EmployeeContribution"].DefaultCellStyle.Format = "N2";
                        dgvRates.Columns["EmployeeContribution"].Width = 110;

                        dgvRates.Columns["EmployerContribution"].HeaderText = "Employer (₱)";
                        dgvRates.Columns["EmployerContribution"].DefaultCellStyle.Format = "N2";
                        dgvRates.Columns["EmployerContribution"].Width = 110;

                        dgvRates.Columns["TotalContribution"].HeaderText = "Total (₱)";
                        dgvRates.Columns["TotalContribution"].DefaultCellStyle.Format = "N2";
                        dgvRates.Columns["TotalContribution"].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        dgvRates.Columns["TotalContribution"].Width = 100;

                        dgvRates.Columns["EffectiveDate"].HeaderText = "Effective Date";
                        dgvRates.Columns["EffectiveDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                        dgvRates.Columns["EffectiveDate"].Width = 110;

                        dgvRates.Columns["IsActive"].HeaderText = "Active";
                        dgvRates.Columns["IsActive"].Width = 60;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            PhilHealthConfigDialog dialog = new PhilHealthConfigDialog(connectionString);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRates.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a PhilHealth record to edit.", "Info",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rateId = Convert.ToInt32(dgvRates.SelectedRows[0].Cells["RateID"].Value);
            PhilHealthConfigDialog dialog = new PhilHealthConfigDialog(connectionString, rateId);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRates.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a PhilHealth record to delete.", "Info",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this PhilHealth rate configuration?",
                                                 "Confirm Delete",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int rateId = Convert.ToInt32(dgvRates.SelectedRows[0].Cells["RateID"].Value);
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM StatutoryRates WHERE RateID = @RateID", conn);
                        cmd.Parameters.AddWithValue("@RateID", rateId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("PhilHealth rate deleted successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting record: " + ex.Message, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}