//working before lagyan ng update buttton

//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class FormerEmployeesModal : Form
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";

//        private DataGridView dgvFormerEmployees;
//        private ComboBox cmbStatusFilter;
//        private Button btnRehire;
//        private Button btnClose;
//        private DateTimePicker dtpDateEnd;
//        private Button btnUpdateDateEnd;
//        private Label lblTotalFormer;

//        public FormerEmployeesModal()
//        {
//            try
//            {
//                InitializeComponent();
//                InitializeCustomComponents();
//                LoadFormerEmployees();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error initializing form: {ex.Message}\n\nStack Trace: {ex.StackTrace}",
//                    "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void InitializeComponent()
//        {
//            this.Text = "Former Employees Management";
//            this.Size = new Size(1000, 600);
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.FormBorderStyle = FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.MinimizeBox = false;
//            this.BackColor = Color.White;
//        }

//        private void InitializeCustomComponents()
//        {
//            try
//            {
//                // Title Label
//                Label lblTitle = new Label
//                {
//                    Text = "Former Employees",
//                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
//                    Location = new Point(20, 20),
//                    AutoSize = true
//                };
//                this.Controls.Add(lblTitle);

//                // Filter Label
//                Label lblFilter = new Label
//                {
//                    Text = "Filter by Status:",
//                    Location = new Point(20, 60),
//                    AutoSize = true,
//                    Font = new Font("Segoe UI", 9F)
//                };
//                this.Controls.Add(lblFilter);

//                // Status Filter ComboBox
//                cmbStatusFilter = new ComboBox
//                {
//                    Location = new Point(120, 57),
//                    Width = 150,
//                    DropDownStyle = ComboBoxStyle.DropDownList
//                };
//                cmbStatusFilter.Items.AddRange(new object[] { "All", "Resigned", "Terminated", "Deceased" });
//                cmbStatusFilter.SelectedIndex = 0;
//                cmbStatusFilter.SelectedIndexChanged += CmbStatusFilter_SelectedIndexChanged;
//                this.Controls.Add(cmbStatusFilter);

//                // Total Count Label
//                lblTotalFormer = new Label
//                {
//                    Text = "Total: 0",
//                    Location = new Point(290, 60),
//                    AutoSize = true,
//                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
//                };
//                this.Controls.Add(lblTotalFormer);

//                // DataGridView
//                dgvFormerEmployees = new DataGridView
//                {
//                    Location = new Point(20, 100),
//                    Size = new Size(940, 320),
//                    AllowUserToAddRows = false,
//                    AllowUserToDeleteRows = false,
//                    ReadOnly = true,
//                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
//                    MultiSelect = false,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    RowHeadersVisible = false,
//                    BackgroundColor = Color.White,
//                    BorderStyle = BorderStyle.Fixed3D
//                };
//                dgvFormerEmployees.SelectionChanged += DgvFormerEmployees_SelectionChanged;
//                this.Controls.Add(dgvFormerEmployees);

//                // Date End Label
//                Label lblDateEnd = new Label
//                {
//                    Text = "End Date:",
//                    Location = new Point(20, 440),
//                    AutoSize = true,
//                    Font = new Font("Segoe UI", 9F)
//                };
//                this.Controls.Add(lblDateEnd);

//                // Date End Picker
//                dtpDateEnd = new DateTimePicker
//                {
//                    Location = new Point(100, 437),
//                    Width = 200,
//                    Format = DateTimePickerFormat.Short
//                };
//                this.Controls.Add(dtpDateEnd);

//                // Update Date End Button
//                btnUpdateDateEnd = new Button
//                {
//                    Text = "Update End Date",
//                    Location = new Point(310, 435),
//                    Size = new Size(130, 30),
//                    BackColor = Color.DodgerBlue,
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat
//                };
//                btnUpdateDateEnd.FlatAppearance.BorderSize = 0;
//                btnUpdateDateEnd.Click += BtnUpdateDateEnd_Click;
//                this.Controls.Add(btnUpdateDateEnd);

//                // Rehire Button
//                btnRehire = new Button
//                {
//                    Text = "Rehire Employee",
//                    Location = new Point(700, 500),
//                    Size = new Size(130, 35),
//                    BackColor = Color.Green,
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat,
//                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
//                };
//                btnRehire.FlatAppearance.BorderSize = 0;
//                btnRehire.Click += BtnRehire_Click;
//                this.Controls.Add(btnRehire);

//                // Close Button
//                btnClose = new Button
//                {
//                    Text = "Close",
//                    Location = new Point(840, 500),
//                    Size = new Size(120, 35),
//                    BackColor = Color.Gray,
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat,
//                    Font = new Font("Segoe UI", 9F)
//                };
//                btnClose.FlatAppearance.BorderSize = 0;
//                btnClose.Click += (s, e) => this.Close();
//                this.Controls.Add(btnClose);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error creating controls: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void LoadFormerEmployees(string statusFilter = "All")
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    string query = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FullName,
//                            e.EmploymentStatus,
//                            e.DateHired,
//                            e.DateEnd,
//                            e.ContactNumber,
//                            e.EmailAddress,
//                            ISNULL(jr.JobTitle, 'N/A') as JobTitle,
//                            e.ReasonForLeaving
//                        FROM Employees e
//                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                        WHERE e.EmploymentStatus IN ('Resigned', 'Terminated', 'Deceased')";

//                    if (statusFilter != "All")
//                    {
//                        query += " AND e.EmploymentStatus = @StatusFilter";
//                    }

//                    query += " ORDER BY e.DateEnd DESC, e.EmployeeID DESC";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        if (statusFilter != "All")
//                        {
//                            cmd.Parameters.AddWithValue("@StatusFilter", statusFilter);
//                        }

//                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
//                        {
//                            DataTable dt = new DataTable();
//                            da.Fill(dt);

//                            dgvFormerEmployees.DataSource = dt;

//                            // Configure columns if data exists
//                            if (dgvFormerEmployees.Columns.Count > 0)
//                            {
//                                ConfigureGridColumns();
//                                ApplyRowColors();
//                            }

//                            lblTotalFormer.Text = $"Total: {dt.Rows.Count} former employee(s)";

//                            // Show message if no former employees exist
//                            if (dt.Rows.Count == 0)
//                            {
//                                lblTotalFormer.Text = "Total: 0 (No former employees found)";
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading former employees: {ex.Message}\n\nDetails: {ex.StackTrace}",
//                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void ConfigureGridColumns()
//        {
//            try
//            {
//                if (dgvFormerEmployees.Columns["EmployeeID"] != null)
//                {
//                    dgvFormerEmployees.Columns["EmployeeID"].HeaderText = "ID";
//                    dgvFormerEmployees.Columns["EmployeeID"].Width = 50;
//                }

//                if (dgvFormerEmployees.Columns["FullName"] != null)
//                {
//                    dgvFormerEmployees.Columns["FullName"].HeaderText = "Full Name";
//                    dgvFormerEmployees.Columns["FullName"].Width = 150;
//                }

//                if (dgvFormerEmployees.Columns["EmploymentStatus"] != null)
//                {
//                    dgvFormerEmployees.Columns["EmploymentStatus"].HeaderText = "Status";
//                    dgvFormerEmployees.Columns["EmploymentStatus"].Width = 100;
//                }

//                if (dgvFormerEmployees.Columns["DateHired"] != null)
//                {
//                    dgvFormerEmployees.Columns["DateHired"].HeaderText = "Date Hired";
//                    dgvFormerEmployees.Columns["DateHired"].Width = 100;
//                    dgvFormerEmployees.Columns["DateHired"].DefaultCellStyle.Format = "yyyy-MM-dd";
//                }

//                if (dgvFormerEmployees.Columns["DateEnd"] != null)
//                {
//                    dgvFormerEmployees.Columns["DateEnd"].HeaderText = "Date End";
//                    dgvFormerEmployees.Columns["DateEnd"].Width = 100;
//                    dgvFormerEmployees.Columns["DateEnd"].DefaultCellStyle.Format = "yyyy-MM-dd";
//                }

//                if (dgvFormerEmployees.Columns["ContactNumber"] != null)
//                {
//                    dgvFormerEmployees.Columns["ContactNumber"].HeaderText = "Contact";
//                    dgvFormerEmployees.Columns["ContactNumber"].Width = 100;
//                }

//                if (dgvFormerEmployees.Columns["EmailAddress"] != null)
//                {
//                    dgvFormerEmployees.Columns["EmailAddress"].HeaderText = "Email";
//                    dgvFormerEmployees.Columns["EmailAddress"].Width = 150;
//                }

//                if (dgvFormerEmployees.Columns["JobTitle"] != null)
//                {
//                    dgvFormerEmployees.Columns["JobTitle"].HeaderText = "Job Title";
//                    dgvFormerEmployees.Columns["JobTitle"].Width = 120;
//                }

//                if (dgvFormerEmployees.Columns["ReasonForLeaving"] != null)
//                {
//                    dgvFormerEmployees.Columns["ReasonForLeaving"].HeaderText = "Reason";
//                    dgvFormerEmployees.Columns["ReasonForLeaving"].Width = 120;
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"Error configuring columns: {ex.Message}");
//            }
//        }

//        private void ApplyRowColors()
//        {
//            try
//            {
//                foreach (DataGridViewRow row in dgvFormerEmployees.Rows)
//                {
//                    if (row.Cells["EmploymentStatus"].Value != null)
//                    {
//                        string status = row.Cells["EmploymentStatus"].Value.ToString();
//                        switch (status)
//                        {
//                            case "Resigned":
//                                row.DefaultCellStyle.BackColor = Color.LightYellow;
//                                break;
//                            case "Terminated":
//                                row.DefaultCellStyle.BackColor = Color.LightCoral;
//                                break;
//                            case "Deceased":
//                                row.DefaultCellStyle.BackColor = Color.LightGray;
//                                break;
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"Error applying colors: {ex.Message}");
//            }
//        }

//        private void CmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            if (cmbStatusFilter.SelectedItem != null)
//            {
//                LoadFormerEmployees(cmbStatusFilter.SelectedItem.ToString());
//            }
//        }

//        private void DgvFormerEmployees_SelectionChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (dgvFormerEmployees.SelectedRows.Count > 0)
//                {
//                    var selectedRow = dgvFormerEmployees.SelectedRows[0];

//                    if (selectedRow.Cells["EmploymentStatus"].Value != null)
//                    {
//                        string status = selectedRow.Cells["EmploymentStatus"].Value.ToString();

//                        // Disable rehire button for deceased employees
//                        btnRehire.Enabled = (status != "Deceased");
//                    }

//                    // Load the DateEnd value
//                    if (selectedRow.Cells["DateEnd"].Value != null &&
//                        selectedRow.Cells["DateEnd"].Value != DBNull.Value)
//                    {
//                        dtpDateEnd.Value = Convert.ToDateTime(selectedRow.Cells["DateEnd"].Value);
//                    }
//                    else
//                    {
//                        dtpDateEnd.Value = DateTime.Today;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"Selection error: {ex.Message}");
//            }
//        }

//        private void BtnUpdateDateEnd_Click(object sender, EventArgs e)
//        {
//            if (dgvFormerEmployees.SelectedRows.Count == 0)
//            {
//                MessageBox.Show("Please select an employee first.", "No Selection",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            try
//            {
//                int employeeID = Convert.ToInt32(dgvFormerEmployees.SelectedRows[0].Cells["EmployeeID"].Value);
//                string employeeName = dgvFormerEmployees.SelectedRows[0].Cells["FullName"].Value?.ToString() ?? "Unknown";

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    string query = "UPDATE Employees SET DateEnd = @DateEnd WHERE EmployeeID = @EmployeeID";
//                    SqlCommand cmd = new SqlCommand(query, conn);
//                    cmd.Parameters.AddWithValue("@DateEnd", dtpDateEnd.Value);
//                    cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

//                    conn.Open();
//                    cmd.ExecuteNonQuery();
//                }

//                MessageBox.Show($"End date for {employeeName} updated successfully to {dtpDateEnd.Value:yyyy-MM-dd}!",
//                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                LoadFormerEmployees(cmbStatusFilter.SelectedItem?.ToString() ?? "All");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error updating end date: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnRehire_Click(object sender, EventArgs e)
//        {
//            if (dgvFormerEmployees.SelectedRows.Count == 0)
//            {
//                MessageBox.Show("Please select an employee to rehire.", "No Selection",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            try
//            {
//                var selectedRow = dgvFormerEmployees.SelectedRows[0];
//                string employeeName = selectedRow.Cells["FullName"].Value?.ToString() ?? "Unknown";
//                string status = selectedRow.Cells["EmploymentStatus"].Value?.ToString() ?? "";

//                if (status == "Deceased")
//                {
//                    MessageBox.Show("Cannot rehire deceased employees.", "Invalid Operation",
//                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                    return;
//                }

//                DialogResult result = MessageBox.Show(
//                    $"Are you sure you want to rehire {employeeName}?\n\n" +
//                    "This will:\n" +
//                    "- Set their status back to 'Active'\n" +
//                    "- Update their hire date to today\n" +
//                    "- Clear their end date",
//                    "Confirm Rehire",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Question);

//                if (result == DialogResult.Yes)
//                {
//                    int employeeID = Convert.ToInt32(selectedRow.Cells["EmployeeID"].Value);

//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        string query = @"
//                            UPDATE Employees 
//                            SET EmploymentStatus = 'Active',
//                                DateHired = @NewHireDate,
//                                DateEnd = NULL,
//                                ReasonForLeaving = NULL
//                            WHERE EmployeeID = @EmployeeID";

//                        SqlCommand cmd = new SqlCommand(query, conn);
//                        cmd.Parameters.AddWithValue("@NewHireDate", DateTime.Today);
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

//                        conn.Open();
//                        cmd.ExecuteNonQuery();
//                    }

//                    // Log the rehire event
//                    LogRehireEvent(employeeID, employeeName);

//                    MessageBox.Show($"{employeeName} has been successfully rehired!", "Success",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);

//                    LoadFormerEmployees(cmbStatusFilter.SelectedItem?.ToString() ?? "All");
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error rehiring employee: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void LogRehireEvent(int employeeID, string employeeName)
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    string query = @"
//                        INSERT INTO SystemAuditLog 
//                        (EventType, EventDescription, EventTime, IsSuccessful, AdditionalInfo)
//                        VALUES 
//                        (@EventType, @EventDescription, @EventTime, @IsSuccessful, @AdditionalInfo)";

//                    SqlCommand cmd = new SqlCommand(query, conn);
//                    cmd.Parameters.AddWithValue("@EventType", "Employee Rehire");
//                    cmd.Parameters.AddWithValue("@EventDescription", $"Employee {employeeName} (ID: {employeeID}) was rehired");
//                    cmd.Parameters.AddWithValue("@EventTime", DateTime.Now);
//                    cmd.Parameters.AddWithValue("@IsSuccessful", true);
//                    cmd.Parameters.AddWithValue("@AdditionalInfo", $"Rehire Date: {DateTime.Today:yyyy-MM-dd}");

//                    conn.Open();
//                    cmd.ExecuteNonQuery();
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"Logging error: {ex.Message}");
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
    public partial class FormerEmployeesModal : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";

        private DataGridView dgvFormerEmployees;
        private ComboBox cmbStatusFilter;
        private Button btnRehire;
        private Button btnClose;
        private DateTimePicker dtpDateEnd;
        private Button btnUpdateDateEnd;
        private Button btnUpdateStatus;
        private Button btnSaveChanges;
        private Label lblTotalFormer;

        public FormerEmployeesModal()
        {
            try
            {
                InitializeComponent();
                InitializeCustomComponents();
                LoadFormerEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing form: {ex.Message}\n\nStack Trace: {ex.StackTrace}",
                    "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Former Employees Management";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
        }

        private void InitializeCustomComponents()
        {
            try
            {
                // Title Label
                Label lblTitle = new Label
                {
                    Text = "Former Employees",
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    Location = new Point(20, 20),
                    AutoSize = true
                };
                this.Controls.Add(lblTitle);

                // Filter Label
                Label lblFilter = new Label
                {
                    Text = "Filter by Status:",
                    Location = new Point(20, 60),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F)
                };
                this.Controls.Add(lblFilter);

                // Status Filter ComboBox
                cmbStatusFilter = new ComboBox
                {
                    Location = new Point(120, 57),
                    Width = 150,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbStatusFilter.Items.AddRange(new object[] { "All", "Resigned", "Terminated", "Deceased" });
                cmbStatusFilter.SelectedIndex = 0;
                cmbStatusFilter.SelectedIndexChanged += CmbStatusFilter_SelectedIndexChanged;
                this.Controls.Add(cmbStatusFilter);

                // Total Count Label
                lblTotalFormer = new Label
                {
                    Text = "Total: 0",
                    Location = new Point(290, 60),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };
                this.Controls.Add(lblTotalFormer);

                // DataGridView (Now Editable)
                dgvFormerEmployees = new DataGridView
                {
                    Location = new Point(20, 100),
                    Size = new Size(940, 320),
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    ReadOnly = false, // ✅ Changed to editable
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    RowHeadersVisible = false,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.Fixed3D,
                    EditMode = DataGridViewEditMode.EditOnEnter
                };
                dgvFormerEmployees.SelectionChanged += DgvFormerEmployees_SelectionChanged;
                dgvFormerEmployees.CellBeginEdit += DgvFormerEmployees_CellBeginEdit;
                dgvFormerEmployees.CellEndEdit += DgvFormerEmployees_CellEndEdit;
                this.Controls.Add(dgvFormerEmployees);

                // Save Changes Button
                btnSaveChanges = new Button
                {
                    Text = "💾 Save All Changes",
                    Location = new Point(20, 430),
                    Size = new Size(140, 35),
                    BackColor = Color.FromArgb(76, 175, 80),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Enabled = false
                };
                btnSaveChanges.FlatAppearance.BorderSize = 0;
                btnSaveChanges.Click += BtnSaveChanges_Click;
                this.Controls.Add(btnSaveChanges);

                // Date End Label
                Label lblDateEnd = new Label
                {
                    Text = "End Date:",
                    Location = new Point(20, 480),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F)
                };
                this.Controls.Add(lblDateEnd);

                // Date End Picker
                dtpDateEnd = new DateTimePicker
                {
                    Location = new Point(100, 477),
                    Width = 200,
                    Format = DateTimePickerFormat.Short
                };
                this.Controls.Add(dtpDateEnd);

                // Update Date End Button
                btnUpdateDateEnd = new Button
                {
                    Text = "Update End Date",
                    Location = new Point(310, 475),
                    Size = new Size(130, 30),
                    BackColor = Color.DodgerBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnUpdateDateEnd.FlatAppearance.BorderSize = 0;
                btnUpdateDateEnd.Click += BtnUpdateDateEnd_Click;
                this.Controls.Add(btnUpdateDateEnd);

                // Update Status Button
                btnUpdateStatus = new Button
                {
                    Text = "Update Status",
                    Location = new Point(450, 475),
                    Size = new Size(130, 30),
                    BackColor = Color.Orange,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };
                btnUpdateStatus.FlatAppearance.BorderSize = 0;
                btnUpdateStatus.Click += BtnUpdateStatus_Click;
                this.Controls.Add(btnUpdateStatus);

                // Rehire Button
                btnRehire = new Button
                {
                    Text = "Rehire Employee",
                    Location = new Point(700, 540),
                    Size = new Size(130, 35),
                    BackColor = Color.Green,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };
                btnRehire.FlatAppearance.BorderSize = 0;
                btnRehire.Click += BtnRehire_Click;
                this.Controls.Add(btnRehire);

                // Close Button
                btnClose = new Button
                {
                    Text = "Close",
                    Location = new Point(840, 540),
                    Size = new Size(120, 35),
                    BackColor = Color.Gray,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F)
                };
                btnClose.FlatAppearance.BorderSize = 0;
                btnClose.Click += (s, e) => this.Close();
                this.Controls.Add(btnClose);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating controls: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFormerEmployees(string statusFilter = "All")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            e.EmployeeID,
                            e.FullName,
                            e.EmploymentStatus,
                            e.DateHired,
                            e.DateEnd,
                            e.ContactNumber,
                            e.EmailAddress,
                            ISNULL(jr.JobTitle, 'N/A') as JobTitle,
                            e.ReasonForLeaving
                        FROM Employees e
                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
                        WHERE e.EmploymentStatus IN ('Resigned', 'Terminated', 'Deceased')";

                    if (statusFilter != "All")
                    {
                        query += " AND e.EmploymentStatus = @StatusFilter";
                    }

                    query += " ORDER BY e.DateEnd DESC, e.EmployeeID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (statusFilter != "All")
                        {
                            cmd.Parameters.AddWithValue("@StatusFilter", statusFilter);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dgvFormerEmployees.DataSource = dt;

                            // Configure columns if data exists
                            if (dgvFormerEmployees.Columns.Count > 0)
                            {
                                ConfigureGridColumns();
                                ApplyRowColors();
                            }

                            lblTotalFormer.Text = $"Total: {dt.Rows.Count} former employee(s)";

                            // Show message if no former employees exist
                            if (dt.Rows.Count == 0)
                            {
                                lblTotalFormer.Text = "Total: 0 (No former employees found)";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading former employees: {ex.Message}\n\nDetails: {ex.StackTrace}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            try
            {
                // Make EmployeeID read-only
                if (dgvFormerEmployees.Columns["EmployeeID"] != null)
                {
                    dgvFormerEmployees.Columns["EmployeeID"].HeaderText = "ID";
                    dgvFormerEmployees.Columns["EmployeeID"].Width = 50;
                    dgvFormerEmployees.Columns["EmployeeID"].ReadOnly = true;
                }

                if (dgvFormerEmployees.Columns["FullName"] != null)
                {
                    dgvFormerEmployees.Columns["FullName"].HeaderText = "Full Name";
                    dgvFormerEmployees.Columns["FullName"].Width = 150;
                }

                // Make EmploymentStatus a ComboBox column
                if (dgvFormerEmployees.Columns["EmploymentStatus"] != null)
                {
                    DataGridViewComboBoxColumn statusColumn = new DataGridViewComboBoxColumn
                    {
                        Name = "EmploymentStatus",
                        HeaderText = "Status",
                        Width = 100,
                        DataPropertyName = "EmploymentStatus",
                        DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                    };
                    statusColumn.Items.AddRange(new string[] { "Resigned", "Terminated", "Deceased" });

                    int statusIndex = dgvFormerEmployees.Columns["EmploymentStatus"].Index;
                    dgvFormerEmployees.Columns.RemoveAt(statusIndex);
                    dgvFormerEmployees.Columns.Insert(statusIndex, statusColumn);
                }

                if (dgvFormerEmployees.Columns["DateHired"] != null)
                {
                    dgvFormerEmployees.Columns["DateHired"].HeaderText = "Date Hired";
                    dgvFormerEmployees.Columns["DateHired"].Width = 100;
                    dgvFormerEmployees.Columns["DateHired"].DefaultCellStyle.Format = "yyyy-MM-dd";
                }

                if (dgvFormerEmployees.Columns["DateEnd"] != null)
                {
                    dgvFormerEmployees.Columns["DateEnd"].HeaderText = "Date End";
                    dgvFormerEmployees.Columns["DateEnd"].Width = 100;
                    dgvFormerEmployees.Columns["DateEnd"].DefaultCellStyle.Format = "yyyy-MM-dd";
                }

                if (dgvFormerEmployees.Columns["ContactNumber"] != null)
                {
                    dgvFormerEmployees.Columns["ContactNumber"].HeaderText = "Contact";
                    dgvFormerEmployees.Columns["ContactNumber"].Width = 100;
                }

                if (dgvFormerEmployees.Columns["EmailAddress"] != null)
                {
                    dgvFormerEmployees.Columns["EmailAddress"].HeaderText = "Email";
                    dgvFormerEmployees.Columns["EmailAddress"].Width = 150;
                }

                if (dgvFormerEmployees.Columns["JobTitle"] != null)
                {
                    dgvFormerEmployees.Columns["JobTitle"].HeaderText = "Job Title";
                    dgvFormerEmployees.Columns["JobTitle"].Width = 120;
                    dgvFormerEmployees.Columns["JobTitle"].ReadOnly = true;
                }

                if (dgvFormerEmployees.Columns["ReasonForLeaving"] != null)
                {
                    dgvFormerEmployees.Columns["ReasonForLeaving"].HeaderText = "Reason";
                    dgvFormerEmployees.Columns["ReasonForLeaving"].Width = 120;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error configuring columns: {ex.Message}");
            }
        }

        private void ApplyRowColors()
        {
            try
            {
                foreach (DataGridViewRow row in dgvFormerEmployees.Rows)
                {
                    if (row.Cells["EmploymentStatus"].Value != null)
                    {
                        string status = row.Cells["EmploymentStatus"].Value.ToString();
                        switch (status)
                        {
                            case "Resigned":
                                row.DefaultCellStyle.BackColor = Color.LightYellow;
                                break;
                            case "Terminated":
                                row.DefaultCellStyle.BackColor = Color.LightCoral;
                                break;
                            case "Deceased":
                                row.DefaultCellStyle.BackColor = Color.LightGray;
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error applying colors: {ex.Message}");
            }
        }

        private void DgvFormerEmployees_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            // Store original value for validation
            if (dgvFormerEmployees.Columns[e.ColumnIndex].Name == "EmploymentStatus")
            {
                dgvFormerEmployees.Tag = dgvFormerEmployees.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            }
        }

        private void DgvFormerEmployees_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Enable save button when changes are made
            btnSaveChanges.Enabled = true;
            btnSaveChanges.BackColor = Color.FromArgb(255, 152, 0); // Orange to indicate unsaved changes
        }

        private void BtnSaveChanges_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to save all changes to the database?\n\n" +
                "This will update all modified employee records.",
                "Confirm Save",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int updatedCount = 0;
                    DataTable dt = (DataTable)dgvFormerEmployees.DataSource;

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        foreach (DataRow row in dt.Rows)
                        {
                            if (row.RowState == DataRowState.Modified)
                            {
                                string query = @"
                                    UPDATE Employees 
                                    SET FullName = @FullName,
                                        EmploymentStatus = @EmploymentStatus,
                                        DateHired = @DateHired,
                                        DateEnd = @DateEnd,
                                        ContactNumber = @ContactNumber,
                                        EmailAddress = @EmailAddress,
                                        ReasonForLeaving = @ReasonForLeaving
                                    WHERE EmployeeID = @EmployeeID";

                                using (SqlCommand cmd = new SqlCommand(query, conn))
                                {
                                    cmd.Parameters.AddWithValue("@FullName", row["FullName"]);
                                    cmd.Parameters.AddWithValue("@EmploymentStatus", row["EmploymentStatus"]);
                                    cmd.Parameters.AddWithValue("@DateHired", row["DateHired"]);
                                    cmd.Parameters.AddWithValue("@DateEnd",
                                        row["DateEnd"] == DBNull.Value ? (object)DBNull.Value : row["DateEnd"]);
                                    cmd.Parameters.AddWithValue("@ContactNumber", row["ContactNumber"]);
                                    cmd.Parameters.AddWithValue("@EmailAddress",
                                        row["EmailAddress"] == DBNull.Value ? (object)DBNull.Value : row["EmailAddress"]);
                                    cmd.Parameters.AddWithValue("@ReasonForLeaving",
                                        row["ReasonForLeaving"] == DBNull.Value ? (object)DBNull.Value : row["ReasonForLeaving"]);
                                    cmd.Parameters.AddWithValue("@EmployeeID", row["EmployeeID"]);

                                    cmd.ExecuteNonQuery();
                                    updatedCount++;
                                }
                            }
                        }
                    }

                    dt.AcceptChanges();
                    btnSaveChanges.Enabled = false;
                    btnSaveChanges.BackColor = Color.FromArgb(76, 175, 80);

                    MessageBox.Show($"Successfully updated {updatedCount} employee record(s)!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadFormerEmployees(cmbStatusFilter.SelectedItem?.ToString() ?? "All");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving changes: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvFormerEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRow = dgvFormerEmployees.SelectedRows[0];
                string employeeName = selectedRow.Cells["FullName"].Value?.ToString() ?? "Unknown";
                string currentStatus = selectedRow.Cells["EmploymentStatus"].Value?.ToString() ?? "";

                // Create status selection form
                using (Form statusForm = new Form())
                {
                    statusForm.Text = "Update Employment Status";
                    statusForm.Size = new Size(400, 250);
                    statusForm.StartPosition = FormStartPosition.CenterParent;
                    statusForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    statusForm.MaximizeBox = false;
                    statusForm.MinimizeBox = false;

                    Label lblInfo = new Label
                    {
                        Text = $"Update status for: {employeeName}\nCurrent Status: {currentStatus}",
                        Location = new Point(20, 20),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 9F)
                    };
                    statusForm.Controls.Add(lblInfo);

                    Label lblNewStatus = new Label
                    {
                        Text = "New Status:",
                        Location = new Point(20, 80),
                        AutoSize = true
                    };
                    statusForm.Controls.Add(lblNewStatus);

                    ComboBox cmbNewStatus = new ComboBox
                    {
                        Location = new Point(20, 105),
                        Width = 340,
                        DropDownStyle = ComboBoxStyle.DropDownList
                    };
                    cmbNewStatus.Items.AddRange(new object[] { "Resigned", "Terminated", "Deceased" });
                    cmbNewStatus.SelectedItem = currentStatus;
                    statusForm.Controls.Add(cmbNewStatus);

                    Button btnConfirm = new Button
                    {
                        Text = "Update",
                        Location = new Point(180, 160),
                        Size = new Size(90, 30),
                        BackColor = Color.Green,
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat
                    };
                    btnConfirm.FlatAppearance.BorderSize = 0;
                    btnConfirm.Click += (s, ev) => statusForm.DialogResult = DialogResult.OK;
                    statusForm.Controls.Add(btnConfirm);

                    Button btnCancelDialog = new Button
                    {
                        Text = "Cancel",
                        Location = new Point(280, 160),
                        Size = new Size(80, 30),
                        BackColor = Color.Gray,
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat
                    };
                    btnCancelDialog.FlatAppearance.BorderSize = 0;
                    btnCancelDialog.Click += (s, ev) => statusForm.DialogResult = DialogResult.Cancel;
                    statusForm.Controls.Add(btnCancelDialog);

                    if (statusForm.ShowDialog() == DialogResult.OK && cmbNewStatus.SelectedItem != null)
                    {
                        string newStatus = cmbNewStatus.SelectedItem.ToString();
                        int employeeID = Convert.ToInt32(selectedRow.Cells["EmployeeID"].Value);

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            string query = "UPDATE Employees SET EmploymentStatus = @NewStatus WHERE EmployeeID = @EmployeeID";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@NewStatus", newStatus);
                            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        LogStatusChangeEvent(employeeID, employeeName, currentStatus, newStatus);

                        MessageBox.Show($"Status for {employeeName} updated from '{currentStatus}' to '{newStatus}'!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadFormerEmployees(cmbStatusFilter.SelectedItem?.ToString() ?? "All");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating status: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatusFilter.SelectedItem != null)
            {
                LoadFormerEmployees(cmbStatusFilter.SelectedItem.ToString());
            }
        }

        private void DgvFormerEmployees_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvFormerEmployees.SelectedRows.Count > 0)
                {
                    var selectedRow = dgvFormerEmployees.SelectedRows[0];

                    if (selectedRow.Cells["EmploymentStatus"].Value != null)
                    {
                        string status = selectedRow.Cells["EmploymentStatus"].Value.ToString();

                        // Disable rehire button for deceased employees
                        btnRehire.Enabled = (status != "Deceased");
                    }

                    // Load the DateEnd value
                    if (selectedRow.Cells["DateEnd"].Value != null &&
                        selectedRow.Cells["DateEnd"].Value != DBNull.Value)
                    {
                        dtpDateEnd.Value = Convert.ToDateTime(selectedRow.Cells["DateEnd"].Value);
                    }
                    else
                    {
                        dtpDateEnd.Value = DateTime.Today;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Selection error: {ex.Message}");
            }
        }

        private void BtnUpdateDateEnd_Click(object sender, EventArgs e)
        {
            if (dgvFormerEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int employeeID = Convert.ToInt32(dgvFormerEmployees.SelectedRows[0].Cells["EmployeeID"].Value);
                string employeeName = dgvFormerEmployees.SelectedRows[0].Cells["FullName"].Value?.ToString() ?? "Unknown";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Employees SET DateEnd = @DateEnd WHERE EmployeeID = @EmployeeID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DateEnd", dtpDateEnd.Value);
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show($"End date for {employeeName} updated successfully to {dtpDateEnd.Value:yyyy-MM-dd}!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadFormerEmployees(cmbStatusFilter.SelectedItem?.ToString() ?? "All");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating end date: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRehire_Click(object sender, EventArgs e)
        {
            if (dgvFormerEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee to rehire.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRow = dgvFormerEmployees.SelectedRows[0];
                string employeeName = selectedRow.Cells["FullName"].Value?.ToString() ?? "Unknown";
                string status = selectedRow.Cells["EmploymentStatus"].Value?.ToString() ?? "";

                if (status == "Deceased")
                {
                    MessageBox.Show("Cannot rehire deceased employees.", "Invalid Operation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to rehire {employeeName}?\n\n" +
                    "This will:\n" +
                    "- Set their status back to 'Active'\n" +
                    "- Update their hire date to today\n" +
                    "- Clear their end date",
                    "Confirm Rehire",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int employeeID = Convert.ToInt32(selectedRow.Cells["EmployeeID"].Value);

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = @"
                            UPDATE Employees 
                            SET EmploymentStatus = 'Active',
                                DateHired = @NewHireDate,
                                DateEnd = NULL,
                                ReasonForLeaving = NULL
                            WHERE EmployeeID = @EmployeeID";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@NewHireDate", DateTime.Today);
                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }

                    LogRehireEvent(employeeID, employeeName);

                    MessageBox.Show($"{employeeName} has been successfully rehired!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadFormerEmployees(cmbStatusFilter.SelectedItem?.ToString() ?? "All");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error rehiring employee: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LogRehireEvent(int employeeID, string employeeName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO SystemAuditLog 
                        (EventType, EventDescription, EventTime, IsSuccessful, AdditionalInfo)
                        VALUES 
                        (@EventType, @EventDescription, @EventTime, @IsSuccessful, @AdditionalInfo)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@EventType", "Employee Rehire");
                    cmd.Parameters.AddWithValue("@EventDescription", $"Employee {employeeName} (ID: {employeeID}) was rehired");
                    cmd.Parameters.AddWithValue("@EventTime", DateTime.Now);
                    cmd.Parameters.AddWithValue("@IsSuccessful", true);
                    cmd.Parameters.AddWithValue("@AdditionalInfo", $"Rehire Date: {DateTime.Today:yyyy-MM-dd}");

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logging error: {ex.Message}");
            }
        }

        private void LogStatusChangeEvent(int employeeID, string employeeName, string oldStatus, string newStatus)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO SystemAuditLog 
                        (EventType, EventDescription, EventTime, IsSuccessful, AdditionalInfo)
                        VALUES 
                        (@EventType, @EventDescription, @EventTime, @IsSuccessful, @AdditionalInfo)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@EventType", "Employment Status Change");
                    cmd.Parameters.AddWithValue("@EventDescription",
                        $"Employee {employeeName} (ID: {employeeID}) status changed from '{oldStatus}' to '{newStatus}'");
                    cmd.Parameters.AddWithValue("@EventTime", DateTime.Now);
                    cmd.Parameters.AddWithValue("@IsSuccessful", true);
                    cmd.Parameters.AddWithValue("@AdditionalInfo",
                        $"Previous Status: {oldStatus}, New Status: {newStatus}");

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logging error: {ex.Message}");
            }
        }
    }
}