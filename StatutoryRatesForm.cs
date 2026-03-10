//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class StatutoryRatesForm : Form
//    {
//        private string connectionString;
//        private DataGridView dgvRates;
//        private Button btnAdd, btnEdit, btnDelete, btnClose;
//        private Panel headerPanel, buttonPanel;

//        public StatutoryRatesForm(string connString)
//        {
//            connectionString = connString;
//            InitializeComponent();
//            SetupCustomControls();
//            LoadData();
//        }

//        private void InitializeComponent()
//        {
//            this.SuspendLayout();
//            this.ClientSize = new System.Drawing.Size(900, 600);
//            this.Name = "StatutoryRatesForm";
//            this.Text = "Statutory Contribution Rates";
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.FormBorderStyle = FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.BackColor = Color.White;
//            this.ResumeLayout(false);
//        }

//        private void SetupCustomControls()
//        {
//            // Button Panel (Add FIRST so it goes to back)
//            buttonPanel = new Panel
//            {
//                Dock = DockStyle.Bottom,
//                Height = 70,
//                BackColor = Color.FromArgb(236, 240, 241)
//            };
//            this.Controls.Add(buttonPanel);

//            // Buttons
//            btnAdd = CreateButton("Add New", new Point(20, 17), Color.FromArgb(39, 174, 96));
//            btnEdit = CreateButton("Edit", new Point(140, 17), Color.FromArgb(52, 152, 219));
//            btnDelete = CreateButton("Delete", new Point(240, 17), Color.FromArgb(231, 76, 60));
//            btnClose = CreateButton("Close", new Point(750, 17), Color.FromArgb(149, 165, 166));

//            btnAdd.Click += BtnAdd_Click;
//            btnEdit.Click += BtnEdit_Click;
//            btnDelete.Click += BtnDelete_Click;
//            btnClose.Click += (s, e) => this.Close();

//            buttonPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnClose });

//            // Header Panel
//            headerPanel = new Panel
//            {
//                Dock = DockStyle.Top,
//                Height = 70,
//                BackColor = Color.FromArgb(46, 204, 113)
//            };
//            this.Controls.Add(headerPanel);

//            Label titleLabel = new Label
//            {
//                Text = "Statutory Contribution Rates (SSS, PhilHealth, PAG-IBIG)",
//                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
//                ForeColor = Color.White,
//                Location = new Point(20, 25),
//                AutoSize = true,
//                BackColor = Color.Transparent
//            };
//            headerPanel.Controls.Add(titleLabel);
//            dgvRates = new DataGridView
//            {
//                Top = headerPanel.Bottom + 10,
//                Left = 0,
//                Width = this.ClientSize.Width,
//                Height = this.ClientSize.Height - headerPanel.Height - buttonPanel.Height - 10,
//                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,

//                AllowUserToAddRows = false,
//                AllowUserToDeleteRows = false,
//                ReadOnly = true,
//                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
//                MultiSelect = false,
//                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                BackgroundColor = Color.White,
//                BorderStyle = BorderStyle.None,
//                RowHeadersVisible = false,
//                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
//                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
//                {
//                    BackColor = Color.FromArgb(52, 152, 219),
//                    ForeColor = Color.White,
//                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
//                    Padding = new Padding(5)
//                }
//            };
//            this.Controls.Add(dgvRates);
//        }
//        private Button CreateButton(string text, Point location, Color backColor)
//        {
//            return new Button
//            {
//                Text = text,
//                Size = new Size(100, 36),
//                Location = location,
//                BackColor = backColor,
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
//                Cursor = Cursors.Hand,
//                FlatAppearance = { BorderSize = 0 }
//            };
//        }

//        private void LoadData()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    string query = @"SELECT RateID, ContributionType, MinSalary, MaxSalary, 
//                                    EmployeeContribution, EmployerContribution, 
//                                    EffectiveDate, IsActive 
//                                    FROM StatutoryRates ORDER BY ContributionType, MinSalary";

//                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
//                    DataTable dt = new DataTable();
//                    adapter.Fill(dt);
//                    dgvRates.DataSource = dt;

//                    dgvRates.Columns["RateID"].Visible = false;
//                    dgvRates.Columns["ContributionType"].HeaderText = "Type";
//                    dgvRates.Columns["MinSalary"].HeaderText = "Min Salary";
//                    dgvRates.Columns["MaxSalary"].HeaderText = "Max Salary";
//                    dgvRates.Columns["EmployeeContribution"].HeaderText = "Employee";
//                    dgvRates.Columns["EmployerContribution"].HeaderText = "Employer";
//                    dgvRates.Columns["EffectiveDate"].HeaderText = "Effective Date";
//                    dgvRates.Columns["IsActive"].HeaderText = "Active";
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
//            StatutoryRateDialog dialog = new StatutoryRateDialog(connectionString);
//            if (dialog.ShowDialog() == DialogResult.OK)
//            {
//                LoadData();
//            }
//        }

//        private void BtnEdit_Click(object sender, EventArgs e)
//        {
//            if (dgvRates.SelectedRows.Count == 0)
//            {
//                MessageBox.Show("Please select a record to edit.", "Info",
//                              MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            int rateId = Convert.ToInt32(dgvRates.SelectedRows[0].Cells["RateID"].Value);
//            StatutoryRateDialog dialog = new StatutoryRateDialog(connectionString, rateId);
//            if (dialog.ShowDialog() == DialogResult.OK)
//            {
//                LoadData();
//            }
//        }

//        private void BtnDelete_Click(object sender, EventArgs e)
//        {
//            if (dgvRates.SelectedRows.Count == 0)
//            {
//                MessageBox.Show("Please select a record to delete.", "Info",
//                              MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            if (MessageBox.Show("Are you sure you want to delete this record?", "Confirm",
//                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
//                    }
//                    MessageBox.Show("Record deleted successfully!", "Success",
//                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    LoadData();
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
    public partial class StatutoryRatesForm : Form
    {
        private string connectionString;
        private DataGridView dgvRates;
        private Button btnAdd, btnEdit, btnDelete, btnClose;
        private Panel headerPanel, buttonPanel;

        public StatutoryRatesForm(string connString)
        {
            connectionString = connString;
            InitializeComponent();
            SetupCustomControls();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Name = "StatutoryRatesForm";
            this.Text = "SSS Contribution Rates";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false; // Disable minimize button
            this.BackColor = Color.White;
            this.ResumeLayout(false);
        }

        private void SetupCustomControls()
        {
            // Button Panel
            buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(236, 240, 241)
            };
            this.Controls.Add(buttonPanel);

            // Calculate button positions for uniform spacing
            int buttonWidth = 100;
            int buttonSpacing = 15; // Uniform spacing between buttons
            int totalWidth = (buttonWidth * 4) + (buttonSpacing * 3); // 4 buttons + 3 spaces
            int startX = (this.ClientSize.Width - totalWidth) / 2; // Center the button group
            int buttonY = 17;

            // Buttons with uniform spacing
            btnAdd = CreateButton("Add New", new Point(startX, buttonY), Color.FromArgb(39, 174, 96));
            btnEdit = CreateButton("Edit", new Point(startX + buttonWidth + buttonSpacing, buttonY), Color.FromArgb(52, 152, 219));
            btnDelete = CreateButton("Delete", new Point(startX + (buttonWidth + buttonSpacing) * 2, buttonY), Color.FromArgb(231, 76, 60));
            btnClose = CreateButton("Close", new Point(startX + (buttonWidth + buttonSpacing) * 3, buttonY), Color.FromArgb(149, 165, 166));

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click += (s, e) => this.Close();

            buttonPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnClose });

            // Header Panel
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(46, 204, 113)
            };
            this.Controls.Add(headerPanel);

            Label titleLabel = new Label
            {
                Text = "SSS Contribution Rates",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 25),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(titleLabel);

            dgvRates = new DataGridView
            {
                Top = headerPanel.Bottom + 10,
                Left = 0,
                Width = this.ClientSize.Width,
                Height = this.ClientSize.Height - headerPanel.Height - buttonPanel.Height - 10,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,

                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(52, 152, 219),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Padding = new Padding(5)
                }
            };
            this.Controls.Add(dgvRates);
        }

        private Button CreateButton(string text, Point location, Color backColor)
        {
            return new Button
            {
                Text = text,
                Size = new Size(100, 36),
                Location = location,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Filter to only show SSS data
                    string query = @"SELECT RateID, ContributionType, MinSalary, MaxSalary, 
                                    EmployeeContribution, EmployerContribution, 
                                    MSC, EC, EffectiveDate, IsActive 
                                    FROM StatutoryRates 
                                    WHERE ContributionType = 'SSS'
                                    ORDER BY MinSalary";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvRates.DataSource = dt;

                    dgvRates.Columns["RateID"].Visible = false;
                    dgvRates.Columns["ContributionType"].HeaderText = "Type";
                    dgvRates.Columns["MinSalary"].HeaderText = "Min Salary";
                    dgvRates.Columns["MaxSalary"].HeaderText = "Max Salary";
                    dgvRates.Columns["EmployeeContribution"].HeaderText = "Employee";
                    dgvRates.Columns["EmployerContribution"].HeaderText = "Employer";
                    dgvRates.Columns["MSC"].HeaderText = "MSC";
                    dgvRates.Columns["EC"].HeaderText = "EC";
                    dgvRates.Columns["EffectiveDate"].HeaderText = "Effective Date";
                    dgvRates.Columns["IsActive"].HeaderText = "Active";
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
            StatutoryRateDialog dialog = new StatutoryRateDialog(connectionString);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRates.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to edit.", "Info",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rateId = Convert.ToInt32(dgvRates.SelectedRows[0].Cells["RateID"].Value);
            StatutoryRateDialog dialog = new StatutoryRateDialog(connectionString, rateId);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRates.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.", "Info",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this record?", "Confirm",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                    }
                    MessageBox.Show("Record deleted successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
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