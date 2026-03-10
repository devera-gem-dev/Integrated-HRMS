//Ayoss ito

//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Windows.Forms;
//using System.Data.SqlClient;
//using System.Linq;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Payroll : System.Windows.Forms.UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;"; // Replace with your actual connection string

//        public Payroll()
//        {
//            InitializeComponent();

//            // IMPORTANT:
//            // All runtime logic MUST run AFTER InitializeComponent
//            InitializeGrid();
//            HookEvents();
//            UpdateStatus("Status: Waiting...");
//        }

//        // =========================
//        // GRID INITIALIZATION
//        // =========================
//        private void InitializeGrid()
//        {
//            if (dgvPayroll == null) return; // safety for designer

//            dgvPayroll.Columns.Clear();

//            dgvPayroll.Columns.Add("EmpID", "Employee ID");
//            dgvPayroll.Columns.Add("Name", "Employee Name");
//            dgvPayroll.Columns.Add("Hours", "Hours");
//            dgvPayroll.Columns.Add("Gross", "Gross Pay");
//            dgvPayroll.Columns.Add("SSS", "SSS");
//            dgvPayroll.Columns.Add("PhilHealth", "PhilHealth");
//            dgvPayroll.Columns.Add("PagIbig", "Pag-IBIG");
//            dgvPayroll.Columns.Add("Attendance", "Attendance Deduction");
//            dgvPayroll.Columns.Add("TotalDed", "Total Deduction");
//            dgvPayroll.Columns.Add("Net", "Net Pay");

//            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvPayroll.ReadOnly = true;
//            dgvPayroll.AllowUserToAddRows = false;
//            dgvPayroll.MultiSelect = false;
//            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
//        }

//        // =========================
//        // EVENT HOOKING
//        // =========================
//        // =========================
//        // EVENT HOOKING
//        // =========================
//        private void HookEvents()
//        {
//            if (btnLoadData != null)
//                btnLoadData.Click += BtnLoadData_Click;

//            if (btnGenerate != null)
//                btnGenerate.Click += BtnGenerate_Click;

//            if (btnViewPast != null)
//                btnViewPast.Click += BtnViewPast_Click;

//            if (btnPrint != null)
//                btnPrint.Click += BtnPrint_Click;

//            if (btnExport != null)
//                btnExport.Click += BtnExport_Click;

//            if (btnRelease != null)
//                btnRelease.Click += BtnRelease_Click;

//            if (txtSearch != null)
//                txtSearch.TextChanged += TxtSearch_TextChanged;
//        }

//        // =========================
//        // BUTTON EVENTS
//        // =========================
//        private void BtnLoadData_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Loading payroll data...");

//            // TEMPORARY IMPLEMENTATION - Load employee weekly records
//            try
//            {
//                // Get date range for the current week
//                DateTime startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1); // Monday
//                DateTime endDate = startDate.AddDays(6); // Sunday

//                var payrollData = LoadEmployeeWeeklyRecords(startDate, endDate);

//                dgvPayroll.Rows.Clear();
//                decimal totalPayout = 0;

//                foreach (var p in payrollData)
//                {
//                    decimal deductions = p.SSS + p.PhilHealth + p.PagIbig + p.AttendanceDeduction;
//                    decimal net = p.GrossPay - deductions;

//                    dgvPayroll.Rows.Add(
//                        p.EmployeeID,
//                        p.Name,
//                        p.Hours,
//                        $"₱{p.GrossPay:N2}",
//                        $"₱{p.SSS:N2}",
//                        $"₱{p.PhilHealth:N2}",
//                        $"₱{p.PagIbig:N2}",
//                        $"₱{p.AttendanceDeduction:N2}",
//                        $"₱{deductions:N2}",
//                        $"₱{net:N2}"
//                    );

//                    totalPayout += net;
//                }

//                lblTotal.Text = $"Total Employees: {payrollData.Count} | Total Payout: ₱{totalPayout:N2}";
//                UpdateStatus($"Status: Loaded {payrollData.Count} employee records for {startDate:MM/dd} - {endDate:MM/dd}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error loading data.");
//            }
//        }

//        private List<PayrollItem> LoadEmployeeWeeklyRecords(DateTime startDate, DateTime endDate)
//        {
//            var payrollItems = new List<PayrollItem>();

//            // TEMPORARY: Return sample data if no database connection
//            // Replace this with actual database query later
//            if (string.IsNullOrEmpty(connectionString) || connectionString.Contains("YOUR_CONNECTION_STRING"))
//            {
//                return GetSampleData();
//            }

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FirstName + ' ' + e.LastName AS Name,
//                            e.HourlyRate,
//                            ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHours
//                        FROM Employees e
//                        LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                            AND a.Date BETWEEN @StartDate AND @EndDate
//                        GROUP BY e.EmployeeID, e.FirstName, e.LastName, e.HourlyRate
//                        ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                string empId = reader["EmployeeID"].ToString();
//                                string name = reader["Name"].ToString();
//                                decimal hourlyRate = Convert.ToDecimal(reader["HourlyRate"]);
//                                int totalHours = Convert.ToInt32(reader["TotalHours"]);
//                                decimal grossPay = totalHours * hourlyRate;

//                                payrollItems.Add(new PayrollItem
//                                {
//                                    EmployeeID = empId,
//                                    Name = name,
//                                    Hours = totalHours,
//                                    GrossPay = grossPay,
//                                    SSS = CalculateSSS(grossPay),
//                                    PhilHealth = CalculatePhilHealth(grossPay),
//                                    PagIbig = CalculatePagIbig(grossPay),
//                                    AttendanceDeduction = 0 // Calculate based on absences if needed
//                                });
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Database error: {ex.Message}\nUsing sample data instead.",
//                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return GetSampleData();
//            }

//            return payrollItems;
//        }

//        // Simple contribution calculations (these should match Philippine standards)
//        private decimal CalculateSSS(decimal grossPay)
//        {
//            // Simplified SSS calculation - replace with actual SSS table
//            if (grossPay < 3000) return 135;
//            if (grossPay < 6000) return 270;
//            return 405;
//        }

//        private decimal CalculatePhilHealth(decimal grossPay)
//        {
//            // Simplified PhilHealth calculation - replace with actual rates
//            return grossPay * 0.015m; // 1.5% of gross
//        }

//        private decimal CalculatePagIbig(decimal grossPay)
//        {
//            // Simplified Pag-IBIG calculation - replace with actual rates
//            decimal contribution = grossPay * 0.02m; // 2% of gross
//            return Math.Min(contribution, 100); // Cap at 100
//        }

//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            dgvPayroll.Rows.Clear();

//            var data = GetSampleData();
//            decimal totalPayout = 0;

//            foreach (var p in data)
//            {
//                decimal deductions = p.SSS + p.PhilHealth + p.PagIbig + p.AttendanceDeduction;
//                decimal net = p.GrossPay - deductions;

//                dgvPayroll.Rows.Add(
//                    p.EmployeeID,
//                    p.Name,
//                    p.Hours,
//                    $"₱{p.GrossPay:N2}",
//                    $"₱{p.SSS:N2}",
//                    $"₱{p.PhilHealth:N2}",
//                    $"₱{p.PagIbig:N2}",
//                    $"₱{p.AttendanceDeduction:N2}",
//                    $"₱{deductions:N2}",
//                    $"₱{net:N2}"
//                );

//                totalPayout += net;
//            }

//            lblTotal.Text = $"Total Employees: {data.Count} | Total Payout: ₱{totalPayout:N2}";
//            UpdateStatus("Status: Payroll generated successfully.");
//        }

//        private void BtnViewPast_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Opening payroll history...");

//            // TEMPORARY IMPLEMENTATION - Open past payroll history
//            try
//            {
//                // Create a simple form to show past payroll records
//                Form historyForm = new Form
//                {
//                    Text = "Payroll History",
//                    Size = new Size(800, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvHistory = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false
//                };

//                dgvHistory.Columns.Add("PayrollID", "Payroll ID");
//                dgvHistory.Columns.Add("Period", "Pay Period");
//                dgvHistory.Columns.Add("Employees", "Employees");
//                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
//                dgvHistory.Columns.Add("DateGenerated", "Date Generated");

//                // Add sample history data
//                dgvHistory.Rows.Add("PAY-001", "Dec 11-17, 2025", "15", "₱85,500.00", "Dec 18, 2025");
//                dgvHistory.Rows.Add("PAY-002", "Dec 4-10, 2025", "15", "₱84,200.00", "Dec 11, 2025");
//                dgvHistory.Rows.Add("PAY-003", "Nov 27-Dec 3, 2025", "14", "₱78,900.00", "Dec 4, 2025");

//                historyForm.Controls.Add(dgvHistory);
//                historyForm.ShowDialog();

//                UpdateStatus("Status: Payroll history closed.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error opening history.");
//            }
//        }

//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Print requested.");

//            // TEMPORARY IMPLEMENTATION - Print functionality
//            try
//            {
//                if (dgvPayroll.Rows.Count == 0)
//                {
//                    MessageBox.Show("No payroll data to print.", "Print",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    return;
//                }

//                MessageBox.Show("Print functionality will be implemented here.\n\n" +
//                    "This will include:\n" +
//                    "- Print preview\n" +
//                    "- Payslip generation\n" +
//                    "- Summary reports",
//                    "Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                UpdateStatus("Status: Print preview closed.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error printing: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Export requested.");

//            // TEMPORARY IMPLEMENTATION - Export functionality
//            try
//            {
//                if (dgvPayroll.Rows.Count == 0)
//                {
//                    MessageBox.Show("No payroll data to export.", "Export",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    return;
//                }

//                SaveFileDialog saveDialog = new SaveFileDialog
//                {
//                    Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
//                    Title = "Export Payroll Data",
//                    FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
//                };

//                if (saveDialog.ShowDialog() == DialogResult.OK)
//                {
//                    // Simulate export
//                    MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
//                        "Export functionality will be fully implemented later.",
//                        "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                    UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error exporting: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnRelease_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Payroll released.");

//            // TEMPORARY IMPLEMENTATION - Release payroll
//            try
//            {
//                if (dgvPayroll.Rows.Count == 0)
//                {
//                    MessageBox.Show("No payroll data to release.", "Release Payroll",
//                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                    return;
//                }

//                DialogResult result = MessageBox.Show(
//                    "Are you sure you want to release this payroll?\n\n" +
//                    "This action will:\n" +
//                    "- Mark payroll as released\n" +
//                    "- Lock the records\n" +
//                    "- Notify employees\n\n" +
//                    "This cannot be undone.",
//                    "Confirm Payroll Release",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Question);

//                if (result == DialogResult.Yes)
//                {
//                    // Simulate release process
//                    MessageBox.Show("Payroll has been released successfully!\n\n" +
//                        "Employees have been notified.",
//                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                    UpdateStatus($"Status: Payroll released on {DateTime.Now:MM/dd/yyyy hh:mm tt}");
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error releasing payroll: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        // =========================
//        // SEARCH
//        // =========================
//        private void TxtSearch_TextChanged(object sender, EventArgs e)
//        {
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["Name"].Value == null) continue;

//                row.Visible = row.Cells["Name"].Value
//                    .ToString()
//                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
//            }
//        }

//        // =========================
//        // HELPERS
//        // =========================
//        private void UpdateStatus(string message)
//        {
//            if (lblStatus != null)
//                lblStatus.Text = message;
//        }

//        private List<PayrollItem> GetSampleData()
//        {
//            return new List<PayrollItem>
//            {
//                new PayrollItem
//                {
//                    EmployeeID = "EMP-001",
//                    Name = "Juan Dela Cruz",
//                    Hours = 40,
//                    GrossPay = 6000,
//                    SSS = 135,
//                    PhilHealth = 90,
//                    PagIbig = 100,
//                    AttendanceDeduction = 120
//                },
//                new PayrollItem
//                {
//                    EmployeeID = "EMP-002",
//                    Name = "Maria Santos",
//                    Hours = 38,
//                    GrossPay = 5700,
//                    SSS = 135,
//                    PhilHealth = 90,
//                    PagIbig = 100,
//                    AttendanceDeduction = 80
//                },
//                new PayrollItem
//                {
//                    EmployeeID = "EMP-003",
//                    Name = "Pedro Reyes",
//                    Hours = 40,
//                    GrossPay = 6200,
//                    SSS = 135,
//                    PhilHealth = 93,
//                    PagIbig = 100,
//                    AttendanceDeduction = 0
//                }
//            };
//        }

//        // =========================
//        // MODEL
//        // =========================
//        private class PayrollItem
//        {
//            public string EmployeeID { get; set; }
//            public string Name { get; set; }
//            public int Hours { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal SSS { get; set; }
//            public decimal PhilHealth { get; set; }
//            public decimal PagIbig { get; set; }
//            public decimal AttendanceDeduction { get; set; }
//        }
//    }
//}





//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Controls;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Payroll : System.Windows.Forms.UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;"; // Replace with your actual connection string

//        public Payroll()
//        {
//            InitializeComponent();

//            // IMPORTANT:
//            // All runtime logic MUST run AFTER InitializeComponent
//            InitializeGrid();
//            HookEvents();
//            UpdateStatus("Status: Waiting...");
//        }

//        // =========================
//        // GRID INITIALIZATION
//        // =========================
//        private void InitializeGrid()
//        {
//            if (dgvPayroll == null) return; // safety for designer

//            dgvPayroll.Columns.Clear();

//            dgvPayroll.Columns.Add("EmpID", "Employee ID");
//            dgvPayroll.Columns.Add("Name", "Employee Name");
//            dgvPayroll.Columns.Add("Hours", "Hours");
//            dgvPayroll.Columns.Add("Gross", "Gross Pay");
//            dgvPayroll.Columns.Add("SSS", "SSS");
//            dgvPayroll.Columns.Add("PhilHealth", "PhilHealth");
//            dgvPayroll.Columns.Add("PagIbig", "Pag-IBIG");
//            dgvPayroll.Columns.Add("Attendance", "Attendance Deduction");
//            dgvPayroll.Columns.Add("TotalDed", "Total Deduction");
//            dgvPayroll.Columns.Add("Net", "Net Pay");

//            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvPayroll.ReadOnly = true;
//            dgvPayroll.AllowUserToAddRows = false;
//            dgvPayroll.MultiSelect = false;
//            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
//        }

//        // =========================
//        // EVENT HOOKING
//        // =========================
//        // =========================
//        // EVENT HOOKING
//        // =========================
//        private void HookEvents()
//        {
//            if (btnLoadData != null)
//                btnLoadData.Click += BtnLoadData_Click;

//            if (btnGenerate != null)
//                btnGenerate.Click += BtnGenerate_Click;

//            if (btnViewPast != null)
//                btnViewPast.Click += BtnViewPast_Click;

//            if (btnPrint != null)
//                btnPrint.Click += BtnPrint_Click;

//            if (btnExport != null)
//                btnExport.Click += BtnExport_Click;

//            if (btnRelease != null)
//                btnRelease.Click += BtnRelease_Click;

//            if (txtSearch != null)
//                txtSearch.TextChanged += TxtSearch_TextChanged;
//        }

//        // =========================
//        // BUTTON EVENTS
//        // =========================
//        private void BtnLoadData_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Loading payroll data...");

//            // TEMPORARY IMPLEMENTATION - Load employee weekly records
//            try
//            {
//                // Get date range for the current week
//                DateTime startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1); // Monday
//                DateTime endDate = startDate.AddDays(6); // Sunday

//                var payrollData = LoadEmployeeWeeklyRecords(startDate, endDate);

//                dgvPayroll.Rows.Clear();
//                decimal totalPayout = 0;

//                foreach (var p in payrollData)
//                {
//                    decimal deductions = p.SSS + p.PhilHealth + p.PagIbig + p.AttendanceDeduction;
//                    decimal net = p.GrossPay - deductions;

//                    dgvPayroll.Rows.Add(
//                        p.EmployeeID,
//                        p.Name,
//                        p.Hours,
//                        $"₱{p.GrossPay:N2}",
//                        $"₱{p.SSS:N2}",
//                        $"₱{p.PhilHealth:N2}",
//                        $"₱{p.PagIbig:N2}",
//                        $"₱{p.AttendanceDeduction:N2}",
//                        $"₱{deductions:N2}",
//                        $"₱{net:N2}"
//                    );

//                    totalPayout += net;
//                }

//                lblTotal.Text = $"Total Employees: {payrollData.Count} | Total Payout: ₱{totalPayout:N2}";
//                UpdateStatus($"Status: Loaded {payrollData.Count} employee records for {startDate:MM/dd} - {endDate:MM/dd}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error loading data.");
//            }
//        }

//        private List<PayrollItem> LoadEmployeeWeeklyRecords(DateTime startDate, DateTime endDate)
//        {
//            var payrollItems = new List<PayrollItem>();

//            // TEMPORARY: Return sample data if no database connection
//            // Replace this with actual database query later
//            if (string.IsNullOrEmpty(connectionString) || connectionString.Contains("YOUR_CONNECTION_STRING"))
//            {
//                return GetSampleData();
//            }

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FirstName + ' ' + e.LastName AS Name,
//                            e.HourlyRate,
//                            ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHours
//                        FROM Employees e
//                        LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                            AND a.Date BETWEEN @StartDate AND @EndDate
//                        GROUP BY e.EmployeeID, e.FirstName, e.LastName, e.HourlyRate
//                        ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                string empId = reader["EmployeeID"].ToString();
//                                string name = reader["Name"].ToString();
//                                decimal hourlyRate = Convert.ToDecimal(reader["HourlyRate"]);
//                                int totalHours = Convert.ToInt32(reader["TotalHours"]);
//                                decimal grossPay = totalHours * hourlyRate;

//                                payrollItems.Add(new PayrollItem
//                                {
//                                    EmployeeID = empId,
//                                    Name = name,
//                                    Hours = totalHours,
//                                    GrossPay = grossPay,
//                                    SSS = CalculateSSS(grossPay),
//                                    PhilHealth = CalculatePhilHealth(grossPay),
//                                    PagIbig = CalculatePagIbig(grossPay),
//                                    AttendanceDeduction = 0 // Calculate based on absences if needed
//                                });
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Database error: {ex.Message}\nUsing sample data instead.",
//                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return GetSampleData();
//            }

//            return payrollItems;
//        }

//        // Simple contribution calculations (these should match Philippine standards)
//        private decimal CalculateSSS(decimal grossPay)
//        {
//            // Simplified SSS calculation - replace with actual SSS table
//            if (grossPay < 3000) return 135;
//            if (grossPay < 6000) return 270;
//            return 405;
//        }

//        private decimal CalculatePhilHealth(decimal grossPay)
//        {
//            // Simplified PhilHealth calculation - replace with actual rates
//            return grossPay * 0.015m; // 1.5% of gross
//        }

//        private decimal CalculatePagIbig(decimal grossPay)
//        {
//            // Simplified Pag-IBIG calculation - replace with actual rates
//            decimal contribution = grossPay * 0.02m; // 2% of gross
//            return Math.Min(contribution, 100); // Cap at 100
//        }

//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            dgvPayroll.Rows.Clear();

//            var data = GetSampleData();
//            decimal totalPayout = 0;

//            foreach (var p in data)
//            {
//                decimal deductions = p.SSS + p.PhilHealth + p.PagIbig + p.AttendanceDeduction;
//                decimal net = p.GrossPay - deductions;

//                dgvPayroll.Rows.Add(
//                    p.EmployeeID,
//                    p.Name,
//                    p.Hours,
//                    $"₱{p.GrossPay:N2}",
//                    $"₱{p.SSS:N2}",
//                    $"₱{p.PhilHealth:N2}",
//                    $"₱{p.PagIbig:N2}",
//                    $"₱{p.AttendanceDeduction:N2}",
//                    $"₱{deductions:N2}",
//                    $"₱{net:N2}"
//                );

//                totalPayout += net;
//            }

//            lblTotal.Text = $"Total Employees: {data.Count} | Total Payout: ₱{totalPayout:N2}";
//            UpdateStatus("Status: Payroll generated successfully.");
//        }

//        private void BtnViewPast_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Opening payroll history...");

//            // TEMPORARY IMPLEMENTATION - Open past payroll history
//            try
//            {
//                // Create a simple form to show past payroll records
//                Form historyForm = new Form
//                {
//                    Text = "Payroll History",
//                    Size = new Size(800, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvHistory = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false
//                };

//                dgvHistory.Columns.Add("PayrollID", "Payroll ID");
//                dgvHistory.Columns.Add("Period", "Pay Period");
//                dgvHistory.Columns.Add("Employees", "Employees");
//                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
//                dgvHistory.Columns.Add("DateGenerated", "Date Generated");

//                // Add sample history data
//                dgvHistory.Rows.Add("PAY-001", "Dec 11-17, 2025", "15", "₱85,500.00", "Dec 18, 2025");
//                dgvHistory.Rows.Add("PAY-002", "Dec 4-10, 2025", "15", "₱84,200.00", "Dec 11, 2025");
//                dgvHistory.Rows.Add("PAY-003", "Nov 27-Dec 3, 2025", "14", "₱78,900.00", "Dec 4, 2025");

//                historyForm.Controls.Add(dgvHistory);
//                historyForm.ShowDialog();

//                UpdateStatus("Status: Payroll history closed.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error opening history.");
//            }
//        }

//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Print requested.");

//            // TEMPORARY IMPLEMENTATION - Print functionality
//            try
//            {
//                if (dgvPayroll.Rows.Count == 0)
//                {
//                    MessageBox.Show("No payroll data to print.", "Print",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    return;
//                }

//                MessageBox.Show("Print functionality will be implemented here.\n\n" +
//                    "This will include:\n" +
//                    "- Print preview\n" +
//                    "- Payslip generation\n" +
//                    "- Summary reports",
//                    "Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                UpdateStatus("Status: Print preview closed.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error printing: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Export requested.");

//            // TEMPORARY IMPLEMENTATION - Export functionality
//            try
//            {
//                if (dgvPayroll.Rows.Count == 0)
//                {
//                    MessageBox.Show("No payroll data to export.", "Export",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    return;
//                }

//                SaveFileDialog saveDialog = new SaveFileDialog
//                {
//                    Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
//                    Title = "Export Payroll Data",
//                    FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
//                };

//                if (saveDialog.ShowDialog() == DialogResult.OK)
//                {
//                    // Simulate export
//                    MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
//                        "Export functionality will be fully implemented later.",
//                        "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                    UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error exporting: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnRelease_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Payroll released.");

//            // TEMPORARY IMPLEMENTATION - Release payroll
//            try
//            {
//                if (dgvPayroll.Rows.Count == 0)
//                {
//                    MessageBox.Show("No payroll data to release.", "Release Payroll",
//                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                    return;
//                }

//                DialogResult result = MessageBox.Show(
//                    "Are you sure you want to release this payroll?\n\n" +
//                    "This action will:\n" +
//                    "- Mark payroll as released\n" +
//                    "- Lock the records\n" +
//                    "- Notify employees\n\n" +
//                    "This cannot be undone.",
//                    "Confirm Payroll Release",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Question);

//                if (result == DialogResult.Yes)
//                {
//                    // Simulate release process
//                    MessageBox.Show("Payroll has been released successfully!\n\n" +
//                        "Employees have been notified.",
//                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                    UpdateStatus($"Status: Payroll released on {DateTime.Now:MM/dd/yyyy hh:mm tt}");
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error releasing payroll: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        // =========================
//        // SEARCH
//        // =========================
//        private void TxtSearch_TextChanged(object sender, EventArgs e)
//        {
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["Name"].Value == null) continue;

//                row.Visible = row.Cells["Name"].Value
//                    .ToString()
//                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
//            }
//        }

//        // =========================
//        // HELPERS
//        // =========================
//        private void UpdateStatus(string message)
//        {
//            if (lblStatus != null)
//                lblStatus.Text = message;
//        }

//        private List<PayrollItem> GetSampleData()
//        {
//            return new List<PayrollItem>
//            {
//                new PayrollItem
//                {
//                    EmployeeID = "EMP-001",
//                    Name = "Juan Dela Cruz",
//                    Hours = 40,
//                    GrossPay = 6000,
//                    SSS = 135,
//                    PhilHealth = 90,
//                    PagIbig = 100,
//                    AttendanceDeduction = 120
//                },
//                new PayrollItem
//                {
//                    EmployeeID = "EMP-002",
//                    Name = "Maria Santos",
//                    Hours = 38,
//                    GrossPay = 5700,
//                    SSS = 135,
//                    PhilHealth = 90,
//                    PagIbig = 100,
//                    AttendanceDeduction = 80
//                },
//                new PayrollItem
//                {
//                    EmployeeID = "EMP-003",
//                    Name = "Pedro Reyes",
//                    Hours = 40,
//                    GrossPay = 6200,
//                    SSS = 135,
//                    PhilHealth = 93,
//                    PagIbig = 100,
//                    AttendanceDeduction = 0
//                }
//            };
//        }

//        // =========================
//        // MODEL
//        // =========================
//        private class PayrollItem
//        {
//            public string EmployeeID { get; set; }
//            public string Name { get; set; }
//            public int Hours { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal SSS { get; set; }
//            public decimal PhilHealth { get; set; }
//            public decimal PagIbig { get; set; }
//            public decimal AttendanceDeduction { get; set; }
//        }
//    }
//}


///maganda ui wala lang functions

//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Controls;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Payroll : System.Windows.Forms.UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;"; // Replace with your actual connection string

//        public Payroll()
//        {
//            InitializeComponent();

//            // IMPORTANT:
//            // All runtime logic MUST run AFTER InitializeComponent
//            InitializeGrid();
//            HookEvents();
//            UpdateStatus("Status: Waiting...");
//        }

//        // =========================
//        // GRID INITIALIZATION
//        // =========================
//        private void InitializeGrid()
//        {
//            if (dgvPayroll == null) return; // safety for designer

//            dgvPayroll.Columns.Clear();

//            dgvPayroll.Columns.Add("EmpID", "Employee ID");
//            dgvPayroll.Columns.Add("Name", "Employee Name");
//            dgvPayroll.Columns.Add("Hours", "Hours");
//            dgvPayroll.Columns.Add("Gross", "Gross Pay");
//            dgvPayroll.Columns.Add("SSS", "SSS");
//            dgvPayroll.Columns.Add("PhilHealth", "PhilHealth");
//            dgvPayroll.Columns.Add("PagIbig", "Pag-IBIG");
//            dgvPayroll.Columns.Add("Attendance", "Attendance Deduction");
//            dgvPayroll.Columns.Add("TotalDed", "Total Deduction");
//            dgvPayroll.Columns.Add("Net", "Net Pay");

//            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvPayroll.ReadOnly = true;
//            dgvPayroll.AllowUserToAddRows = false;
//            dgvPayroll.MultiSelect = false;
//            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
//        }

//        // =========================
//        // EVENT HOOKING
//        // =========================
//        // =========================
//        // EVENT HOOKING
//        // =========================
//        private void HookEvents()
//        {
//            if (btnLoadData != null)
//                btnLoadData.Click += BtnLoadData_Click;

//            if (btnGenerate != null)
//                btnGenerate.Click += BtnGenerate_Click;

//            if (btnViewPast != null)
//                btnViewPast.Click += BtnViewPast_Click;

//            if (btnPrint != null)
//                btnPrint.Click += BtnPrint_Click;

//            if (btnExport != null)
//                btnExport.Click += BtnExport_Click;

//            if (btnRelease != null)
//                btnRelease.Click += BtnRelease_Click;

//            if (txtSearch != null)
//                txtSearch.TextChanged += TxtSearch_TextChanged;
//        }

//        // =========================
//        // BUTTON EVENTS
//        // =========================
//        private void BtnLoadData_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Loading payroll data...");

//            // TEMPORARY IMPLEMENTATION - Load employee weekly records
//            try
//            {
//                // Get date range for the current week
//                DateTime startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1); // Monday
//                DateTime endDate = startDate.AddDays(6); // Sunday

//                var payrollData = LoadEmployeeWeeklyRecords(startDate, endDate);

//                dgvPayroll.Rows.Clear();
//                decimal totalPayout = 0;

//                foreach (var p in payrollData)
//                {
//                    decimal deductions = p.SSS + p.PhilHealth + p.PagIbig + p.AttendanceDeduction;
//                    decimal net = p.GrossPay - deductions;

//                    dgvPayroll.Rows.Add(
//                        p.EmployeeID,
//                        p.Name,
//                        p.Hours,
//                        $"₱{p.GrossPay:N2}",
//                        $"₱{p.SSS:N2}",
//                        $"₱{p.PhilHealth:N2}",
//                        $"₱{p.PagIbig:N2}",
//                        $"₱{p.AttendanceDeduction:N2}",
//                        $"₱{deductions:N2}",
//                        $"₱{net:N2}"
//                    );

//                    totalPayout += net;
//                }

//                lblTotal.Text = $"Total Employees: {payrollData.Count} | Total Payout: ₱{totalPayout:N2}";
//                UpdateStatus($"Status: Loaded {payrollData.Count} employee records for {startDate:MM/dd} - {endDate:MM/dd}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error loading data.");
//            }
//        }

//        private List<PayrollItem> LoadEmployeeWeeklyRecords(DateTime startDate, DateTime endDate)
//        {
//            var payrollItems = new List<PayrollItem>();

//            // TEMPORARY: Return sample data if no database connection
//            // Replace this with actual database query later
//            if (string.IsNullOrEmpty(connectionString) || connectionString.Contains("YOUR_CONNECTION_STRING"))
//            {
//                return GetSampleData();
//            }

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FirstName + ' ' + e.LastName AS Name,
//                            e.HourlyRate,
//                            ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHours
//                        FROM Employees e
//                        LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                            AND a.Date BETWEEN @StartDate AND @EndDate
//                        GROUP BY e.EmployeeID, e.FirstName, e.LastName, e.HourlyRate
//                        ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                string empId = reader["EmployeeID"].ToString();
//                                string name = reader["Name"].ToString();
//                                decimal hourlyRate = Convert.ToDecimal(reader["HourlyRate"]);
//                                int totalHours = Convert.ToInt32(reader["TotalHours"]);
//                                decimal grossPay = totalHours * hourlyRate;

//                                payrollItems.Add(new PayrollItem
//                                {
//                                    EmployeeID = empId,
//                                    Name = name,
//                                    Hours = totalHours,
//                                    GrossPay = grossPay,
//                                    SSS = CalculateSSS(grossPay),
//                                    PhilHealth = CalculatePhilHealth(grossPay),
//                                    PagIbig = CalculatePagIbig(grossPay),
//                                    AttendanceDeduction = 0 // Calculate based on absences if needed
//                                });
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Database error: {ex.Message}\nUsing sample data instead.",
//                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return GetSampleData();
//            }

//            return payrollItems;
//        }

//        // Simple contribution calculations (these should match Philippine standards)
//        private decimal CalculateSSS(decimal grossPay)
//        {
//            // Simplified SSS calculation - replace with actual SSS table
//            if (grossPay < 3000) return 135;
//            if (grossPay < 6000) return 270;
//            return 405;
//        }

//        private decimal CalculatePhilHealth(decimal grossPay)
//        {
//            // Simplified PhilHealth calculation - replace with actual rates
//            return grossPay * 0.015m; // 1.5% of gross
//        }

//        private decimal CalculatePagIbig(decimal grossPay)
//        {
//            // Simplified Pag-IBIG calculation - replace with actual rates
//            decimal contribution = grossPay * 0.02m; // 2% of gross
//            return Math.Min(contribution, 100); // Cap at 100
//        }

//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            dgvPayroll.Rows.Clear();

//            var data = GetSampleData();
//            decimal totalPayout = 0;

//            foreach (var p in data)
//            {
//                decimal deductions = p.SSS + p.PhilHealth + p.PagIbig + p.AttendanceDeduction;
//                decimal net = p.GrossPay - deductions;

//                dgvPayroll.Rows.Add(
//                    p.EmployeeID,
//                    p.Name,
//                    p.Hours,
//                    $"₱{p.GrossPay:N2}",
//                    $"₱{p.SSS:N2}",
//                    $"₱{p.PhilHealth:N2}",
//                    $"₱{p.PagIbig:N2}",
//                    $"₱{p.AttendanceDeduction:N2}",
//                    $"₱{deductions:N2}",
//                    $"₱{net:N2}"
//                );

//                totalPayout += net;
//            }

//            lblTotal.Text = $"Total Employees: {data.Count} | Total Payout: ₱{totalPayout:N2}";
//            UpdateStatus("Status: Payroll generated successfully.");
//        }

//        private void BtnViewPast_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Opening payroll history...");

//            // TEMPORARY IMPLEMENTATION - Open past payroll history
//            try
//            {
//                // Create a simple form to show past payroll records
//                Form historyForm = new Form
//                {
//                    Text = "Payroll History",
//                    Size = new Size(800, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvHistory = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false
//                };

//                dgvHistory.Columns.Add("PayrollID", "Payroll ID");
//                dgvHistory.Columns.Add("Period", "Pay Period");
//                dgvHistory.Columns.Add("Employees", "Employees");
//                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
//                dgvHistory.Columns.Add("DateGenerated", "Date Generated");

//                // Add sample history data
//                dgvHistory.Rows.Add("PAY-001", "Dec 11-17, 2025", "15", "₱85,500.00", "Dec 18, 2025");
//                dgvHistory.Rows.Add("PAY-002", "Dec 4-10, 2025", "15", "₱84,200.00", "Dec 11, 2025");
//                dgvHistory.Rows.Add("PAY-003", "Nov 27-Dec 3, 2025", "14", "₱78,900.00", "Dec 4, 2025");

//                historyForm.Controls.Add(dgvHistory);
//                historyForm.ShowDialog();

//                UpdateStatus("Status: Payroll history closed.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error opening history.");
//            }
//        }

//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Print requested.");

//            // TEMPORARY IMPLEMENTATION - Print functionality
//            try
//            {
//                if (dgvPayroll.Rows.Count == 0)
//                {
//                    MessageBox.Show("No payroll data to print.", "Print",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    return;
//                }

//                MessageBox.Show("Print functionality will be implemented here.\n\n" +
//                    "This will include:\n" +
//                    "- Print preview\n" +
//                    "- Payslip generation\n" +
//                    "- Summary reports",
//                    "Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                UpdateStatus("Status: Print preview closed.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error printing: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Export requested.");

//            // TEMPORARY IMPLEMENTATION - Export functionality
//            try
//            {
//                if (dgvPayroll.Rows.Count == 0)
//                {
//                    MessageBox.Show("No payroll data to export.", "Export",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    return;
//                }

//                SaveFileDialog saveDialog = new SaveFileDialog
//                {
//                    Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
//                    Title = "Export Payroll Data",
//                    FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
//                };

//                if (saveDialog.ShowDialog() == DialogResult.OK)
//                {
//                    // Simulate export
//                    MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
//                        "Export functionality will be fully implemented later.",
//                        "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                    UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error exporting: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnRelease_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Payroll released.");

//            // TEMPORARY IMPLEMENTATION - Release payroll
//            try
//            {
//                if (dgvPayroll.Rows.Count == 0)
//                {
//                    MessageBox.Show("No payroll data to release.", "Release Payroll",
//                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                    return;
//                }

//                DialogResult result = MessageBox.Show(
//                    "Are you sure you want to release this payroll?\n\n" +
//                    "This action will:\n" +
//                    "- Mark payroll as released\n" +
//                    "- Lock the records\n" +
//                    "- Notify employees\n\n" +
//                    "This cannot be undone.",
//                    "Confirm Payroll Release",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Question);

//                if (result == DialogResult.Yes)
//                {
//                    // Simulate release process
//                    MessageBox.Show("Payroll has been released successfully!\n\n" +
//                        "Employees have been notified.",
//                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                    UpdateStatus($"Status: Payroll released on {DateTime.Now:MM/dd/yyyy hh:mm tt}");
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error releasing payroll: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        // =========================
//        // SEARCH
//        // =========================
//        private void TxtSearch_TextChanged(object sender, EventArgs e)
//        {
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["Name"].Value == null) continue;

//                row.Visible = row.Cells["Name"].Value
//                    .ToString()
//                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
//            }
//        }

//        // =========================
//        // HELPERS
//        // =========================
//        private void UpdateStatus(string message)
//        {
//            if (lblStatus != null)
//                lblStatus.Text = message;
//        }

//        private List<PayrollItem> GetSampleData()
//        {
//            return new List<PayrollItem>
//            {
//                new PayrollItem
//                {
//                    EmployeeID = "EMP-001",
//                    Name = "Juan Dela Cruz",
//                    Hours = 40,
//                    GrossPay = 6000,
//                    SSS = 135,
//                    PhilHealth = 90,
//                    PagIbig = 100,
//                    AttendanceDeduction = 120
//                },
//                new PayrollItem
//                {
//                    EmployeeID = "EMP-002",
//                    Name = "Maria Santos",
//                    Hours = 38,
//                    GrossPay = 5700,
//                    SSS = 135,
//                    PhilHealth = 90,
//                    PagIbig = 100,
//                    AttendanceDeduction = 80
//                },
//                new PayrollItem
//                {
//                    EmployeeID = "EMP-003",
//                    Name = "Pedro Reyes",
//                    Hours = 40,
//                    GrossPay = 6200,
//                    SSS = 135,
//                    PhilHealth = 93,
//                    PagIbig = 100,
//                    AttendanceDeduction = 0
//                }
//            };
//        }

//        // =========================
//        // MODEL
//        // =========================
//        private class PayrollItem
//        {
//            public string EmployeeID { get; set; }
//            public string Name { get; set; }
//            public int Hours { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal SSS { get; set; }
//            public decimal PhilHealth { get; set; }
//            public decimal PagIbig { get; set; }
//            public decimal AttendanceDeduction { get; set; }
//        }
//    }
//}

//solid to boy gumagana ang datagrid view at may sariling modal form 
//wala lang proper count ng late, undertime at mali ang ss, pag ibig at philhealth computation

//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Payroll : System.Windows.Forms.UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;";

//        public Payroll()
//        {
//            InitializeComponent();
//            InitializeGrid();
//            HookEvents();
//            UpdateStatus("Status: Waiting...");
//        }
//        private void InitializeGrid()
//        {
//            if (dgvPayroll == null) return;

//            dgvPayroll.Columns.Clear();

//            dgvPayroll.Columns.Add("EmpID", "Emp ID");
//            dgvPayroll.Columns.Add("FullName", "Full Name");
//            dgvPayroll.Columns.Add("PayrollPeriod", "Payroll Period");
//            dgvPayroll.Columns.Add("TotalHoursWorked", "Total Hours Worked");
//            dgvPayroll.Columns.Add("GrossPay", "Gross Pay");
//            dgvPayroll.Columns.Add("TotalDeductions", "Total Deductions");
//            dgvPayroll.Columns.Add("NetPay", "Net Pay");
//            dgvPayroll.Columns.Add("Status", "Status");

//            // Add Action button column
//            DataGridViewButtonColumn btnView = new DataGridViewButtonColumn();
//            btnView.Name = "Action";
//            btnView.HeaderText = "Action";
//            btnView.Text = "View";
//            btnView.UseColumnTextForButtonValue = true;
//            dgvPayroll.Columns.Add(btnView);

//            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvPayroll.ReadOnly = false;
//            dgvPayroll.Columns["EmpID"].ReadOnly = true;
//            dgvPayroll.Columns["FullName"].ReadOnly = true;
//            dgvPayroll.Columns["PayrollPeriod"].ReadOnly = true;
//            dgvPayroll.Columns["TotalHoursWorked"].ReadOnly = true;
//            dgvPayroll.Columns["GrossPay"].ReadOnly = true;
//            dgvPayroll.Columns["TotalDeductions"].ReadOnly = true;
//            dgvPayroll.Columns["NetPay"].ReadOnly = true;
//            dgvPayroll.Columns["Status"].ReadOnly = true;
//            dgvPayroll.Columns["Action"].ReadOnly = true;

//            dgvPayroll.AllowUserToAddRows = false;
//            dgvPayroll.MultiSelect = false;
//            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

//            // Handle cell click for View button
//            dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//            dgvPayroll.CellFormatting += DgvPayroll_CellFormatting;
//        }
//        private void DgvPayroll_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
//        {
//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
//            {
//                string status = e.Value.ToString();
//                DataGridViewCell cell = dgvPayroll.Rows[e.RowIndex].Cells[e.ColumnIndex];

//                switch (status.ToLower())
//                {
//                    case "draft":
//                        cell.Style.BackColor = Color.FromArgb(255, 243, 205); // Yellow
//                        cell.Style.ForeColor = Color.FromArgb(133, 100, 4);
//                        break;
//                    case "generated":
//                        cell.Style.BackColor = Color.FromArgb(219, 234, 254); // Blue
//                        cell.Style.ForeColor = Color.FromArgb(30, 64, 175);
//                        break;
//                    case "released":
//                        cell.Style.BackColor = Color.FromArgb(220, 252, 231); // Green
//                        cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        break;
//                }
//            }
//        }
//        private void DgvPayroll_CellContentClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Action")
//            {
//                // Get employee details from the row
//                int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//                string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//                // Get dates from date pickers
//                DateTime dateFrom = dtpFrom.Value.Date;
//                DateTime dateTo = dtpTo.Value.Date;

//                // Open modal form
//                PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//                modal.ShowDialog();

//                // Refresh grid after modal closes (in case changes were made)
//                BtnLoadData_Click(sender, e);
//            }
//        }
//        private void ShowPayrollDetails(string empId, string fullName, string period, string status)
//        {
//            MessageBox.Show($"Viewing payroll details for:\n\n" +
//                $"Employee ID: {empId}\n" +
//                $"Name: {fullName}\n" +
//                $"Period: {period}\n" +
//                $"Status: {status}\n\n" +
//                "Detailed payroll view will be implemented here.",
//                "Payroll Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }
//        private void HookEvents()
//        {
//            if (btnLoadData != null)
//                btnLoadData.Click += BtnLoadData_Click;

//            if (btnGenerate != null)
//                btnGenerate.Click += BtnGenerate_Click;

//            if (btnViewPast != null)
//                btnViewPast.Click += BtnViewPast_Click;

//            if (btnPrint != null)
//                btnPrint.Click += BtnPrint_Click;

//            if (btnExport != null)
//                btnExport.Click += BtnExport_Click;

//            if (btnRelease != null)
//                btnRelease.Click += BtnRelease_Click;

//            if (txtSearch != null)
//                txtSearch.TextChanged += TxtSearch_TextChanged;

//            // Add these new event handlers
//            if (dgvPayroll != null)
//            {
//                dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//                dgvPayroll.CellDoubleClick += DgvPayroll_CellDoubleClick;
//            }
//        }
//        private void BtnLoadData_Click(object sender, EventArgs e)
//        {
//            // Check if date pickers exist
//            if (dtpFrom == null || dtpTo == null)
//            {
//                MessageBox.Show("Date pickers not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }

//            DateTime startDate = dtpFrom.Value.Date;
//            DateTime endDate = dtpTo.Value.Date;

//            // Validate 7-day range
//            TimeSpan span = endDate - startDate;
//            if (span.Days != 6)
//            {
//                MessageBox.Show("Payroll period must be exactly 7 days (from-to date range).",
//                    "Invalid Period", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            UpdateStatus("Status: Loading payroll data...");

//            try
//            {
//                var payrollData = LoadPayrollData(startDate, endDate);

//                dgvPayroll.Rows.Clear();
//                decimal totalPayout = 0;
//                int employeeCount = 0;

//                foreach (var p in payrollData)
//                {
//                    dgvPayroll.Rows.Add(
//                        p.EmployeeID,
//                        p.FullName,
//                        p.PayrollPeriod,
//                        FormatHours(p.TotalHoursWorked),
//                        $"₱{p.GrossPay:N2}",
//                        $"₱{p.TotalDeductions:N2}",
//                        $"₱{p.NetPay:N2}",
//                        p.Status
//                    );

//                    totalPayout += p.NetPay;
//                    employeeCount++;
//                }

//                if (lblTotal != null)
//                    lblTotal.Text = $"Total Employees: {employeeCount} | Total Payout: ₱{totalPayout:N2}";

//                UpdateStatus($"Status: Loaded {employeeCount} employee records for {startDate:MM/dd/yyyy} - {endDate:MM/dd/yyyy}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error loading data.");
//            }
//        }
//        private List<PayrollItem> LoadPayrollData(DateTime startDate, DateTime endDate)
//        {
//            var payrollItems = new List<PayrollItem>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FullName,
//                            jr.DailyRate,
//                            ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHoursWorked
//                        FROM Employees e
//                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                        LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                            AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
//                        WHERE e.EmploymentStatus = 'Active'
//                        GROUP BY e.EmployeeID, e.FullName, jr.DailyRate
//                        ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                int empId = Convert.ToInt32(reader["EmployeeID"]);
//                                string fullName = reader["FullName"].ToString();
//                                decimal dailyRate = reader["DailyRate"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["DailyRate"])
//                                    : 500m; // Default rate
//                                decimal totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["TotalHoursWorked"])
//                                    : 0m;

//                                // Calculate gross pay using the specified formula
//                                decimal grossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

//                                // Calculate deductions
//                                decimal sss = CalculateSSS(grossPay);
//                                decimal philHealth = CalculatePhilHealth(grossPay);
//                                decimal pagIbig = CalculatePagIbig(grossPay);
//                                decimal totalDeductions = sss + philHealth + pagIbig;

//                                decimal netPay = grossPay - totalDeductions;

//                                string payrollPeriod = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";

//                                payrollItems.Add(new PayrollItem
//                                {
//                                    EmployeeID = empId,
//                                    FullName = fullName,
//                                    PayrollPeriod = payrollPeriod,
//                                    TotalHoursWorked = totalHoursWorked,
//                                    GrossPay = grossPay,
//                                    TotalDeductions = totalDeductions,
//                                    NetPay = netPay,
//                                    Status = "Draft" // Default status
//                                });
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Database error: {ex.Message}");
//            }

//            return payrollItems;
//        }
//        private decimal CalculateGrossPay(decimal totalHoursWorked, decimal dailyRate)
//        {
//            const int hoursPerDay = 8;

//            // Calculate hourly and minute rates
//            decimal hourlyRate = dailyRate / hoursPerDay;
//            decimal minuteRate = hourlyRate / 60;

//            // Split hours into whole hours and minutes
//            int wholeHours = (int)totalHoursWorked;
//            decimal fractionalHours = totalHoursWorked - wholeHours;
//            int workedMinutes = (int)(fractionalHours * 60);

//            // Calculate pay
//            decimal wholeHoursPay = wholeHours * hourlyRate;
//            decimal minutePay = workedMinutes * minuteRate;

//            decimal totalPay = wholeHoursPay + minutePay;

//            return Math.Round(totalPay, 2);
//        }
//        private decimal CalculateSSS(decimal grossPay)
//        {
//            // Philippine SSS contribution table (2024 rates - employee share)
//            // This is a simplified version, adjust based on actual SSS table
//            if (grossPay < 3000) return 135m;
//            if (grossPay < 3250) return 157.50m;
//            if (grossPay < 3750) return 180m;
//            if (grossPay < 4250) return 202.50m;
//            if (grossPay < 4750) return 225m;
//            if (grossPay < 5250) return 247.50m;
//            if (grossPay < 5750) return 270m;
//            if (grossPay < 6250) return 292.50m;
//            if (grossPay < 6750) return 315m;
//            if (grossPay < 7250) return 337.50m;
//            if (grossPay < 7750) return 360m;
//            if (grossPay < 8250) return 382.50m;
//            if (grossPay < 8750) return 405m;
//            if (grossPay < 9250) return 427.50m;
//            if (grossPay < 9750) return 450m;
//            if (grossPay < 10250) return 472.50m;
//            if (grossPay < 10750) return 495m;
//            if (grossPay < 11250) return 517.50m;
//            if (grossPay < 11750) return 540m;
//            if (grossPay < 12250) return 562.50m;
//            if (grossPay < 12750) return 585m;
//            if (grossPay < 13250) return 607.50m;
//            if (grossPay < 13750) return 630m;
//            if (grossPay < 14250) return 652.50m;
//            if (grossPay < 14750) return 675m;
//            if (grossPay >= 14750) return 697.50m;

//            return 135m;
//        }
//        private decimal CalculatePhilHealth(decimal grossPay)
//        {
//            // PhilHealth premium rate: 5% of basic salary (2.5% employee share)
//            // Minimum: ₱500/month, Maximum: ₱5,000/month
//            decimal monthlyGross = grossPay * 4; // Approximate monthly from weekly
//            decimal premium = monthlyGross * 0.025m; // 2.5% employee share

//            if (premium < 500) premium = 500;
//            if (premium > 5000) premium = 5000;

//            // Convert back to weekly
//            return Math.Round(premium / 4, 2);
//        }
//        private decimal CalculatePagIbig(decimal grossPay)
//        {
//            // Pag-IBIG contribution: 2% of monthly basic salary
//            // Employee share: 2% (up to ₱100 max per month)
//            decimal monthlyGross = grossPay * 4; // Approximate monthly from weekly
//            decimal contribution = monthlyGross * 0.02m; // 2%

//            if (contribution > 100) contribution = 100; // Monthly cap

//            // Convert back to weekly
//            return Math.Round(contribution / 4, 2);
//        }
//        private string FormatHours(decimal hours)
//        {
//            int wholeHours = (int)hours;
//            int minutes = (int)((hours - wholeHours) * 60);
//            return $"{wholeHours}h {minutes}m";
//        }
//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("Please load payroll data first.", "Generate Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Generate payroll for all employees?\n\n" +
//                "This will change status from Draft to Generated.",
//                "Confirm Generate",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                // Update all Draft statuses to Generated
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    if (row.Cells["Status"].Value?.ToString() == "Draft")
//                    {
//                        row.Cells["Status"].Value = "Generated";
//                    }
//                }

//                UpdateStatus("Status: Payroll generated successfully.");
//                MessageBox.Show("Payroll has been generated successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }
//        private void BtnRelease_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to release.", "Release Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            // Check if there are any Generated payrolls
//            bool hasGenerated = false;
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["Status"].Value?.ToString() == "Generated")
//                {
//                    hasGenerated = true;
//                    break;
//                }
//            }

//            if (!hasGenerated)
//            {
//                MessageBox.Show("No generated payroll to release. Please generate payroll first.",
//                    "Release Payroll", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to release this payroll?\n\n" +
//                "This action will:\n" +
//                "- Mark payroll as Released\n" +
//                "- Lock the records\n" +
//                "- Make payslips official\n\n" +
//                "This cannot be undone.",
//                "Confirm Payroll Release",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning);

//            if (result == DialogResult.Yes)
//            {
//                // Update all Generated statuses to Released
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    if (row.Cells["Status"].Value?.ToString() == "Generated")
//                    {
//                        row.Cells["Status"].Value = "Released";
//                    }
//                }

//                UpdateStatus($"Status: Payroll released on {DateTime.Now:MM/dd/yyyy hh:mm tt}");
//                MessageBox.Show("Payroll has been released successfully!\n\nRecords are now locked.",
//                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }
//        private void DgvPayroll_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            // Get employee details from the row
//            int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//            string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//            // Get dates from date pickers
//            DateTime dateFrom = dtpFrom.Value.Date;
//            DateTime dateTo = dtpTo.Value.Date;

//            // Open modal form
//            PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//            modal.ShowDialog();

//            // Refresh grid after modal closes
//            BtnLoadData_Click(sender, e);
//        }
//        private void BtnViewPast_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Opening payroll history...");

//            try
//            {
//                Form historyForm = new Form
//                {
//                    Text = "Payroll History",
//                    Size = new Size(900, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvHistory = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false
//                };

//                dgvHistory.Columns.Add("Period", "Pay Period");
//                dgvHistory.Columns.Add("Employees", "Employees");
//                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
//                dgvHistory.Columns.Add("Status", "Status");
//                dgvHistory.Columns.Add("DateGenerated", "Date Generated");

//                // Add sample history data
//                dgvHistory.Rows.Add("Dec 22-28, 2025", "15", "₱85,500.00", "Released", "Dec 29, 2025");
//                dgvHistory.Rows.Add("Dec 15-21, 2025", "15", "₱84,200.00", "Released", "Dec 22, 2025");
//                dgvHistory.Rows.Add("Dec 08-14, 2025", "14", "₱78,900.00", "Released", "Dec 15, 2025");

//                historyForm.Controls.Add(dgvHistory);
//                historyForm.ShowDialog();

//                UpdateStatus("Status: Ready.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error opening history.");
//            }
//        }
//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to print.", "Print",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            MessageBox.Show("Print functionality will include:\n\n" +
//                "- Payslip generation for each employee\n" +
//                "- Summary report\n" +
//                "- Print preview\n\n" +
//                "This feature will be implemented next.",
//                "Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);

//            UpdateStatus("Status: Print preview closed.");
//        }
//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to export.", "Export",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            SaveFileDialog saveDialog = new SaveFileDialog
//            {
//                Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
//                Title = "Export Payroll Data",
//                FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
//            };

//            if (saveDialog.ShowDialog() == DialogResult.OK)
//            {
//                MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
//                    "Export functionality will be fully implemented in the next update.",
//                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
//            }
//        }
//        private void TxtSearch_TextChanged(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtSearch.Text))
//            {
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    row.Visible = true;
//                }
//                return;
//            }

//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["FullName"].Value == null) continue;

//                row.Visible = row.Cells["FullName"].Value
//                    .ToString()
//                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
//            }
//        }
//        private void UpdateStatus(string message)
//        {
//            if (lblStatus != null)
//                lblStatus.Text = message;
//        }
//        private class PayrollItem
//        {
//            public int EmployeeID { get; set; }
//            public string FullName { get; set; }
//            public string PayrollPeriod { get; set; }
//            public decimal TotalHoursWorked { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal TotalDeductions { get; set; }
//            public decimal NetPay { get; set; }
//            public string Status { get; set; }
//        }
//    }
//}






//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Payroll : System.Windows.Forms.UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;";

//        public Payroll()
//        {
//            InitializeComponent();
//            InitializeGrid();
//            HookEvents();
//            UpdateStatus("Status: Waiting...");
//        }
//        private void InitializeGrid()
//        {
//            if (dgvPayroll == null) return;

//            dgvPayroll.Columns.Clear();

//            dgvPayroll.Columns.Add("EmpID", "Emp ID");
//            dgvPayroll.Columns.Add("FullName", "Full Name");
//            dgvPayroll.Columns.Add("PayrollPeriod", "Payroll Period");
//            dgvPayroll.Columns.Add("TotalHoursWorked", "Total Hours Worked");
//            dgvPayroll.Columns.Add("GrossPay", "Gross Pay");
//            dgvPayroll.Columns.Add("TotalDeductions", "Total Deductions");
//            dgvPayroll.Columns.Add("NetPay", "Net Pay");
//            dgvPayroll.Columns.Add("Status", "Status");

//            // Add Action button column
//            DataGridViewButtonColumn btnView = new DataGridViewButtonColumn();
//            btnView.Name = "Action";
//            btnView.HeaderText = "Action";
//            btnView.Text = "View";
//            btnView.UseColumnTextForButtonValue = true;
//            dgvPayroll.Columns.Add(btnView);

//            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvPayroll.ReadOnly = false;
//            dgvPayroll.Columns["EmpID"].ReadOnly = true;
//            dgvPayroll.Columns["FullName"].ReadOnly = true;
//            dgvPayroll.Columns["PayrollPeriod"].ReadOnly = true;
//            dgvPayroll.Columns["TotalHoursWorked"].ReadOnly = true;
//            dgvPayroll.Columns["GrossPay"].ReadOnly = true;
//            dgvPayroll.Columns["TotalDeductions"].ReadOnly = true;
//            dgvPayroll.Columns["NetPay"].ReadOnly = true;
//            dgvPayroll.Columns["Status"].ReadOnly = true;
//            dgvPayroll.Columns["Action"].ReadOnly = true;

//            dgvPayroll.AllowUserToAddRows = false;
//            dgvPayroll.MultiSelect = false;
//            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

//            // Handle cell click for View button
//            dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//            dgvPayroll.CellFormatting += DgvPayroll_CellFormatting;
//        }
//        private void DgvPayroll_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
//        {
//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
//            {
//                string status = e.Value.ToString();
//                DataGridViewCell cell = dgvPayroll.Rows[e.RowIndex].Cells[e.ColumnIndex];

//                switch (status.ToLower())
//                {
//                    case "draft":
//                        cell.Style.BackColor = Color.FromArgb(255, 243, 205); // Yellow
//                        cell.Style.ForeColor = Color.FromArgb(133, 100, 4);
//                        break;
//                    case "generated":
//                        cell.Style.BackColor = Color.FromArgb(219, 234, 254); // Blue
//                        cell.Style.ForeColor = Color.FromArgb(30, 64, 175);
//                        break;
//                    case "released":
//                        cell.Style.BackColor = Color.FromArgb(220, 252, 231); // Green
//                        cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        break;
//                }
//            }
//        }
//        private void DgvPayroll_CellContentClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Action")
//            {
//                // Get employee details from the row
//                int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//                string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//                // Get dates from date pickers
//                DateTime dateFrom = dtpFrom.Value.Date;
//                DateTime dateTo = dtpTo.Value.Date;

//                // Open modal form
//                PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//                modal.ShowDialog();

//                // Refresh grid after modal closes (in case changes were made)
//                BtnLoadData_Click(sender, e);
//            }
//        }
//        private void ShowPayrollDetails(string empId, string fullName, string period, string status)
//        {
//            MessageBox.Show($"Viewing payroll details for:\n\n" +
//                $"Employee ID: {empId}\n" +
//                $"Name: {fullName}\n" +
//                $"Period: {period}\n" +
//                $"Status: {status}\n\n" +
//                "Detailed payroll view will be implemented here.",
//                "Payroll Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }
//        private void HookEvents()
//        {
//            if (btnLoadData != null)
//                btnLoadData.Click += BtnLoadData_Click;

//            if (btnGenerate != null)
//                btnGenerate.Click += BtnGenerate_Click;

//            if (btnViewPast != null)
//                btnViewPast.Click += BtnViewPast_Click;

//            if (btnPrint != null)
//                btnPrint.Click += BtnPrint_Click;

//            if (btnExport != null)
//                btnExport.Click += BtnExport_Click;

//            if (btnRelease != null)
//                btnRelease.Click += BtnRelease_Click;

//            if (txtSearch != null)
//                txtSearch.TextChanged += TxtSearch_TextChanged;

//            // Add these new event handlers
//            if (dgvPayroll != null)
//            {
//                dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//                dgvPayroll.CellDoubleClick += DgvPayroll_CellDoubleClick;
//            }
//        }
//        private void BtnLoadData_Click(object sender, EventArgs e)
//        {
//            // Check if date pickers exist
//            if (dtpFrom == null || dtpTo == null)
//            {
//                MessageBox.Show("Date pickers not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }

//            DateTime startDate = dtpFrom.Value.Date;
//            DateTime endDate = dtpTo.Value.Date;

//            // Validate 7-day range
//            TimeSpan span = endDate - startDate;
//            if (span.Days != 6)
//            {
//                MessageBox.Show("Payroll period must be exactly 7 days (from-to date range).",
//                    "Invalid Period", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            UpdateStatus("Status: Loading payroll data...");

//            try
//            {
//                var payrollData = LoadPayrollData(startDate, endDate);

//                dgvPayroll.Rows.Clear();
//                decimal totalPayout = 0;
//                int employeeCount = 0;

//                foreach (var p in payrollData)
//                {
//                    dgvPayroll.Rows.Add(
//                        p.EmployeeID,
//                        p.FullName,
//                        p.PayrollPeriod,
//                        FormatHours(p.TotalHoursWorked),
//                        $"₱{p.GrossPay:N2}",
//                        $"₱{p.TotalDeductions:N2}",
//                        $"₱{p.NetPay:N2}",
//                        p.Status
//                    );

//                    totalPayout += p.NetPay;
//                    employeeCount++;
//                }

//                if (lblTotal != null)
//                    lblTotal.Text = $"Total Employees: {employeeCount} | Total Payout: ₱{totalPayout:N2}";

//                UpdateStatus($"Status: Loaded {employeeCount} employee records for {startDate:MM/dd/yyyy} - {endDate:MM/dd/yyyy}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error loading data.");
//            }
//        }
//        private List<PayrollItem> LoadPayrollData(DateTime startDate, DateTime endDate)
//        {
//            var payrollItems = new List<PayrollItem>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FullName,
//                            jr.DailyRate,
//                            ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHoursWorked
//                        FROM Employees e
//                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                        LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                            AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
//                        WHERE e.EmploymentStatus = 'Active'
//                        GROUP BY e.EmployeeID, e.FullName, jr.DailyRate
//                        ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                int empId = Convert.ToInt32(reader["EmployeeID"]);
//                                string fullName = reader["FullName"].ToString();
//                                decimal dailyRate = reader["DailyRate"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["DailyRate"])
//                                    : 500m; // Default rate
//                                decimal totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["TotalHoursWorked"])
//                                    : 0m;

//                                // Calculate gross pay using the specified formula
//                                decimal grossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

//                                // Calculate deductions
//                                decimal sss = CalculateSSS(grossPay);
//                                decimal philHealth = CalculatePhilHealth(grossPay);
//                                decimal pagIbig = CalculatePagIbig(grossPay);
//                                decimal totalDeductions = sss + philHealth + pagIbig;

//                                decimal netPay = grossPay - totalDeductions;

//                                string payrollPeriod = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";

//                                payrollItems.Add(new PayrollItem
//                                {
//                                    EmployeeID = empId,
//                                    FullName = fullName,
//                                    PayrollPeriod = payrollPeriod,
//                                    TotalHoursWorked = totalHoursWorked,
//                                    GrossPay = grossPay,
//                                    TotalDeductions = totalDeductions,
//                                    NetPay = netPay,
//                                    Status = "Draft" // Default status
//                                });
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Database error: {ex.Message}");
//            }

//            return payrollItems;
//        }
//        private decimal CalculateGrossPay(decimal totalHoursWorked, decimal dailyRate)
//        {
//            const int hoursPerDay = 8;

//            // Calculate hourly and minute rates
//            decimal hourlyRate = dailyRate / hoursPerDay;
//            decimal minuteRate = hourlyRate / 60;

//            // Split hours into whole hours and minutes
//            int wholeHours = (int)totalHoursWorked;
//            decimal fractionalHours = totalHoursWorked - wholeHours;
//            int workedMinutes = (int)(fractionalHours * 60);

//            // Calculate pay
//            decimal wholeHoursPay = wholeHours * hourlyRate;
//            decimal minutePay = workedMinutes * minuteRate;

//            decimal totalPay = wholeHoursPay + minutePay;

//            return Math.Round(totalPay, 2);
//        }
//        private decimal CalculateSSS(decimal grossPay)
//        {
//            // Philippine SSS contribution table (2024 rates - employee share)
//            // This is a simplified version, adjust based on actual SSS table
//            if (grossPay < 3000) return 135m;
//            if (grossPay < 3250) return 157.50m;
//            if (grossPay < 3750) return 180m;
//            if (grossPay < 4250) return 202.50m;
//            if (grossPay < 4750) return 225m;
//            if (grossPay < 5250) return 247.50m;
//            if (grossPay < 5750) return 270m;
//            if (grossPay < 6250) return 292.50m;
//            if (grossPay < 6750) return 315m;
//            if (grossPay < 7250) return 337.50m;
//            if (grossPay < 7750) return 360m;
//            if (grossPay < 8250) return 382.50m;
//            if (grossPay < 8750) return 405m;
//            if (grossPay < 9250) return 427.50m;
//            if (grossPay < 9750) return 450m;
//            if (grossPay < 10250) return 472.50m;
//            if (grossPay < 10750) return 495m;
//            if (grossPay < 11250) return 517.50m;
//            if (grossPay < 11750) return 540m;
//            if (grossPay < 12250) return 562.50m;
//            if (grossPay < 12750) return 585m;
//            if (grossPay < 13250) return 607.50m;
//            if (grossPay < 13750) return 630m;
//            if (grossPay < 14250) return 652.50m;
//            if (grossPay < 14750) return 675m;
//            if (grossPay >= 14750) return 697.50m;

//            return 135m;
//        }
//        private decimal CalculatePhilHealth(decimal grossPay)
//        {
//            // PhilHealth premium rate: 5% of basic salary (2.5% employee share)
//            // Minimum: ₱500/month, Maximum: ₱5,000/month
//            decimal monthlyGross = grossPay * 4; // Approximate monthly from weekly
//            decimal premium = monthlyGross * 0.025m; // 2.5% employee share

//            if (premium < 500) premium = 500;
//            if (premium > 5000) premium = 5000;

//            // Convert back to weekly
//            return Math.Round(premium / 4, 2);
//        }
//        private decimal CalculatePagIbig(decimal grossPay)
//        {
//            // Pag-IBIG contribution: 2% of monthly basic salary
//            // Employee share: 2% (up to ₱100 max per month)
//            decimal monthlyGross = grossPay * 4; // Approximate monthly from weekly
//            decimal contribution = monthlyGross * 0.02m; // 2%

//            if (contribution > 100) contribution = 100; // Monthly cap

//            // Convert back to weekly
//            return Math.Round(contribution / 4, 2);
//        }
//        private string FormatHours(decimal hours)
//        {
//            int wholeHours = (int)hours;
//            int minutes = (int)((hours - wholeHours) * 60);
//            return $"{wholeHours}h {minutes}m";
//        }
//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("Please load payroll data first.", "Generate Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Generate payroll for all employees?\n\n" +
//                "This will change status from Draft to Generated.",
//                "Confirm Generate",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                // Update all Draft statuses to Generated
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    if (row.Cells["Status"].Value?.ToString() == "Draft")
//                    {
//                        row.Cells["Status"].Value = "Generated";
//                    }
//                }

//                UpdateStatus("Status: Payroll generated successfully.");
//                MessageBox.Show("Payroll has been generated successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }
//        private void BtnRelease_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to release.", "Release Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            // Check if there are any Generated payrolls
//            bool hasGenerated = false;
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["Status"].Value?.ToString() == "Generated")
//                {
//                    hasGenerated = true;
//                    break;
//                }
//            }

//            if (!hasGenerated)
//            {
//                MessageBox.Show("No generated payroll to release. Please generate payroll first.",
//                    "Release Payroll", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to release this payroll?\n\n" +
//                "This action will:\n" +
//                "- Mark payroll as Released\n" +
//                "- Lock the records\n" +
//                "- Make payslips official\n\n" +
//                "This cannot be undone.",
//                "Confirm Payroll Release",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning);

//            if (result == DialogResult.Yes)
//            {
//                // Update all Generated statuses to Released
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    if (row.Cells["Status"].Value?.ToString() == "Generated")
//                    {
//                        row.Cells["Status"].Value = "Released";
//                    }
//                }

//                UpdateStatus($"Status: Payroll released on {DateTime.Now:MM/dd/yyyy hh:mm tt}");
//                MessageBox.Show("Payroll has been released successfully!\n\nRecords are now locked.",
//                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }
//        private void DgvPayroll_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            // Get employee details from the row
//            int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//            string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//            // Get dates from date pickers
//            DateTime dateFrom = dtpFrom.Value.Date;
//            DateTime dateTo = dtpTo.Value.Date;

//            // Open modal form
//            PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//            modal.ShowDialog();

//            // Refresh grid after modal closes
//            BtnLoadData_Click(sender, e);
//        }
//        private void BtnViewPast_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Opening payroll history...");

//            try
//            {
//                Form historyForm = new Form
//                {
//                    Text = "Payroll History",
//                    Size = new Size(900, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvHistory = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false
//                };

//                dgvHistory.Columns.Add("Period", "Pay Period");
//                dgvHistory.Columns.Add("Employees", "Employees");
//                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
//                dgvHistory.Columns.Add("Status", "Status");
//                dgvHistory.Columns.Add("DateGenerated", "Date Generated");

//                // Add sample history data
//                dgvHistory.Rows.Add("Dec 22-28, 2025", "15", "₱85,500.00", "Released", "Dec 29, 2025");
//                dgvHistory.Rows.Add("Dec 15-21, 2025", "15", "₱84,200.00", "Released", "Dec 22, 2025");
//                dgvHistory.Rows.Add("Dec 08-14, 2025", "14", "₱78,900.00", "Released", "Dec 15, 2025");

//                historyForm.Controls.Add(dgvHistory);
//                historyForm.ShowDialog();

//                UpdateStatus("Status: Ready.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error opening history.");
//            }
//        }
//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to print.", "Print",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            MessageBox.Show("Print functionality will include:\n\n" +
//                "- Payslip generation for each employee\n" +
//                "- Summary report\n" +
//                "- Print preview\n\n" +
//                "This feature will be implemented next.",
//                "Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);

//            UpdateStatus("Status: Print preview closed.");
//        }
//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to export.", "Export",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            SaveFileDialog saveDialog = new SaveFileDialog
//            {
//                Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
//                Title = "Export Payroll Data",
//                FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
//            };

//            if (saveDialog.ShowDialog() == DialogResult.OK)
//            {
//                MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
//                    "Export functionality will be fully implemented in the next update.",
//                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
//            }
//        }
//        private void TxtSearch_TextChanged(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtSearch.Text))
//            {
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    row.Visible = true;
//                }
//                return;
//            }

//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["FullName"].Value == null) continue;

//                row.Visible = row.Cells["FullName"].Value
//                    .ToString()
//                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
//            }
//        }
//        private void UpdateStatus(string message)
//        {
//            if (lblStatus != null)
//                lblStatus.Text = message;
//        }
//        private class PayrollItem
//        {
//            public int EmployeeID { get; set; }
//            public string FullName { get; set; }
//            public string PayrollPeriod { get; set; }
//            public decimal TotalHoursWorked { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal TotalDeductions { get; set; }
//            public decimal NetPay { get; set; }
//            public string Status { get; set; }
//        }
//    }
//}




//working before put the 

//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Payroll : System.Windows.Forms.UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;";

//        public Payroll()
//        {
//            InitializeComponent();
//            InitializeGrid();
//            HookEvents();
//            UpdateStatus("Status: Waiting...");
//        }
//        private void InitializeGrid()
//        {
//            if (dgvPayroll == null) return;

//            dgvPayroll.Columns.Clear();

//            dgvPayroll.Columns.Add("EmpID", "Emp ID");
//            dgvPayroll.Columns.Add("FullName", "Full Name");
//            dgvPayroll.Columns.Add("PayrollPeriod", "Payroll Period");
//            dgvPayroll.Columns.Add("TotalHoursWorked", "Total Hours Worked");
//            dgvPayroll.Columns.Add("GrossPay", "Gross Pay");
//            dgvPayroll.Columns.Add("TotalDeductions", "Total Deductions");
//            dgvPayroll.Columns.Add("NetPay", "Net Pay");
//            dgvPayroll.Columns.Add("Status", "Status");

//            // Add Action button column
//            DataGridViewButtonColumn btnView = new DataGridViewButtonColumn();
//            btnView.Name = "Action";
//            btnView.HeaderText = "Action";
//            btnView.Text = "View";
//            btnView.UseColumnTextForButtonValue = true;
//            dgvPayroll.Columns.Add(btnView);

//            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvPayroll.ReadOnly = false;
//            dgvPayroll.Columns["EmpID"].ReadOnly = true;
//            dgvPayroll.Columns["FullName"].ReadOnly = true;
//            dgvPayroll.Columns["PayrollPeriod"].ReadOnly = true;
//            dgvPayroll.Columns["TotalHoursWorked"].ReadOnly = true;
//            dgvPayroll.Columns["GrossPay"].ReadOnly = true;
//            dgvPayroll.Columns["TotalDeductions"].ReadOnly = true;
//            dgvPayroll.Columns["NetPay"].ReadOnly = true;
//            dgvPayroll.Columns["Status"].ReadOnly = true;
//            dgvPayroll.Columns["Action"].ReadOnly = true;

//            dgvPayroll.AllowUserToAddRows = false;
//            dgvPayroll.MultiSelect = false;
//            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

//            // Handle cell click for View button
//            dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//            dgvPayroll.CellFormatting += DgvPayroll_CellFormatting;
//        }
//        private void DgvPayroll_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
//        {
//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
//            {
//                string status = e.Value.ToString();
//                DataGridViewCell cell = dgvPayroll.Rows[e.RowIndex].Cells[e.ColumnIndex];

//                switch (status.ToLower())
//                {
//                    case "draft":
//                        cell.Style.BackColor = Color.FromArgb(255, 243, 205); // Yellow
//                        cell.Style.ForeColor = Color.FromArgb(133, 100, 4);
//                        break;
//                    case "generated":
//                        cell.Style.BackColor = Color.FromArgb(219, 234, 254); // Blue
//                        cell.Style.ForeColor = Color.FromArgb(30, 64, 175);
//                        break;
//                    case "released":
//                        cell.Style.BackColor = Color.FromArgb(220, 252, 231); // Green
//                        cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        break;
//                }
//            }
//        }
//        private void DgvPayroll_CellContentClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Action")
//            {
//                // Get employee details from the row
//                int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//                string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//                // Get dates from date pickers
//                DateTime dateFrom = dtpFrom.Value.Date;
//                DateTime dateTo = dtpTo.Value.Date;

//                // Open modal form
//                PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//                modal.ShowDialog();

//                // Refresh grid after modal closes (in case changes were made)
//                BtnLoadData_Click(sender, e);
//            }
//        }
//        private void ShowPayrollDetails(string empId, string fullName, string period, string status)
//        {
//            MessageBox.Show($"Viewing payroll details for:\n\n" +
//                $"Employee ID: {empId}\n" +
//                $"Name: {fullName}\n" +
//                $"Period: {period}\n" +
//                $"Status: {status}\n\n" +
//                "Detailed payroll view will be implemented here.",
//                "Payroll Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }
//        private void HookEvents()
//        {
//            if (btnLoadData != null)
//                btnLoadData.Click += BtnLoadData_Click;

//            if (btnGenerate != null)
//                btnGenerate.Click += BtnGenerate_Click;

//            if (btnViewPast != null)
//                btnViewPast.Click += BtnViewPast_Click;

//            if (btnPrint != null)
//                btnPrint.Click += BtnPrint_Click;

//            if (btnExport != null)
//                btnExport.Click += BtnExport_Click;

//            if (btnRelease != null)
//                btnRelease.Click += BtnRelease_Click;

//            if (txtSearch != null)
//                txtSearch.TextChanged += TxtSearch_TextChanged;

//            // Add these new event handlers
//            if (dgvPayroll != null)
//            {
//                dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//                dgvPayroll.CellDoubleClick += DgvPayroll_CellDoubleClick;
//            }
//        }
//        private void BtnLoadData_Click(object sender, EventArgs e)
//        {
//            // Check if date pickers exist
//            if (dtpFrom == null || dtpTo == null)
//            {
//                MessageBox.Show("Date pickers not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }

//            DateTime startDate = dtpFrom.Value.Date;
//            DateTime endDate = dtpTo.Value.Date;

//            // Validate 7-day range
//            TimeSpan span = endDate - startDate;
//            if (span.Days != 6)
//            {
//                MessageBox.Show("Payroll period must be exactly 7 days (from-to date range).",
//                    "Invalid Period", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            UpdateStatus("Status: Loading payroll data...");

//            try
//            {
//                var payrollData = LoadPayrollData(startDate, endDate);

//                dgvPayroll.Rows.Clear();
//                decimal totalPayout = 0;
//                int employeeCount = 0;

//                foreach (var p in payrollData)
//                {
//                    dgvPayroll.Rows.Add(
//                        p.EmployeeID,
//                        p.FullName,
//                        p.PayrollPeriod,
//                        FormatHours(p.TotalHoursWorked),
//                        $"₱{p.GrossPay:N2}",
//                        $"₱{p.TotalDeductions:N2}",
//                        $"₱{p.NetPay:N2}",
//                        p.Status
//                    );

//                    totalPayout += p.NetPay;
//                    employeeCount++;
//                }

//                if (lblTotal != null)
//                    lblTotal.Text = $"Total Employees: {employeeCount} | Total Payout: ₱{totalPayout:N2}";

//                UpdateStatus($"Status: Loaded {employeeCount} employee records for {startDate:MM/dd/yyyy} - {endDate:MM/dd/yyyy}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error loading data.");
//            }
//        }
//        private List<PayrollItem> LoadPayrollData(DateTime startDate, DateTime endDate)
//        {
//            var payrollItems = new List<PayrollItem>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FullName,
//                            jr.DailyRate,
//                            ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHoursWorked
//                        FROM Employees e
//                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                        LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                            AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
//                        WHERE e.EmploymentStatus = 'Active'
//                        GROUP BY e.EmployeeID, e.FullName, jr.DailyRate
//                        ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                int empId = Convert.ToInt32(reader["EmployeeID"]);
//                                string fullName = reader["FullName"].ToString();
//                                decimal dailyRate = reader["DailyRate"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["DailyRate"])
//                                    : 500m; // Default rate
//                                decimal totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["TotalHoursWorked"])
//                                    : 0m;

//                                // Calculate gross pay using the specified formula
//                                decimal grossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

//                                // Calculate deductions
//                                decimal sss = CalculateSSS(grossPay);
//                                decimal philHealth = CalculatePhilHealth(grossPay);
//                                decimal pagIbig = CalculatePagIbig(grossPay);
//                                decimal totalDeductions = sss + philHealth + pagIbig;

//                                decimal netPay = grossPay - totalDeductions;

//                                string payrollPeriod = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";

//                                payrollItems.Add(new PayrollItem
//                                {
//                                    EmployeeID = empId,
//                                    FullName = fullName,
//                                    PayrollPeriod = payrollPeriod,
//                                    TotalHoursWorked = totalHoursWorked,
//                                    GrossPay = grossPay,
//                                    TotalDeductions = totalDeductions,
//                                    NetPay = netPay,
//                                    Status = "Draft" // Default status
//                                });
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Database error: {ex.Message}");
//            }

//            return payrollItems;
//        }
//        private decimal CalculateGrossPay(decimal totalHoursWorked, decimal dailyRate)
//        {
//            const int hoursPerDay = 8;

//            // Calculate hourly and minute rates
//            decimal hourlyRate = dailyRate / hoursPerDay;
//            decimal minuteRate = hourlyRate / 60;

//            // Split hours into whole hours and minutes
//            int wholeHours = (int)totalHoursWorked;
//            decimal fractionalHours = totalHoursWorked - wholeHours;
//            int workedMinutes = (int)(fractionalHours * 60);

//            // Calculate pay
//            decimal wholeHoursPay = wholeHours * hourlyRate;
//            decimal minutePay = workedMinutes * minuteRate;

//            decimal totalPay = wholeHoursPay + minutePay;

//            return Math.Round(totalPay, 2);
//        }
//        private decimal CalculateSSS(decimal grossPay)
//        {
//            // Philippine SSS contribution table (2024 rates - employee share)
//            // This is a simplified version, adjust based on actual SSS table
//            if (grossPay < 3000) return 135m;
//            if (grossPay < 3250) return 157.50m;
//            if (grossPay < 3750) return 180m;
//            if (grossPay < 4250) return 202.50m;
//            if (grossPay < 4750) return 225m;
//            if (grossPay < 5250) return 247.50m;
//            if (grossPay < 5750) return 270m;
//            if (grossPay < 6250) return 292.50m;
//            if (grossPay < 6750) return 315m;
//            if (grossPay < 7250) return 337.50m;
//            if (grossPay < 7750) return 360m;
//            if (grossPay < 8250) return 382.50m;
//            if (grossPay < 8750) return 405m;
//            if (grossPay < 9250) return 427.50m;
//            if (grossPay < 9750) return 450m;
//            if (grossPay < 10250) return 472.50m;
//            if (grossPay < 10750) return 495m;
//            if (grossPay < 11250) return 517.50m;
//            if (grossPay < 11750) return 540m;
//            if (grossPay < 12250) return 562.50m;
//            if (grossPay < 12750) return 585m;
//            if (grossPay < 13250) return 607.50m;
//            if (grossPay < 13750) return 630m;
//            if (grossPay < 14250) return 652.50m;
//            if (grossPay < 14750) return 675m;
//            if (grossPay >= 14750) return 697.50m;

//            return 135m;
//        }
//        private decimal CalculatePhilHealth(decimal grossPay)
//        {
//            // PhilHealth premium rate: 5% of basic salary (2.5% employee share)
//            // Minimum: ₱500/month, Maximum: ₱5,000/month
//            decimal monthlyGross = grossPay * 4; // Approximate monthly from weekly
//            decimal premium = monthlyGross * 0.025m; // 2.5% employee share

//            if (premium < 500) premium = 500;
//            if (premium > 5000) premium = 5000;

//            // Convert back to weekly
//            return Math.Round(premium / 4, 2);
//        }
//        private decimal CalculatePagIbig(decimal grossPay)
//        {
//            // Pag-IBIG contribution: 2% of monthly basic salary
//            // Employee share: 2% (up to ₱100 max per month)
//            decimal monthlyGross = grossPay * 4; // Approximate monthly from weekly
//            decimal contribution = monthlyGross * 0.02m; // 2%

//            if (contribution > 100) contribution = 100; // Monthly cap

//            // Convert back to weekly
//            return Math.Round(contribution / 4, 2);
//        }
//        private string FormatHours(decimal hours)
//        {
//            int wholeHours = (int)hours;
//            int minutes = (int)((hours - wholeHours) * 60);
//            return $"{wholeHours}h {minutes}m";
//        }
//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("Please load payroll data first.", "Generate Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Generate payroll for all employees?\n\n" +
//                "This will change status from Draft to Generated.",
//                "Confirm Generate",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                // Update all Draft statuses to Generated
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    if (row.Cells["Status"].Value?.ToString() == "Draft")
//                    {
//                        row.Cells["Status"].Value = "Generated";
//                    }
//                }

//                UpdateStatus("Status: Payroll generated successfully.");
//                MessageBox.Show("Payroll has been generated successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }
//        private void BtnRelease_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to release.", "Release Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            // Check if there are any Generated payrolls
//            bool hasGenerated = false;
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["Status"].Value?.ToString() == "Generated")
//                {
//                    hasGenerated = true;
//                    break;
//                }
//            }

//            if (!hasGenerated)
//            {
//                MessageBox.Show("No generated payroll to release. Please generate payroll first.",
//                    "Release Payroll", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to release this payroll?\n\n" +
//                "This action will:\n" +
//                "- Mark payroll as Released\n" +
//                "- Lock the records\n" +
//                "- Make payslips official\n\n" +
//                "This cannot be undone.",
//                "Confirm Payroll Release",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning);

//            if (result == DialogResult.Yes)
//            {
//                // Update all Generated statuses to Released
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    if (row.Cells["Status"].Value?.ToString() == "Generated")
//                    {
//                        row.Cells["Status"].Value = "Released";
//                    }
//                }

//                UpdateStatus($"Status: Payroll released on {DateTime.Now:MM/dd/yyyy hh:mm tt}");
//                MessageBox.Show("Payroll has been released successfully!\n\nRecords are now locked.",
//                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }
//        private void DgvPayroll_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            // Get employee details from the row
//            int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//            string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//            // Get dates from date pickers
//            DateTime dateFrom = dtpFrom.Value.Date;
//            DateTime dateTo = dtpTo.Value.Date;

//            // Open modal form
//            PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//            modal.ShowDialog();

//            // Refresh grid after modal closes
//            BtnLoadData_Click(sender, e);
//        }
//        private void BtnViewPast_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Opening payroll history...");

//            try
//            {
//                Form historyForm = new Form
//                {
//                    Text = "Payroll History",
//                    Size = new Size(900, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvHistory = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false
//                };

//                dgvHistory.Columns.Add("Period", "Pay Period");
//                dgvHistory.Columns.Add("Employees", "Employees");
//                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
//                dgvHistory.Columns.Add("Status", "Status");
//                dgvHistory.Columns.Add("DateGenerated", "Date Generated");

//                // Add sample history data
//                dgvHistory.Rows.Add("Dec 22-28, 2025", "15", "₱85,500.00", "Released", "Dec 29, 2025");
//                dgvHistory.Rows.Add("Dec 15-21, 2025", "15", "₱84,200.00", "Released", "Dec 22, 2025");
//                dgvHistory.Rows.Add("Dec 08-14, 2025", "14", "₱78,900.00", "Released", "Dec 15, 2025");

//                historyForm.Controls.Add(dgvHistory);
//                historyForm.ShowDialog();

//                UpdateStatus("Status: Ready.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error opening history.");
//            }
//        }
//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to print.", "Print",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            MessageBox.Show("Print functionality will include:\n\n" +
//                "- Payslip generation for each employee\n" +
//                "- Summary report\n" +
//                "- Print preview\n\n" +
//                "This feature will be implemented next.",
//                "Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);

//            UpdateStatus("Status: Print preview closed.");
//        }
//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to export.", "Export",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            SaveFileDialog saveDialog = new SaveFileDialog
//            {
//                Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
//                Title = "Export Payroll Data",
//                FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
//            };

//            if (saveDialog.ShowDialog() == DialogResult.OK)
//            {
//                MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
//                    "Export functionality will be fully implemented in the next update.",
//                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
//            }
//        }
//        private void TxtSearch_TextChanged(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtSearch.Text))
//            {
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    row.Visible = true;
//                }
//                return;
//            }

//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["FullName"].Value == null) continue;

//                row.Visible = row.Cells["FullName"].Value
//                    .ToString()
//                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
//            }
//        }
//        private void UpdateStatus(string message)
//        {
//            if (lblStatus != null)
//                lblStatus.Text = message;
//        }
//        private class PayrollItem
//        {
//            public int EmployeeID { get; set; }
//            public string FullName { get; set; }
//            public string PayrollPeriod { get; set; }
//            public decimal TotalHoursWorked { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal TotalDeductions { get; set; }
//            public decimal NetPay { get; set; }
//            public string Status { get; set; }
//        }
//    }
//}

//working code before polished the draft and release button, and the close button
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Payroll : UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;MultipleActiveResultSets=True;";

//        private const decimal MISSING_TIMELOG_PENALTY = 50m;

//        public Payroll()
//        {
//            InitializeComponent();
//            InitializeGrid();
//            HookEvents();
//            UpdateStatus("Status: Waiting...");
//        }

//        private void InitializeGrid()
//        {
//            if (dgvPayroll == null) return;

//            dgvPayroll.Columns.Clear();

//            dgvPayroll.Columns.Add("EmpID", "Emp ID");
//            dgvPayroll.Columns.Add("FullName", "Full Name");
//            dgvPayroll.Columns.Add("PayrollPeriod", "Payroll Period");
//            dgvPayroll.Columns.Add("TotalHoursWorked", "Total Hours Worked");
//            dgvPayroll.Columns.Add("GrossPay", "Gross Pay");
//            dgvPayroll.Columns.Add("TotalDeductions", "Total Deductions");
//            dgvPayroll.Columns.Add("NetPay", "Net Pay");
//            dgvPayroll.Columns.Add("Status", "Status");

//            DataGridViewButtonColumn btnView = new DataGridViewButtonColumn();
//            btnView.Name = "Action";
//            btnView.HeaderText = "Action";
//            btnView.Text = "View";
//            btnView.UseColumnTextForButtonValue = true;
//            dgvPayroll.Columns.Add(btnView);

//            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvPayroll.ReadOnly = false;
//            dgvPayroll.Columns["EmpID"].ReadOnly = true;
//            dgvPayroll.Columns["FullName"].ReadOnly = true;
//            dgvPayroll.Columns["PayrollPeriod"].ReadOnly = true;
//            dgvPayroll.Columns["TotalHoursWorked"].ReadOnly = true;
//            dgvPayroll.Columns["GrossPay"].ReadOnly = true;
//            dgvPayroll.Columns["TotalDeductions"].ReadOnly = true;
//            dgvPayroll.Columns["NetPay"].ReadOnly = true;
//            dgvPayroll.Columns["Status"].ReadOnly = true;
//            dgvPayroll.Columns["Action"].ReadOnly = true;

//            dgvPayroll.AllowUserToAddRows = false;
//            dgvPayroll.MultiSelect = false;
//            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

//            dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//            dgvPayroll.CellFormatting += DgvPayroll_CellFormatting;
//        }

//        private void DgvPayroll_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
//        {
//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
//            {
//                string status = e.Value.ToString();
//                DataGridViewCell cell = dgvPayroll.Rows[e.RowIndex].Cells[e.ColumnIndex];

//                switch (status.ToLower())
//                {
//                    case "draft":
//                        cell.Style.BackColor = Color.FromArgb(255, 243, 205);
//                        cell.Style.ForeColor = Color.FromArgb(133, 100, 4);
//                        break;
//                    case "generated":
//                        cell.Style.BackColor = Color.FromArgb(219, 234, 254);
//                        cell.Style.ForeColor = Color.FromArgb(30, 64, 175);
//                        break;
//                    case "released":
//                        cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                        cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        break;
//                }
//            }
//        }

//        private void DgvPayroll_CellContentClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Action")
//            {
//                int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//                string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//                DateTime dateFrom = dtpFrom.Value.Date;
//                DateTime dateTo = dtpTo.Value.Date;

//                PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//                modal.ShowDialog();

//                BtnLoadData_Click(sender, e);
//            }
//        }

//        private void HookEvents()
//        {
//            if (btnLoadData != null)
//                btnLoadData.Click += BtnLoadData_Click;

//            if (btnGenerate != null)
//                btnGenerate.Click += BtnGenerate_Click;

//            if (btnViewPast != null)
//                btnViewPast.Click += BtnViewPast_Click;

//            if (btnPrint != null)
//                btnPrint.Click += BtnPrint_Click;

//            if (btnExport != null)
//                btnExport.Click += BtnExport_Click;

//            if (btnRelease != null)
//                btnRelease.Click += BtnRelease_Click;

//            if (txtSearch != null)
//                txtSearch.TextChanged += TxtSearch_TextChanged;

//            if (dgvPayroll != null)
//            {
//                dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//                dgvPayroll.CellDoubleClick += DgvPayroll_CellDoubleClick;
//            }
//        }

//        private void BtnLoadData_Click(object sender, EventArgs e)
//        {
//            if (dtpFrom == null || dtpTo == null)
//            {
//                MessageBox.Show("Date pickers not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }

//            DateTime startDate = dtpFrom.Value.Date;
//            DateTime endDate = dtpTo.Value.Date;

//            TimeSpan span = endDate - startDate;
//            if (span.Days != 6)
//            {
//                MessageBox.Show("Payroll period must be exactly 7 days (from-to date range).",
//                    "Invalid Period", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            UpdateStatus("Status: Loading payroll data...");

//            try
//            {
//                var payrollData = LoadPayrollData(startDate, endDate);

//                dgvPayroll.Rows.Clear();
//                decimal totalPayout = 0;
//                int employeeCount = 0;

//                foreach (var p in payrollData)
//                {
//                    dgvPayroll.Rows.Add(
//                        p.EmployeeID,
//                        p.FullName,
//                        p.PayrollPeriod,
//                        FormatHours(p.TotalHoursWorked),
//                        $"₱{p.GrossPay:N2}",
//                        $"₱{p.TotalDeductions:N2}",
//                        $"₱{p.NetPay:N2}",
//                        p.Status
//                    );

//                    totalPayout += p.NetPay;
//                    employeeCount++;
//                }

//                if (lblTotal != null)
//                    lblTotal.Text = $"Total Employees: {employeeCount} | Total Payout: ₱{totalPayout:N2}";

//                UpdateStatus($"Status: Loaded {employeeCount} employee records for {startDate:MM/dd/yyyy} - {endDate:MM/dd/yyyy}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error loading data.");
//            }
//        }

//        private List<PayrollItem> LoadPayrollData(DateTime startDate, DateTime endDate)
//        {
//            var payrollItems = new List<PayrollItem>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    e.EmployeeID,
//                    e.FullName,
//                    jr.DailyRate,
//                    ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHoursWorked,
//                    ISNULL(SUM(CASE WHEN a.IsLate = 1 THEN 1 ELSE 0 END), 0) AS TotalLateDays,
//                    ISNULL(SUM(CASE WHEN a.IsUndertime = 1 THEN 1 ELSE 0 END), 0) AS TotalUndertimeDays,
//                    ISNULL(SUM(ISNULL(a.MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs,
//                    p.PayrollStatus
//                FROM Employees e
//                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                    AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
//                LEFT JOIN Payroll p ON e.EmployeeID = p.EmployeeID
//                    AND p.PayPeriodStart = @StartDate 
//                    AND p.PayPeriodEnd = @EndDate
//                WHERE e.EmploymentStatus = 'Active'
//                GROUP BY e.EmployeeID, e.FullName, jr.DailyRate, p.PayrollStatus
//                ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                int empId = Convert.ToInt32(reader["EmployeeID"]);
//                                string fullName = reader["FullName"].ToString();
//                                decimal dailyRate = reader["DailyRate"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["DailyRate"])
//                                    : 500m;
//                                decimal totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["TotalHoursWorked"])
//                                    : 0m;
//                                int totalLateDays = Convert.ToInt32(reader["TotalLateDays"]);
//                                int totalUndertimeDays = Convert.ToInt32(reader["TotalUndertimeDays"]);
//                                int totalMissingTimeLogs = Convert.ToInt32(reader["TotalMissingTimeLogs"]);

//                                // Get status from database, default to "Draft" if null
//                                string status = reader["PayrollStatus"] != DBNull.Value
//                                    ? reader["PayrollStatus"].ToString()
//                                    : "Draft";

//                                // Calculate weekly gross pay
//                                decimal weeklyGrossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

//                                // Calculate monthly salary for statutory calculations (26 working days)
//                                decimal monthlySalary = dailyRate * 26m;

//                                // Determine which week of the month (1-4)
//                                int weekNumber = DetermineWeekOfMonth(startDate, endDate);
//                                bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

//                                // Calculate monthly contributions
//                                decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
//                                decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//                                decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

//                                // Divide into weekly with centavo adjustment
//                                decimal weeklySss = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek);
//                                decimal weeklyPhilHealth = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek);
//                                decimal weeklyPagIbig = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek);

//                                // Calculate missing time log penalty
//                                decimal missingTimeLogDeduction = totalMissingTimeLogs * MISSING_TIMELOG_PENALTY;

//                                // Total deductions
//                                decimal totalDeductions = weeklySss + weeklyPhilHealth + weeklyPagIbig + missingTimeLogDeduction;

//                                // Net pay
//                                decimal netPay = weeklyGrossPay - totalDeductions;

//                                string payrollPeriod = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";

//                                payrollItems.Add(new PayrollItem
//                                {
//                                    EmployeeID = empId,
//                                    FullName = fullName,
//                                    PayrollPeriod = payrollPeriod,
//                                    TotalHoursWorked = totalHoursWorked,
//                                    GrossPay = weeklyGrossPay,
//                                    SSSDeduction = weeklySss,
//                                    PhilHealthDeduction = weeklyPhilHealth,
//                                    PagIbigDeduction = weeklyPagIbig,
//                                    MissingTimeLogDeduction = missingTimeLogDeduction,
//                                    TotalDeductions = totalDeductions,
//                                    NetPay = netPay,
//                                    Status = status, // Use status from database
//                                    TotalLateDays = totalLateDays,
//                                    TotalUndertimeDays = totalUndertimeDays,
//                                    TotalMissingTimeLogs = totalMissingTimeLogs
//                                });
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Database error: {ex.Message}");
//            }

//            return payrollItems;
//        }

//        private decimal CalculateGrossPay(decimal totalHoursWorked, decimal dailyRate)
//        {
//            const int hoursPerDay = 8;

//            decimal hourlyRate = dailyRate / hoursPerDay;
//            decimal minuteRate = hourlyRate / 60;

//            int wholeHours = (int)totalHoursWorked;
//            decimal fractionalHours = totalHoursWorked - wholeHours;
//            int workedMinutes = (int)(fractionalHours * 60);

//            decimal wholeHoursPay = wholeHours * hourlyRate;
//            decimal minutePay = workedMinutes * minuteRate;

//            decimal totalPay = wholeHoursPay + minutePay;

//            return Math.Round(totalPay, 2);
//        }

//        /// <summary>
//        /// Calculate monthly SSS employee share (5% of MSC) based on 2025 contribution table
//        /// </summary>
//        private decimal CalculateMonthlySSSEmployeeShare(decimal monthlySalary)
//        {
//            // SSS 2025 Contribution Table - Simplified brackets
//            // Employee pays 5% of MSC
//            decimal msc = 0;

//            if (monthlySalary < 4250m) msc = 4000m;
//            else if (monthlySalary < 4750m) msc = 4500m;
//            else if (monthlySalary < 5250m) msc = 5000m;
//            else if (monthlySalary < 5750m) msc = 5500m;
//            else if (monthlySalary < 6250m) msc = 6000m;
//            else if (monthlySalary < 6750m) msc = 6500m;
//            else if (monthlySalary < 7250m) msc = 7000m;
//            else if (monthlySalary < 7750m) msc = 7500m;
//            else if (monthlySalary < 8250m) msc = 8000m;
//            else if (monthlySalary < 8750m) msc = 8500m;
//            else if (monthlySalary < 9250m) msc = 9000m;
//            else if (monthlySalary < 9750m) msc = 9500m;
//            else if (monthlySalary < 10250m) msc = 10000m;
//            else if (monthlySalary < 10750m) msc = 10500m;
//            else if (monthlySalary < 11250m) msc = 11000m;
//            else if (monthlySalary < 11750m) msc = 11500m;
//            else if (monthlySalary < 12250m) msc = 12000m;
//            else if (monthlySalary < 12750m) msc = 12500m;
//            else if (monthlySalary < 13250m) msc = 13000m;
//            else if (monthlySalary < 13750m) msc = 13500m;
//            else if (monthlySalary < 14250m) msc = 14000m;
//            else if (monthlySalary < 14750m) msc = 14500m;
//            else if (monthlySalary < 15250m) msc = 15000m;
//            else if (monthlySalary < 15750m) msc = 15500m;
//            else if (monthlySalary < 16250m) msc = 16000m;
//            else if (monthlySalary < 16750m) msc = 16500m;
//            else if (monthlySalary < 17250m) msc = 17000m;
//            else if (monthlySalary < 17750m) msc = 17500m;
//            else if (monthlySalary < 18250m) msc = 18000m;
//            else if (monthlySalary < 18750m) msc = 18500m;
//            else if (monthlySalary < 19250m) msc = 19000m;
//            else if (monthlySalary < 19750m) msc = 19500m;
//            else if (monthlySalary < 20250m) msc = 20000m;
//            else if (monthlySalary < 20750m) msc = 20500m;
//            else if (monthlySalary < 21250m) msc = 21000m;
//            else if (monthlySalary < 21750m) msc = 21500m;
//            else if (monthlySalary < 22250m) msc = 22000m;
//            else if (monthlySalary < 22750m) msc = 22500m;
//            else if (monthlySalary < 23250m) msc = 23000m;
//            else if (monthlySalary < 23750m) msc = 23500m;
//            else if (monthlySalary < 24250m) msc = 24000m;
//            else if (monthlySalary < 24750m) msc = 24500m;
//            else if (monthlySalary < 25250m) msc = 25000m;
//            else if (monthlySalary < 25750m) msc = 25500m;
//            else if (monthlySalary < 26250m) msc = 26000m;
//            else if (monthlySalary < 26750m) msc = 26500m;
//            else if (monthlySalary < 27250m) msc = 27000m;
//            else if (monthlySalary < 27750m) msc = 27500m;
//            else if (monthlySalary < 28250m) msc = 28000m;
//            else if (monthlySalary < 28750m) msc = 28500m;
//            else if (monthlySalary < 29250m) msc = 29000m;
//            else if (monthlySalary >= 29750m) msc = 30000m;
//            else msc = 29500m;

//            // Employee share is 5% of MSC
//            return Math.Round(msc * 0.05m, 2);
//        }

//        /// <summary>
//        /// Calculate monthly PhilHealth employee share (2.5% with floor and ceiling)
//        /// </summary>
//        private decimal CalculateMonthlyPhilHealthEmployeeShare(decimal monthlySalary)
//        {
//            // PhilHealth 2025: 5% total (2.5% employee + 2.5% employer)
//            // Floor: ₱10,000, Ceiling: ₱100,000
//            decimal baseSalary = monthlySalary;

//            if (baseSalary < 10000m)
//                baseSalary = 10000m;
//            else if (baseSalary > 100000m)
//                baseSalary = 100000m;

//            // Employee share is 2.5%
//            return Math.Round(baseSalary * 0.025m, 2);
//        }

//        /// <summary>
//        /// Calculate monthly Pag-IBIG employee share (2% with ₱10,000 cap)
//        /// </summary>
//        private decimal CalculateMonthlyPagIbigEmployeeShare(decimal monthlySalary)
//        {
//            // Pag-IBIG 2025: 2% employee + 2% employer
//            // Salary base capped at ₱10,000
//            decimal baseSalary = monthlySalary;

//            if (baseSalary > 10000m)
//                baseSalary = 10000m;

//            // Employee share is 2%
//            return Math.Round(baseSalary * 0.02m, 2);
//        }
//        private decimal DivideIntoWeeks(decimal monthlyAmount, int weekNumber, bool isFinalWeek)
//        {
//            if (isFinalWeek)
//            {
//                // For the final week, calculate the remainder
//                decimal regularWeeklyAmount = Math.Floor((monthlyAmount / 4m) * 100) / 100; // Round down to 2 decimals
//                decimal threeWeeksTotal = regularWeeklyAmount * 3m;
//                decimal finalWeekAmount = monthlyAmount - threeWeeksTotal;

//                return Math.Round(finalWeekAmount, 2);
//            }
//            else
//            {
//                // For weeks 1-3, use the regular division (rounded down)
//                return Math.Floor((monthlyAmount / 4m) * 100) / 100;
//            }
//        }
//        private string FormatHours(decimal hours)
//        {
//            int wholeHours = (int)hours;
//            int minutes = (int)((hours - wholeHours) * 60);
//            return $"{wholeHours}h {minutes}m";
//        }
//        private int DetermineWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            // Use the start date to determine the week number
//            int dayOfMonth = startDate.Day;

//            if (dayOfMonth <= 7)
//                return 1;
//            else if (dayOfMonth <= 14)
//                return 2;
//            else if (dayOfMonth <= 21)
//                return 3;
//            else
//                return 4;
//        }
//        private bool IsFinalWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            // Get the last day of the month
//            int lastDayOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);
//            DateTime lastDate = new DateTime(endDate.Year, endDate.Month, lastDayOfMonth);

//            // Check if the payroll period includes the last day of the month
//            return endDate >= lastDate;
//        }
//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("Please load payroll data first.", "Generate Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Generate payroll for all employees?\n\n" +
//                "This will:\n" +
//                "- Save payroll records to database\n" +
//                "- Change status from Draft to Generated\n" +
//                "- Lock most editing capabilities",
//                "Confirm Generate",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        conn.Open();

//                        foreach (DataGridViewRow row in dgvPayroll.Rows)
//                        {
//                            if (row.Cells["Status"].Value?.ToString() == "Draft")
//                            {
//                                int empId = Convert.ToInt32(row.Cells["EmpID"].Value);

//                                // Check if record exists
//                                string checkQuery = @"SELECT PayrollID FROM Payroll 
//                                            WHERE EmployeeID = @EmployeeID 
//                                            AND PayPeriodStart = @StartDate 
//                                            AND PayPeriodEnd = @EndDate";

//                                int? payrollId = null;
//                                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
//                                {
//                                    checkCmd.Parameters.AddWithValue("@EmployeeID", empId);
//                                    checkCmd.Parameters.AddWithValue("@StartDate", dtpFrom.Value.Date);
//                                    checkCmd.Parameters.AddWithValue("@EndDate", dtpTo.Value.Date);

//                                    object result2 = checkCmd.ExecuteScalar();
//                                    if (result2 != null)
//                                        payrollId = Convert.ToInt32(result2);
//                                }

//                                if (payrollId.HasValue)
//                                {
//                                    // Update status
//                                    string updateQuery = @"UPDATE Payroll SET PayrollStatus = 'Generated' 
//                                                 WHERE PayrollID = @PayrollID";
//                                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
//                                    {
//                                        cmd.Parameters.AddWithValue("@PayrollID", payrollId.Value);
//                                        cmd.ExecuteNonQuery();
//                                    }
//                                }
//                                else
//                                {
//                                    // Create new record with Generated status
//                                    // This assumes you've already saved during the detail view
//                                    // You may want to create records here if they don't exist
//                                }

//                                row.Cells["Status"].Value = "Generated";
//                            }
//                        }
//                    }

//                    UpdateStatus("Status: Payroll generated successfully.");
//                    MessageBox.Show("Payroll has been generated successfully!", "Success",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error generating payroll: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }
//        private void BtnRelease_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to release.", "Release Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            bool hasGenerated = false;
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["Status"].Value?.ToString() == "Generated")
//                {
//                    hasGenerated = true;
//                    break;
//                }
//            }

//            if (!hasGenerated)
//            {
//                MessageBox.Show("No generated payroll to release. Please generate payroll first.",
//                    "Release Payroll", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to release this payroll?\n\n" +
//                "This action will:\n" +
//                "- Mark payroll as Released\n" +
//                "- Lock ALL editing capabilities\n" +
//                "- Make payslips official\n" +
//                "- Set the paid date\n\n" +
//                "This cannot be undone.",
//                "Confirm Payroll Release",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        conn.Open();

//                        foreach (DataGridViewRow row in dgvPayroll.Rows)
//                        {
//                            if (row.Cells["Status"].Value?.ToString() == "Generated")
//                            {
//                                int empId = Convert.ToInt32(row.Cells["EmpID"].Value);

//                                string updateQuery = @"UPDATE Payroll SET 
//                                             PayrollStatus = 'Released',
//                                             PaidDate = @PaidDate
//                                             WHERE EmployeeID = @EmployeeID 
//                                             AND PayPeriodStart = @StartDate 
//                                             AND PayPeriodEnd = @EndDate
//                                             AND PayrollStatus = 'Generated'";

//                                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
//                                {
//                                    cmd.Parameters.AddWithValue("@PaidDate", DateTime.Now);
//                                    cmd.Parameters.AddWithValue("@EmployeeID", empId);
//                                    cmd.Parameters.AddWithValue("@StartDate", dtpFrom.Value.Date);
//                                    cmd.Parameters.AddWithValue("@EndDate", dtpTo.Value.Date);
//                                    cmd.ExecuteNonQuery();
//                                }

//                                row.Cells["Status"].Value = "Released";
//                            }
//                        }
//                    }

//                    UpdateStatus($"Status: Payroll released on {DateTime.Now:MM/dd/yyyy hh:mm tt}");
//                    MessageBox.Show("Payroll has been released successfully!\n\nRecords are now locked and visible in Payroll History.",
//                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error releasing payroll: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }
//        private void DgvPayroll_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//            string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//            DateTime dateFrom = dtpFrom.Value.Date;
//            DateTime dateTo = dtpTo.Value.Date;

//            PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//            modal.ShowDialog();

//            BtnLoadData_Click(sender, e);
//        }
//        private void BtnViewPast_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Opening payroll history...");

//            try
//            {
//                Form historyForm = new Form
//                {
//                    Text = "Payroll History",
//                    Size = new Size(1000, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvHistory = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false,
//                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
//                };

//                dgvHistory.Columns.Add("PayPeriodStart", "Period Start");
//                dgvHistory.Columns.Add("PayPeriodEnd", "Period End");
//                dgvHistory.Columns.Add("Employees", "Employees");
//                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
//                dgvHistory.Columns.Add("Status", "Status");
//                dgvHistory.Columns.Add("GeneratedDate", "Date Generated");

//                DataGridViewButtonColumn btnViewDetails = new DataGridViewButtonColumn
//                {
//                    Name = "ViewDetails",
//                    HeaderText = "Action",
//                    Text = "View Details",
//                    UseColumnTextForButtonValue = true,
//                    Width = 100
//                };
//                dgvHistory.Columns.Add(btnViewDetails);

//                // Load actual payroll history from database
//                LoadPayrollHistory(dgvHistory);

//                // Handle cell click for viewing details
//                dgvHistory.CellContentClick += (s, args) =>
//                {
//                    if (args.RowIndex < 0) return;

//                    if (dgvHistory.Columns[args.ColumnIndex].Name == "ViewDetails")
//                    {
//                        DateTime periodStart = Convert.ToDateTime(dgvHistory.Rows[args.RowIndex].Cells["PayPeriodStart"].Value);
//                        DateTime periodEnd = Convert.ToDateTime(dgvHistory.Rows[args.RowIndex].Cells["PayPeriodEnd"].Value);

//                        // Show detailed list of employees for this period
//                        ShowPayrollPeriodDetails(periodStart, periodEnd);
//                    }
//                };

//                // Apply cell formatting for status
//                dgvHistory.CellFormatting += (s, args) =>
//                {
//                    if (dgvHistory.Columns[args.ColumnIndex].Name == "Status" && args.Value != null)
//                    {
//                        string status = args.Value.ToString();
//                        DataGridViewCell cell = dgvHistory.Rows[args.RowIndex].Cells[args.ColumnIndex];

//                        if (status.ToLower() == "released")
//                        {
//                            cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                            cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        }
//                    }
//                };

//                historyForm.Controls.Add(dgvHistory);
//                historyForm.ShowDialog();

//                UpdateStatus("Status: Ready.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error opening history.");
//            }
//        }
//        private void LoadPayrollHistory(DataGridView dgv)
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    // Query to get distinct payroll periods with released status
//                    string query = @"
//                SELECT 
//                    PayPeriodStart,
//                    PayPeriodEnd,
//                    COUNT(DISTINCT EmployeeID) AS EmployeeCount,
//                    SUM(NetPay) AS TotalPayout,
//                    PayrollStatus,
//                    MAX(GeneratedDate) AS GeneratedDate
//                FROM Payroll
//                WHERE PayrollStatus = 'Released'
//                GROUP BY PayPeriodStart, PayPeriodEnd, PayrollStatus
//                ORDER BY PayPeriodStart DESC";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                DateTime periodStart = Convert.ToDateTime(reader["PayPeriodStart"]);
//                                DateTime periodEnd = Convert.ToDateTime(reader["PayPeriodEnd"]);
//                                int employeeCount = Convert.ToInt32(reader["EmployeeCount"]);
//                                decimal totalPayout = Convert.ToDecimal(reader["TotalPayout"]);
//                                string status = reader["PayrollStatus"].ToString();
//                                DateTime generatedDate = reader["GeneratedDate"] != DBNull.Value
//                                    ? Convert.ToDateTime(reader["GeneratedDate"])
//                                    : DateTime.Now;

//                                dgv.Rows.Add(
//                                    periodStart.ToString("yyyy-MM-dd"),
//                                    periodEnd.ToString("yyyy-MM-dd"),
//                                    employeeCount,
//                                    $"₱{totalPayout:N2}",
//                                    status,
//                                    generatedDate.ToString("MMM dd, yyyy hh:mm tt")
//                                );
//                            }
//                        }
//                    }

//                    if (dgv.Rows.Count == 0)
//                    {
//                        MessageBox.Show("No released payroll history found.", "Payroll History",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading payroll history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }
//        private void ShowPayrollPeriodDetails(DateTime periodStart, DateTime periodEnd)
//        {
//            try
//            {
//                Form detailsForm = new Form
//                {
//                    Text = $"Payroll Details - {periodStart:MMM dd} to {periodEnd:MMM dd, yyyy}",
//                    Size = new Size(1000, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvDetails = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false,
//                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
//                };

//                dgvDetails.Columns.Add("EmployeeID", "Emp ID");
//                dgvDetails.Columns.Add("FullName", "Full Name");
//                dgvDetails.Columns.Add("GrossPay", "Gross Pay");
//                dgvDetails.Columns.Add("TotalDeductions", "Deductions");
//                dgvDetails.Columns.Add("NetPay", "Net Pay");
//                dgvDetails.Columns.Add("Status", "Status");

//                DataGridViewButtonColumn btnView = new DataGridViewButtonColumn
//                {
//                    Name = "ViewPayslip",
//                    HeaderText = "Action",
//                    Text = "View",
//                    UseColumnTextForButtonValue = true,
//                    Width = 80
//                };
//                dgvDetails.Columns.Add(btnView);

//                // Load payroll details for this period
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    p.EmployeeID,
//                    e.FullName,
//                    p.GrossPay,
//                    p.TotalDeductions,
//                    p.NetPay,
//                    p.PayrollStatus
//                FROM Payroll p
//                INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
//                WHERE p.PayPeriodStart = @PeriodStart 
//                AND p.PayPeriodEnd = @PeriodEnd
//                ORDER BY e.FullName";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@PeriodStart", periodStart);
//                        cmd.Parameters.AddWithValue("@PeriodEnd", periodEnd);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                dgvDetails.Rows.Add(
//                                    reader["EmployeeID"],
//                                    reader["FullName"],
//                                    $"₱{Convert.ToDecimal(reader["GrossPay"]):N2}",
//                                    $"₱{Convert.ToDecimal(reader["TotalDeductions"]):N2}",
//                                    $"₱{Convert.ToDecimal(reader["NetPay"]):N2}",
//                                    reader["PayrollStatus"]
//                                );
//                            }
//                        }
//                    }
//                }

//                // Handle view payslip click
//                dgvDetails.CellContentClick += (s, args) =>
//                {
//                    if (args.RowIndex < 0) return;

//                    if (dgvDetails.Columns[args.ColumnIndex].Name == "ViewPayslip")
//                    {
//                        int empId = Convert.ToInt32(dgvDetails.Rows[args.RowIndex].Cells["EmployeeID"].Value);
//                        string status = dgvDetails.Rows[args.RowIndex].Cells["Status"].Value?.ToString();

//                        PayrollDetailsModal modal = new PayrollDetailsModal(empId, periodStart, periodEnd, status);
//                        modal.ShowDialog();
//                    }
//                };

//                // Style status cells
//                dgvDetails.CellFormatting += (s, args) =>
//                {
//                    if (dgvDetails.Columns[args.ColumnIndex].Name == "Status" && args.Value != null)
//                    {
//                        string status = args.Value.ToString();
//                        DataGridViewCell cell = dgvDetails.Rows[args.RowIndex].Cells[args.ColumnIndex];

//                        if (status.ToLower() == "released")
//                        {
//                            cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                            cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        }
//                    }
//                };

//                detailsForm.Controls.Add(dgvDetails);
//                detailsForm.ShowDialog();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error showing period details: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }
//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to print.", "Print",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            MessageBox.Show("Print functionality will include:\n\n" +
//                "- Payslip generation for each employee\n" +
//                "- Summary report\n" +
//                "- Print preview\n\n" +
//                "This feature will be implemented next.",
//                "Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);

//            UpdateStatus("Status: Print preview closed.");
//        }
//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to export.", "Export",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            SaveFileDialog saveDialog = new SaveFileDialog
//            {
//                Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
//                Title = "Export Payroll Data",
//                FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
//            };

//            if (saveDialog.ShowDialog() == DialogResult.OK)
//            {
//                MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
//                    "Export functionality will be fully implemented in the next update.",
//                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
//            }
//        }
//        private void TxtSearch_TextChanged(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtSearch.Text))
//            {
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    row.Visible = true;
//                }
//                return;
//            }

//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["FullName"].Value == null) continue;

//                row.Visible = row.Cells["FullName"].Value
//                    .ToString()
//                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
//            }
//        }
//        private void UpdateStatus(string message)
//        {
//            if (lblStatus != null)
//                lblStatus.Text = message;
//        }
//        private class PayrollItem
//        {
//            public int EmployeeID { get; set; }
//            public string FullName { get; set; }
//            public string PayrollPeriod { get; set; }
//            public decimal TotalHoursWorked { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal SSSDeduction { get; set; }
//            public decimal PhilHealthDeduction { get; set; }
//            public decimal PagIbigDeduction { get; set; }
//            public decimal MissingTimeLogDeduction { get; set; }
//            public decimal TotalDeductions { get; set; }
//            public decimal NetPay { get; set; }
//            public string Status { get; set; }
//            public int TotalLateDays { get; set; }
//            public int TotalUndertimeDays { get; set; }
//            public int TotalMissingTimeLogs { get; set; }
//        }
//    }
//}



//working pero kulang ng print payslips


//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Payroll : UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;MultipleActiveResultSets=True;";

//        private const decimal MISSING_TIMELOG_PENALTY = 50m;

//        public Payroll()
//        {
//            InitializeComponent();
//            InitializeGrid();
//            HookEvents();
//            UpdateStatus("Status: Waiting...");
//        }

//        private void InitializeGrid()
//        {
//            if (dgvPayroll == null) return;

//            dgvPayroll.Columns.Clear();

//            dgvPayroll.Columns.Add("EmpID", "Emp ID");
//            dgvPayroll.Columns.Add("FullName", "Full Name");
//            dgvPayroll.Columns.Add("PayrollPeriod", "Payroll Period");
//            dgvPayroll.Columns.Add("TotalHoursWorked", "Total Hours Worked");
//            dgvPayroll.Columns.Add("GrossPay", "Gross Pay");
//            dgvPayroll.Columns.Add("TotalDeductions", "Total Deductions");
//            dgvPayroll.Columns.Add("NetPay", "Net Pay");
//            dgvPayroll.Columns.Add("Status", "Status");

//            DataGridViewButtonColumn btnView = new DataGridViewButtonColumn();
//            btnView.Name = "Action";
//            btnView.HeaderText = "Action";
//            btnView.Text = "View";
//            btnView.UseColumnTextForButtonValue = true;
//            dgvPayroll.Columns.Add(btnView);

//            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvPayroll.ReadOnly = false;
//            dgvPayroll.Columns["EmpID"].ReadOnly = true;
//            dgvPayroll.Columns["FullName"].ReadOnly = true;
//            dgvPayroll.Columns["PayrollPeriod"].ReadOnly = true;
//            dgvPayroll.Columns["TotalHoursWorked"].ReadOnly = true;
//            dgvPayroll.Columns["GrossPay"].ReadOnly = true;
//            dgvPayroll.Columns["TotalDeductions"].ReadOnly = true;
//            dgvPayroll.Columns["NetPay"].ReadOnly = true;
//            dgvPayroll.Columns["Status"].ReadOnly = true;
//            dgvPayroll.Columns["Action"].ReadOnly = true;

//            dgvPayroll.AllowUserToAddRows = false;
//            dgvPayroll.MultiSelect = false;
//            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

//            // Only hook CellFormatting here, CellContentClick will be hooked in HookEvents()
//            dgvPayroll.CellFormatting += DgvPayroll_CellFormatting;
//        }

//        private void DgvPayroll_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
//        {
//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
//            {
//                string status = e.Value.ToString();
//                DataGridViewCell cell = dgvPayroll.Rows[e.RowIndex].Cells[e.ColumnIndex];

//                switch (status.ToLower())
//                {
//                    case "draft":
//                        cell.Style.BackColor = Color.FromArgb(255, 243, 205);
//                        cell.Style.ForeColor = Color.FromArgb(133, 100, 4);
//                        break;
//                    case "generated":
//                        cell.Style.BackColor = Color.FromArgb(219, 234, 254);
//                        cell.Style.ForeColor = Color.FromArgb(30, 64, 175);
//                        break;
//                    case "released":
//                        cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                        cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        break;
//                }
//            }
//        }

//        private void DgvPayroll_CellContentClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Action")
//            {
//                int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//                string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//                DateTime dateFrom = dtpFrom.Value.Date;
//                DateTime dateTo = dtpTo.Value.Date;

//                PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//                if (modal.ShowDialog() == DialogResult.OK)
//                {
//                    BtnLoadData_Click(sender, e);
//                }
//            }
//        }

//        private void HookEvents()
//        {
//            if (btnLoadData != null)
//                btnLoadData.Click += BtnLoadData_Click;

//            if (btnGenerate != null)
//                btnGenerate.Click += BtnGenerate_Click;

//            if (btnViewPast != null)
//                btnViewPast.Click += BtnViewPast_Click;

//            if (btnPrint != null)
//                btnPrint.Click += BtnPrint_Click;

//            if (btnExport != null)
//                btnExport.Click += BtnExport_Click;

//            if (btnRelease != null)
//                btnRelease.Click += BtnRelease_Click;

//            if (txtSearch != null)
//                txtSearch.TextChanged += TxtSearch_TextChanged;

//            if (dgvPayroll != null)
//            {
//                dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//                dgvPayroll.CellDoubleClick += DgvPayroll_CellDoubleClick;
//            }
//        }

//        private void BtnLoadData_Click(object sender, EventArgs e)
//        {
//            if (dtpFrom == null || dtpTo == null)
//            {
//                MessageBox.Show("Date pickers not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }

//            DateTime startDate = dtpFrom.Value.Date;
//            DateTime endDate = dtpTo.Value.Date;

//            TimeSpan span = endDate - startDate;
//            if (span.Days != 6)
//            {
//                MessageBox.Show("Payroll period must be exactly 7 days (from-to date range).",
//                    "Invalid Period", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            UpdateStatus("Status: Loading payroll data...");

//            try
//            {
//                var payrollData = LoadPayrollData(startDate, endDate);

//                dgvPayroll.Rows.Clear();
//                decimal totalPayout = 0;
//                int employeeCount = 0;

//                foreach (var p in payrollData)
//                {
//                    dgvPayroll.Rows.Add(
//                        p.EmployeeID,
//                        p.FullName,
//                        p.PayrollPeriod,
//                        FormatHours(p.TotalHoursWorked),
//                        $"₱{p.GrossPay:N2}",
//                        $"₱{p.TotalDeductions:N2}",
//                        $"₱{p.NetPay:N2}",
//                        p.Status
//                    );

//                    totalPayout += p.NetPay;
//                    employeeCount++;
//                }

//                if (lblTotal != null)
//                    lblTotal.Text = $"Total Employees: {employeeCount} | Total Payout: ₱{totalPayout:N2}";

//                UpdateStatus($"Status: Loaded {employeeCount} employee records for {startDate:MM/dd/yyyy} - {endDate:MM/dd/yyyy}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error loading data.");
//            }
//        }

//        private List<PayrollItem> LoadPayrollData(DateTime startDate, DateTime endDate)
//        {
//            var payrollItems = new List<PayrollItem>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    e.EmployeeID,
//                    e.FullName,
//                    jr.DailyRate,
//                    ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHoursWorked,
//                    ISNULL(SUM(CASE WHEN a.IsLate = 1 THEN 1 ELSE 0 END), 0) AS TotalLateDays,
//                    ISNULL(SUM(CASE WHEN a.IsUndertime = 1 THEN 1 ELSE 0 END), 0) AS TotalUndertimeDays,
//                    ISNULL(SUM(ISNULL(a.MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs,
//                    p.PayrollStatus
//                FROM Employees e
//                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                    AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
//                LEFT JOIN Payroll p ON e.EmployeeID = p.EmployeeID
//                    AND p.PayPeriodStart = @StartDate 
//                    AND p.PayPeriodEnd = @EndDate
//                WHERE e.EmploymentStatus = 'Active'
//                GROUP BY e.EmployeeID, e.FullName, jr.DailyRate, p.PayrollStatus
//                ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                int empId = Convert.ToInt32(reader["EmployeeID"]);
//                                string fullName = reader["FullName"].ToString();
//                                decimal dailyRate = reader["DailyRate"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["DailyRate"])
//                                    : 500m;
//                                decimal totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["TotalHoursWorked"])
//                                    : 0m;
//                                int totalLateDays = Convert.ToInt32(reader["TotalLateDays"]);
//                                int totalUndertimeDays = Convert.ToInt32(reader["TotalUndertimeDays"]);
//                                int totalMissingTimeLogs = Convert.ToInt32(reader["TotalMissingTimeLogs"]);

//                                // Get status from database, default to "Draft" if null
//                                string status = reader["PayrollStatus"] != DBNull.Value
//                                    ? reader["PayrollStatus"].ToString()
//                                    : "Draft";

//                                // Calculate weekly gross pay
//                                decimal weeklyGrossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

//                                // Calculate monthly salary for statutory calculations (26 working days)
//                                decimal monthlySalary = dailyRate * 26m;

//                                // Determine which week of the month (1-4)
//                                int weekNumber = DetermineWeekOfMonth(startDate, endDate);
//                                bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

//                                // Calculate monthly contributions
//                                decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
//                                decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//                                decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

//                                // Divide into weekly with centavo adjustment
//                                decimal weeklySss = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek);
//                                decimal weeklyPhilHealth = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek);
//                                decimal weeklyPagIbig = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek);

//                                // Calculate missing time log penalty
//                                decimal missingTimeLogDeduction = totalMissingTimeLogs * MISSING_TIMELOG_PENALTY;

//                                // Total deductions
//                                decimal totalDeductions = weeklySss + weeklyPhilHealth + weeklyPagIbig + missingTimeLogDeduction;

//                                // Net pay
//                                decimal netPay = weeklyGrossPay - totalDeductions;

//                                string payrollPeriod = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";

//                                payrollItems.Add(new PayrollItem
//                                {
//                                    EmployeeID = empId,
//                                    FullName = fullName,
//                                    PayrollPeriod = payrollPeriod,
//                                    TotalHoursWorked = totalHoursWorked,
//                                    GrossPay = weeklyGrossPay,
//                                    SSSDeduction = weeklySss,
//                                    PhilHealthDeduction = weeklyPhilHealth,
//                                    PagIbigDeduction = weeklyPagIbig,
//                                    MissingTimeLogDeduction = missingTimeLogDeduction,
//                                    TotalDeductions = totalDeductions,
//                                    NetPay = netPay,
//                                    Status = status,
//                                    TotalLateDays = totalLateDays,
//                                    TotalUndertimeDays = totalUndertimeDays,
//                                    TotalMissingTimeLogs = totalMissingTimeLogs
//                                });
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Database error: {ex.Message}");
//            }

//            return payrollItems;
//        }

//        private decimal CalculateGrossPay(decimal totalHoursWorked, decimal dailyRate)
//        {
//            const int hoursPerDay = 8;

//            decimal hourlyRate = dailyRate / hoursPerDay;
//            decimal minuteRate = hourlyRate / 60;

//            int wholeHours = (int)totalHoursWorked;
//            decimal fractionalHours = totalHoursWorked - wholeHours;
//            int workedMinutes = (int)(fractionalHours * 60);

//            decimal wholeHoursPay = wholeHours * hourlyRate;
//            decimal minutePay = workedMinutes * minuteRate;

//            decimal totalPay = wholeHoursPay + minutePay;

//            return Math.Round(totalPay, 2);
//        }

//        private decimal CalculateMonthlySSSEmployeeShare(decimal monthlySalary)
//        {
//            decimal msc = 0;

//            if (monthlySalary < 4250m) msc = 4000m;
//            else if (monthlySalary < 4750m) msc = 4500m;
//            else if (monthlySalary < 5250m) msc = 5000m;
//            else if (monthlySalary < 5750m) msc = 5500m;
//            else if (monthlySalary < 6250m) msc = 6000m;
//            else if (monthlySalary < 6750m) msc = 6500m;
//            else if (monthlySalary < 7250m) msc = 7000m;
//            else if (monthlySalary < 7750m) msc = 7500m;
//            else if (monthlySalary < 8250m) msc = 8000m;
//            else if (monthlySalary < 8750m) msc = 8500m;
//            else if (monthlySalary < 9250m) msc = 9000m;
//            else if (monthlySalary < 9750m) msc = 9500m;
//            else if (monthlySalary < 10250m) msc = 10000m;
//            else if (monthlySalary < 10750m) msc = 10500m;
//            else if (monthlySalary < 11250m) msc = 11000m;
//            else if (monthlySalary < 11750m) msc = 11500m;
//            else if (monthlySalary < 12250m) msc = 12000m;
//            else if (monthlySalary < 12750m) msc = 12500m;
//            else if (monthlySalary < 13250m) msc = 13000m;
//            else if (monthlySalary < 13750m) msc = 13500m;
//            else if (monthlySalary < 14250m) msc = 14000m;
//            else if (monthlySalary < 14750m) msc = 14500m;
//            else if (monthlySalary < 15250m) msc = 15000m;
//            else if (monthlySalary < 15750m) msc = 15500m;
//            else if (monthlySalary < 16250m) msc = 16000m;
//            else if (monthlySalary < 16750m) msc = 16500m;
//            else if (monthlySalary < 17250m) msc = 17000m;
//            else if (monthlySalary < 17750m) msc = 17500m;
//            else if (monthlySalary < 18250m) msc = 18000m;
//            else if (monthlySalary < 18750m) msc = 18500m;
//            else if (monthlySalary < 19250m) msc = 19000m;
//            else if (monthlySalary < 19750m) msc = 19500m;
//            else if (monthlySalary < 20250m) msc = 20000m;
//            else if (monthlySalary < 20750m) msc = 20500m;
//            else if (monthlySalary < 21250m) msc = 21000m;
//            else if (monthlySalary < 21750m) msc = 21500m;
//            else if (monthlySalary < 22250m) msc = 22000m;
//            else if (monthlySalary < 22750m) msc = 22500m;
//            else if (monthlySalary < 23250m) msc = 23000m;
//            else if (monthlySalary < 23750m) msc = 23500m;
//            else if (monthlySalary < 24250m) msc = 24000m;
//            else if (monthlySalary < 24750m) msc = 24500m;
//            else if (monthlySalary < 25250m) msc = 25000m;
//            else if (monthlySalary < 25750m) msc = 25500m;
//            else if (monthlySalary < 26250m) msc = 26000m;
//            else if (monthlySalary < 26750m) msc = 26500m;
//            else if (monthlySalary < 27250m) msc = 27000m;
//            else if (monthlySalary < 27750m) msc = 27500m;
//            else if (monthlySalary < 28250m) msc = 28000m;
//            else if (monthlySalary < 28750m) msc = 28500m;
//            else if (monthlySalary < 29250m) msc = 29000m;
//            else if (monthlySalary >= 29750m) msc = 30000m;
//            else msc = 29500m;

//            return Math.Round(msc * 0.05m, 2);
//        }

//        private decimal CalculateMonthlyPhilHealthEmployeeShare(decimal monthlySalary)
//        {
//            decimal baseSalary = monthlySalary;

//            if (baseSalary < 10000m)
//                baseSalary = 10000m;
//            else if (baseSalary > 100000m)
//                baseSalary = 100000m;

//            return Math.Round(baseSalary * 0.025m, 2);
//        }

//        private decimal CalculateMonthlyPagIbigEmployeeShare(decimal monthlySalary)
//        {
//            decimal baseSalary = monthlySalary;

//            if (baseSalary > 10000m)
//                baseSalary = 10000m;

//            return Math.Round(baseSalary * 0.02m, 2);
//        }

//        private decimal DivideIntoWeeks(decimal monthlyAmount, int weekNumber, bool isFinalWeek)
//        {
//            if (isFinalWeek)
//            {
//                decimal regularWeeklyAmount = Math.Floor((monthlyAmount / 4m) * 100) / 100;
//                decimal threeWeeksTotal = regularWeeklyAmount * 3m;
//                decimal finalWeekAmount = monthlyAmount - threeWeeksTotal;
//                return Math.Round(finalWeekAmount, 2);
//            }
//            else
//            {
//                return Math.Floor((monthlyAmount / 4m) * 100) / 100;
//            }
//        }

//        private string FormatHours(decimal hours)
//        {
//            int wholeHours = (int)hours;
//            int minutes = (int)((hours - wholeHours) * 60);
//            return $"{wholeHours}h {minutes}m";
//        }

//        private int DetermineWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            int dayOfMonth = startDate.Day;

//            if (dayOfMonth <= 7)
//                return 1;
//            else if (dayOfMonth <= 14)
//                return 2;
//            else if (dayOfMonth <= 21)
//                return 3;
//            else
//                return 4;
//        }

//        private bool IsFinalWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            int lastDayOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);
//            DateTime lastDate = new DateTime(endDate.Year, endDate.Month, lastDayOfMonth);
//            return endDate >= lastDate;
//        }

//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("Please load payroll data first.", "Generate Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Generate payroll for all employees?\n\n" +
//                "This will:\n" +
//                "- Save payroll records to database\n" +
//                "- Change status from Draft to Generated\n" +
//                "- Lock most editing capabilities",
//                "Confirm Generate",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    int processedCount = 0;
//                    int errorCount = 0;

//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        conn.Open();

//                        foreach (DataGridViewRow row in dgvPayroll.Rows)
//                        {
//                            string currentStatus = row.Cells["Status"].Value?.ToString() ?? "Draft";

//                            // Only process Draft records
//                            if (currentStatus.ToLower() != "draft")
//                                continue;

//                            try
//                            {
//                                int empId = Convert.ToInt32(row.Cells["EmpID"].Value);

//                                // Get payroll data for this employee
//                                decimal grossPay = decimal.Parse(row.Cells["GrossPay"].Value.ToString().Replace("₱", "").Replace(",", ""));
//                                decimal totalDeductions = decimal.Parse(row.Cells["TotalDeductions"].Value.ToString().Replace("₱", "").Replace(",", ""));
//                                decimal netPay = decimal.Parse(row.Cells["NetPay"].Value.ToString().Replace("₱", "").Replace(",", ""));

//                                // Get hours worked
//                                string hoursText = row.Cells["TotalHoursWorked"].Value.ToString();
//                                decimal totalHoursWorked = ParseHoursFromText(hoursText);

//                                // Calculate individual components (retrieve from database or recalculate)
//                                var calculations = RecalculateEmployeePayroll(conn, empId, dtpFrom.Value.Date, dtpTo.Value.Date);

//                                // Check if record exists
//                                int? existingPayrollId = GetPayrollId(conn, empId, dtpFrom.Value.Date, dtpTo.Value.Date);

//                                if (existingPayrollId.HasValue)
//                                {
//                                    // Update existing record to Generated status
//                                    string updateQuery = @"
//                                        UPDATE Payroll SET 
//                                            PayrollStatus = 'Generated',
//                                            GeneratedDate = @GeneratedDate
//                                        WHERE PayrollID = @PayrollID";

//                                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
//                                    {
//                                        cmd.Parameters.AddWithValue("@GeneratedDate", DateTime.Now);
//                                        cmd.Parameters.AddWithValue("@PayrollID", existingPayrollId.Value);
//                                        cmd.ExecuteNonQuery();
//                                    }
//                                }
//                                else
//                                {
//                                    // Create new payroll record with Generated status
//                                    string insertQuery = @"
//                                        INSERT INTO Payroll (
//                                            EmployeeID, PayPeriodStart, PayPeriodEnd, TotalHoursWorked,
//                                            HourlyRate, GrossPay, SSSDeduction, PhilHealthDeduction,
//                                            PagIBIGDeduction, AdjustmentDeductions, AdjustmentRemarks,
//                                            TotalDeductions, NetPay, PayrollStatus, GeneratedDate
//                                        ) VALUES (
//                                            @EmployeeID, @PayPeriodStart, @PayPeriodEnd, @TotalHoursWorked,
//                                            @HourlyRate, @GrossPay, @SSSDeduction, @PhilHealthDeduction,
//                                            @PagIBIGDeduction, @AdjustmentDeductions, @AdjustmentRemarks,
//                                            @TotalDeductions, @NetPay, 'Generated', @GeneratedDate
//                                        )";

//                                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
//                                    {
//                                        cmd.Parameters.AddWithValue("@EmployeeID", empId);
//                                        cmd.Parameters.AddWithValue("@PayPeriodStart", dtpFrom.Value.Date);
//                                        cmd.Parameters.AddWithValue("@PayPeriodEnd", dtpTo.Value.Date);
//                                        cmd.Parameters.AddWithValue("@TotalHoursWorked", totalHoursWorked);
//                                        cmd.Parameters.AddWithValue("@HourlyRate", calculations.HourlyRate);
//                                        cmd.Parameters.AddWithValue("@GrossPay", grossPay);
//                                        cmd.Parameters.AddWithValue("@SSSDeduction", calculations.SSSDeduction);
//                                        cmd.Parameters.AddWithValue("@PhilHealthDeduction", calculations.PhilHealthDeduction);
//                                        cmd.Parameters.AddWithValue("@PagIBIGDeduction", calculations.PagIbigDeduction);
//                                        cmd.Parameters.AddWithValue("@AdjustmentDeductions", 0);
//                                        cmd.Parameters.AddWithValue("@AdjustmentRemarks", DBNull.Value);
//                                        cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
//                                        cmd.Parameters.AddWithValue("@NetPay", netPay);
//                                        cmd.Parameters.AddWithValue("@GeneratedDate", DateTime.Now);
//                                        cmd.ExecuteNonQuery();
//                                    }
//                                }

//                                // Update grid status
//                                row.Cells["Status"].Value = "Generated";
//                                processedCount++;
//                            }
//                            catch (Exception ex)
//                            {
//                                errorCount++;
//                                System.Diagnostics.Debug.WriteLine($"Error processing employee {row.Cells["EmpID"].Value}: {ex.Message}");
//                            }
//                        }
//                    }

//                    UpdateStatus($"Status: Payroll generated successfully. Processed: {processedCount}, Errors: {errorCount}");

//                    string message = $"Payroll has been generated successfully!\n\nProcessed: {processedCount} employees";
//                    if (errorCount > 0)
//                        message += $"\nErrors: {errorCount} employees (check logs for details)";

//                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error generating payroll: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    UpdateStatus("Status: Error generating payroll.");
//                }
//            }
//        }

//        private decimal ParseHoursFromText(string hoursText)
//        {
//            // Parse "Xh Ym" format
//            try
//            {
//                var parts = hoursText.Split(new[] { 'h', 'm' }, StringSplitOptions.RemoveEmptyEntries);
//                int hours = int.Parse(parts[0].Trim());
//                int minutes = parts.Length > 1 ? int.Parse(parts[1].Trim()) : 0;
//                return hours + (minutes / 60m);
//            }
//            catch
//            {
//                return 0;
//            }
//        }

//        private int? GetPayrollId(SqlConnection conn, int employeeId, DateTime startDate, DateTime endDate)
//        {
//            string query = @"SELECT PayrollID FROM Payroll 
//                           WHERE EmployeeID = @EmployeeID 
//                           AND PayPeriodStart = @StartDate 
//                           AND PayPeriodEnd = @EndDate";

//            using (SqlCommand cmd = new SqlCommand(query, conn))
//            {
//                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
//                cmd.Parameters.AddWithValue("@StartDate", startDate);
//                cmd.Parameters.AddWithValue("@EndDate", endDate);

//                object result = cmd.ExecuteScalar();
//                return result != null ? (int?)Convert.ToInt32(result) : null;
//            }
//        }

//        private PayrollCalculation RecalculateEmployeePayroll(SqlConnection conn, int employeeId, DateTime startDate, DateTime endDate)
//        {
//            // Get employee's daily rate
//            decimal dailyRate = 500m;
//            string rateQuery = @"SELECT jr.DailyRate FROM Employees e 
//                                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID 
//                                WHERE e.EmployeeID = @EmployeeID";

//            using (SqlCommand cmd = new SqlCommand(rateQuery, conn))
//            {
//                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
//                object result = cmd.ExecuteScalar();
//                if (result != null && result != DBNull.Value)
//                    dailyRate = Convert.ToDecimal(result);
//            }

//            decimal monthlySalary = dailyRate * 26m;
//            int weekNumber = DetermineWeekOfMonth(startDate, endDate);
//            bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

//            decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
//            decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//            decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

//            return new PayrollCalculation
//            {
//                HourlyRate = dailyRate / 8m,
//                SSSDeduction = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek),
//                PhilHealthDeduction = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek),
//                PagIbigDeduction = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek)
//            };
//        }

//        private void BtnRelease_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to release.", "Release Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            bool hasGenerated = false;
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["Status"].Value?.ToString().ToLower() == "generated")
//                {
//                    hasGenerated = true;
//                    break;
//                }
//            }

//            if (!hasGenerated)
//            {
//                MessageBox.Show("No generated payroll to release. Please generate payroll first.",
//                    "Release Payroll", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to release this payroll?\n\n" +
//                "This action will:\n" +
//                "- Mark payroll as Released\n" +
//                "- Lock ALL editing capabilities\n" +
//                "- Make payslips official\n" +
//                "- Set the paid date\n\n" +
//                "This cannot be undone.",
//                "Confirm Payroll Release",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    int releasedCount = 0;
//                    DateTime paidDate = DateTime.Now;

//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        conn.Open();

//                        foreach (DataGridViewRow row in dgvPayroll.Rows)
//                        {
//                            if (row.Cells["Status"].Value?.ToString().ToLower() == "generated")
//                            {
//                                int empId = Convert.ToInt32(row.Cells["EmpID"].Value);

//                                string updateQuery = @"
//                                    UPDATE Payroll SET 
//                                        PayrollStatus = 'Released',
//                                        PaidDate = @PaidDate
//                                    WHERE EmployeeID = @EmployeeID 
//                                    AND PayPeriodStart = @StartDate 
//                                    AND PayPeriodEnd = @EndDate
//                                    AND PayrollStatus = 'Generated'";

//                                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
//                                {
//                                    cmd.Parameters.AddWithValue("@PaidDate", paidDate);
//                                    cmd.Parameters.AddWithValue("@EmployeeID", empId);
//                                    cmd.Parameters.AddWithValue("@StartDate", dtpFrom.Value.Date);
//                                    cmd.Parameters.AddWithValue("@EndDate", dtpTo.Value.Date);

//                                    int rowsAffected = cmd.ExecuteNonQuery();
//                                    if (rowsAffected > 0)
//                                    {
//                                        row.Cells["Status"].Value = "Released";
//                                        releasedCount++;
//                                    }
//                                }
//                            }
//                        }
//                    }

//                    UpdateStatus($"Status: Payroll released on {paidDate:MM/dd/yyyy hh:mm tt}");
//                    MessageBox.Show(
//                        $"Payroll has been released successfully!\n\n" +
//                        $"Released: {releasedCount} employees\n\n" +
//                        $"Records are now locked and visible in Payroll History.",
//                        "Success",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error releasing payroll: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    UpdateStatus("Status: Error releasing payroll.");
//                }
//            }
//        }

//        private void DgvPayroll_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//            string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//            DateTime dateFrom = dtpFrom.Value.Date;
//            DateTime dateTo = dtpTo.Value.Date;

//            PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//            if (modal.ShowDialog() == DialogResult.OK)
//            {
//                BtnLoadData_Click(sender, e);
//            }
//        }

//        private void BtnViewPast_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Opening payroll history...");

//            try
//            {
//                Form historyForm = new Form
//                {
//                    Text = "Payroll History",
//                    Size = new Size(1000, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvHistory = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false,
//                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
//                };

//                dgvHistory.Columns.Add("PayPeriodStart", "Period Start");
//                dgvHistory.Columns.Add("PayPeriodEnd", "Period End");
//                dgvHistory.Columns.Add("Employees", "Employees");
//                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
//                dgvHistory.Columns.Add("Status", "Status");
//                dgvHistory.Columns.Add("GeneratedDate", "Date Generated");

//                DataGridViewButtonColumn btnViewDetails = new DataGridViewButtonColumn
//                {
//                    Name = "ViewDetails",
//                    HeaderText = "Action",
//                    Text = "View Details",
//                    UseColumnTextForButtonValue = true,
//                    Width = 100
//                };
//                dgvHistory.Columns.Add(btnViewDetails);

//                LoadPayrollHistory(dgvHistory);

//                dgvHistory.CellContentClick += (s, args) =>
//                {
//                    if (args.RowIndex < 0) return;

//                    if (dgvHistory.Columns[args.ColumnIndex].Name == "ViewDetails")
//                    {
//                        DateTime periodStart = Convert.ToDateTime(dgvHistory.Rows[args.RowIndex].Cells["PayPeriodStart"].Value);
//                        DateTime periodEnd = Convert.ToDateTime(dgvHistory.Rows[args.RowIndex].Cells["PayPeriodEnd"].Value);
//                        ShowPayrollPeriodDetails(periodStart, periodEnd);
//                    }
//                };

//                dgvHistory.CellFormatting += (s, args) =>
//                {
//                    if (dgvHistory.Columns[args.ColumnIndex].Name == "Status" && args.Value != null)
//                    {
//                        string status = args.Value.ToString();
//                        DataGridViewCell cell = dgvHistory.Rows[args.RowIndex].Cells[args.ColumnIndex];

//                        if (status.ToLower() == "released")
//                        {
//                            cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                            cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        }
//                    }
//                };

//                historyForm.Controls.Add(dgvHistory);
//                historyForm.ShowDialog();

//                UpdateStatus("Status: Ready.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error opening history.");
//            }
//        }

//        private void LoadPayrollHistory(DataGridView dgv)
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    PayPeriodStart,
//                    PayPeriodEnd,
//                    COUNT(DISTINCT EmployeeID) AS EmployeeCount,
//                    SUM(NetPay) AS TotalPayout,
//                    PayrollStatus,
//                    MAX(GeneratedDate) AS GeneratedDate
//                FROM Payroll
//                WHERE PayrollStatus = 'Released'
//                GROUP BY PayPeriodStart, PayPeriodEnd, PayrollStatus
//                ORDER BY PayPeriodStart DESC";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                DateTime periodStart = Convert.ToDateTime(reader["PayPeriodStart"]);
//                                DateTime periodEnd = Convert.ToDateTime(reader["PayPeriodEnd"]);
//                                int employeeCount = Convert.ToInt32(reader["EmployeeCount"]);
//                                decimal totalPayout = Convert.ToDecimal(reader["TotalPayout"]);
//                                string status = reader["PayrollStatus"].ToString();
//                                DateTime generatedDate = reader["GeneratedDate"] != DBNull.Value
//                                    ? Convert.ToDateTime(reader["GeneratedDate"])
//                                    : DateTime.Now;

//                                dgv.Rows.Add(
//                                    periodStart.ToString("yyyy-MM-dd"),
//                                    periodEnd.ToString("yyyy-MM-dd"),
//                                    employeeCount,
//                                    $"₱{totalPayout:N2}",
//                                    status,
//                                    generatedDate.ToString("MMM dd, yyyy hh:mm tt")
//                                );
//                            }
//                        }
//                    }

//                    if (dgv.Rows.Count == 0)
//                    {
//                        MessageBox.Show("No released payroll history found.", "Payroll History",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading payroll history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void ShowPayrollPeriodDetails(DateTime periodStart, DateTime periodEnd)
//        {
//            try
//            {
//                Form detailsForm = new Form
//                {
//                    Text = $"Payroll Details - {periodStart:MMM dd} to {periodEnd:MMM dd, yyyy}",
//                    Size = new Size(1000, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvDetails = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false,
//                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
//                };

//                dgvDetails.Columns.Add("EmployeeID", "Emp ID");
//                dgvDetails.Columns.Add("FullName", "Full Name");
//                dgvDetails.Columns.Add("GrossPay", "Gross Pay");
//                dgvDetails.Columns.Add("TotalDeductions", "Deductions");
//                dgvDetails.Columns.Add("NetPay", "Net Pay");
//                dgvDetails.Columns.Add("Status", "Status");

//                DataGridViewButtonColumn btnView = new DataGridViewButtonColumn
//                {
//                    Name = "ViewPayslip",
//                    HeaderText = "Action",
//                    Text = "View",
//                    UseColumnTextForButtonValue = true,
//                    Width = 80
//                };
//                dgvDetails.Columns.Add(btnView);

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    p.EmployeeID,
//                    e.FullName,
//                    p.GrossPay,
//                    p.TotalDeductions,
//                    p.NetPay,
//                    p.PayrollStatus
//                FROM Payroll p
//                INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
//                WHERE p.PayPeriodStart = @PeriodStart 
//                AND p.PayPeriodEnd = @PeriodEnd
//                ORDER BY e.FullName";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@PeriodStart", periodStart);
//                        cmd.Parameters.AddWithValue("@PeriodEnd", periodEnd);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                dgvDetails.Rows.Add(
//                                    reader["EmployeeID"],
//                                    reader["FullName"],
//                                    $"₱{Convert.ToDecimal(reader["GrossPay"]):N2}",
//                                    $"₱{Convert.ToDecimal(reader["TotalDeductions"]):N2}",
//                                    $"₱{Convert.ToDecimal(reader["NetPay"]):N2}",
//                                    reader["PayrollStatus"]
//                                );
//                            }
//                        }
//                    }
//                }

//                dgvDetails.CellContentClick += (s, args) =>
//                {
//                    if (args.RowIndex < 0) return;

//                    if (dgvDetails.Columns[args.ColumnIndex].Name == "ViewPayslip")
//                    {
//                        int empId = Convert.ToInt32(dgvDetails.Rows[args.RowIndex].Cells["EmployeeID"].Value);
//                        string status = dgvDetails.Rows[args.RowIndex].Cells["Status"].Value?.ToString();

//                        PayrollDetailsModal modal = new PayrollDetailsModal(empId, periodStart, periodEnd, status);
//                        modal.ShowDialog();
//                    }
//                };

//                dgvDetails.CellFormatting += (s, args) =>
//                {
//                    if (dgvDetails.Columns[args.ColumnIndex].Name == "Status" && args.Value != null)
//                    {
//                        string status = args.Value.ToString();
//                        DataGridViewCell cell = dgvDetails.Rows[args.RowIndex].Cells[args.ColumnIndex];

//                        if (status.ToLower() == "released")
//                        {
//                            cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                            cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        }
//                    }
//                };

//                detailsForm.Controls.Add(dgvDetails);
//                detailsForm.ShowDialog();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error showing period details: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to print.", "Print",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            MessageBox.Show("Print functionality will include:\n\n" +
//                "- Payslip generation for each employee\n" +
//                "- Summary report\n" +
//                "- Print preview\n\n" +
//                "This feature will be implemented next.",
//                "Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);

//            UpdateStatus("Status: Print preview closed.");
//        }

//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to export.", "Export",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            SaveFileDialog saveDialog = new SaveFileDialog
//            {
//                Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
//                Title = "Export Payroll Data",
//                FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
//            };

//            if (saveDialog.ShowDialog() == DialogResult.OK)
//            {
//                MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
//                    "Export functionality will be fully implemented in the next update.",
//                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
//            }
//        }

//        private void TxtSearch_TextChanged(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtSearch.Text))
//            {
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    row.Visible = true;
//                }
//                return;
//            }

//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["FullName"].Value == null) continue;

//                row.Visible = row.Cells["FullName"].Value
//                    .ToString()
//                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
//            }
//        }

//        private void UpdateStatus(string message)
//        {
//            if (lblStatus != null)
//                lblStatus.Text = message;
//        }

//        private class PayrollItem
//        {
//            public int EmployeeID { get; set; }
//            public string FullName { get; set; }
//            public string PayrollPeriod { get; set; }
//            public decimal TotalHoursWorked { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal SSSDeduction { get; set; }
//            public decimal PhilHealthDeduction { get; set; }
//            public decimal PagIbigDeduction { get; set; }
//            public decimal MissingTimeLogDeduction { get; set; }
//            public decimal TotalDeductions { get; set; }
//            public decimal NetPay { get; set; }
//            public string Status { get; set; }
//            public int TotalLateDays { get; set; }
//            public int TotalUndertimeDays { get; set; }
//            public int TotalMissingTimeLogs { get; set; }
//        }

//        private class PayrollCalculation
//        {
//            public decimal HourlyRate { get; set; }
//            public decimal SSSDeduction { get; set; }
//            public decimal PhilHealthDeduction { get; set; }
//            public decimal PagIbigDeduction { get; set; }
//        }
//    }
//}





//SUperrrrrr
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Drawing.Printing;
//using System.Linq;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Payroll : UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;MultipleActiveResultSets=True;";

//        private const decimal MISSING_TIMELOG_PENALTY = 50m;
//        public Payroll()
//        {
//            InitializeComponent();
//            InitializeGrid();
//            HookEvents();
//            UpdateStatus("Status: Waiting...");
//        }
//        private void InitializeGrid()
//        {
//            if (dgvPayroll == null) return;

//            dgvPayroll.Columns.Clear();

//            dgvPayroll.Columns.Add("EmpID", "Emp ID");
//            dgvPayroll.Columns.Add("FullName", "Full Name");
//            dgvPayroll.Columns.Add("PayrollPeriod", "Payroll Period");
//            dgvPayroll.Columns.Add("TotalHoursWorked", "Total Hours Worked");
//            dgvPayroll.Columns.Add("GrossPay", "Gross Pay");
//            dgvPayroll.Columns.Add("TotalDeductions", "Total Deductions");
//            dgvPayroll.Columns.Add("NetPay", "Net Pay");
//            dgvPayroll.Columns.Add("Status", "Status");

//            DataGridViewButtonColumn btnView = new DataGridViewButtonColumn();
//            btnView.Name = "Action";
//            btnView.HeaderText = "Action";
//            btnView.Text = "View";
//            btnView.UseColumnTextForButtonValue = true;
//            dgvPayroll.Columns.Add(btnView);

//            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvPayroll.ReadOnly = false;
//            dgvPayroll.Columns["EmpID"].ReadOnly = true;
//            dgvPayroll.Columns["FullName"].ReadOnly = true;
//            dgvPayroll.Columns["PayrollPeriod"].ReadOnly = true;
//            dgvPayroll.Columns["TotalHoursWorked"].ReadOnly = true;
//            dgvPayroll.Columns["GrossPay"].ReadOnly = true;
//            dgvPayroll.Columns["TotalDeductions"].ReadOnly = true;
//            dgvPayroll.Columns["NetPay"].ReadOnly = true;
//            dgvPayroll.Columns["Status"].ReadOnly = true;
//            dgvPayroll.Columns["Action"].ReadOnly = true;

//            dgvPayroll.AllowUserToAddRows = false;
//            dgvPayroll.MultiSelect = false;
//            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

//            // Only hook CellFormatting here, CellContentClick will be hooked in HookEvents()
//            dgvPayroll.CellFormatting += DgvPayroll_CellFormatting;
//        }
//        private void DgvPayroll_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
//        {
//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
//            {
//                string status = e.Value.ToString();
//                DataGridViewCell cell = dgvPayroll.Rows[e.RowIndex].Cells[e.ColumnIndex];

//                switch (status.ToLower())
//                {
//                    case "draft":
//                        cell.Style.BackColor = Color.FromArgb(255, 243, 205);
//                        cell.Style.ForeColor = Color.FromArgb(133, 100, 4);
//                        break;
//                    case "generated":
//                        cell.Style.BackColor = Color.FromArgb(219, 234, 254);
//                        cell.Style.ForeColor = Color.FromArgb(30, 64, 175);
//                        break;
//                    case "released":
//                        cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                        cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        break;
//                }
//            }
//        }
//        private void DgvPayroll_CellContentClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Action")
//            {
//                int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//                string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//                DateTime dateFrom = dtpFrom.Value.Date;
//                DateTime dateTo = dtpTo.Value.Date;

//                PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//                if (modal.ShowDialog() == DialogResult.OK)
//                {
//                    BtnLoadData_Click(sender, e);
//                }
//            }
//        }
//        private void HookEvents()
//        {
//            if (btnLoadData != null)
//                btnLoadData.Click += BtnLoadData_Click;

//            if (btnGenerate != null)
//                btnGenerate.Click += BtnGenerate_Click;

//            if (btnViewPast != null)
//                btnViewPast.Click += BtnViewPast_Click;

//            if (btnPrint != null)
//                btnPrint.Click += BtnPrint_Click;

//            if (btnExport != null)
//                btnExport.Click += BtnExport_Click;

//            if (btnRelease != null)
//                btnRelease.Click += BtnRelease_Click;

//            if (txtSearch != null)
//                txtSearch.TextChanged += TxtSearch_TextChanged;

//            if (dgvPayroll != null)
//            {
//                dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//                dgvPayroll.CellDoubleClick += DgvPayroll_CellDoubleClick;
//            }
//        }
//        private void BtnLoadData_Click(object sender, EventArgs e)
//        {
//            if (dtpFrom == null || dtpTo == null)
//            {
//                MessageBox.Show("Date pickers not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }

//            DateTime startDate = dtpFrom.Value.Date;
//            DateTime endDate = dtpTo.Value.Date;

//            TimeSpan span = endDate - startDate;
//            if (span.Days != 6)
//            {
//                MessageBox.Show("Payroll period must be exactly 7 days (from-to date range).",
//                    "Invalid Period", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            UpdateStatus("Status: Loading payroll data...");

//            try
//            {
//                var payrollData = LoadPayrollData(startDate, endDate);

//                dgvPayroll.Rows.Clear();
//                decimal totalPayout = 0;
//                int employeeCount = 0;

//                foreach (var p in payrollData)
//                {
//                    dgvPayroll.Rows.Add(
//                        p.EmployeeID,
//                        p.FullName,
//                        p.PayrollPeriod,
//                        FormatHours(p.TotalHoursWorked),
//                        $"₱{p.GrossPay:N2}",
//                        $"₱{p.TotalDeductions:N2}",
//                        $"₱{p.NetPay:N2}",
//                        p.Status
//                    );

//                    totalPayout += p.NetPay;
//                    employeeCount++;
//                }

//                if (lblTotal != null)
//                    lblTotal.Text = $"Total Employees: {employeeCount} | Total Payout: ₱{totalPayout:N2}";

//                UpdateStatus($"Status: Loaded {employeeCount} employee records for {startDate:MM/dd/yyyy} - {endDate:MM/dd/yyyy}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error loading data.");
//            }
//        }
//        private List<PayrollItem> LoadPayrollData(DateTime startDate, DateTime endDate)
//        {
//            var payrollItems = new List<PayrollItem>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    e.EmployeeID,
//                    e.FullName,
//                    jr.DailyRate,
//                    ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHoursWorked,
//                    ISNULL(SUM(CASE WHEN a.IsLate = 1 THEN 1 ELSE 0 END), 0) AS TotalLateDays,
//                    ISNULL(SUM(CASE WHEN a.IsUndertime = 1 THEN 1 ELSE 0 END), 0) AS TotalUndertimeDays,
//                    ISNULL(SUM(ISNULL(a.MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs,
//                    p.PayrollStatus
//                FROM Employees e
//                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                    AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
//                LEFT JOIN Payroll p ON e.EmployeeID = p.EmployeeID
//                    AND p.PayPeriodStart = @StartDate 
//                    AND p.PayPeriodEnd = @EndDate
//                WHERE e.EmploymentStatus = 'Active'
//                GROUP BY e.EmployeeID, e.FullName, jr.DailyRate, p.PayrollStatus
//                ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                int empId = Convert.ToInt32(reader["EmployeeID"]);
//                                string fullName = reader["FullName"].ToString();
//                                decimal dailyRate = reader["DailyRate"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["DailyRate"])
//                                    : 500m;
//                                decimal totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["TotalHoursWorked"])
//                                    : 0m;
//                                int totalLateDays = Convert.ToInt32(reader["TotalLateDays"]);
//                                int totalUndertimeDays = Convert.ToInt32(reader["TotalUndertimeDays"]);
//                                int totalMissingTimeLogs = Convert.ToInt32(reader["TotalMissingTimeLogs"]);

//                                // Get status from database, default to "Draft" if null
//                                string status = reader["PayrollStatus"] != DBNull.Value
//                                    ? reader["PayrollStatus"].ToString()
//                                    : "Draft";

//                                // Calculate weekly gross pay
//                                decimal weeklyGrossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

//                                // Calculate monthly salary for statutory calculations (26 working days)
//                                decimal monthlySalary = dailyRate * 26m;

//                                // Determine which week of the month (1-4)
//                                int weekNumber = DetermineWeekOfMonth(startDate, endDate);
//                                bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

//                                // Calculate monthly contributions
//                                decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
//                                decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//                                decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

//                                // Divide into weekly with centavo adjustment
//                                decimal weeklySss = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek);
//                                decimal weeklyPhilHealth = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek);
//                                decimal weeklyPagIbig = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek);

//                                // Calculate missing time log penalty
//                                decimal missingTimeLogDeduction = totalMissingTimeLogs * MISSING_TIMELOG_PENALTY;

//                                // Total deductions
//                                decimal totalDeductions = weeklySss + weeklyPhilHealth + weeklyPagIbig + missingTimeLogDeduction;

//                                // Net pay
//                                decimal netPay = weeklyGrossPay - totalDeductions;

//                                string payrollPeriod = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";

//                                payrollItems.Add(new PayrollItem
//                                {
//                                    EmployeeID = empId,
//                                    FullName = fullName,
//                                    PayrollPeriod = payrollPeriod,
//                                    TotalHoursWorked = totalHoursWorked,
//                                    GrossPay = weeklyGrossPay,
//                                    SSSDeduction = weeklySss,
//                                    PhilHealthDeduction = weeklyPhilHealth,
//                                    PagIbigDeduction = weeklyPagIbig,
//                                    MissingTimeLogDeduction = missingTimeLogDeduction,
//                                    TotalDeductions = totalDeductions,
//                                    NetPay = netPay,
//                                    Status = status,
//                                    TotalLateDays = totalLateDays,
//                                    TotalUndertimeDays = totalUndertimeDays,
//                                    TotalMissingTimeLogs = totalMissingTimeLogs
//                                });
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Database error: {ex.Message}");
//            }

//            return payrollItems;
//        }
//        private List<PayslipData> CollectPayslipData()
//        {
//            List<PayslipData> payslips = new List<PayslipData>();
//            DateTime startDate = dtpFrom.Value.Date;
//            DateTime endDate = dtpTo.Value.Date;

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    e.EmployeeID,
//                    e.FullName,
//                    jr.JobTitle,
//                    p.GrossPay,
//                    p.SSSDeduction,
//                    p.PhilHealthDeduction,
//                    p.PagIBIGDeduction,
//                    p.TotalDeductions,
//                    p.NetPay,
//                    p.PayrollStatus,
//                    p.GeneratedDate,
//                    p.PayrollID,
//                    ISNULL(SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END), 0) AS PresentDays,
//                    ISNULL(SUM(CASE WHEN a.Status = 'Absent' THEN 1 ELSE 0 END), 0) AS AbsentDays,
//                    ISNULL(SUM(ISNULL(a.LateMinutes, 0)), 0) AS TotalLateMinutes,
//                    ISNULL(SUM(ISNULL(a.UndertimeHours, 0) * 60), 0) AS TotalUndertimeMinutes,
//                    ISNULL(SUM(ISNULL(a.MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs
//                FROM Payroll p
//                INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
//                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                    AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
//                WHERE p.PayPeriodStart = @StartDate 
//                AND p.PayPeriodEnd = @EndDate
//                AND (p.PayrollStatus = 'Generated' OR p.PayrollStatus = 'Released')
//                GROUP BY e.EmployeeID, e.FullName, jr.JobTitle, p.GrossPay,
//                    p.SSSDeduction, p.PhilHealthDeduction, p.PagIBIGDeduction,
//                    p.TotalDeductions, p.NetPay, p.PayrollStatus, p.GeneratedDate, p.PayrollID
//                ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                int employeeId = Convert.ToInt32(reader["EmployeeID"]);
//                                int payrollId = Convert.ToInt32(reader["PayrollID"]);
//                                int presentDays = Convert.ToInt32(reader["PresentDays"]);
//                                int totalMissingTimeLogs = Convert.ToInt32(reader["TotalMissingTimeLogs"]);
//                                decimal missingTimeLogDeduction = totalMissingTimeLogs * MISSING_TIMELOG_PENALTY;

//                                PayslipData payslip = new PayslipData
//                                {
//                                    EmployeeNo = $"EMP-{employeeId:D5}",
//                                    EmployeeName = reader["FullName"].ToString(),
//                                    JobRole = reader["JobTitle"] != DBNull.Value ? reader["JobTitle"].ToString() : "N/A",
//                                    PayrollPeriod = $"{startDate:MMM dd} – {endDate:MMM dd, yyyy}",
//                                    PayDate = endDate.AddDays(5).ToString("MMM dd, yyyy"),
//                                    PayslipNo = $"PS-{DateTime.Now.Year}-{payrollId:D5}",
//                                    BasicPay = Convert.ToDecimal(reader["GrossPay"]),
//                                    SSSDeduction = Convert.ToDecimal(reader["SSSDeduction"]),
//                                    PhilHealthDeduction = Convert.ToDecimal(reader["PhilHealthDeduction"]),
//                                    PagIbigDeduction = Convert.ToDecimal(reader["PagIBIGDeduction"]),
//                                    MissingTimeLogDeduction = missingTimeLogDeduction,
//                                    CashAdvance = 0,
//                                    TotalEarnings = Convert.ToDecimal(reader["GrossPay"]),
//                                    TotalDeductions = Convert.ToDecimal(reader["TotalDeductions"]),
//                                    GrossPay = Convert.ToDecimal(reader["GrossPay"]),
//                                    NetPay = Convert.ToDecimal(reader["NetPay"]),
//                                    WorkDays = 7,
//                                    PresentDays = presentDays,
//                                    AbsentDays = Convert.ToInt32(reader["AbsentDays"]),
//                                    LateMinutes = Convert.ToInt32(reader["TotalLateMinutes"]),
//                                    UndertimeMinutes = Convert.ToInt32(reader["TotalUndertimeMinutes"])
//                                };
//                                payslips.Add(payslip);
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Error collecting payslip data: {ex.Message}");
//            }
//            return payslips;
//        }
//        private decimal CalculateGrossPay(decimal totalHoursWorked, decimal dailyRate)
//        {
//            const int hoursPerDay = 8;

//            decimal hourlyRate = dailyRate / hoursPerDay;
//            decimal minuteRate = hourlyRate / 60;

//            int wholeHours = (int)totalHoursWorked;
//            decimal fractionalHours = totalHoursWorked - wholeHours;
//            int workedMinutes = (int)(fractionalHours * 60);

//            decimal wholeHoursPay = wholeHours * hourlyRate;
//            decimal minutePay = workedMinutes * minuteRate;

//            decimal totalPay = wholeHoursPay + minutePay;

//            return Math.Round(totalPay, 2);
//        }
//        private decimal CalculateMonthlySSSEmployeeShare(decimal monthlySalary)
//        {
//            decimal msc = 0;

//            if (monthlySalary < 4250m) msc = 4000m;
//            else if (monthlySalary < 4750m) msc = 4500m;
//            else if (monthlySalary < 5250m) msc = 5000m;
//            else if (monthlySalary < 5750m) msc = 5500m;
//            else if (monthlySalary < 6250m) msc = 6000m;
//            else if (monthlySalary < 6750m) msc = 6500m;
//            else if (monthlySalary < 7250m) msc = 7000m;
//            else if (monthlySalary < 7750m) msc = 7500m;
//            else if (monthlySalary < 8250m) msc = 8000m;
//            else if (monthlySalary < 8750m) msc = 8500m;
//            else if (monthlySalary < 9250m) msc = 9000m;
//            else if (monthlySalary < 9750m) msc = 9500m;
//            else if (monthlySalary < 10250m) msc = 10000m;
//            else if (monthlySalary < 10750m) msc = 10500m;
//            else if (monthlySalary < 11250m) msc = 11000m;
//            else if (monthlySalary < 11750m) msc = 11500m;
//            else if (monthlySalary < 12250m) msc = 12000m;
//            else if (monthlySalary < 12750m) msc = 12500m;
//            else if (monthlySalary < 13250m) msc = 13000m;
//            else if (monthlySalary < 13750m) msc = 13500m;
//            else if (monthlySalary < 14250m) msc = 14000m;
//            else if (monthlySalary < 14750m) msc = 14500m;
//            else if (monthlySalary < 15250m) msc = 15000m;
//            else if (monthlySalary < 15750m) msc = 15500m;
//            else if (monthlySalary < 16250m) msc = 16000m;
//            else if (monthlySalary < 16750m) msc = 16500m;
//            else if (monthlySalary < 17250m) msc = 17000m;
//            else if (monthlySalary < 17750m) msc = 17500m;
//            else if (monthlySalary < 18250m) msc = 18000m;
//            else if (monthlySalary < 18750m) msc = 18500m;
//            else if (monthlySalary < 19250m) msc = 19000m;
//            else if (monthlySalary < 19750m) msc = 19500m;
//            else if (monthlySalary < 20250m) msc = 20000m;
//            else if (monthlySalary < 20750m) msc = 20500m;
//            else if (monthlySalary < 21250m) msc = 21000m;
//            else if (monthlySalary < 21750m) msc = 21500m;
//            else if (monthlySalary < 22250m) msc = 22000m;
//            else if (monthlySalary < 22750m) msc = 22500m;
//            else if (monthlySalary < 23250m) msc = 23000m;
//            else if (monthlySalary < 23750m) msc = 23500m;
//            else if (monthlySalary < 24250m) msc = 24000m;
//            else if (monthlySalary < 24750m) msc = 24500m;
//            else if (monthlySalary < 25250m) msc = 25000m;
//            else if (monthlySalary < 25750m) msc = 25500m;
//            else if (monthlySalary < 26250m) msc = 26000m;
//            else if (monthlySalary < 26750m) msc = 26500m;
//            else if (monthlySalary < 27250m) msc = 27000m;
//            else if (monthlySalary < 27750m) msc = 27500m;
//            else if (monthlySalary < 28250m) msc = 28000m;
//            else if (monthlySalary < 28750m) msc = 28500m;
//            else if (monthlySalary < 29250m) msc = 29000m;
//            else if (monthlySalary >= 29750m) msc = 30000m;
//            else msc = 29500m;

//            return Math.Round(msc * 0.05m, 2);
//        }
//        private decimal CalculateMonthlyPhilHealthEmployeeShare(decimal monthlySalary)
//        {
//            decimal baseSalary = monthlySalary;

//            if (baseSalary < 10000m)
//                baseSalary = 10000m;
//            else if (baseSalary > 100000m)
//                baseSalary = 100000m;

//            return Math.Round(baseSalary * 0.025m, 2);
//        }
//        private decimal CalculateMonthlyPagIbigEmployeeShare(decimal monthlySalary)
//        {
//            decimal baseSalary = monthlySalary;

//            if (baseSalary > 10000m)
//                baseSalary = 10000m;

//            return Math.Round(baseSalary * 0.02m, 2);
//        }
//        private decimal DivideIntoWeeks(decimal monthlyAmount, int weekNumber, bool isFinalWeek)
//        {
//            if (isFinalWeek)
//            {
//                decimal regularWeeklyAmount = Math.Floor((monthlyAmount / 4m) * 100) / 100;
//                decimal threeWeeksTotal = regularWeeklyAmount * 3m;
//                decimal finalWeekAmount = monthlyAmount - threeWeeksTotal;
//                return Math.Round(finalWeekAmount, 2);
//            }
//            else
//            {
//                return Math.Floor((monthlyAmount / 4m) * 100) / 100;
//            }
//        }
//        private string FormatHours(decimal hours)
//        {
//            int wholeHours = (int)hours;
//            int minutes = (int)((hours - wholeHours) * 60);
//            return $"{wholeHours}h {minutes}m";
//        }
//        private int DetermineWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            int dayOfMonth = startDate.Day;

//            if (dayOfMonth <= 7)
//                return 1;
//            else if (dayOfMonth <= 14)
//                return 2;
//            else if (dayOfMonth <= 21)
//                return 3;
//            else
//                return 4;
//        }
//        private bool IsFinalWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            int lastDayOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);
//            DateTime lastDate = new DateTime(endDate.Year, endDate.Month, lastDayOfMonth);
//            return endDate >= lastDate;
//        }
//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("Please load payroll data first.", "Generate Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Generate payroll for all employees?\n\n" +
//                "This will:\n" +
//                "- Save payroll records to database\n" +
//                "- Change status from Draft to Generated\n" +
//                "- Lock most editing capabilities",
//                "Confirm Generate",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    int processedCount = 0;
//                    int errorCount = 0;

//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        conn.Open();

//                        foreach (DataGridViewRow row in dgvPayroll.Rows)
//                        {
//                            string currentStatus = row.Cells["Status"].Value?.ToString() ?? "Draft";

//                            // Only process Draft records
//                            if (currentStatus.ToLower() != "draft")
//                                continue;

//                            try
//                            {
//                                int empId = Convert.ToInt32(row.Cells["EmpID"].Value);

//                                // Get payroll data for this employee
//                                decimal grossPay = decimal.Parse(row.Cells["GrossPay"].Value.ToString().Replace("₱", "").Replace(",", ""));
//                                decimal totalDeductions = decimal.Parse(row.Cells["TotalDeductions"].Value.ToString().Replace("₱", "").Replace(",", ""));
//                                decimal netPay = decimal.Parse(row.Cells["NetPay"].Value.ToString().Replace("₱", "").Replace(",", ""));

//                                // Get hours worked
//                                string hoursText = row.Cells["TotalHoursWorked"].Value.ToString();
//                                decimal totalHoursWorked = ParseHoursFromText(hoursText);

//                                // Calculate individual components (retrieve from database or recalculate)
//                                var calculations = RecalculateEmployeePayroll(conn, empId, dtpFrom.Value.Date, dtpTo.Value.Date);

//                                // Check if record exists
//                                int? existingPayrollId = GetPayrollId(conn, empId, dtpFrom.Value.Date, dtpTo.Value.Date);

//                                if (existingPayrollId.HasValue)
//                                {
//                                    // Update existing record to Generated status
//                                    string updateQuery = @"
//                                        UPDATE Payroll SET 
//                                            PayrollStatus = 'Generated',
//                                            GeneratedDate = @GeneratedDate
//                                        WHERE PayrollID = @PayrollID";

//                                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
//                                    {
//                                        cmd.Parameters.AddWithValue("@GeneratedDate", DateTime.Now);
//                                        cmd.Parameters.AddWithValue("@PayrollID", existingPayrollId.Value);
//                                        cmd.ExecuteNonQuery();
//                                    }
//                                }
//                                else
//                                {
//                                    // Create new payroll record with Generated status
//                                    string insertQuery = @"
//                                        INSERT INTO Payroll (
//                                            EmployeeID, PayPeriodStart, PayPeriodEnd, TotalHoursWorked,
//                                            HourlyRate, GrossPay, SSSDeduction, PhilHealthDeduction,
//                                            PagIBIGDeduction, AdjustmentDeductions, AdjustmentRemarks,
//                                            TotalDeductions, NetPay, PayrollStatus, GeneratedDate
//                                        ) VALUES (
//                                            @EmployeeID, @PayPeriodStart, @PayPeriodEnd, @TotalHoursWorked,
//                                            @HourlyRate, @GrossPay, @SSSDeduction, @PhilHealthDeduction,
//                                            @PagIBIGDeduction, @AdjustmentDeductions, @AdjustmentRemarks,
//                                            @TotalDeductions, @NetPay, 'Generated', @GeneratedDate
//                                        )";

//                                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
//                                    {
//                                        cmd.Parameters.AddWithValue("@EmployeeID", empId);
//                                        cmd.Parameters.AddWithValue("@PayPeriodStart", dtpFrom.Value.Date);
//                                        cmd.Parameters.AddWithValue("@PayPeriodEnd", dtpTo.Value.Date);
//                                        cmd.Parameters.AddWithValue("@TotalHoursWorked", totalHoursWorked);
//                                        cmd.Parameters.AddWithValue("@HourlyRate", calculations.HourlyRate);
//                                        cmd.Parameters.AddWithValue("@GrossPay", grossPay);
//                                        cmd.Parameters.AddWithValue("@SSSDeduction", calculations.SSSDeduction);
//                                        cmd.Parameters.AddWithValue("@PhilHealthDeduction", calculations.PhilHealthDeduction);
//                                        cmd.Parameters.AddWithValue("@PagIBIGDeduction", calculations.PagIbigDeduction);
//                                        cmd.Parameters.AddWithValue("@AdjustmentDeductions", 0);
//                                        cmd.Parameters.AddWithValue("@AdjustmentRemarks", DBNull.Value);
//                                        cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
//                                        cmd.Parameters.AddWithValue("@NetPay", netPay);
//                                        cmd.Parameters.AddWithValue("@GeneratedDate", DateTime.Now);
//                                        cmd.ExecuteNonQuery();
//                                    }
//                                }

//                                // Update grid status
//                                row.Cells["Status"].Value = "Generated";
//                                processedCount++;
//                            }
//                            catch (Exception ex)
//                            {
//                                errorCount++;
//                                System.Diagnostics.Debug.WriteLine($"Error processing employee {row.Cells["EmpID"].Value}: {ex.Message}");
//                            }
//                        }
//                    }

//                    UpdateStatus($"Status: Payroll generated successfully. Processed: {processedCount}, Errors: {errorCount}");

//                    string message = $"Payroll has been generated successfully!\n\nProcessed: {processedCount} employees";
//                    if (errorCount > 0)
//                        message += $"\nErrors: {errorCount} employees (check logs for details)";

//                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error generating payroll: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    UpdateStatus("Status: Error generating payroll.");
//                }
//            }
//        }
//        private decimal ParseHoursFromText(string hoursText)
//        {
//            // Parse "Xh Ym" format
//            try
//            {
//                var parts = hoursText.Split(new[] { 'h', 'm' }, StringSplitOptions.RemoveEmptyEntries);
//                int hours = int.Parse(parts[0].Trim());
//                int minutes = parts.Length > 1 ? int.Parse(parts[1].Trim()) : 0;
//                return hours + (minutes / 60m);
//            }
//            catch
//            {
//                return 0;
//            }
//        }
//        private int? GetPayrollId(SqlConnection conn, int employeeId, DateTime startDate, DateTime endDate)
//        {
//            string query = @"SELECT PayrollID FROM Payroll 
//                           WHERE EmployeeID = @EmployeeID 
//                           AND PayPeriodStart = @StartDate 
//                           AND PayPeriodEnd = @EndDate";

//            using (SqlCommand cmd = new SqlCommand(query, conn))
//            {
//                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
//                cmd.Parameters.AddWithValue("@StartDate", startDate);
//                cmd.Parameters.AddWithValue("@EndDate", endDate);

//                object result = cmd.ExecuteScalar();
//                return result != null ? (int?)Convert.ToInt32(result) : null;
//            }
//        }
//        private PayrollCalculation RecalculateEmployeePayroll(SqlConnection conn, int employeeId, DateTime startDate, DateTime endDate)
//        {
//            // Get employee's daily rate
//            decimal dailyRate = 500m;
//            string rateQuery = @"SELECT jr.DailyRate FROM Employees e 
//                                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID 
//                                WHERE e.EmployeeID = @EmployeeID";

//            using (SqlCommand cmd = new SqlCommand(rateQuery, conn))
//            {
//                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
//                object result = cmd.ExecuteScalar();
//                if (result != null && result != DBNull.Value)
//                    dailyRate = Convert.ToDecimal(result);
//            }

//            decimal monthlySalary = dailyRate * 26m;
//            int weekNumber = DetermineWeekOfMonth(startDate, endDate);
//            bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

//            decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
//            decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//            decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

//            return new PayrollCalculation
//            {
//                HourlyRate = dailyRate / 8m,
//                SSSDeduction = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek),
//                PhilHealthDeduction = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek),
//                PagIbigDeduction = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek)
//            };
//        }
//        private void BtnRelease_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to release.", "Release Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            bool hasGenerated = false;
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["Status"].Value?.ToString().ToLower() == "generated")
//                {
//                    hasGenerated = true;
//                    break;
//                }
//            }

//            if (!hasGenerated)
//            {
//                MessageBox.Show("No generated payroll to release. Please generate payroll first.",
//                    "Release Payroll", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to release this payroll?\n\n" +
//                "This action will:\n" +
//                "- Mark payroll as Released\n" +
//                "- Lock ALL editing capabilities\n" +
//                "- Make payslips official\n" +
//                "- Set the paid date\n\n" +
//                "This cannot be undone.",
//                "Confirm Payroll Release",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    int releasedCount = 0;
//                    DateTime paidDate = DateTime.Now;

//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        conn.Open();

//                        foreach (DataGridViewRow row in dgvPayroll.Rows)
//                        {
//                            if (row.Cells["Status"].Value?.ToString().ToLower() == "generated")
//                            {
//                                int empId = Convert.ToInt32(row.Cells["EmpID"].Value);

//                                string updateQuery = @"
//                                    UPDATE Payroll SET 
//                                        PayrollStatus = 'Released',
//                                        PaidDate = @PaidDate
//                                    WHERE EmployeeID = @EmployeeID 
//                                    AND PayPeriodStart = @StartDate 
//                                    AND PayPeriodEnd = @EndDate
//                                    AND PayrollStatus = 'Generated'";

//                                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
//                                {
//                                    cmd.Parameters.AddWithValue("@PaidDate", paidDate);
//                                    cmd.Parameters.AddWithValue("@EmployeeID", empId);
//                                    cmd.Parameters.AddWithValue("@StartDate", dtpFrom.Value.Date);
//                                    cmd.Parameters.AddWithValue("@EndDate", dtpTo.Value.Date);

//                                    int rowsAffected = cmd.ExecuteNonQuery();
//                                    if (rowsAffected > 0)
//                                    {
//                                        row.Cells["Status"].Value = "Released";
//                                        releasedCount++;
//                                    }
//                                }
//                            }
//                        }
//                    }

//                    UpdateStatus($"Status: Payroll released on {paidDate:MM/dd/yyyy hh:mm tt}");
//                    MessageBox.Show(
//                        $"Payroll has been released successfully!\n\n" +
//                        $"Released: {releasedCount} employees\n\n" +
//                        $"Records are now locked and visible in Payroll History.",
//                        "Success",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error releasing payroll: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    UpdateStatus("Status: Error releasing payroll.");
//                }
//            }
//        }
//        private void DgvPayroll_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//            string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//            DateTime dateFrom = dtpFrom.Value.Date;
//            DateTime dateTo = dtpTo.Value.Date;

//            PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//            if (modal.ShowDialog() == DialogResult.OK)
//            {
//                BtnLoadData_Click(sender, e);
//            }
//        }
//        private void BtnViewPast_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Opening payroll history...");

//            try
//            {
//                Form historyForm = new Form
//                {
//                    Text = "Payroll History",
//                    Size = new Size(1000, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvHistory = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false,
//                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
//                };

//                dgvHistory.Columns.Add("PayPeriodStart", "Period Start");
//                dgvHistory.Columns.Add("PayPeriodEnd", "Period End");
//                dgvHistory.Columns.Add("Employees", "Employees");
//                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
//                dgvHistory.Columns.Add("Status", "Status");
//                dgvHistory.Columns.Add("GeneratedDate", "Date Generated");

//                DataGridViewButtonColumn btnViewDetails = new DataGridViewButtonColumn
//                {
//                    Name = "ViewDetails",
//                    HeaderText = "Action",
//                    Text = "View Details",
//                    UseColumnTextForButtonValue = true,
//                    Width = 100
//                };
//                dgvHistory.Columns.Add(btnViewDetails);

//                LoadPayrollHistory(dgvHistory);

//                dgvHistory.CellContentClick += (s, args) =>
//                {
//                    if (args.RowIndex < 0) return;

//                    if (dgvHistory.Columns[args.ColumnIndex].Name == "ViewDetails")
//                    {
//                        DateTime periodStart = Convert.ToDateTime(dgvHistory.Rows[args.RowIndex].Cells["PayPeriodStart"].Value);
//                        DateTime periodEnd = Convert.ToDateTime(dgvHistory.Rows[args.RowIndex].Cells["PayPeriodEnd"].Value);
//                        ShowPayrollPeriodDetails(periodStart, periodEnd);
//                    }
//                };

//                dgvHistory.CellFormatting += (s, args) =>
//                {
//                    if (dgvHistory.Columns[args.ColumnIndex].Name == "Status" && args.Value != null)
//                    {
//                        string status = args.Value.ToString();
//                        DataGridViewCell cell = dgvHistory.Rows[args.RowIndex].Cells[args.ColumnIndex];

//                        if (status.ToLower() == "released")
//                        {
//                            cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                            cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        }
//                    }
//                };

//                historyForm.Controls.Add(dgvHistory);
//                historyForm.ShowDialog();

//                UpdateStatus("Status: Ready.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error opening history.");
//            }
//        }
//        private void LoadPayrollHistory(DataGridView dgv)
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    PayPeriodStart,
//                    PayPeriodEnd,
//                    COUNT(DISTINCT EmployeeID) AS EmployeeCount,
//                    SUM(NetPay) AS TotalPayout,
//                    PayrollStatus,
//                    MAX(GeneratedDate) AS GeneratedDate
//                FROM Payroll
//                WHERE PayrollStatus = 'Released'
//                GROUP BY PayPeriodStart, PayPeriodEnd, PayrollStatus
//                ORDER BY PayPeriodStart DESC";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                DateTime periodStart = Convert.ToDateTime(reader["PayPeriodStart"]);
//                                DateTime periodEnd = Convert.ToDateTime(reader["PayPeriodEnd"]);
//                                int employeeCount = Convert.ToInt32(reader["EmployeeCount"]);
//                                decimal totalPayout = Convert.ToDecimal(reader["TotalPayout"]);
//                                string status = reader["PayrollStatus"].ToString();
//                                DateTime generatedDate = reader["GeneratedDate"] != DBNull.Value
//                                    ? Convert.ToDateTime(reader["GeneratedDate"])
//                                    : DateTime.Now;

//                                dgv.Rows.Add(
//                                    periodStart.ToString("yyyy-MM-dd"),
//                                    periodEnd.ToString("yyyy-MM-dd"),
//                                    employeeCount,
//                                    $"₱{totalPayout:N2}",
//                                    status,
//                                    generatedDate.ToString("MMM dd, yyyy hh:mm tt")
//                                );
//                            }
//                        }
//                    }

//                    if (dgv.Rows.Count == 0)
//                    {
//                        MessageBox.Show("No released payroll history found.", "Payroll History",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading payroll history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }
//        private void ShowPayrollPeriodDetails(DateTime periodStart, DateTime periodEnd)
//        {
//            try
//            {
//                Form detailsForm = new Form
//                {
//                    Text = $"Payroll Details - {periodStart:MMM dd} to {periodEnd:MMM dd, yyyy}",
//                    Size = new Size(1000, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvDetails = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false,
//                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
//                };

//                dgvDetails.Columns.Add("EmployeeID", "Emp ID");
//                dgvDetails.Columns.Add("FullName", "Full Name");
//                dgvDetails.Columns.Add("GrossPay", "Gross Pay");
//                dgvDetails.Columns.Add("TotalDeductions", "Deductions");
//                dgvDetails.Columns.Add("NetPay", "Net Pay");
//                dgvDetails.Columns.Add("Status", "Status");

//                DataGridViewButtonColumn btnView = new DataGridViewButtonColumn
//                {
//                    Name = "ViewPayslip",
//                    HeaderText = "Action",
//                    Text = "View",
//                    UseColumnTextForButtonValue = true,
//                    Width = 80
//                };
//                dgvDetails.Columns.Add(btnView);

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    p.EmployeeID,
//                    e.FullName,
//                    p.GrossPay,
//                    p.TotalDeductions,
//                    p.NetPay,
//                    p.PayrollStatus
//                FROM Payroll p
//                INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
//                WHERE p.PayPeriodStart = @PeriodStart 
//                AND p.PayPeriodEnd = @PeriodEnd
//                ORDER BY e.FullName";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@PeriodStart", periodStart);
//                        cmd.Parameters.AddWithValue("@PeriodEnd", periodEnd);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                dgvDetails.Rows.Add(
//                                    reader["EmployeeID"],
//                                    reader["FullName"],
//                                    $"₱{Convert.ToDecimal(reader["GrossPay"]):N2}",
//                                    $"₱{Convert.ToDecimal(reader["TotalDeductions"]):N2}",
//                                    $"₱{Convert.ToDecimal(reader["NetPay"]):N2}",
//                                    reader["PayrollStatus"]
//                                );
//                            }
//                        }
//                    }
//                }

//                dgvDetails.CellContentClick += (s, args) =>
//                {
//                    if (args.RowIndex < 0) return;

//                    if (dgvDetails.Columns[args.ColumnIndex].Name == "ViewPayslip")
//                    {
//                        int empId = Convert.ToInt32(dgvDetails.Rows[args.RowIndex].Cells["EmployeeID"].Value);
//                        string status = dgvDetails.Rows[args.RowIndex].Cells["Status"].Value?.ToString();

//                        PayrollDetailsModal modal = new PayrollDetailsModal(empId, periodStart, periodEnd, status);
//                        modal.ShowDialog();
//                    }
//                };

//                dgvDetails.CellFormatting += (s, args) =>
//                {
//                    if (dgvDetails.Columns[args.ColumnIndex].Name == "Status" && args.Value != null)
//                    {
//                        string status = args.Value.ToString();
//                        DataGridViewCell cell = dgvDetails.Rows[args.RowIndex].Cells[args.ColumnIndex];

//                        if (status.ToLower() == "released")
//                        {
//                            cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                            cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        }
//                    }
//                };

//                detailsForm.Controls.Add(dgvDetails);
//                detailsForm.ShowDialog();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error showing period details: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }
//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to print.", "Print",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            // Check if there are any Generated or Released payrolls
//            bool hasValidPayroll = false;
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                string status = row.Cells["Status"].Value?.ToString()?.ToLower();
//                if (status == "generated" || status == "released")
//                {
//                    hasValidPayroll = true;
//                    break;
//                }
//            }

//            if (!hasValidPayroll)
//            {
//                MessageBox.Show("Payslips can only be printed for Generated or Released payroll.\n\n" +
//                    "Please generate the payroll first.",
//                    "Print Payslips", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Print all payslips for this payroll period?\n\n" +
//                "This will generate payslips for all employees with Generated or Released status.",
//                "Print All Payslips",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    List<PayslipData> payslips = CollectPayslipData();

//                    if (payslips.Count == 0)
//                    {
//                        MessageBox.Show("No payslips available to print.", "Print",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                        return;
//                    }

//                    PayslipPrintPreview previewForm = new PayslipPrintPreview(payslips);
//                    previewForm.ShowDialog();

//                    UpdateStatus($"Status: Print preview closed. {payslips.Count} payslips ready.");
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error preparing payslips for print: {ex.Message}",
//                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    UpdateStatus("Status: Error preparing print.");
//                }
//            }
//        }
//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to export.", "Export",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            SaveFileDialog saveDialog = new SaveFileDialog
//            {
//                Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
//                Title = "Export Payroll Data",
//                FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
//            };

//            if (saveDialog.ShowDialog() == DialogResult.OK)
//            {
//                MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
//                    "Export functionality will be fully implemented in the next update.",
//                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
//            }
//        }
//        private void TxtSearch_TextChanged(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtSearch.Text))
//            {
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    row.Visible = true;
//                }
//                return;
//            }

//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["FullName"].Value == null) continue;

//                row.Visible = row.Cells["FullName"].Value
//                    .ToString()
//                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
//            }
//        }
//        private void UpdateStatus(string message)
//        {
//            if (lblStatus != null)
//                lblStatus.Text = message;
//        }
//        private class PayrollItem
//        {
//            public int EmployeeID { get; set; }
//            public string FullName { get; set; }
//            public string PayrollPeriod { get; set; }
//            public decimal TotalHoursWorked { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal SSSDeduction { get; set; }
//            public decimal PhilHealthDeduction { get; set; }
//            public decimal PagIbigDeduction { get; set; }
//            public decimal MissingTimeLogDeduction { get; set; }
//            public decimal TotalDeductions { get; set; }
//            public decimal NetPay { get; set; }
//            public string Status { get; set; }
//            public int TotalLateDays { get; set; }
//            public int TotalUndertimeDays { get; set; }
//            public int TotalMissingTimeLogs { get; set; }
//        }
//        private class PayrollCalculation
//        {
//            public decimal HourlyRate { get; set; }
//            public decimal SSSDeduction { get; set; }
//            public decimal PhilHealthDeduction { get; set; }
//            public decimal PagIbigDeduction { get; set; }
//        }
//        public class PayslipData
//        {
//            public string EmployeeNo { get; set; }
//            public string EmployeeName { get; set; }
//            public string JobRole { get; set; }
//            public string PayrollPeriod { get; set; }
//            public string PayDate { get; set; }
//            public string PayslipNo { get; set; }
//            public decimal BasicPay { get; set; }
//            public decimal SSSDeduction { get; set; }
//            public decimal PhilHealthDeduction { get; set; }
//            public decimal PagIbigDeduction { get; set; }
//            public decimal MissingTimeLogDeduction { get; set; }
//            public decimal CashAdvance { get; set; }
//            public decimal TotalEarnings { get; set; }
//            public decimal TotalDeductions { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal NetPay { get; set; }
//            public int WorkDays { get; set; }
//            public int PresentDays { get; set; }
//            public int AbsentDays { get; set; }
//            public int LateMinutes { get; set; }
//            public int UndertimeMinutes { get; set; }
//        }
//        public class PayslipPrintPreview : Form
//        {
//            private List<PayslipData> payslips;
//            private PrintDocument printDocument;
//            private PrintPreviewControl printPreviewControl;
//            private int currentPayslipIndex = 0;
//            private int previewPayslipIndex = 0;
//            private Button btnPrint, btnClose, btnPrevious, btnNext;
//            private Label lblPageInfo;

//            public PayslipPrintPreview(List<PayslipData> payslipData)
//            {
//                this.payslips = payslipData;
//                InitializeComponents();
//                SetupPrintDocument();
//                UpdatePreview();
//            }

//            private void InitializeComponents()
//            {
//                this.Text = "Payslip Print Preview";
//                this.Size = new Size(1100, 800);
//                this.StartPosition = FormStartPosition.CenterParent;
//                this.BackColor = Color.White;
//                this.WindowState = FormWindowState.Maximized; // Maximize for better view

//                Panel topPanel = new Panel
//                {
//                    Dock = DockStyle.Top,
//                    Height = 55,
//                    BackColor = Color.FromArgb(45, 52, 54),
//                    Padding = new Padding(8)
//                };

//                btnPrint = new Button
//                {
//                    Text = "Print All",
//                    Size = new Size(95, 38),
//                    Location = new Point(8, 8),
//                    BackColor = Color.FromArgb(94, 148, 255),
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat,
//                    Cursor = Cursors.Hand,
//                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
//                };
//                btnPrint.FlatAppearance.BorderSize = 0;
//                btnPrint.Click += BtnPrint_Click;

//                btnClose = new Button
//                {
//                    Text = "Close",
//                    Size = new Size(95, 38),
//                    Location = new Point(110, 8),
//                    BackColor = Color.FromArgb(231, 76, 60),
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat,
//                    Cursor = Cursors.Hand,
//                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
//                };
//                btnClose.FlatAppearance.BorderSize = 0;
//                btnClose.Click += (s, e) => this.Close();

//                btnPrevious = new Button
//                {
//                    Text = "◄ Previous",
//                    Size = new Size(100, 38),
//                    Location = new Point(220, 8),
//                    BackColor = Color.FromArgb(52, 152, 219),
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat,
//                    Cursor = Cursors.Hand,
//                    Enabled = false,
//                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
//                };
//                btnPrevious.FlatAppearance.BorderSize = 0;
//                btnPrevious.Click += BtnPrevious_Click;

//                btnNext = new Button
//                {
//                    Text = "Next ►",
//                    Size = new Size(100, 38),
//                    Location = new Point(328, 8),
//                    BackColor = Color.FromArgb(52, 152, 219),
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat,
//                    Cursor = Cursors.Hand,
//                    Enabled = payslips.Count > 1,
//                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
//                };
//                btnNext.FlatAppearance.BorderSize = 0;
//                btnNext.Click += BtnNext_Click;

//                lblPageInfo = new Label
//                {
//                    Text = $"Payslip 1 of {payslips.Count}",
//                    AutoSize = true,
//                    Location = new Point(445, 18),
//                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
//                    ForeColor = Color.White
//                };

//                topPanel.Controls.Add(btnPrint);
//                topPanel.Controls.Add(btnClose);
//                topPanel.Controls.Add(btnPrevious);
//                topPanel.Controls.Add(btnNext);
//                topPanel.Controls.Add(lblPageInfo);

//                printPreviewControl = new PrintPreviewControl
//                {
//                    Dock = DockStyle.Fill,
//                    Zoom = 1.3, // Increased zoom for better visibility
//                    AutoZoom = false
//                };

//                this.Controls.Add(printPreviewControl);
//                this.Controls.Add(topPanel);
//            }

//            private void BtnPrevious_Click(object sender, EventArgs e)
//            {
//                if (previewPayslipIndex > 0)
//                {
//                    previewPayslipIndex--;
//                    UpdatePreview();
//                }
//            }

//            private void BtnNext_Click(object sender, EventArgs e)
//            {
//                if (previewPayslipIndex < payslips.Count - 1)
//                {
//                    previewPayslipIndex++;
//                    UpdatePreview();
//                }
//            }

//            private void UpdatePreview()
//            {
//                btnPrevious.Enabled = previewPayslipIndex > 0;
//                btnNext.Enabled = previewPayslipIndex < payslips.Count - 1;
//                lblPageInfo.Text = $"Payslip {previewPayslipIndex + 1} of {payslips.Count}";
//                currentPayslipIndex = previewPayslipIndex;
//                printPreviewControl.InvalidatePreview();
//            }

//            private void SetupPrintDocument()
//            {
//                printDocument = new PrintDocument();
//                printDocument.DefaultPageSettings.PaperSize = new PaperSize("Half A4",
//                    (int)(8.27 * 100), (int)(5.85 * 100));
//                printDocument.DefaultPageSettings.Margins = new Margins(30, 30, 30, 30);
//                printDocument.PrintPage += PrintDocument_PrintPage;
//                printPreviewControl.Document = printDocument;
//            }

//            private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
//            {
//                if (currentPayslipIndex >= payslips.Count)
//                {
//                    e.HasMorePages = false;
//                    return;
//                }

//                PayslipData payslip = payslips[currentPayslipIndex];
//                Graphics g = e.Graphics;

//                // Larger fonts
//                Font headerFont = new Font("Courier New", 10, FontStyle.Bold);
//                Font normalFont = new Font("Courier New", 9, FontStyle.Regular);
//                Font smallFont = new Font("Courier New", 8, FontStyle.Regular);
//                Font titleFont = new Font("Courier New", 12, FontStyle.Bold);
//                Font netPayFont = new Font("Courier New", 10, FontStyle.Bold);

//                Brush blackBrush = Brushes.Black;
//                Pen borderPen = new Pen(Color.Black, 2); // Thicker border

//                int leftMargin = 50;
//                int rightMargin = e.MarginBounds.Right - 30;
//                int contentWidth = rightMargin - leftMargin;

//                int y = 40;
//                int startY = y;

//                int contentHeight = CalculateContentHeight(payslip);

//                Rectangle borderRect = new Rectangle(leftMargin - 15, startY - 15,
//                    contentWidth + 30, contentHeight + 30);
//                g.DrawRectangle(borderPen, borderRect);

//                // Company Header
//                g.DrawString("JEFF & JESS HARDWARE & CONSTRUCTION SUPPLIES",
//                    headerFont, blackBrush, leftMargin, y);
//                y += 18;
//                g.DrawString("Blk1 lot 7EVR road Brgy.Lawang Pari, CSJDM, Bulacan",
//                    smallFont, blackBrush, leftMargin, y);
//                y += 14;
//                g.DrawString("TIN: 123-456-789-000", smallFont, blackBrush, leftMargin, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Title
//                string title = "PAYSLIP";
//                SizeF titleSize = g.MeasureString(title, titleFont);
//                g.DrawString(title, titleFont, blackBrush,
//                    leftMargin + (contentWidth - titleSize.Width) / 2, y);
//                y += 25;

//                // Payroll Period
//                g.DrawString($"Payroll Period: {payslip.PayrollPeriod}   Pay Date: {payslip.PayDate}",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 15;
//                g.DrawString($"Payslip No: {payslip.PayslipNo}", normalFont, blackBrush, leftMargin, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Employee Info
//                g.DrawString($"Employee No : {payslip.EmployeeNo}", normalFont, blackBrush, leftMargin, y);
//                y += 15;
//                g.DrawString($"Employee Name: {payslip.EmployeeName}  Pay Method      : Cash",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 15;
//                g.DrawString($"Job Role    : {payslip.JobRole}", normalFont, blackBrush, leftMargin, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Earnings and Deductions Header
//                g.DrawString("EARNINGS", normalFont, blackBrush, leftMargin, y);
//                g.DrawString("DEDUCTIONS", normalFont, blackBrush, leftMargin + 300, y);
//                y += 15;
//                g.DrawString(new string('-', 60), normalFont, blackBrush, leftMargin, y);
//                y += 17;

//                // Earnings Column
//                int earningsY = y;
//                g.DrawString($"Basic Pay ({payslip.WorkDays} days)", normalFont, blackBrush, leftMargin, earningsY);
//                g.DrawString($"₱{payslip.BasicPay:N2}", normalFont, blackBrush, leftMargin + 180, earningsY);

//                // Deductions Column
//                int deductionsY = y;
//                g.DrawString("SSS", normalFont, blackBrush, leftMargin + 300, deductionsY);
//                g.DrawString($"₱{payslip.SSSDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
//                deductionsY += 15;

//                g.DrawString("PhilHealth", normalFont, blackBrush, leftMargin + 300, deductionsY);
//                g.DrawString($"₱{payslip.PhilHealthDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
//                deductionsY += 15;

//                g.DrawString("Pag-IBIG", normalFont, blackBrush, leftMargin + 300, deductionsY);
//                g.DrawString($"₱{payslip.PagIbigDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
//                deductionsY += 15;

//                if (payslip.MissingTimeLogDeduction > 0)
//                {
//                    g.DrawString("Missing Time Logs", normalFont, blackBrush, leftMargin + 300, deductionsY);
//                    g.DrawString($"₱{payslip.MissingTimeLogDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
//                    deductionsY += 15;
//                }

//                if (payslip.CashAdvance > 0)
//                {
//                    g.DrawString("Cash Advance", normalFont, blackBrush, leftMargin + 300, deductionsY);
//                    g.DrawString($"₱{payslip.CashAdvance:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
//                    deductionsY += 15;
//                }

//                y = Math.Max(earningsY, deductionsY) + 20;

//                // Totals
//                g.DrawString($"TOTAL EARNINGS           ₱{payslip.TotalEarnings:N2}",
//                    normalFont, blackBrush, leftMargin, y);
//                g.DrawString($"TOTAL DEDUCTIONS ₱{payslip.TotalDeductions:N2}",
//                    normalFont, blackBrush, leftMargin + 300, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Summary Section
//                g.DrawString($"GROSS PAY        :  ₱{payslip.GrossPay:N2}",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 15;
//                g.DrawString($"TOTAL DEDUCTIONS : ₱{payslip.TotalDeductions:N2}",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 20;

//                decimal netPay = payslip.GrossPay - payslip.TotalDeductions;
//                g.DrawString($"NET PAY          : ₱{netPay:N2}",
//                    netPayFont, blackBrush, leftMargin, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Attendance Section
//                g.DrawString($"Attendance: Work Days {payslip.WorkDays} | Present {payslip.PresentDays} | Absent {payslip.AbsentDays}",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 15;
//                g.DrawString($"Late: {payslip.LateMinutes} mins | Undertime: {payslip.UndertimeMinutes} mins",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Footer
//                g.DrawString("Prepared By: JeffnJessHRMgmt System", smallFont, blackBrush, leftMargin, y);
//                y += 12;
//                g.DrawString($"Generated On: {DateTime.Now:MMM dd, yyyy hh:mm tt}",
//                    smallFont, blackBrush, leftMargin, y);
//                y += 12;
//                g.DrawString("This is a system-generated payslip.", smallFont, blackBrush, leftMargin, y);

//                currentPayslipIndex++;
//                e.HasMorePages = currentPayslipIndex < payslips.Count;
//            }

//            private int CalculateContentHeight(PayslipData payslip)
//            {
//                int height = 0;

//                // Header section
//                height += 18 + 14 + 20 + 15;

//                // Title section
//                height += 25 + 15 + 15 + 20 + 15;

//                // Employee info
//                height += 15 + 15 + 15 + 20 + 15;

//                // Earnings/Deductions header
//                height += 15 + 15 + 17;

//                // Deductions count
//                int deductionLines = 3;
//                if (payslip.MissingTimeLogDeduction > 0) deductionLines++;
//                if (payslip.CashAdvance > 0) deductionLines++;

//                height += Math.Max(1, deductionLines) * 15 + 20;

//                // Totals
//                height += 20 + 15;

//                // Summary
//                height += 15 + 15 + 20 + 20 + 15;

//                // Attendance
//                height += 15 + 15 + 20 + 15;

//                // Footer
//                height += 12 + 12 + 12;

//                return height;
//            }

//            private void BtnPrint_Click(object sender, EventArgs e)
//            {
//                try
//                {
//                    PrintDialog printDialog = new PrintDialog();
//                    printDialog.Document = printDocument;

//                    if (printDialog.ShowDialog() == DialogResult.OK)
//                    {
//                        currentPayslipIndex = 0;
//                        printDocument.Print();
//                        MessageBox.Show($"Successfully printed {payslips.Count} payslip(s).",
//                            "Print Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error printing: {ex.Message}", "Print Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }
//    }
//}


//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Drawing.Printing;
//using System.Linq;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Payroll : UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;MultipleActiveResultSets=True;";

//        private const decimal MISSING_TIMELOG_PENALTY = 50m;
//        public Payroll()
//        {
//            InitializeComponent();
//            InitializeGrid();
//            HookEvents();
//            UpdateStatus("Status: Waiting...");
//        }
//        private void InitializeGrid()
//        {
//            if (dgvPayroll == null) return;

//            dgvPayroll.Columns.Clear();

//            dgvPayroll.Columns.Add("EmpID", "Emp ID");
//            dgvPayroll.Columns.Add("FullName", "Full Name");
//            dgvPayroll.Columns.Add("PayrollPeriod", "Payroll Period");
//            dgvPayroll.Columns.Add("TotalHoursWorked", "Total Hours Worked");
//            dgvPayroll.Columns.Add("GrossPay", "Gross Pay");
//            dgvPayroll.Columns.Add("TotalDeductions", "Total Deductions");
//            dgvPayroll.Columns.Add("NetPay", "Net Pay");
//            dgvPayroll.Columns.Add("Status", "Status");

//            DataGridViewButtonColumn btnView = new DataGridViewButtonColumn();
//            btnView.Name = "Action";
//            btnView.HeaderText = "Action";
//            btnView.Text = "View";
//            btnView.UseColumnTextForButtonValue = true;
//            dgvPayroll.Columns.Add(btnView);

//            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvPayroll.ReadOnly = false;
//            dgvPayroll.Columns["EmpID"].ReadOnly = true;
//            dgvPayroll.Columns["FullName"].ReadOnly = true;
//            dgvPayroll.Columns["PayrollPeriod"].ReadOnly = true;
//            dgvPayroll.Columns["TotalHoursWorked"].ReadOnly = true;
//            dgvPayroll.Columns["GrossPay"].ReadOnly = true;
//            dgvPayroll.Columns["TotalDeductions"].ReadOnly = true;
//            dgvPayroll.Columns["NetPay"].ReadOnly = true;
//            dgvPayroll.Columns["Status"].ReadOnly = true;
//            dgvPayroll.Columns["Action"].ReadOnly = true;

//            dgvPayroll.AllowUserToAddRows = false;
//            dgvPayroll.MultiSelect = false;
//            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

//            // Only hook CellFormatting here, CellContentClick will be hooked in HookEvents()
//            dgvPayroll.CellFormatting += DgvPayroll_CellFormatting;
//        }
//        private void DgvPayroll_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
//        {
//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
//            {
//                string status = e.Value.ToString();
//                DataGridViewCell cell = dgvPayroll.Rows[e.RowIndex].Cells[e.ColumnIndex];

//                switch (status.ToLower())
//                {
//                    case "draft":
//                        cell.Style.BackColor = Color.FromArgb(255, 243, 205);
//                        cell.Style.ForeColor = Color.FromArgb(133, 100, 4);
//                        break;
//                    case "generated":
//                        cell.Style.BackColor = Color.FromArgb(219, 234, 254);
//                        cell.Style.ForeColor = Color.FromArgb(30, 64, 175);
//                        break;
//                    case "released":
//                        cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                        cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        break;
//                }
//            }
//        }
//        private void DgvPayroll_CellContentClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Action")
//            {
//                int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//                string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//                DateTime dateFrom = dtpFrom.Value.Date;
//                DateTime dateTo = dtpTo.Value.Date;

//                PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//                if (modal.ShowDialog() == DialogResult.OK)
//                {
//                    BtnLoadData_Click(sender, e);
//                }
//            }
//        }
//        private void HookEvents()
//        {
//            if (btnLoadData != null)
//                btnLoadData.Click += BtnLoadData_Click;

//            if (btnGenerate != null)
//                btnGenerate.Click += BtnGenerate_Click;

//            if (btnViewPast != null)
//                btnViewPast.Click += BtnViewPast_Click;

//            if (btnPrint != null)
//                btnPrint.Click += BtnPrint_Click;

//            if (btnExport != null)
//                btnExport.Click += BtnExport_Click;

//            if (btnRelease != null)
//                btnRelease.Click += BtnRelease_Click;

//            if (txtSearch != null)
//                txtSearch.TextChanged += TxtSearch_TextChanged;

//            if (dgvPayroll != null)
//            {
//                dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;
//                dgvPayroll.CellDoubleClick += DgvPayroll_CellDoubleClick;
//            }
//        }
//        private void BtnLoadData_Click(object sender, EventArgs e)
//        {
//            if (dtpFrom == null || dtpTo == null)
//            {
//                MessageBox.Show("Date pickers not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }

//            DateTime startDate = dtpFrom.Value.Date;
//            DateTime endDate = dtpTo.Value.Date;

//            TimeSpan span = endDate - startDate;
//            if (span.Days != 6)
//            {
//                MessageBox.Show("Payroll period must be exactly 7 days (from-to date range).",
//                    "Invalid Period", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            UpdateStatus("Status: Loading payroll data...");

//            try
//            {
//                var payrollData = LoadPayrollData(startDate, endDate);

//                dgvPayroll.Rows.Clear();
//                decimal totalPayout = 0;
//                int employeeCount = 0;

//                foreach (var p in payrollData)
//                {
//                    dgvPayroll.Rows.Add(
//                        p.EmployeeID,
//                        p.FullName,
//                        p.PayrollPeriod,
//                        FormatHours(p.TotalHoursWorked),
//                        $"₱{p.GrossPay:N2}",
//                        $"₱{p.TotalDeductions:N2}",
//                        $"₱{p.NetPay:N2}",
//                        p.Status
//                    );

//                    totalPayout += p.NetPay;
//                    employeeCount++;
//                }

//                if (lblTotal != null)
//                    lblTotal.Text = $"Total Employees: {employeeCount} | Total Payout: ₱{totalPayout:N2}";

//                UpdateStatus($"Status: Loaded {employeeCount} employee records for {startDate:MM/dd/yyyy} - {endDate:MM/dd/yyyy}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error loading data.");
//            }
//        }
//        private List<PayrollItem> LoadPayrollData(DateTime startDate, DateTime endDate)
//        {
//            var payrollItems = new List<PayrollItem>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    e.EmployeeID,
//                    e.FullName,
//                    jr.DailyRate,
//                    ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHoursWorked,
//                    ISNULL(SUM(CASE WHEN a.IsLate = 1 THEN 1 ELSE 0 END), 0) AS TotalLateDays,
//                    ISNULL(SUM(CASE WHEN a.IsUndertime = 1 THEN 1 ELSE 0 END), 0) AS TotalUndertimeDays,
//                    ISNULL(SUM(ISNULL(a.MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs,
//                    p.PayrollStatus
//                FROM Employees e
//                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                    AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
//                LEFT JOIN Payroll p ON e.EmployeeID = p.EmployeeID
//                    AND p.PayPeriodStart = @StartDate 
//                    AND p.PayPeriodEnd = @EndDate
//                WHERE e.EmploymentStatus = 'Active'
//                GROUP BY e.EmployeeID, e.FullName, jr.DailyRate, p.PayrollStatus
//                ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                int empId = Convert.ToInt32(reader["EmployeeID"]);
//                                string fullName = reader["FullName"].ToString();
//                                decimal dailyRate = reader["DailyRate"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["DailyRate"])
//                                    : 500m;
//                                decimal totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value
//                                    ? Convert.ToDecimal(reader["TotalHoursWorked"])
//                                    : 0m;
//                                int totalLateDays = Convert.ToInt32(reader["TotalLateDays"]);
//                                int totalUndertimeDays = Convert.ToInt32(reader["TotalUndertimeDays"]);
//                                int totalMissingTimeLogs = Convert.ToInt32(reader["TotalMissingTimeLogs"]);

//                                // Get status from database, default to "Draft" if null
//                                string status = reader["PayrollStatus"] != DBNull.Value
//                                    ? reader["PayrollStatus"].ToString()
//                                    : "Draft";

//                                // Calculate weekly gross pay
//                                decimal weeklyGrossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

//                                // Calculate monthly salary for statutory calculations (26 working days)
//                                decimal monthlySalary = dailyRate * 26m;

//                                // Determine which week of the month (1-4)
//                                int weekNumber = DetermineWeekOfMonth(startDate, endDate);
//                                bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

//                                // Calculate monthly contributions
//                                decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
//                                decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//                                decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

//                                // Divide into weekly with centavo adjustment
//                                decimal weeklySss = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek);
//                                decimal weeklyPhilHealth = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek);
//                                decimal weeklyPagIbig = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek);

//                                // Calculate missing time log penalty
//                                decimal missingTimeLogDeduction = totalMissingTimeLogs * MISSING_TIMELOG_PENALTY;

//                                // Total deductions
//                                decimal totalDeductions = weeklySss + weeklyPhilHealth + weeklyPagIbig + missingTimeLogDeduction;

//                                // Net pay
//                                decimal netPay = weeklyGrossPay - totalDeductions;

//                                string payrollPeriod = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";

//                                payrollItems.Add(new PayrollItem
//                                {
//                                    EmployeeID = empId,
//                                    FullName = fullName,
//                                    PayrollPeriod = payrollPeriod,
//                                    TotalHoursWorked = totalHoursWorked,
//                                    GrossPay = weeklyGrossPay,
//                                    SSSDeduction = weeklySss,
//                                    PhilHealthDeduction = weeklyPhilHealth,
//                                    PagIbigDeduction = weeklyPagIbig,
//                                    MissingTimeLogDeduction = missingTimeLogDeduction,
//                                    TotalDeductions = totalDeductions,
//                                    NetPay = netPay,
//                                    Status = status,
//                                    TotalLateDays = totalLateDays,
//                                    TotalUndertimeDays = totalUndertimeDays,
//                                    TotalMissingTimeLogs = totalMissingTimeLogs
//                                });
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Database error: {ex.Message}");
//            }

//            return payrollItems;
//        }
//        private List<PayslipData> CollectPayslipData()
//        {
//            List<PayslipData> payslips = new List<PayslipData>();
//            DateTime startDate = dtpFrom.Value.Date;
//            DateTime endDate = dtpTo.Value.Date;

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    e.EmployeeID,
//                    e.FullName,
//                    jr.JobTitle,
//                    p.GrossPay,
//                    p.SSSDeduction,
//                    p.PhilHealthDeduction,
//                    p.PagIBIGDeduction,
//                    p.TotalDeductions,
//                    p.NetPay,
//                    p.PayrollStatus,
//                    p.GeneratedDate,
//                    p.PayrollID,
//                    ISNULL(SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END), 0) AS PresentDays,
//                    ISNULL(SUM(CASE WHEN a.Status = 'Absent' THEN 1 ELSE 0 END), 0) AS AbsentDays,
//                    ISNULL(SUM(ISNULL(a.LateMinutes, 0)), 0) AS TotalLateMinutes,
//                    ISNULL(SUM(ISNULL(a.UndertimeHours, 0) * 60), 0) AS TotalUndertimeMinutes,
//                    ISNULL(SUM(ISNULL(a.MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs
//                FROM Payroll p
//                INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
//                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
//                    AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
//                WHERE p.PayPeriodStart = @StartDate 
//                AND p.PayPeriodEnd = @EndDate
//                AND (p.PayrollStatus = 'Generated' OR p.PayrollStatus = 'Released')
//                GROUP BY e.EmployeeID, e.FullName, jr.JobTitle, p.GrossPay,
//                    p.SSSDeduction, p.PhilHealthDeduction, p.PagIBIGDeduction,
//                    p.TotalDeductions, p.NetPay, p.PayrollStatus, p.GeneratedDate, p.PayrollID
//                ORDER BY e.EmployeeID";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                int employeeId = Convert.ToInt32(reader["EmployeeID"]);
//                                int payrollId = Convert.ToInt32(reader["PayrollID"]);
//                                int presentDays = Convert.ToInt32(reader["PresentDays"]);
//                                int totalMissingTimeLogs = Convert.ToInt32(reader["TotalMissingTimeLogs"]);
//                                decimal missingTimeLogDeduction = totalMissingTimeLogs * MISSING_TIMELOG_PENALTY;

//                                PayslipData payslip = new PayslipData
//                                {
//                                    EmployeeNo = $"EMP-{employeeId:D5}",
//                                    EmployeeName = reader["FullName"].ToString(),
//                                    JobRole = reader["JobTitle"] != DBNull.Value ? reader["JobTitle"].ToString() : "N/A",
//                                    PayrollPeriod = $"{startDate:MMM dd} – {endDate:MMM dd, yyyy}",
//                                    PayDate = endDate.AddDays(5).ToString("MMM dd, yyyy"),
//                                    PayslipNo = $"PS-{DateTime.Now.Year}-{payrollId:D5}",
//                                    BasicPay = Convert.ToDecimal(reader["GrossPay"]),
//                                    SSSDeduction = Convert.ToDecimal(reader["SSSDeduction"]),
//                                    PhilHealthDeduction = Convert.ToDecimal(reader["PhilHealthDeduction"]),
//                                    PagIbigDeduction = Convert.ToDecimal(reader["PagIBIGDeduction"]),
//                                    MissingTimeLogDeduction = missingTimeLogDeduction,
//                                    CashAdvance = 0,
//                                    TotalEarnings = Convert.ToDecimal(reader["GrossPay"]),
//                                    TotalDeductions = Convert.ToDecimal(reader["TotalDeductions"]),
//                                    GrossPay = Convert.ToDecimal(reader["GrossPay"]),
//                                    NetPay = Convert.ToDecimal(reader["NetPay"]),
//                                    WorkDays = 7,
//                                    PresentDays = presentDays,
//                                    AbsentDays = Convert.ToInt32(reader["AbsentDays"]),
//                                    LateMinutes = Convert.ToInt32(reader["TotalLateMinutes"]),
//                                    UndertimeMinutes = Convert.ToInt32(reader["TotalUndertimeMinutes"])
//                                };
//                                payslips.Add(payslip);
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Error collecting payslip data: {ex.Message}");
//            }
//            return payslips;
//        }
//        private decimal CalculateGrossPay(decimal totalHoursWorked, decimal dailyRate)
//        {
//            const int hoursPerDay = 8;

//            decimal hourlyRate = dailyRate / hoursPerDay;
//            decimal minuteRate = hourlyRate / 60;

//            int wholeHours = (int)totalHoursWorked;
//            decimal fractionalHours = totalHoursWorked - wholeHours;
//            int workedMinutes = (int)(fractionalHours * 60);

//            decimal wholeHoursPay = wholeHours * hourlyRate;
//            decimal minutePay = workedMinutes * minuteRate;

//            decimal totalPay = wholeHoursPay + minutePay;

//            return Math.Round(totalPay, 2);
//        }
//        private decimal CalculateMonthlySSSEmployeeShare(decimal monthlySalary)
//        {
//            decimal msc = 0;

//            if (monthlySalary < 4250m) msc = 4000m;
//            else if (monthlySalary < 4750m) msc = 4500m;
//            else if (monthlySalary < 5250m) msc = 5000m;
//            else if (monthlySalary < 5750m) msc = 5500m;
//            else if (monthlySalary < 6250m) msc = 6000m;
//            else if (monthlySalary < 6750m) msc = 6500m;
//            else if (monthlySalary < 7250m) msc = 7000m;
//            else if (monthlySalary < 7750m) msc = 7500m;
//            else if (monthlySalary < 8250m) msc = 8000m;
//            else if (monthlySalary < 8750m) msc = 8500m;
//            else if (monthlySalary < 9250m) msc = 9000m;
//            else if (monthlySalary < 9750m) msc = 9500m;
//            else if (monthlySalary < 10250m) msc = 10000m;
//            else if (monthlySalary < 10750m) msc = 10500m;
//            else if (monthlySalary < 11250m) msc = 11000m;
//            else if (monthlySalary < 11750m) msc = 11500m;
//            else if (monthlySalary < 12250m) msc = 12000m;
//            else if (monthlySalary < 12750m) msc = 12500m;
//            else if (monthlySalary < 13250m) msc = 13000m;
//            else if (monthlySalary < 13750m) msc = 13500m;
//            else if (monthlySalary < 14250m) msc = 14000m;
//            else if (monthlySalary < 14750m) msc = 14500m;
//            else if (monthlySalary < 15250m) msc = 15000m;
//            else if (monthlySalary < 15750m) msc = 15500m;
//            else if (monthlySalary < 16250m) msc = 16000m;
//            else if (monthlySalary < 16750m) msc = 16500m;
//            else if (monthlySalary < 17250m) msc = 17000m;
//            else if (monthlySalary < 17750m) msc = 17500m;
//            else if (monthlySalary < 18250m) msc = 18000m;
//            else if (monthlySalary < 18750m) msc = 18500m;
//            else if (monthlySalary < 19250m) msc = 19000m;
//            else if (monthlySalary < 19750m) msc = 19500m;
//            else if (monthlySalary < 20250m) msc = 20000m;
//            else if (monthlySalary < 20750m) msc = 20500m;
//            else if (monthlySalary < 21250m) msc = 21000m;
//            else if (monthlySalary < 21750m) msc = 21500m;
//            else if (monthlySalary < 22250m) msc = 22000m;
//            else if (monthlySalary < 22750m) msc = 22500m;
//            else if (monthlySalary < 23250m) msc = 23000m;
//            else if (monthlySalary < 23750m) msc = 23500m;
//            else if (monthlySalary < 24250m) msc = 24000m;
//            else if (monthlySalary < 24750m) msc = 24500m;
//            else if (monthlySalary < 25250m) msc = 25000m;
//            else if (monthlySalary < 25750m) msc = 25500m;
//            else if (monthlySalary < 26250m) msc = 26000m;
//            else if (monthlySalary < 26750m) msc = 26500m;
//            else if (monthlySalary < 27250m) msc = 27000m;
//            else if (monthlySalary < 27750m) msc = 27500m;
//            else if (monthlySalary < 28250m) msc = 28000m;
//            else if (monthlySalary < 28750m) msc = 28500m;
//            else if (monthlySalary < 29250m) msc = 29000m;
//            else if (monthlySalary >= 29750m) msc = 30000m;
//            else msc = 29500m;

//            return Math.Round(msc * 0.05m, 2);
//        }
//        private decimal CalculateMonthlyPhilHealthEmployeeShare(decimal monthlySalary)
//        {
//            decimal baseSalary = monthlySalary;

//            if (baseSalary < 10000m)
//                baseSalary = 10000m;
//            else if (baseSalary > 100000m)
//                baseSalary = 100000m;

//            return Math.Round(baseSalary * 0.025m, 2);
//        }
//        private decimal CalculateMonthlyPagIbigEmployeeShare(decimal monthlySalary)
//        {
//            decimal baseSalary = monthlySalary;

//            if (baseSalary > 10000m)
//                baseSalary = 10000m;

//            return Math.Round(baseSalary * 0.02m, 2);
//        }
//        private decimal DivideIntoWeeks(decimal monthlyAmount, int weekNumber, bool isFinalWeek)
//        {
//            if (isFinalWeek)
//            {
//                decimal regularWeeklyAmount = Math.Floor((monthlyAmount / 4m) * 100) / 100;
//                decimal threeWeeksTotal = regularWeeklyAmount * 3m;
//                decimal finalWeekAmount = monthlyAmount - threeWeeksTotal;
//                return Math.Round(finalWeekAmount, 2);
//            }
//            else
//            {
//                return Math.Floor((monthlyAmount / 4m) * 100) / 100;
//            }
//        }
//        private string FormatHours(decimal hours)
//        {
//            int wholeHours = (int)hours;
//            int minutes = (int)((hours - wholeHours) * 60);
//            return $"{wholeHours}h {minutes}m";
//        }
//        private int DetermineWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            int dayOfMonth = startDate.Day;

//            if (dayOfMonth <= 7)
//                return 1;
//            else if (dayOfMonth <= 14)
//                return 2;
//            else if (dayOfMonth <= 21)
//                return 3;
//            else
//                return 4;
//        }
//        private bool IsFinalWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            int lastDayOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);
//            DateTime lastDate = new DateTime(endDate.Year, endDate.Month, lastDayOfMonth);
//            return endDate >= lastDate;
//        }
//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("Please load payroll data first.", "Generate Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Generate payroll for all employees?\n\n" +
//                "This will:\n" +
//                "- Save payroll records to database\n" +
//                "- Change status from Draft to Generated\n" +
//                "- Lock most editing capabilities",
//                "Confirm Generate",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    int processedCount = 0;
//                    int errorCount = 0;

//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        conn.Open();

//                        foreach (DataGridViewRow row in dgvPayroll.Rows)
//                        {
//                            string currentStatus = row.Cells["Status"].Value?.ToString() ?? "Draft";

//                            // Only process Draft records
//                            if (currentStatus.ToLower() != "draft")
//                                continue;

//                            try
//                            {
//                                int empId = Convert.ToInt32(row.Cells["EmpID"].Value);

//                                // Get payroll data for this employee
//                                decimal grossPay = decimal.Parse(row.Cells["GrossPay"].Value.ToString().Replace("₱", "").Replace(",", ""));
//                                decimal totalDeductions = decimal.Parse(row.Cells["TotalDeductions"].Value.ToString().Replace("₱", "").Replace(",", ""));
//                                decimal netPay = decimal.Parse(row.Cells["NetPay"].Value.ToString().Replace("₱", "").Replace(",", ""));

//                                // Get hours worked
//                                string hoursText = row.Cells["TotalHoursWorked"].Value.ToString();
//                                decimal totalHoursWorked = ParseHoursFromText(hoursText);

//                                // Calculate individual components (retrieve from database or recalculate)
//                                var calculations = RecalculateEmployeePayroll(conn, empId, dtpFrom.Value.Date, dtpTo.Value.Date);

//                                // Check if record exists
//                                int? existingPayrollId = GetPayrollId(conn, empId, dtpFrom.Value.Date, dtpTo.Value.Date);

//                                if (existingPayrollId.HasValue)
//                                {
//                                    // Update existing record to Generated status
//                                    string updateQuery = @"
//                                        UPDATE Payroll SET 
//                                            PayrollStatus = 'Generated',
//                                            GeneratedDate = @GeneratedDate
//                                        WHERE PayrollID = @PayrollID";

//                                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
//                                    {
//                                        cmd.Parameters.AddWithValue("@GeneratedDate", DateTime.Now);
//                                        cmd.Parameters.AddWithValue("@PayrollID", existingPayrollId.Value);
//                                        cmd.ExecuteNonQuery();
//                                    }
//                                }
//                                else
//                                {
//                                    // Create new payroll record with Generated status
//                                    string insertQuery = @"
//                                        INSERT INTO Payroll (
//                                            EmployeeID, PayPeriodStart, PayPeriodEnd, TotalHoursWorked,
//                                            HourlyRate, GrossPay, SSSDeduction, PhilHealthDeduction,
//                                            PagIBIGDeduction, AdjustmentDeductions, AdjustmentRemarks,
//                                            TotalDeductions, NetPay, PayrollStatus, GeneratedDate
//                                        ) VALUES (
//                                            @EmployeeID, @PayPeriodStart, @PayPeriodEnd, @TotalHoursWorked,
//                                            @HourlyRate, @GrossPay, @SSSDeduction, @PhilHealthDeduction,
//                                            @PagIBIGDeduction, @AdjustmentDeductions, @AdjustmentRemarks,
//                                            @TotalDeductions, @NetPay, 'Generated', @GeneratedDate
//                                        )";

//                                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
//                                    {
//                                        cmd.Parameters.AddWithValue("@EmployeeID", empId);
//                                        cmd.Parameters.AddWithValue("@PayPeriodStart", dtpFrom.Value.Date);
//                                        cmd.Parameters.AddWithValue("@PayPeriodEnd", dtpTo.Value.Date);
//                                        cmd.Parameters.AddWithValue("@TotalHoursWorked", totalHoursWorked);
//                                        cmd.Parameters.AddWithValue("@HourlyRate", calculations.HourlyRate);
//                                        cmd.Parameters.AddWithValue("@GrossPay", grossPay);
//                                        cmd.Parameters.AddWithValue("@SSSDeduction", calculations.SSSDeduction);
//                                        cmd.Parameters.AddWithValue("@PhilHealthDeduction", calculations.PhilHealthDeduction);
//                                        cmd.Parameters.AddWithValue("@PagIBIGDeduction", calculations.PagIbigDeduction);
//                                        cmd.Parameters.AddWithValue("@AdjustmentDeductions", 0);
//                                        cmd.Parameters.AddWithValue("@AdjustmentRemarks", DBNull.Value);
//                                        cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
//                                        cmd.Parameters.AddWithValue("@NetPay", netPay);
//                                        cmd.Parameters.AddWithValue("@GeneratedDate", DateTime.Now);
//                                        cmd.ExecuteNonQuery();
//                                    }
//                                }

//                                // Update grid status
//                                row.Cells["Status"].Value = "Generated";
//                                processedCount++;
//                            }
//                            catch (Exception ex)
//                            {
//                                errorCount++;
//                                System.Diagnostics.Debug.WriteLine($"Error processing employee {row.Cells["EmpID"].Value}: {ex.Message}");
//                            }
//                        }
//                    }

//                    UpdateStatus($"Status: Payroll generated successfully. Processed: {processedCount}, Errors: {errorCount}");

//                    string message = $"Payroll has been generated successfully!\n\nProcessed: {processedCount} employees";
//                    if (errorCount > 0)
//                        message += $"\nErrors: {errorCount} employees (check logs for details)";

//                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error generating payroll: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    UpdateStatus("Status: Error generating payroll.");
//                }
//            }
//        }
//        private decimal ParseHoursFromText(string hoursText)
//        {
//            // Parse "Xh Ym" format
//            try
//            {
//                var parts = hoursText.Split(new[] { 'h', 'm' }, StringSplitOptions.RemoveEmptyEntries);
//                int hours = int.Parse(parts[0].Trim());
//                int minutes = parts.Length > 1 ? int.Parse(parts[1].Trim()) : 0;
//                return hours + (minutes / 60m);
//            }
//            catch
//            {
//                return 0;
//            }
//        }
//        private int? GetPayrollId(SqlConnection conn, int employeeId, DateTime startDate, DateTime endDate)
//        {
//            string query = @"SELECT PayrollID FROM Payroll 
//                           WHERE EmployeeID = @EmployeeID 
//                           AND PayPeriodStart = @StartDate 
//                           AND PayPeriodEnd = @EndDate";

//            using (SqlCommand cmd = new SqlCommand(query, conn))
//            {
//                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
//                cmd.Parameters.AddWithValue("@StartDate", startDate);
//                cmd.Parameters.AddWithValue("@EndDate", endDate);

//                object result = cmd.ExecuteScalar();
//                return result != null ? (int?)Convert.ToInt32(result) : null;
//            }
//        }
//        private PayrollCalculation RecalculateEmployeePayroll(SqlConnection conn, int employeeId, DateTime startDate, DateTime endDate)
//        {
//            // Get employee's daily rate
//            decimal dailyRate = 500m;
//            string rateQuery = @"SELECT jr.DailyRate FROM Employees e 
//                                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID 
//                                WHERE e.EmployeeID = @EmployeeID";

//            using (SqlCommand cmd = new SqlCommand(rateQuery, conn))
//            {
//                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
//                object result = cmd.ExecuteScalar();
//                if (result != null && result != DBNull.Value)
//                    dailyRate = Convert.ToDecimal(result);
//            }

//            decimal monthlySalary = dailyRate * 26m;
//            int weekNumber = DetermineWeekOfMonth(startDate, endDate);
//            bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

//            decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
//            decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//            decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

//            return new PayrollCalculation
//            {
//                HourlyRate = dailyRate / 8m,
//                SSSDeduction = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek),
//                PhilHealthDeduction = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek),
//                PagIbigDeduction = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek)
//            };
//        }
//        private void BtnRelease_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to release.", "Release Payroll",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            bool hasGenerated = false;
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["Status"].Value?.ToString().ToLower() == "generated")
//                {
//                    hasGenerated = true;
//                    break;
//                }
//            }

//            if (!hasGenerated)
//            {
//                MessageBox.Show("No generated payroll to release. Please generate payroll first.",
//                    "Release Payroll", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to release this payroll?\n\n" +
//                "This action will:\n" +
//                "- Mark payroll as Released\n" +
//                "- Lock ALL editing capabilities\n" +
//                "- Make payslips official\n" +
//                "- Set the paid date\n\n" +
//                "This cannot be undone.",
//                "Confirm Payroll Release",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    int releasedCount = 0;
//                    DateTime paidDate = DateTime.Now;

//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        conn.Open();

//                        foreach (DataGridViewRow row in dgvPayroll.Rows)
//                        {
//                            if (row.Cells["Status"].Value?.ToString().ToLower() == "generated")
//                            {
//                                int empId = Convert.ToInt32(row.Cells["EmpID"].Value);

//                                string updateQuery = @"
//                                    UPDATE Payroll SET 
//                                        PayrollStatus = 'Released',
//                                        PaidDate = @PaidDate
//                                    WHERE EmployeeID = @EmployeeID 
//                                    AND PayPeriodStart = @StartDate 
//                                    AND PayPeriodEnd = @EndDate
//                                    AND PayrollStatus = 'Generated'";

//                                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
//                                {
//                                    cmd.Parameters.AddWithValue("@PaidDate", paidDate);
//                                    cmd.Parameters.AddWithValue("@EmployeeID", empId);
//                                    cmd.Parameters.AddWithValue("@StartDate", dtpFrom.Value.Date);
//                                    cmd.Parameters.AddWithValue("@EndDate", dtpTo.Value.Date);

//                                    int rowsAffected = cmd.ExecuteNonQuery();
//                                    if (rowsAffected > 0)
//                                    {
//                                        row.Cells["Status"].Value = "Released";
//                                        releasedCount++;
//                                    }
//                                }
//                            }
//                        }
//                    }

//                    UpdateStatus($"Status: Payroll released on {paidDate:MM/dd/yyyy hh:mm tt}");
//                    MessageBox.Show(
//                        $"Payroll has been released successfully!\n\n" +
//                        $"Released: {releasedCount} employees\n\n" +
//                        $"Records are now locked and visible in Payroll History.",
//                        "Success",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error releasing payroll: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    UpdateStatus("Status: Error releasing payroll.");
//                }
//            }
//        }
//        private void DgvPayroll_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
//            string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

//            DateTime dateFrom = dtpFrom.Value.Date;
//            DateTime dateTo = dtpTo.Value.Date;

//            PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
//            if (modal.ShowDialog() == DialogResult.OK)
//            {
//                BtnLoadData_Click(sender, e);
//            }
//        }
//        private void BtnViewPast_Click(object sender, EventArgs e)
//        {
//            UpdateStatus("Status: Opening payroll history...");

//            try
//            {
//                Form historyForm = new Form
//                {
//                    Text = "Payroll History",
//                    Size = new Size(1000, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvHistory = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false,
//                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
//                };

//                dgvHistory.Columns.Add("PayPeriodStart", "Period Start");
//                dgvHistory.Columns.Add("PayPeriodEnd", "Period End");
//                dgvHistory.Columns.Add("Employees", "Employees");
//                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
//                dgvHistory.Columns.Add("Status", "Status");
//                dgvHistory.Columns.Add("GeneratedDate", "Date Generated");

//                DataGridViewButtonColumn btnViewDetails = new DataGridViewButtonColumn
//                {
//                    Name = "ViewDetails",
//                    HeaderText = "Action",
//                    Text = "View Details",
//                    UseColumnTextForButtonValue = true,
//                    Width = 100
//                };
//                dgvHistory.Columns.Add(btnViewDetails);

//                LoadPayrollHistory(dgvHistory);

//                dgvHistory.CellContentClick += (s, args) =>
//                {
//                    if (args.RowIndex < 0) return;

//                    if (dgvHistory.Columns[args.ColumnIndex].Name == "ViewDetails")
//                    {
//                        DateTime periodStart = Convert.ToDateTime(dgvHistory.Rows[args.RowIndex].Cells["PayPeriodStart"].Value);
//                        DateTime periodEnd = Convert.ToDateTime(dgvHistory.Rows[args.RowIndex].Cells["PayPeriodEnd"].Value);
//                        ShowPayrollPeriodDetails(periodStart, periodEnd);
//                    }
//                };

//                dgvHistory.CellFormatting += (s, args) =>
//                {
//                    if (dgvHistory.Columns[args.ColumnIndex].Name == "Status" && args.Value != null)
//                    {
//                        string status = args.Value.ToString();
//                        DataGridViewCell cell = dgvHistory.Rows[args.RowIndex].Cells[args.ColumnIndex];

//                        if (status.ToLower() == "released")
//                        {
//                            cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                            cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        }
//                    }
//                };

//                historyForm.Controls.Add(dgvHistory);
//                historyForm.ShowDialog();

//                UpdateStatus("Status: Ready.");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                UpdateStatus("Status: Error opening history.");
//            }
//        }
//        private void LoadPayrollHistory(DataGridView dgv)
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    PayPeriodStart,
//                    PayPeriodEnd,
//                    COUNT(DISTINCT EmployeeID) AS EmployeeCount,
//                    SUM(NetPay) AS TotalPayout,
//                    PayrollStatus,
//                    MAX(GeneratedDate) AS GeneratedDate
//                FROM Payroll
//                WHERE PayrollStatus = 'Released'
//                GROUP BY PayPeriodStart, PayPeriodEnd, PayrollStatus
//                ORDER BY PayPeriodStart DESC";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                DateTime periodStart = Convert.ToDateTime(reader["PayPeriodStart"]);
//                                DateTime periodEnd = Convert.ToDateTime(reader["PayPeriodEnd"]);
//                                int employeeCount = Convert.ToInt32(reader["EmployeeCount"]);
//                                decimal totalPayout = Convert.ToDecimal(reader["TotalPayout"]);
//                                string status = reader["PayrollStatus"].ToString();
//                                DateTime generatedDate = reader["GeneratedDate"] != DBNull.Value
//                                    ? Convert.ToDateTime(reader["GeneratedDate"])
//                                    : DateTime.Now;

//                                dgv.Rows.Add(
//                                    periodStart.ToString("yyyy-MM-dd"),
//                                    periodEnd.ToString("yyyy-MM-dd"),
//                                    employeeCount,
//                                    $"₱{totalPayout:N2}",
//                                    status,
//                                    generatedDate.ToString("MMM dd, yyyy hh:mm tt")
//                                );
//                            }
//                        }
//                    }

//                    if (dgv.Rows.Count == 0)
//                    {
//                        MessageBox.Show("No released payroll history found.", "Payroll History",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading payroll history: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }
//        private void ShowPayrollPeriodDetails(DateTime periodStart, DateTime periodEnd)
//        {
//            try
//            {
//                Form detailsForm = new Form
//                {
//                    Text = $"Payroll Details - {periodStart:MMM dd} to {periodEnd:MMM dd, yyyy}",
//                    Size = new Size(1000, 600),
//                    StartPosition = FormStartPosition.CenterParent
//                };

//                DataGridView dgvDetails = new DataGridView
//                {
//                    Dock = DockStyle.Fill,
//                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                    ReadOnly = true,
//                    AllowUserToAddRows = false,
//                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
//                };

//                dgvDetails.Columns.Add("EmployeeID", "Emp ID");
//                dgvDetails.Columns.Add("FullName", "Full Name");
//                dgvDetails.Columns.Add("GrossPay", "Gross Pay");
//                dgvDetails.Columns.Add("TotalDeductions", "Deductions");
//                dgvDetails.Columns.Add("NetPay", "Net Pay");
//                dgvDetails.Columns.Add("Status", "Status");

//                DataGridViewButtonColumn btnView = new DataGridViewButtonColumn
//                {
//                    Name = "ViewPayslip",
//                    HeaderText = "Action",
//                    Text = "View",
//                    UseColumnTextForButtonValue = true,
//                    Width = 80
//                };
//                dgvDetails.Columns.Add(btnView);

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"
//                SELECT 
//                    p.EmployeeID,
//                    e.FullName,
//                    p.GrossPay,
//                    p.TotalDeductions,
//                    p.NetPay,
//                    p.PayrollStatus
//                FROM Payroll p
//                INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
//                WHERE p.PayPeriodStart = @PeriodStart 
//                AND p.PayPeriodEnd = @PeriodEnd
//                ORDER BY e.FullName";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@PeriodStart", periodStart);
//                        cmd.Parameters.AddWithValue("@PeriodEnd", periodEnd);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                dgvDetails.Rows.Add(
//                                    reader["EmployeeID"],
//                                    reader["FullName"],
//                                    $"₱{Convert.ToDecimal(reader["GrossPay"]):N2}",
//                                    $"₱{Convert.ToDecimal(reader["TotalDeductions"]):N2}",
//                                    $"₱{Convert.ToDecimal(reader["NetPay"]):N2}",
//                                    reader["PayrollStatus"]
//                                );
//                            }
//                        }
//                    }
//                }

//                dgvDetails.CellContentClick += (s, args) =>
//                {
//                    if (args.RowIndex < 0) return;

//                    if (dgvDetails.Columns[args.ColumnIndex].Name == "ViewPayslip")
//                    {
//                        int empId = Convert.ToInt32(dgvDetails.Rows[args.RowIndex].Cells["EmployeeID"].Value);
//                        string status = dgvDetails.Rows[args.RowIndex].Cells["Status"].Value?.ToString();

//                        PayrollDetailsModal modal = new PayrollDetailsModal(empId, periodStart, periodEnd, status);
//                        modal.ShowDialog();
//                    }
//                };

//                dgvDetails.CellFormatting += (s, args) =>
//                {
//                    if (dgvDetails.Columns[args.ColumnIndex].Name == "Status" && args.Value != null)
//                    {
//                        string status = args.Value.ToString();
//                        DataGridViewCell cell = dgvDetails.Rows[args.RowIndex].Cells[args.ColumnIndex];

//                        if (status.ToLower() == "released")
//                        {
//                            cell.Style.BackColor = Color.FromArgb(220, 252, 231);
//                            cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
//                        }
//                    }
//                };

//                detailsForm.Controls.Add(dgvDetails);
//                detailsForm.ShowDialog();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error showing period details: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }
//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to print.", "Print",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            // Check if there are any Generated or Released payrolls
//            bool hasValidPayroll = false;
//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                string status = row.Cells["Status"].Value?.ToString()?.ToLower();
//                if (status == "generated" || status == "released")
//                {
//                    hasValidPayroll = true;
//                    break;
//                }
//            }

//            if (!hasValidPayroll)
//            {
//                MessageBox.Show("Payslips can only be printed for Generated or Released payroll.\n\n" +
//                    "Please generate the payroll first.",
//                    "Print Payslips", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Print all payslips for this payroll period?\n\n" +
//                "This will generate payslips for all employees with Generated or Released status.",
//                "Print All Payslips",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    List<PayslipData> payslips = CollectPayslipData();

//                    if (payslips.Count == 0)
//                    {
//                        MessageBox.Show("No payslips available to print.", "Print",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                        return;
//                    }

//                    PayslipPrintPreview previewForm = new PayslipPrintPreview(payslips);
//                    previewForm.ShowDialog();

//                    UpdateStatus($"Status: Print preview closed. {payslips.Count} payslips ready.");
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error preparing payslips for print: {ex.Message}",
//                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    UpdateStatus("Status: Error preparing print.");
//                }
//            }
//        }
//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvPayroll.Rows.Count == 0)
//            {
//                MessageBox.Show("No payroll data to export.", "Export",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            SaveFileDialog saveDialog = new SaveFileDialog
//            {
//                Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
//                Title = "Export Payroll Data",
//                FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
//            };

//            if (saveDialog.ShowDialog() == DialogResult.OK)
//            {
//                MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
//                    "Export functionality will be fully implemented in the next update.",
//                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
//            }
//        }
//        private void TxtSearch_TextChanged(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtSearch.Text))
//            {
//                foreach (DataGridViewRow row in dgvPayroll.Rows)
//                {
//                    row.Visible = true;
//                }
//                return;
//            }

//            foreach (DataGridViewRow row in dgvPayroll.Rows)
//            {
//                if (row.Cells["FullName"].Value == null) continue;

//                row.Visible = row.Cells["FullName"].Value
//                    .ToString()
//                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
//            }
//        }
//        private void UpdateStatus(string message)
//        {
//            if (lblStatus != null)
//                lblStatus.Text = message;
//        }
//        private class PayrollItem
//        {
//            public int EmployeeID { get; set; }
//            public string FullName { get; set; }
//            public string PayrollPeriod { get; set; }
//            public decimal TotalHoursWorked { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal SSSDeduction { get; set; }
//            public decimal PhilHealthDeduction { get; set; }
//            public decimal PagIbigDeduction { get; set; }
//            public decimal MissingTimeLogDeduction { get; set; }
//            public decimal TotalDeductions { get; set; }
//            public decimal NetPay { get; set; }
//            public string Status { get; set; }
//            public int TotalLateDays { get; set; }
//            public int TotalUndertimeDays { get; set; }
//            public int TotalMissingTimeLogs { get; set; }
//        }
//        private class PayrollCalculation
//        {
//            public decimal HourlyRate { get; set; }
//            public decimal SSSDeduction { get; set; }
//            public decimal PhilHealthDeduction { get; set; }
//            public decimal PagIbigDeduction { get; set; }
//        }
//        public class PayslipData
//        {
//            public string EmployeeNo { get; set; }
//            public string EmployeeName { get; set; }
//            public string JobRole { get; set; }
//            public string PayrollPeriod { get; set; }
//            public string PayDate { get; set; }
//            public string PayslipNo { get; set; }
//            public decimal BasicPay { get; set; }
//            public decimal SSSDeduction { get; set; }
//            public decimal PhilHealthDeduction { get; set; }
//            public decimal PagIbigDeduction { get; set; }
//            public decimal MissingTimeLogDeduction { get; set; }
//            public decimal CashAdvance { get; set; }
//            public decimal TotalEarnings { get; set; }
//            public decimal TotalDeductions { get; set; }
//            public decimal GrossPay { get; set; }
//            public decimal NetPay { get; set; }
//            public int WorkDays { get; set; }
//            public int PresentDays { get; set; }
//            public int AbsentDays { get; set; }
//            public int LateMinutes { get; set; }
//            public int UndertimeMinutes { get; set; }
//        }
//        public class PayslipPrintPreview : Form
//        {
//            private List<PayslipData> payslips;
//            private PrintDocument printDocument;
//            private PrintPreviewControl printPreviewControl;
//            private int currentPayslipIndex = 0;
//            private int previewPayslipIndex = 0;
//            private Button btnPrint, btnClose, btnPrevious, btnNext;
//            private Label lblPageInfo;

//            public PayslipPrintPreview(List<PayslipData> payslipData)
//            {
//                this.payslips = payslipData;
//                InitializeComponents();
//                SetupPrintDocument();
//                UpdatePreview();
//            }

//            private void InitializeComponents()
//            {
//                this.Text = "Payslip Print Preview";
//                this.Size = new Size(1100, 800);
//                this.StartPosition = FormStartPosition.CenterParent;
//                this.BackColor = Color.White;
//                this.WindowState = FormWindowState.Maximized; // Maximize for better view

//                Panel topPanel = new Panel
//                {
//                    Dock = DockStyle.Top,
//                    Height = 55,
//                    BackColor = Color.FromArgb(45, 52, 54),
//                    Padding = new Padding(8)
//                };

//                btnPrint = new Button
//                {
//                    Text = "Print All",
//                    Size = new Size(95, 38),
//                    Location = new Point(8, 8),
//                    BackColor = Color.FromArgb(94, 148, 255),
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat,
//                    Cursor = Cursors.Hand,
//                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
//                };
//                btnPrint.FlatAppearance.BorderSize = 0;
//                btnPrint.Click += BtnPrint_Click;

//                btnClose = new Button
//                {
//                    Text = "Close",
//                    Size = new Size(95, 38),
//                    Location = new Point(110, 8),
//                    BackColor = Color.FromArgb(231, 76, 60),
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat,
//                    Cursor = Cursors.Hand,
//                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
//                };
//                btnClose.FlatAppearance.BorderSize = 0;
//                btnClose.Click += (s, e) => this.Close();

//                btnPrevious = new Button
//                {
//                    Text = "◄ Previous",
//                    Size = new Size(100, 38),
//                    Location = new Point(220, 8),
//                    BackColor = Color.FromArgb(52, 152, 219),
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat,
//                    Cursor = Cursors.Hand,
//                    Enabled = false,
//                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
//                };
//                btnPrevious.FlatAppearance.BorderSize = 0;
//                btnPrevious.Click += BtnPrevious_Click;

//                btnNext = new Button
//                {
//                    Text = "Next ►",
//                    Size = new Size(100, 38),
//                    Location = new Point(328, 8),
//                    BackColor = Color.FromArgb(52, 152, 219),
//                    ForeColor = Color.White,
//                    FlatStyle = FlatStyle.Flat,
//                    Cursor = Cursors.Hand,
//                    Enabled = payslips.Count > 1,
//                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
//                };
//                btnNext.FlatAppearance.BorderSize = 0;
//                btnNext.Click += BtnNext_Click;

//                lblPageInfo = new Label
//                {
//                    Text = $"Payslip 1 of {payslips.Count}",
//                    AutoSize = true,
//                    Location = new Point(445, 18),
//                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
//                    ForeColor = Color.White
//                };

//                topPanel.Controls.Add(btnPrint);
//                topPanel.Controls.Add(btnClose);
//                topPanel.Controls.Add(btnPrevious);
//                topPanel.Controls.Add(btnNext);
//                topPanel.Controls.Add(lblPageInfo);

//                printPreviewControl = new PrintPreviewControl
//                {
//                    Dock = DockStyle.Fill,
//                    Zoom = 1.3, // Increased zoom for better visibility
//                    AutoZoom = false
//                };

//                this.Controls.Add(printPreviewControl);
//                this.Controls.Add(topPanel);
//            }

//            private void BtnPrevious_Click(object sender, EventArgs e)
//            {
//                if (previewPayslipIndex > 0)
//                {
//                    previewPayslipIndex--;
//                    UpdatePreview();
//                }
//            }

//            private void BtnNext_Click(object sender, EventArgs e)
//            {
//                if (previewPayslipIndex < payslips.Count - 1)
//                {
//                    previewPayslipIndex++;
//                    UpdatePreview();
//                }
//            }

//            private void UpdatePreview()
//            {
//                btnPrevious.Enabled = previewPayslipIndex > 0;
//                btnNext.Enabled = previewPayslipIndex < payslips.Count - 1;
//                lblPageInfo.Text = $"Payslip {previewPayslipIndex + 1} of {payslips.Count}";
//                currentPayslipIndex = previewPayslipIndex;
//                printPreviewControl.InvalidatePreview();
//            }

//            private void SetupPrintDocument()
//            {
//                printDocument = new PrintDocument();
//                printDocument.DefaultPageSettings.PaperSize = new PaperSize("Half A4",
//                    (int)(8.27 * 100), (int)(5.85 * 100));
//                printDocument.DefaultPageSettings.Margins = new Margins(30, 30, 30, 30);
//                printDocument.PrintPage += PrintDocument_PrintPage;
//                printPreviewControl.Document = printDocument;
//            }

//            private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
//            {
//                if (currentPayslipIndex >= payslips.Count)
//                {
//                    e.HasMorePages = false;
//                    return;
//                }

//                PayslipData payslip = payslips[currentPayslipIndex];
//                Graphics g = e.Graphics;

//                // Larger fonts
//                Font headerFont = new Font("Courier New", 10, FontStyle.Bold);
//                Font normalFont = new Font("Courier New", 9, FontStyle.Regular);
//                Font smallFont = new Font("Courier New", 8, FontStyle.Regular);
//                Font titleFont = new Font("Courier New", 12, FontStyle.Bold);
//                Font netPayFont = new Font("Courier New", 10, FontStyle.Bold);

//                Brush blackBrush = Brushes.Black;
//                Pen borderPen = new Pen(Color.Black, 2); // Thicker border

//                int leftMargin = 50;
//                int rightMargin = e.MarginBounds.Right - 30;
//                int contentWidth = rightMargin - leftMargin;

//                int y = 40;
//                int startY = y;

//                int contentHeight = CalculateContentHeight(payslip);

//                Rectangle borderRect = new Rectangle(leftMargin - 15, startY - 15,
//                    contentWidth + 30, contentHeight + 30);
//                g.DrawRectangle(borderPen, borderRect);

//                // Company Header
//                g.DrawString("JEFF & JESS HARDWARE & CONSTRUCTION SUPPLIES",
//                    headerFont, blackBrush, leftMargin, y);
//                y += 18;
//                g.DrawString("Blk1 lot 7EVR road Brgy.Lawang Pari, CSJDM, Bulacan",
//                    smallFont, blackBrush, leftMargin, y);
//                y += 14;
//                g.DrawString("TIN: 123-456-789-000", smallFont, blackBrush, leftMargin, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Title
//                string title = "PAYSLIP";
//                SizeF titleSize = g.MeasureString(title, titleFont);
//                g.DrawString(title, titleFont, blackBrush,
//                    leftMargin + (contentWidth - titleSize.Width) / 2, y);
//                y += 25;

//                // Payroll Period
//                g.DrawString($"Payroll Period: {payslip.PayrollPeriod}   Pay Date: {payslip.PayDate}",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 15;
//                g.DrawString($"Payslip No: {payslip.PayslipNo}", normalFont, blackBrush, leftMargin, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Employee Info
//                g.DrawString($"Employee No : {payslip.EmployeeNo}", normalFont, blackBrush, leftMargin, y);
//                y += 15;
//                g.DrawString($"Employee Name: {payslip.EmployeeName}  Pay Method      : Cash",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 15;
//                g.DrawString($"Job Role    : {payslip.JobRole}", normalFont, blackBrush, leftMargin, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Earnings and Deductions Header
//                g.DrawString("EARNINGS", normalFont, blackBrush, leftMargin, y);
//                g.DrawString("DEDUCTIONS", normalFont, blackBrush, leftMargin + 300, y);
//                y += 15;
//                g.DrawString(new string('-', 60), normalFont, blackBrush, leftMargin, y);
//                y += 17;

//                // Earnings Column
//                int earningsY = y;
//                g.DrawString($"Basic Pay ({payslip.WorkDays} days)", normalFont, blackBrush, leftMargin, earningsY);
//                g.DrawString($"₱{payslip.BasicPay:N2}", normalFont, blackBrush, leftMargin + 180, earningsY);

//                // Deductions Column
//                int deductionsY = y;
//                g.DrawString("SSS", normalFont, blackBrush, leftMargin + 300, deductionsY);
//                g.DrawString($"₱{payslip.SSSDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
//                deductionsY += 15;

//                g.DrawString("PhilHealth", normalFont, blackBrush, leftMargin + 300, deductionsY);
//                g.DrawString($"₱{payslip.PhilHealthDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
//                deductionsY += 15;

//                g.DrawString("Pag-IBIG", normalFont, blackBrush, leftMargin + 300, deductionsY);
//                g.DrawString($"₱{payslip.PagIbigDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
//                deductionsY += 15;

//                if (payslip.MissingTimeLogDeduction > 0)
//                {
//                    g.DrawString("Missing Time Logs", normalFont, blackBrush, leftMargin + 300, deductionsY);
//                    g.DrawString($"₱{payslip.MissingTimeLogDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
//                    deductionsY += 15;
//                }

//                if (payslip.CashAdvance > 0)
//                {
//                    g.DrawString("Cash Advance", normalFont, blackBrush, leftMargin + 300, deductionsY);
//                    g.DrawString($"₱{payslip.CashAdvance:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
//                    deductionsY += 15;
//                }

//                y = Math.Max(earningsY, deductionsY) + 20;

//                // Totals
//                g.DrawString($"TOTAL EARNINGS           ₱{payslip.TotalEarnings:N2}",
//                    normalFont, blackBrush, leftMargin, y);
//                g.DrawString($"TOTAL DEDUCTIONS ₱{payslip.TotalDeductions:N2}",
//                    normalFont, blackBrush, leftMargin + 300, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Summary Section
//                g.DrawString($"GROSS PAY        :  ₱{payslip.GrossPay:N2}",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 15;
//                g.DrawString($"TOTAL DEDUCTIONS : ₱{payslip.TotalDeductions:N2}",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 20;

//                decimal netPay = payslip.GrossPay - payslip.TotalDeductions;
//                g.DrawString($"NET PAY          : ₱{netPay:N2}",
//                    netPayFont, blackBrush, leftMargin, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Attendance Section
//                g.DrawString($"Attendance: Work Days {payslip.WorkDays} | Present {payslip.PresentDays} | Absent {payslip.AbsentDays}",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 15;
//                g.DrawString($"Late: {payslip.LateMinutes} mins | Undertime: {payslip.UndertimeMinutes} mins",
//                    normalFont, blackBrush, leftMargin, y);
//                y += 20;

//                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
//                y += 15;

//                // Footer
//                g.DrawString("Prepared By: JeffnJessHRMgmt System", smallFont, blackBrush, leftMargin, y);
//                y += 12;
//                g.DrawString($"Generated On: {DateTime.Now:MMM dd, yyyy hh:mm tt}",
//                    smallFont, blackBrush, leftMargin, y);
//                y += 12;
//                g.DrawString("This is a system-generated payslip.", smallFont, blackBrush, leftMargin, y);

//                currentPayslipIndex++;
//                e.HasMorePages = currentPayslipIndex < payslips.Count;
//            }

//            private int CalculateContentHeight(PayslipData payslip)
//            {
//                int height = 0;

//                // Header section
//                height += 18 + 14 + 20 + 15;

//                // Title section
//                height += 25 + 15 + 15 + 20 + 15;

//                // Employee info
//                height += 15 + 15 + 15 + 20 + 15;

//                // Earnings/Deductions header
//                height += 15 + 15 + 17;

//                // Deductions count
//                int deductionLines = 3;
//                if (payslip.MissingTimeLogDeduction > 0) deductionLines++;
//                if (payslip.CashAdvance > 0) deductionLines++;

//                height += Math.Max(1, deductionLines) * 15 + 20;

//                // Totals
//                height += 20 + 15;

//                // Summary
//                height += 15 + 15 + 20 + 20 + 15;

//                // Attendance
//                height += 15 + 15 + 20 + 15;

//                // Footer
//                height += 12 + 12 + 12;

//                return height;
//            }

//            private void BtnPrint_Click(object sender, EventArgs e)
//            {
//                try
//                {
//                    PrintDialog printDialog = new PrintDialog();
//                    printDialog.Document = printDocument;

//                    if (printDialog.ShowDialog() == DialogResult.OK)
//                    {
//                        currentPayslipIndex = 0;
//                        printDocument.Print();
//                        MessageBox.Show($"Successfully printed {payslips.Count} payslip(s).",
//                            "Print Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error printing: {ex.Message}", "Print Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }
//    }
//}




using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class Payroll : UserControl
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
      Integrated Security=True;MultipleActiveResultSets=True;";
        private const decimal MISSING_TIMELOG_PENALTY = 50m;
        public Payroll()
        {
            InitializeComponent();
            InitializeGrid();
            HookEvents();
            UpdateStatus("Status: Waiting...");
        }
        private void InitializeGrid()
        {
            if (dgvPayroll == null) return;

            dgvPayroll.Columns.Clear();

            dgvPayroll.Columns.Add("EmpID", "Emp ID");
            dgvPayroll.Columns.Add("FullName", "Full Name");
            dgvPayroll.Columns.Add("PayrollPeriod", "Payroll Period");
            dgvPayroll.Columns.Add("TotalHoursWorked", "Total Hours Worked");
            dgvPayroll.Columns.Add("GrossPay", "Gross Pay");
            dgvPayroll.Columns.Add("TotalDeductions", "Total Deductions");
            dgvPayroll.Columns.Add("NetPay", "Net Pay");
            dgvPayroll.Columns.Add("Status", "Status");

            DataGridViewButtonColumn btnView = new DataGridViewButtonColumn();
            btnView.Name = "Action";
            btnView.HeaderText = "Action";
            btnView.Text = "View";
            btnView.UseColumnTextForButtonValue = true;
            dgvPayroll.Columns.Add(btnView);

            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayroll.ReadOnly = false;
            dgvPayroll.Columns["EmpID"].ReadOnly = true;
            dgvPayroll.Columns["FullName"].ReadOnly = true;
            dgvPayroll.Columns["PayrollPeriod"].ReadOnly = true;
            dgvPayroll.Columns["TotalHoursWorked"].ReadOnly = true;
            dgvPayroll.Columns["GrossPay"].ReadOnly = true;
            dgvPayroll.Columns["TotalDeductions"].ReadOnly = true;
            dgvPayroll.Columns["NetPay"].ReadOnly = true;
            dgvPayroll.Columns["Status"].ReadOnly = true;
            dgvPayroll.Columns["Action"].ReadOnly = true;

            dgvPayroll.AllowUserToAddRows = false;
            dgvPayroll.MultiSelect = false;
            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Only hook CellFormatting here, CellContentClick will be hooked in HookEvents()
            dgvPayroll.CellFormatting += DgvPayroll_CellFormatting;
        }
        private void DgvPayroll_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                DataGridViewCell cell = dgvPayroll.Rows[e.RowIndex].Cells[e.ColumnIndex];

                switch (status.ToLower())
                {
                    case "draft":
                        cell.Style.BackColor = Color.FromArgb(255, 243, 205);
                        cell.Style.ForeColor = Color.FromArgb(133, 100, 4);
                        break;
                    case "generated":
                        cell.Style.BackColor = Color.FromArgb(219, 234, 254);
                        cell.Style.ForeColor = Color.FromArgb(30, 64, 175);
                        break;
                    case "released":
                        cell.Style.BackColor = Color.FromArgb(220, 252, 231);
                        cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
                        break;
                }
            }
        }
        private void DgvPayroll_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvPayroll.Columns[e.ColumnIndex].Name == "Action")
            {
                int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
                string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

                DateTime dateFrom = dtpFrom.Value.Date;
                DateTime dateTo = dtpTo.Value.Date;

                PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
                if (modal.ShowDialog() == DialogResult.OK)
                {
                    BtnLoadData_Click(sender, e);
                }
            }
        }
        private void HookEvents()
        {
            // Remove any existing handlers first, then add them
            // This prevents duplicate event handlers

            if (btnLoadData != null)
            {
                btnLoadData.Click -= BtnLoadData_Click;
                btnLoadData.Click += BtnLoadData_Click;
            }

            if (btnGenerate != null)
            {
                btnGenerate.Click -= BtnGenerate_Click;
                btnGenerate.Click += BtnGenerate_Click;
            }

            if (btnViewPast != null)
            {
                btnViewPast.Click -= BtnViewPast_Click;
                btnViewPast.Click += BtnViewPast_Click;
            }

            if (btnPrint != null)
            {
                btnPrint.Click -= BtnPrint_Click;
                btnPrint.Click += BtnPrint_Click;
            }

            if (btnExport != null)
            {
                btnExport.Click -= BtnExport_Click;
                btnExport.Click += BtnExport_Click;
            }

            if (btnRelease != null)
            {
                btnRelease.Click -= BtnRelease_Click;
                btnRelease.Click += BtnRelease_Click;
            }

            if (txtSearch != null)
            {
                txtSearch.TextChanged -= TxtSearch_TextChanged;
                txtSearch.TextChanged += TxtSearch_TextChanged;
            }

            if (btnViewContribution != null)
            {
                btnViewContribution.Click -= BtnViewContribution_Click;
                btnViewContribution.Click += BtnViewContribution_Click;
            }

            if (dgvPayroll != null)
            {
                dgvPayroll.CellContentClick -= DgvPayroll_CellContentClick;
                dgvPayroll.CellContentClick += DgvPayroll_CellContentClick;

                dgvPayroll.CellDoubleClick -= DgvPayroll_CellDoubleClick;
                dgvPayroll.CellDoubleClick += DgvPayroll_CellDoubleClick;
            }
        }
        private void BtnLoadData_Click(object sender, EventArgs e)
        {
            if (dtpFrom == null || dtpTo == null)
            {
                MessageBox.Show("Date pickers not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime startDate = dtpFrom.Value.Date;
            DateTime endDate = dtpTo.Value.Date;

            TimeSpan span = endDate - startDate;
            if (span.Days != 6)
            {
                MessageBox.Show("Payroll period must be exactly 7 days (from-to date range).",
                    "Invalid Period", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UpdateStatus("Status: Loading payroll data...");

            try
            {
                var payrollData = LoadPayrollData(startDate, endDate);

                dgvPayroll.Rows.Clear();
                decimal totalPayout = 0;
                int employeeCount = 0;

                foreach (var p in payrollData)
                {
                    dgvPayroll.Rows.Add(
                        p.EmployeeID,
                        p.FullName,
                        p.PayrollPeriod,
                        FormatHours(p.TotalHoursWorked),
                        $"₱{p.GrossPay:N2}",
                        $"₱{p.TotalDeductions:N2}",
                        $"₱{p.NetPay:N2}",
                        p.Status
                    );

                    totalPayout += p.NetPay;
                    employeeCount++;
                }

                if (lblTotal != null)
                    lblTotal.Text = $"Total Employees: {employeeCount} | Total Payout: ₱{totalPayout:N2}";

                UpdateStatus($"Status: Loaded {employeeCount} employee records for {startDate:MM/dd/yyyy} - {endDate:MM/dd/yyyy}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Status: Error loading data.");
            }
        }
        private void BtnViewContribution_Click(object sender, EventArgs e)
        {
            UpdateStatus("Status: Opening statutory contributions summary...");

            try
            {
                StatutoryContributionsSummary summaryForm = new StatutoryContributionsSummary();
                summaryForm.ShowDialog();

                // Just update status after closing, don't show any message
                UpdateStatus("Status: Ready.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening contributions summary: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Status: Error opening summary.");
            }
        }
        private List<PayrollItem> LoadPayrollData(DateTime startDate, DateTime endDate)
        {
            var payrollItems = new List<PayrollItem>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    e.EmployeeID,
                    e.FullName,
                    jr.DailyRate,
                    ISNULL(SUM(a.TotalHoursWorked), 0) AS TotalHoursWorked,
                    ISNULL(SUM(CASE WHEN a.IsLate = 1 THEN 1 ELSE 0 END), 0) AS TotalLateDays,
                    ISNULL(SUM(CASE WHEN a.IsUndertime = 1 THEN 1 ELSE 0 END), 0) AS TotalUndertimeDays,
                    ISNULL(SUM(ISNULL(a.MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs,
                    p.PayrollStatus
                FROM Employees e
                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
                LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
                    AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
                LEFT JOIN Payroll p ON e.EmployeeID = p.EmployeeID
                    AND p.PayPeriodStart = @StartDate 
                    AND p.PayPeriodEnd = @EndDate
                WHERE e.EmploymentStatus = 'Active'
                GROUP BY e.EmployeeID, e.FullName, jr.DailyRate, p.PayrollStatus
                HAVING ISNULL(SUM(a.TotalHoursWorked), 0) > 0
                ORDER BY e.EmployeeID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int empId = Convert.ToInt32(reader["EmployeeID"]);
                                string fullName = reader["FullName"].ToString();
                                decimal dailyRate = reader["DailyRate"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["DailyRate"])
                                    : 500m;
                                decimal totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalHoursWorked"])
                                    : 0m;
                                int totalLateDays = Convert.ToInt32(reader["TotalLateDays"]);
                                int totalUndertimeDays = Convert.ToInt32(reader["TotalUndertimeDays"]);
                                int totalMissingTimeLogs = Convert.ToInt32(reader["TotalMissingTimeLogs"]);

                                // Get status from database, default to "Draft" if null
                                string status = reader["PayrollStatus"] != DBNull.Value
                                    ? reader["PayrollStatus"].ToString()
                                    : "Draft";

                                // Calculate weekly gross pay
                                decimal weeklyGrossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

                                // Calculate monthly salary for statutory calculations (26 working days)
                                decimal monthlySalary = dailyRate * 26m;

                                // Determine which week of the month (1-4)
                                int weekNumber = DetermineWeekOfMonth(startDate, endDate);
                                bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

                                // Calculate monthly contributions
                                decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
                                decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
                                decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

                                // Divide into weekly with centavo adjustment
                                decimal weeklySss = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek);
                                decimal weeklyPhilHealth = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek);
                                decimal weeklyPagIbig = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek);

                                // Calculate missing time log penalty
                                decimal missingTimeLogDeduction = totalMissingTimeLogs * MISSING_TIMELOG_PENALTY;

                                // Total deductions
                                decimal totalDeductions = weeklySss + weeklyPhilHealth + weeklyPagIbig + missingTimeLogDeduction;

                                // Net pay
                                decimal netPay = weeklyGrossPay - totalDeductions;

                                string payrollPeriod = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";

                                payrollItems.Add(new PayrollItem
                                {
                                    EmployeeID = empId,
                                    FullName = fullName,
                                    PayrollPeriod = payrollPeriod,
                                    TotalHoursWorked = totalHoursWorked,
                                    GrossPay = weeklyGrossPay,
                                    SSSDeduction = weeklySss,
                                    PhilHealthDeduction = weeklyPhilHealth,
                                    PagIbigDeduction = weeklyPagIbig,
                                    MissingTimeLogDeduction = missingTimeLogDeduction,
                                    TotalDeductions = totalDeductions,
                                    NetPay = netPay,
                                    Status = status,
                                    TotalLateDays = totalLateDays,
                                    TotalUndertimeDays = totalUndertimeDays,
                                    TotalMissingTimeLogs = totalMissingTimeLogs
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.Message}");
            }

            return payrollItems;
        }
        private List<PayslipData> CollectPayslipData()
        {
            List<PayslipData> payslips = new List<PayslipData>();
            DateTime startDate = dtpFrom.Value.Date;
            DateTime endDate = dtpTo.Value.Date;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    e.EmployeeID,
                    e.FullName,
                    jr.JobTitle,
                    p.GrossPay,
                    p.SSSDeduction,
                    p.PhilHealthDeduction,
                    p.PagIBIGDeduction,
                    p.TotalDeductions,
                    p.NetPay,
                    p.PayrollStatus,
                    p.GeneratedDate,
                    p.PayrollID,
                    p.TotalHoursWorked,
                    ISNULL(SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END), 0) AS PresentDays,
                    ISNULL(SUM(CASE WHEN a.Status = 'Absent' THEN 1 ELSE 0 END), 0) AS AbsentDays,
                    ISNULL(SUM(ISNULL(a.LateMinutes, 0)), 0) AS TotalLateMinutes,
                    ISNULL(SUM(ISNULL(a.UndertimeHours, 0) * 60), 0) AS TotalUndertimeMinutes,
                    ISNULL(SUM(ISNULL(a.MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs
                FROM Payroll p
                INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
                LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
                LEFT JOIN Attendance a ON e.EmployeeID = a.EmployeeID 
                    AND a.AttendanceDate BETWEEN @StartDate AND @EndDate
                WHERE p.PayPeriodStart = @StartDate 
                AND p.PayPeriodEnd = @EndDate
                AND (p.PayrollStatus = 'Generated' OR p.PayrollStatus = 'Released')
                AND p.TotalHoursWorked > 0
                GROUP BY e.EmployeeID, e.FullName, jr.JobTitle, p.GrossPay,
                    p.SSSDeduction, p.PhilHealthDeduction, p.PagIBIGDeduction,
                    p.TotalDeductions, p.NetPay, p.PayrollStatus, p.GeneratedDate, p.PayrollID, p.TotalHoursWorked
                ORDER BY e.EmployeeID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int employeeId = Convert.ToInt32(reader["EmployeeID"]);
                                int payrollId = Convert.ToInt32(reader["PayrollID"]);
                                int presentDays = Convert.ToInt32(reader["PresentDays"]);
                                int totalMissingTimeLogs = Convert.ToInt32(reader["TotalMissingTimeLogs"]);

                                decimal totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalHoursWorked"])
                                    : 0m;

                                decimal missingTimeLogDeduction = totalMissingTimeLogs * MISSING_TIMELOG_PENALTY;

                                PayslipData payslip = new PayslipData
                                {
                                    EmployeeNo = $"EMP-{employeeId:D5}",
                                    EmployeeName = reader["FullName"].ToString(),
                                    JobRole = reader["JobTitle"] != DBNull.Value ? reader["JobTitle"].ToString() : "N/A",
                                    PayrollPeriod = $"{startDate:MMM dd} – {endDate:MMM dd, yyyy}",
                                    PayDate = endDate.AddDays(5).ToString("MMM dd, yyyy"),
                                    PayslipNo = $"PS-{DateTime.Now.Year}-{payrollId:D5}",
                                    BasicPay = Convert.ToDecimal(reader["GrossPay"]),
                                    SSSDeduction = Convert.ToDecimal(reader["SSSDeduction"]),
                                    PhilHealthDeduction = Convert.ToDecimal(reader["PhilHealthDeduction"]),
                                    PagIbigDeduction = Convert.ToDecimal(reader["PagIBIGDeduction"]),
                                    MissingTimeLogDeduction = missingTimeLogDeduction,
                                    CashAdvance = 0,
                                    TotalEarnings = Convert.ToDecimal(reader["GrossPay"]),
                                    TotalDeductions = Convert.ToDecimal(reader["TotalDeductions"]),
                                    GrossPay = Convert.ToDecimal(reader["GrossPay"]),
                                    NetPay = Convert.ToDecimal(reader["NetPay"]),
                                    WorkDays = 7,
                                    PresentDays = presentDays,
                                    AbsentDays = Convert.ToInt32(reader["AbsentDays"]),
                                    LateMinutes = Convert.ToInt32(reader["TotalLateMinutes"]),
                                    UndertimeMinutes = Convert.ToInt32(reader["TotalUndertimeMinutes"])
                                };
                                payslips.Add(payslip);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error collecting payslip data: {ex.Message}");
            }
            return payslips;
        }
        private decimal CalculateGrossPay(decimal totalHoursWorked, decimal dailyRate)
        {
            const int hoursPerDay = 8;

            decimal hourlyRate = dailyRate / hoursPerDay;
            decimal minuteRate = hourlyRate / 60;

            int wholeHours = (int)totalHoursWorked;
            decimal fractionalHours = totalHoursWorked - wholeHours;
            int workedMinutes = (int)(fractionalHours * 60);

            decimal wholeHoursPay = wholeHours * hourlyRate;
            decimal minutePay = workedMinutes * minuteRate;

            decimal totalPay = wholeHoursPay + minutePay;

            return Math.Round(totalPay, 2);
        }
        private decimal CalculateMonthlySSSEmployeeShare(decimal monthlySalary)
        {
            decimal msc = 0;

            if (monthlySalary < 4250m) msc = 4000m;
            else if (monthlySalary < 4750m) msc = 4500m;
            else if (monthlySalary < 5250m) msc = 5000m;
            else if (monthlySalary < 5750m) msc = 5500m;
            else if (monthlySalary < 6250m) msc = 6000m;
            else if (monthlySalary < 6750m) msc = 6500m;
            else if (monthlySalary < 7250m) msc = 7000m;
            else if (monthlySalary < 7750m) msc = 7500m;
            else if (monthlySalary < 8250m) msc = 8000m;
            else if (monthlySalary < 8750m) msc = 8500m;
            else if (monthlySalary < 9250m) msc = 9000m;
            else if (monthlySalary < 9750m) msc = 9500m;
            else if (monthlySalary < 10250m) msc = 10000m;
            else if (monthlySalary < 10750m) msc = 10500m;
            else if (monthlySalary < 11250m) msc = 11000m;
            else if (monthlySalary < 11750m) msc = 11500m;
            else if (monthlySalary < 12250m) msc = 12000m;
            else if (monthlySalary < 12750m) msc = 12500m;
            else if (monthlySalary < 13250m) msc = 13000m;
            else if (monthlySalary < 13750m) msc = 13500m;
            else if (monthlySalary < 14250m) msc = 14000m;
            else if (monthlySalary < 14750m) msc = 14500m;
            else if (monthlySalary < 15250m) msc = 15000m;
            else if (monthlySalary < 15750m) msc = 15500m;
            else if (monthlySalary < 16250m) msc = 16000m;
            else if (monthlySalary < 16750m) msc = 16500m;
            else if (monthlySalary < 17250m) msc = 17000m;
            else if (monthlySalary < 17750m) msc = 17500m;
            else if (monthlySalary < 18250m) msc = 18000m;
            else if (monthlySalary < 18750m) msc = 18500m;
            else if (monthlySalary < 19250m) msc = 19000m;
            else if (monthlySalary < 19750m) msc = 19500m;
            else if (monthlySalary < 20250m) msc = 20000m;
            else if (monthlySalary < 20750m) msc = 20500m;
            else if (monthlySalary < 21250m) msc = 21000m;
            else if (monthlySalary < 21750m) msc = 21500m;
            else if (monthlySalary < 22250m) msc = 22000m;
            else if (monthlySalary < 22750m) msc = 22500m;
            else if (monthlySalary < 23250m) msc = 23000m;
            else if (monthlySalary < 23750m) msc = 23500m;
            else if (monthlySalary < 24250m) msc = 24000m;
            else if (monthlySalary < 24750m) msc = 24500m;
            else if (monthlySalary < 25250m) msc = 25000m;
            else if (monthlySalary < 25750m) msc = 25500m;
            else if (monthlySalary < 26250m) msc = 26000m;
            else if (monthlySalary < 26750m) msc = 26500m;
            else if (monthlySalary < 27250m) msc = 27000m;
            else if (monthlySalary < 27750m) msc = 27500m;
            else if (monthlySalary < 28250m) msc = 28000m;
            else if (monthlySalary < 28750m) msc = 28500m;
            else if (monthlySalary < 29250m) msc = 29000m;
            else if (monthlySalary >= 29750m) msc = 30000m;
            else msc = 29500m;

            return Math.Round(msc * 0.05m, 2);
        }
        private decimal CalculateMonthlyPhilHealthEmployeeShare(decimal monthlySalary)
        {
            decimal baseSalary = monthlySalary;

            if (baseSalary < 10000m)
                baseSalary = 10000m;
            else if (baseSalary > 100000m)
                baseSalary = 100000m;

            return Math.Round(baseSalary * 0.025m, 2);
        }
        private decimal CalculateMonthlyPagIbigEmployeeShare(decimal monthlySalary)
        {
            decimal baseSalary = monthlySalary;

            if (baseSalary > 10000m)
                baseSalary = 10000m;

            return Math.Round(baseSalary * 0.02m, 2);
        }
        private decimal DivideIntoWeeks(decimal monthlyAmount, int weekNumber, bool isFinalWeek)
        {
            if (isFinalWeek)
            {
                decimal regularWeeklyAmount = Math.Floor((monthlyAmount / 4m) * 100) / 100;
                decimal threeWeeksTotal = regularWeeklyAmount * 3m;
                decimal finalWeekAmount = monthlyAmount - threeWeeksTotal;
                return Math.Round(finalWeekAmount, 2);
            }
            else
            {
                return Math.Floor((monthlyAmount / 4m) * 100) / 100;
            }
        }
        private string FormatHours(decimal hours)
        {
            int wholeHours = (int)hours;
            int minutes = (int)((hours - wholeHours) * 60);
            return $"{wholeHours}h {minutes}m";
        }
        private int DetermineWeekOfMonth(DateTime startDate, DateTime endDate)
        {
            int dayOfMonth = startDate.Day;

            if (dayOfMonth <= 7)
                return 1;
            else if (dayOfMonth <= 14)
                return 2;
            else if (dayOfMonth <= 21)
                return 3;
            else
                return 4;
        }
        private bool IsFinalWeekOfMonth(DateTime startDate, DateTime endDate)
        {
            int lastDayOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);
            DateTime lastDate = new DateTime(endDate.Year, endDate.Month, lastDayOfMonth);
            return endDate >= lastDate;
        }
        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (dgvPayroll.Rows.Count == 0)
            {
                MessageBox.Show("Please load payroll data first.", "Generate Payroll",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Generate payroll for all employees?\n\n" +
                "This will:\n" +
                "- Save payroll records to database\n" +
                "- Change status from Draft to Generated\n" +
                "- Lock most editing capabilities",
                "Confirm Generate",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int processedCount = 0;
                    int errorCount = 0;

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        foreach (DataGridViewRow row in dgvPayroll.Rows)
                        {
                            string currentStatus = row.Cells["Status"].Value?.ToString() ?? "Draft";

                            // Only process Draft records
                            if (currentStatus.ToLower() != "draft")
                                continue;

                            try
                            {
                                int empId = Convert.ToInt32(row.Cells["EmpID"].Value);

                                // Get payroll data for this employee
                                decimal grossPay = decimal.Parse(row.Cells["GrossPay"].Value.ToString().Replace("₱", "").Replace(",", ""));
                                decimal totalDeductions = decimal.Parse(row.Cells["TotalDeductions"].Value.ToString().Replace("₱", "").Replace(",", ""));
                                decimal netPay = decimal.Parse(row.Cells["NetPay"].Value.ToString().Replace("₱", "").Replace(",", ""));

                                // Get hours worked
                                string hoursText = row.Cells["TotalHoursWorked"].Value.ToString();
                                decimal totalHoursWorked = ParseHoursFromText(hoursText);

                                // Calculate individual components
                                var calculations = RecalculateEmployeePayroll(conn, empId, dtpFrom.Value.Date, dtpTo.Value.Date, totalHoursWorked);

                                // Check if record exists
                                int? existingPayrollId = GetPayrollId(conn, empId, dtpFrom.Value.Date, dtpTo.Value.Date);

                                if (existingPayrollId.HasValue)
                                {
                                    // Update existing record to Generated status
                                    string updateQuery = @"
                                UPDATE Payroll SET 
                                    PayrollStatus = 'Generated',
                                    GeneratedDate = @GeneratedDate,
                                    TotalHoursWorked = @TotalHoursWorked,
                                    GrossPay = @GrossPay,
                                    SSSDeduction = @SSSDeduction,
                                    PhilHealthDeduction = @PhilHealthDeduction,
                                    PagIBIGDeduction = @PagIBIGDeduction,
                                    TotalDeductions = @TotalDeductions,
                                    NetPay = @NetPay
                                WHERE PayrollID = @PayrollID";

                                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                                    {
                                        cmd.Parameters.AddWithValue("@GeneratedDate", DateTime.Now);
                                        cmd.Parameters.AddWithValue("@PayrollID", existingPayrollId.Value);
                                        cmd.Parameters.AddWithValue("@TotalHoursWorked", totalHoursWorked);
                                        cmd.Parameters.AddWithValue("@GrossPay", grossPay);
                                        cmd.Parameters.AddWithValue("@SSSDeduction", calculations.SSSDeduction);
                                        cmd.Parameters.AddWithValue("@PhilHealthDeduction", calculations.PhilHealthDeduction);
                                        cmd.Parameters.AddWithValue("@PagIBIGDeduction", calculations.PagIbigDeduction);
                                        cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
                                        cmd.Parameters.AddWithValue("@NetPay", netPay);
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    // Create new payroll record with Generated status
                                    string insertQuery = @"
                                INSERT INTO Payroll (
                                    EmployeeID, PayPeriodStart, PayPeriodEnd, TotalHoursWorked,
                                    HourlyRate, GrossPay, SSSDeduction, PhilHealthDeduction,
                                    PagIBIGDeduction, AdjustmentDeductions, AdjustmentRemarks,
                                    TotalDeductions, NetPay, PayrollStatus, GeneratedDate
                                ) VALUES (
                                    @EmployeeID, @PayPeriodStart, @PayPeriodEnd, @TotalHoursWorked,
                                    @HourlyRate, @GrossPay, @SSSDeduction, @PhilHealthDeduction,
                                    @PagIBIGDeduction, @AdjustmentDeductions, @AdjustmentRemarks,
                                    @TotalDeductions, @NetPay, 'Generated', @GeneratedDate
                                )";

                                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                                    {
                                        cmd.Parameters.AddWithValue("@EmployeeID", empId);
                                        cmd.Parameters.AddWithValue("@PayPeriodStart", dtpFrom.Value.Date);
                                        cmd.Parameters.AddWithValue("@PayPeriodEnd", dtpTo.Value.Date);
                                        cmd.Parameters.AddWithValue("@TotalHoursWorked", totalHoursWorked);
                                        cmd.Parameters.AddWithValue("@HourlyRate", calculations.HourlyRate);
                                        cmd.Parameters.AddWithValue("@GrossPay", grossPay);
                                        cmd.Parameters.AddWithValue("@SSSDeduction", calculations.SSSDeduction);
                                        cmd.Parameters.AddWithValue("@PhilHealthDeduction", calculations.PhilHealthDeduction);
                                        cmd.Parameters.AddWithValue("@PagIBIGDeduction", calculations.PagIbigDeduction);
                                        cmd.Parameters.AddWithValue("@AdjustmentDeductions", 0);
                                        cmd.Parameters.AddWithValue("@AdjustmentRemarks", DBNull.Value);
                                        cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
                                        cmd.Parameters.AddWithValue("@NetPay", netPay);
                                        cmd.Parameters.AddWithValue("@GeneratedDate", DateTime.Now);
                                        cmd.ExecuteNonQuery();
                                    }
                                }

                                // Update grid status
                                row.Cells["Status"].Value = "Generated";
                                processedCount++;
                            }
                            catch (Exception ex)
                            {
                                errorCount++;
                                System.Diagnostics.Debug.WriteLine($"Error processing employee {row.Cells["EmpID"].Value}: {ex.Message}");
                            }
                        }
                    }

                    UpdateStatus($"Status: Payroll generated successfully. Processed: {processedCount}, Errors: {errorCount}");

                    string message = $"Payroll has been generated successfully!\n\nProcessed: {processedCount} employees";
                    if (errorCount > 0)
                        message += $"\nErrors: {errorCount} employees (check logs for details)";

                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error generating payroll: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateStatus("Status: Error generating payroll.");
                }
            }
        }
        private decimal ParseHoursFromText(string hoursText)
        {
            // Parse "Xh Ym" format
            try
            {
                var parts = hoursText.Split(new[] { 'h', 'm' }, StringSplitOptions.RemoveEmptyEntries);
                int hours = int.Parse(parts[0].Trim());
                int minutes = parts.Length > 1 ? int.Parse(parts[1].Trim()) : 0;
                return hours + (minutes / 60m);
            }
            catch
            {
                return 0;
            }
        }
        private int? GetPayrollId(SqlConnection conn, int employeeId, DateTime startDate, DateTime endDate)
        {
            string query = @"SELECT PayrollID FROM Payroll 
                           WHERE EmployeeID = @EmployeeID 
                           AND PayPeriodStart = @StartDate 
                           AND PayPeriodEnd = @EndDate";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                object result = cmd.ExecuteScalar();
                return result != null ? (int?)Convert.ToInt32(result) : null;
            }
        }
        private PayrollCalculation RecalculateEmployeePayroll(SqlConnection conn, int employeeId, DateTime startDate, DateTime endDate, decimal totalHoursWorked)
        {
            // Get employee's daily rate
            decimal dailyRate = 500m;
            string rateQuery = @"SELECT jr.DailyRate FROM Employees e 
                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID 
                        WHERE e.EmployeeID = @EmployeeID";

            using (SqlCommand cmd = new SqlCommand(rateQuery, conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    dailyRate = Convert.ToDecimal(result);
            }

            decimal hourlyRate = dailyRate / 8m;

            // If no hours worked, return zero deductions
            if (totalHoursWorked == 0)
            {
                return new PayrollCalculation
                {
                    HourlyRate = hourlyRate,
                    SSSDeduction = 0m,
                    PhilHealthDeduction = 0m,
                    PagIbigDeduction = 0m
                };
            }

            // Calculate deductions only if employee has worked hours
            decimal monthlySalary = dailyRate * 26m;
            int weekNumber = DetermineWeekOfMonth(startDate, endDate);
            bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

            decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
            decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
            decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

            return new PayrollCalculation
            {
                HourlyRate = hourlyRate,
                SSSDeduction = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek),
                PhilHealthDeduction = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek),
                PagIbigDeduction = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek)
            };
        }
        private void BtnRelease_Click(object sender, EventArgs e)
        {
            if (dgvPayroll.Rows.Count == 0)
            {
                MessageBox.Show("No payroll data to release.", "Release Payroll",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool hasGenerated = false;
            foreach (DataGridViewRow row in dgvPayroll.Rows)
            {
                if (row.Cells["Status"].Value?.ToString().ToLower() == "generated")
                {
                    hasGenerated = true;
                    break;
                }
            }

            if (!hasGenerated)
            {
                MessageBox.Show("No generated payroll to release. Please generate payroll first.",
                    "Release Payroll", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to release this payroll?\n\n" +
                "This action will:\n" +
                "- Mark payroll as Released\n" +
                "- Lock ALL editing capabilities\n" +
                "- Make payslips official\n" +
                "- Set the paid date\n\n" +
                "This cannot be undone.",
                "Confirm Payroll Release",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int releasedCount = 0;
                    DateTime paidDate = DateTime.Now;

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        foreach (DataGridViewRow row in dgvPayroll.Rows)
                        {
                            if (row.Cells["Status"].Value?.ToString().ToLower() == "generated")
                            {
                                int empId = Convert.ToInt32(row.Cells["EmpID"].Value);

                                string updateQuery = @"
                                    UPDATE Payroll SET 
                                        PayrollStatus = 'Released',
                                        PaidDate = @PaidDate
                                    WHERE EmployeeID = @EmployeeID 
                                    AND PayPeriodStart = @StartDate 
                                    AND PayPeriodEnd = @EndDate
                                    AND PayrollStatus = 'Generated'";

                                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                                {
                                    cmd.Parameters.AddWithValue("@PaidDate", paidDate);
                                    cmd.Parameters.AddWithValue("@EmployeeID", empId);
                                    cmd.Parameters.AddWithValue("@StartDate", dtpFrom.Value.Date);
                                    cmd.Parameters.AddWithValue("@EndDate", dtpTo.Value.Date);

                                    int rowsAffected = cmd.ExecuteNonQuery();
                                    if (rowsAffected > 0)
                                    {
                                        row.Cells["Status"].Value = "Released";
                                        releasedCount++;
                                    }
                                }
                            }
                        }
                    }

                    UpdateStatus($"Status: Payroll released on {paidDate:MM/dd/yyyy hh:mm tt}");
                    MessageBox.Show(
                        $"Payroll has been released successfully!\n\n" +
                        $"Released: {releasedCount} employees\n\n" +
                        $"Records are now locked and visible in Payroll History.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error releasing payroll: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateStatus("Status: Error releasing payroll.");
                }
            }
        }
        private void DgvPayroll_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int empId = Convert.ToInt32(dgvPayroll.Rows[e.RowIndex].Cells["EmpID"].Value);
            string status = dgvPayroll.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

            DateTime dateFrom = dtpFrom.Value.Date;
            DateTime dateTo = dtpTo.Value.Date;

            PayrollDetailsModal modal = new PayrollDetailsModal(empId, dateFrom, dateTo, status);
            if (modal.ShowDialog() == DialogResult.OK)
            {
                BtnLoadData_Click(sender, e);
            }
        }
        private void BtnViewPast_Click(object sender, EventArgs e)
        {
            UpdateStatus("Status: Opening payroll history...");

            try
            {
                Form historyForm = new Form
                {
                    Text = "Payroll History",
                    Size = new Size(1000, 600),
                    StartPosition = FormStartPosition.CenterParent
                };

                DataGridView dgvHistory = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
                };

                dgvHistory.Columns.Add("PayPeriodStart", "Period Start");
                dgvHistory.Columns.Add("PayPeriodEnd", "Period End");
                dgvHistory.Columns.Add("Employees", "Employees");
                dgvHistory.Columns.Add("TotalPayout", "Total Payout");
                dgvHistory.Columns.Add("Status", "Status");
                dgvHistory.Columns.Add("GeneratedDate", "Date Generated");

                DataGridViewButtonColumn btnViewDetails = new DataGridViewButtonColumn
                {
                    Name = "ViewDetails",
                    HeaderText = "Action",
                    Text = "View Details",
                    UseColumnTextForButtonValue = true,
                    Width = 100
                };
                dgvHistory.Columns.Add(btnViewDetails);

                LoadPayrollHistory(dgvHistory);

                dgvHistory.CellContentClick += (s, args) =>
                {
                    if (args.RowIndex < 0) return;

                    if (dgvHistory.Columns[args.ColumnIndex].Name == "ViewDetails")
                    {
                        DateTime periodStart = Convert.ToDateTime(dgvHistory.Rows[args.RowIndex].Cells["PayPeriodStart"].Value);
                        DateTime periodEnd = Convert.ToDateTime(dgvHistory.Rows[args.RowIndex].Cells["PayPeriodEnd"].Value);
                        ShowPayrollPeriodDetails(periodStart, periodEnd);
                    }
                };

                dgvHistory.CellFormatting += (s, args) =>
                {
                    if (dgvHistory.Columns[args.ColumnIndex].Name == "Status" && args.Value != null)
                    {
                        string status = args.Value.ToString();
                        DataGridViewCell cell = dgvHistory.Rows[args.RowIndex].Cells[args.ColumnIndex];

                        if (status.ToLower() == "released")
                        {
                            cell.Style.BackColor = Color.FromArgb(220, 252, 231);
                            cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
                        }
                    }
                };

                historyForm.Controls.Add(dgvHistory);
                historyForm.ShowDialog();

                UpdateStatus("Status: Ready.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening history: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Status: Error opening history.");
            }
        }
        private void LoadPayrollHistory(DataGridView dgv)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    PayPeriodStart,
                    PayPeriodEnd,
                    COUNT(DISTINCT EmployeeID) AS EmployeeCount,
                    SUM(NetPay) AS TotalPayout,
                    PayrollStatus,
                    MAX(GeneratedDate) AS GeneratedDate
                FROM Payroll
                WHERE PayrollStatus = 'Released'
                GROUP BY PayPeriodStart, PayPeriodEnd, PayrollStatus
                ORDER BY PayPeriodStart DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime periodStart = Convert.ToDateTime(reader["PayPeriodStart"]);
                                DateTime periodEnd = Convert.ToDateTime(reader["PayPeriodEnd"]);
                                int employeeCount = Convert.ToInt32(reader["EmployeeCount"]);
                                decimal totalPayout = Convert.ToDecimal(reader["TotalPayout"]);
                                string status = reader["PayrollStatus"].ToString();
                                DateTime generatedDate = reader["GeneratedDate"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["GeneratedDate"])
                                    : DateTime.Now;

                                dgv.Rows.Add(
                                    periodStart.ToString("yyyy-MM-dd"),
                                    periodEnd.ToString("yyyy-MM-dd"),
                                    employeeCount,
                                    $"₱{totalPayout:N2}",
                                    status,
                                    generatedDate.ToString("MMM dd, yyyy hh:mm tt")
                                );
                            }
                        }
                    }

                    if (dgv.Rows.Count == 0)
                    {
                        MessageBox.Show("No released payroll history found.", "Payroll History",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading payroll history: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ShowPayrollPeriodDetails(DateTime periodStart, DateTime periodEnd)
        {
            try
            {
                Form detailsForm = new Form
                {
                    Text = $"Payroll Details - {periodStart:MMM dd} to {periodEnd:MMM dd, yyyy}",
                    Size = new Size(1000, 600),
                    StartPosition = FormStartPosition.CenterParent
                };

                DataGridView dgvDetails = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
                };

                dgvDetails.Columns.Add("EmployeeID", "Emp ID");
                dgvDetails.Columns.Add("FullName", "Full Name");
                dgvDetails.Columns.Add("GrossPay", "Gross Pay");
                dgvDetails.Columns.Add("TotalDeductions", "Deductions");
                dgvDetails.Columns.Add("NetPay", "Net Pay");
                dgvDetails.Columns.Add("Status", "Status");

                DataGridViewButtonColumn btnView = new DataGridViewButtonColumn
                {
                    Name = "ViewPayslip",
                    HeaderText = "Action",
                    Text = "View",
                    UseColumnTextForButtonValue = true,
                    Width = 80
                };
                dgvDetails.Columns.Add(btnView);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    p.EmployeeID,
                    e.FullName,
                    p.GrossPay,
                    p.TotalDeductions,
                    p.NetPay,
                    p.PayrollStatus
                FROM Payroll p
                INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
                WHERE p.PayPeriodStart = @PeriodStart 
                AND p.PayPeriodEnd = @PeriodEnd
                AND p.TotalHoursWorked > 0
                ORDER BY e.FullName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PeriodStart", periodStart);
                        cmd.Parameters.AddWithValue("@PeriodEnd", periodEnd);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dgvDetails.Rows.Add(
                                    reader["EmployeeID"],
                                    reader["FullName"],
                                    $"₱{Convert.ToDecimal(reader["GrossPay"]):N2}",
                                    $"₱{Convert.ToDecimal(reader["TotalDeductions"]):N2}",
                                    $"₱{Convert.ToDecimal(reader["NetPay"]):N2}",
                                    reader["PayrollStatus"]
                                );
                            }
                        }
                    }
                }

                dgvDetails.CellContentClick += (s, args) =>
                {
                    if (args.RowIndex < 0) return;

                    if (dgvDetails.Columns[args.ColumnIndex].Name == "ViewPayslip")
                    {
                        int empId = Convert.ToInt32(dgvDetails.Rows[args.RowIndex].Cells["EmployeeID"].Value);
                        string status = dgvDetails.Rows[args.RowIndex].Cells["Status"].Value?.ToString();

                        PayrollDetailsModal modal = new PayrollDetailsModal(empId, periodStart, periodEnd, status);
                        modal.ShowDialog();
                    }
                };

                dgvDetails.CellFormatting += (s, args) =>
                {
                    if (dgvDetails.Columns[args.ColumnIndex].Name == "Status" && args.Value != null)
                    {
                        string status = args.Value.ToString();
                        DataGridViewCell cell = dgvDetails.Rows[args.RowIndex].Cells[args.ColumnIndex];

                        if (status.ToLower() == "released")
                        {
                            cell.Style.BackColor = Color.FromArgb(220, 252, 231);
                            cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
                        }
                    }
                };

                detailsForm.Controls.Add(dgvDetails);
                detailsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error showing period details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (dgvPayroll.Rows.Count == 0)
            {
                MessageBox.Show("No payroll data to print.", "Print",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Check if there are any Generated or Released payrolls
            bool hasValidPayroll = false;
            foreach (DataGridViewRow row in dgvPayroll.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString()?.ToLower();
                if (status == "generated" || status == "released")
                {
                    hasValidPayroll = true;
                    break;
                }
            }

            if (!hasValidPayroll)
            {
                MessageBox.Show("Payslips can only be printed for Generated or Released payroll.\n\n" +
                    "Please generate the payroll first.",
                    "Print Payslips", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Print all payslips for this payroll period?\n\n" +
                "This will generate payslips for all employees with Generated or Released status.",
                "Print All Payslips",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    List<PayslipData> payslips = CollectPayslipData();

                    if (payslips.Count == 0)
                    {
                        MessageBox.Show("No payslips available to print.", "Print",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    PayslipPrintPreview previewForm = new PayslipPrintPreview(payslips);
                    previewForm.ShowDialog();

                    UpdateStatus($"Status: Print preview closed. {payslips.Count} payslips ready.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error preparing payslips for print: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateStatus("Status: Error preparing print.");
                }
            }
        }
        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvPayroll.Rows.Count == 0)
            {
                MessageBox.Show("No payroll data to export.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx|CSV Files|*.csv|PDF Files|*.pdf",
                Title = "Export Payroll Data",
                FileName = $"Payroll_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show($"Payroll data would be exported to:\n{saveDialog.FileName}\n\n" +
                    "Export functionality will be fully implemented in the next update.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UpdateStatus($"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}");
            }
        }
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                foreach (DataGridViewRow row in dgvPayroll.Rows)
                {
                    row.Visible = true;
                }
                return;
            }

            foreach (DataGridViewRow row in dgvPayroll.Rows)
            {
                if (row.Cells["FullName"].Value == null) continue;

                row.Visible = row.Cells["FullName"].Value
                    .ToString()
                    .IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0;
            }
        }
        private void UpdateStatus(string message)
        {
            if (lblStatus != null)
                lblStatus.Text = message;
        }
        private class PayrollItem
        {
            public int EmployeeID { get; set; }
            public string FullName { get; set; }
            public string PayrollPeriod { get; set; }
            public decimal TotalHoursWorked { get; set; }
            public decimal GrossPay { get; set; }
            public decimal SSSDeduction { get; set; }
            public decimal PhilHealthDeduction { get; set; }
            public decimal PagIbigDeduction { get; set; }
            public decimal MissingTimeLogDeduction { get; set; }
            public decimal TotalDeductions { get; set; }
            public decimal NetPay { get; set; }
            public string Status { get; set; }
            public int TotalLateDays { get; set; }
            public int TotalUndertimeDays { get; set; }
            public int TotalMissingTimeLogs { get; set; }
        }
        private class PayrollCalculation
        {
            public decimal HourlyRate { get; set; }
            public decimal SSSDeduction { get; set; }
            public decimal PhilHealthDeduction { get; set; }
            public decimal PagIbigDeduction { get; set; }
        }
        public class PayslipData
        {
            public string EmployeeNo { get; set; }
            public string EmployeeName { get; set; }
            public string JobRole { get; set; }
            public string PayrollPeriod { get; set; }
            public string PayDate { get; set; }
            public string PayslipNo { get; set; }
            public decimal BasicPay { get; set; }
            public decimal SSSDeduction { get; set; }
            public decimal PhilHealthDeduction { get; set; }
            public decimal PagIbigDeduction { get; set; }
            public decimal MissingTimeLogDeduction { get; set; }
            public decimal CashAdvance { get; set; }
            public decimal TotalEarnings { get; set; }
            public decimal TotalDeductions { get; set; }
            public decimal GrossPay { get; set; }
            public decimal NetPay { get; set; }
            public int WorkDays { get; set; }
            public int PresentDays { get; set; }
            public int AbsentDays { get; set; }
            public int LateMinutes { get; set; }
            public int UndertimeMinutes { get; set; }
        }
        public class PayslipPrintPreview : Form
        {
            private List<PayslipData> payslips;
            private PrintDocument printDocument;
            private PrintPreviewControl printPreviewControl;
            private int currentPayslipIndex = 0;
            private int previewPayslipIndex = 0;
            private Button btnPrint, btnClose, btnPrevious, btnNext;
            private Label lblPageInfo;

            public PayslipPrintPreview(List<PayslipData> payslipData)
            {
                this.payslips = payslipData;
                InitializeComponents();
                SetupPrintDocument();
                UpdatePreview();
            }

            private void InitializeComponents()
            {
                this.Text = "Payslip Print Preview";
                this.Size = new Size(1100, 800);
                this.StartPosition = FormStartPosition.CenterParent;
                this.BackColor = Color.White;
                this.WindowState = FormWindowState.Maximized; // Maximize for better view

                Panel topPanel = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 55,
                    BackColor = Color.FromArgb(45, 52, 54),
                    Padding = new Padding(8)
                };

                btnPrint = new Button
                {
                    Text = "Print All",
                    Size = new Size(95, 38),
                    Location = new Point(8, 8),
                    BackColor = Color.FromArgb(94, 148, 255),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                btnPrint.FlatAppearance.BorderSize = 0;
                btnPrint.Click += BtnPrint_Click;

                btnClose = new Button
                {
                    Text = "Close",
                    Size = new Size(95, 38),
                    Location = new Point(110, 8),
                    BackColor = Color.FromArgb(231, 76, 60),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                btnClose.FlatAppearance.BorderSize = 0;
                btnClose.Click += (s, e) => this.Close();

                btnPrevious = new Button
                {
                    Text = "◄ Previous",
                    Size = new Size(100, 38),
                    Location = new Point(220, 8),
                    BackColor = Color.FromArgb(52, 152, 219),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Enabled = false,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                btnPrevious.FlatAppearance.BorderSize = 0;
                btnPrevious.Click += BtnPrevious_Click;

                btnNext = new Button
                {
                    Text = "Next ►",
                    Size = new Size(100, 38),
                    Location = new Point(328, 8),
                    BackColor = Color.FromArgb(52, 152, 219),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Enabled = payslips.Count > 1,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                btnNext.FlatAppearance.BorderSize = 0;
                btnNext.Click += BtnNext_Click;

                lblPageInfo = new Label
                {
                    Text = $"Payslip 1 of {payslips.Count}",
                    AutoSize = true,
                    Location = new Point(445, 18),
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = Color.White
                };

                topPanel.Controls.Add(btnPrint);
                topPanel.Controls.Add(btnClose);
                topPanel.Controls.Add(btnPrevious);
                topPanel.Controls.Add(btnNext);
                topPanel.Controls.Add(lblPageInfo);

                printPreviewControl = new PrintPreviewControl
                {
                    Dock = DockStyle.Fill,
                    Zoom = 1.3, // Increased zoom for better visibility
                    AutoZoom = false
                };

                this.Controls.Add(printPreviewControl);
                this.Controls.Add(topPanel);
            }

            private void BtnPrevious_Click(object sender, EventArgs e)
            {
                if (previewPayslipIndex > 0)
                {
                    previewPayslipIndex--;
                    UpdatePreview();
                }
            }

            private void BtnNext_Click(object sender, EventArgs e)
            {
                if (previewPayslipIndex < payslips.Count - 1)
                {
                    previewPayslipIndex++;
                    UpdatePreview();
                }
            }

            private void UpdatePreview()
            {
                btnPrevious.Enabled = previewPayslipIndex > 0;
                btnNext.Enabled = previewPayslipIndex < payslips.Count - 1;
                lblPageInfo.Text = $"Payslip {previewPayslipIndex + 1} of {payslips.Count}";
                currentPayslipIndex = previewPayslipIndex;
                printPreviewControl.InvalidatePreview();
            }

            private void SetupPrintDocument()
            {
                printDocument = new PrintDocument();
                printDocument.DefaultPageSettings.PaperSize = new PaperSize("Half A4",
                    (int)(8.27 * 100), (int)(5.85 * 100));
                printDocument.DefaultPageSettings.Margins = new Margins(30, 30, 30, 30);
                printDocument.PrintPage += PrintDocument_PrintPage;
                printPreviewControl.Document = printDocument;
            }

            private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
            {
                if (currentPayslipIndex >= payslips.Count)
                {
                    e.HasMorePages = false;
                    return;
                }

                PayslipData payslip = payslips[currentPayslipIndex];
                Graphics g = e.Graphics;

                // Larger fonts
                Font headerFont = new Font("Courier New", 10, FontStyle.Bold);
                Font normalFont = new Font("Courier New", 9, FontStyle.Regular);
                Font smallFont = new Font("Courier New", 8, FontStyle.Regular);
                Font titleFont = new Font("Courier New", 12, FontStyle.Bold);
                Font netPayFont = new Font("Courier New", 10, FontStyle.Bold);

                Brush blackBrush = Brushes.Black;
                Pen borderPen = new Pen(Color.Black, 2); // Thicker border

                int leftMargin = 50;
                int rightMargin = e.MarginBounds.Right - 30;
                int contentWidth = rightMargin - leftMargin;

                int y = 40;
                int startY = y;

                int contentHeight = CalculateContentHeight(payslip);

                Rectangle borderRect = new Rectangle(leftMargin - 15, startY - 15,
                    contentWidth + 30, contentHeight + 30);
                g.DrawRectangle(borderPen, borderRect);

                // Company Header
                g.DrawString("JEFF & JESS HARDWARE & CONSTRUCTION SUPPLIES",
                    headerFont, blackBrush, leftMargin, y);
                y += 18;
                g.DrawString("Blk1 lot 7EVR road Brgy.Lawang Pari, CSJDM, Bulacan",
                    smallFont, blackBrush, leftMargin, y);
                y += 14;
                g.DrawString("TIN: 123-456-789-000", smallFont, blackBrush, leftMargin, y);
                y += 20;

                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
                y += 15;

                // Title
                string title = "PAYSLIP";
                SizeF titleSize = g.MeasureString(title, titleFont);
                g.DrawString(title, titleFont, blackBrush,
                    leftMargin + (contentWidth - titleSize.Width) / 2, y);
                y += 25;

                // Payroll Period
                g.DrawString($"Payroll Period: {payslip.PayrollPeriod}   Pay Date: {payslip.PayDate}",
                    normalFont, blackBrush, leftMargin, y);
                y += 15;
                g.DrawString($"Payslip No: {payslip.PayslipNo}", normalFont, blackBrush, leftMargin, y);
                y += 20;

                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
                y += 15;

                // Employee Info
                g.DrawString($"Employee No : {payslip.EmployeeNo}", normalFont, blackBrush, leftMargin, y);
                y += 15;
                g.DrawString($"Employee Name: {payslip.EmployeeName}  Pay Method      : Cash",
                    normalFont, blackBrush, leftMargin, y);
                y += 15;
                g.DrawString($"Job Role    : {payslip.JobRole}", normalFont, blackBrush, leftMargin, y);
                y += 20;

                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
                y += 15;

                // Earnings and Deductions Header
                g.DrawString("EARNINGS", normalFont, blackBrush, leftMargin, y);
                g.DrawString("DEDUCTIONS", normalFont, blackBrush, leftMargin + 300, y);
                y += 15;
                g.DrawString(new string('-', 60), normalFont, blackBrush, leftMargin, y);
                y += 17;

                // Earnings Column
                int earningsY = y;
                g.DrawString($"Basic Pay ({payslip.WorkDays} days)", normalFont, blackBrush, leftMargin, earningsY);
                g.DrawString($"₱{payslip.BasicPay:N2}", normalFont, blackBrush, leftMargin + 180, earningsY);

                // Deductions Column
                int deductionsY = y;
                g.DrawString("SSS", normalFont, blackBrush, leftMargin + 300, deductionsY);
                g.DrawString($"₱{payslip.SSSDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
                deductionsY += 15;

                g.DrawString("PhilHealth", normalFont, blackBrush, leftMargin + 300, deductionsY);
                g.DrawString($"₱{payslip.PhilHealthDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
                deductionsY += 15;

                g.DrawString("Pag-IBIG", normalFont, blackBrush, leftMargin + 300, deductionsY);
                g.DrawString($"₱{payslip.PagIbigDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
                deductionsY += 15;

                if (payslip.MissingTimeLogDeduction > 0)
                {
                    g.DrawString("Missing Time Logs", normalFont, blackBrush, leftMargin + 300, deductionsY);
                    g.DrawString($"₱{payslip.MissingTimeLogDeduction:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
                    deductionsY += 15;
                }

                if (payslip.CashAdvance > 0)
                {
                    g.DrawString("Cash Advance", normalFont, blackBrush, leftMargin + 300, deductionsY);
                    g.DrawString($"₱{payslip.CashAdvance:N2}", normalFont, blackBrush, rightMargin - 80, deductionsY);
                    deductionsY += 15;
                }

                y = Math.Max(earningsY, deductionsY) + 20;

                // Totals
                g.DrawString($"TOTAL EARNINGS           ₱{payslip.TotalEarnings:N2}",
                    normalFont, blackBrush, leftMargin, y);
                g.DrawString($"TOTAL DEDUCTIONS ₱{payslip.TotalDeductions:N2}",
                    normalFont, blackBrush, leftMargin + 300, y);
                y += 20;

                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
                y += 15;

                // Summary Section
                g.DrawString($"GROSS PAY        :  ₱{payslip.GrossPay:N2}",
                    normalFont, blackBrush, leftMargin, y);
                y += 15;
                g.DrawString($"TOTAL DEDUCTIONS : ₱{payslip.TotalDeductions:N2}",
                    normalFont, blackBrush, leftMargin, y);
                y += 20;

                decimal netPay = payslip.GrossPay - payslip.TotalDeductions;
                g.DrawString($"NET PAY          : ₱{netPay:N2}",
                    netPayFont, blackBrush, leftMargin, y);
                y += 20;

                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
                y += 15;

                // Attendance Section
                g.DrawString($"Attendance: Work Days {payslip.WorkDays} | Present {payslip.PresentDays} | Absent {payslip.AbsentDays}",
                    normalFont, blackBrush, leftMargin, y);
                y += 15;
                g.DrawString($"Late: {payslip.LateMinutes} mins | Undertime: {payslip.UndertimeMinutes} mins",
                    normalFont, blackBrush, leftMargin, y);
                y += 20;

                g.DrawLine(borderPen, leftMargin - 8, y, rightMargin + 8, y);
                y += 15;

                // Footer
                g.DrawString("Prepared By: JeffnJessHRMgmt System", smallFont, blackBrush, leftMargin, y);
                y += 12;
                g.DrawString($"Generated On: {DateTime.Now:MMM dd, yyyy hh:mm tt}",
                    smallFont, blackBrush, leftMargin, y);
                y += 12;
                g.DrawString("This is a system-generated payslip.", smallFont, blackBrush, leftMargin, y);

                currentPayslipIndex++;
                e.HasMorePages = currentPayslipIndex < payslips.Count;
            }

            private int CalculateContentHeight(PayslipData payslip)
            {
                int height = 0;

                // Header section
                height += 18 + 14 + 20 + 15;

                // Title section
                height += 25 + 15 + 15 + 20 + 15;

                // Employee info
                height += 15 + 15 + 15 + 20 + 15;

                // Earnings/Deductions header
                height += 15 + 15 + 17;

                // Deductions count
                int deductionLines = 3;
                if (payslip.MissingTimeLogDeduction > 0) deductionLines++;
                if (payslip.CashAdvance > 0) deductionLines++;

                height += Math.Max(1, deductionLines) * 15 + 20;

                // Totals
                height += 20 + 15;

                // Summary
                height += 15 + 15 + 20 + 20 + 15;

                // Attendance
                height += 15 + 15 + 20 + 15;

                // Footer
                height += 12 + 12 + 12;

                return height;
            }

            private void BtnPrint_Click(object sender, EventArgs e)
            {
                try
                {
                    PrintDialog printDialog = new PrintDialog();
                    printDialog.Document = printDocument;

                    if (printDialog.ShowDialog() == DialogResult.OK)
                    {
                        currentPayslipIndex = 0;
                        printDocument.Print();
                        MessageBox.Show($"Successfully printed {payslips.Count} payslip(s).",
                            "Print Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error printing: {ex.Message}", "Print Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}


