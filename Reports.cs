//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Drawing.Printing;
//using System.IO;
//using System.Linq;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Reports : UserControl
//    {
//        // Use your existing connection string from your project
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";

//        private PrintDocument printDoc;
//        private DataTable currentReportData;

//        // Dictionary to map employee names to IDs
//        private Dictionary<string, int> employeeMap = new Dictionary<string, int>();

//        public Reports()
//        {
//            InitializeComponent();
//            ConfigureDropdowns();
//            HookEvents();
//            LoadEmployees();
//            LoadReportTypes();
//            SetDefaultReportType();
//        }

//        private void ConfigureDropdowns()
//        {
//            // SiticoneDropdown has built-in search functionality
//            // No additional configuration needed - search works automatically when typing
//        }

//        private void HookEvents()
//        {
//            btnGenerate.Click += BtnGenerate_Click;
//            btnPrint.Click += BtnPrint_Click;
//            btnPrintProof.Click += BtnPrintProof_Click;
//            btnExport.Click += BtnExport_Click;
//            btnBack.Click += BtnBack_Click;
//            cmbReportType.SelectedIndexChanged += CmbReportType_SelectedIndexChanged;
//        }

//        private void LoadReportTypes()
//        {
//            cmbReportType.Items.Clear();
//            cmbReportType.Items.Add("Payroll Summary");
//            cmbReportType.Items.Add("Attendance Summary");
//        }

//        private void SetDefaultReportType()
//        {
//            if (cmbReportType.Items.Count > 0)
//                cmbReportType.SelectedIndex = 0;
//        }

//        private void LoadEmployees()
//        {
//            try
//            {
//                cmbEmployee.Items.Clear();
//                employeeMap.Clear();

//                // Add "All Employees" option
//                cmbEmployee.Items.Add("All Employees");

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = @"SELECT EmployeeID, FullName 
//                                   FROM Employees 
//                                   ORDER BY FullName";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int employeeID = reader.GetInt32(0);
//                            string fullName = reader.GetString(1);

//                            // Add employee name to dropdown
//                            cmbEmployee.Items.Add(fullName);

//                            // Map name to ID
//                            employeeMap[fullName] = employeeID;
//                        }
//                    }
//                }

//                if (cmbEmployee.Items.Count > 0)
//                    cmbEmployee.SelectedIndex = 0;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading employees: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void CmbReportType_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            // Enable/disable Print Proof button based on report type
//            if (cmbReportType.SelectedItem != null)
//            {
//                btnPrintProof.Enabled = cmbReportType.SelectedItem.ToString() == "Attendance Summary";
//            }
//        }

//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            if (cmbReportType.SelectedIndex == -1)
//            {
//                MessageBox.Show("Please select a report type.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            if (dtpFrom.Value > dtpTo.Value)
//            {
//                MessageBox.Show("'From' date cannot be later than 'To' date.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            Cursor = Cursors.WaitCursor;

//            try
//            {
//                if (cmbReportType.SelectedItem.ToString() == "Payroll Summary")
//                    GeneratePayrollSummary();
//                else
//                    GenerateAttendanceSummary();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error generating report: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            finally
//            {
//                Cursor = Cursors.Default;
//            }
//        }

//        private void GeneratePayrollSummary()
//        {
//            dgvReport.Columns.Clear();

//            // Setup columns for Payroll Summary
//            dgvReport.Columns.Add("EmployeeID", "ID");
//            dgvReport.Columns.Add("EmployeeName", "Employee Name");
//            dgvReport.Columns.Add("PayPeriod", "Pay Period");
//            dgvReport.Columns.Add("TotalHours", "Total Hours");
//            dgvReport.Columns.Add("HourlyRate", "Hourly Rate");
//            dgvReport.Columns.Add("GrossPay", "Gross Pay");
//            dgvReport.Columns.Add("TotalDeductions", "Total Deductions");
//            dgvReport.Columns.Add("NetPay", "Net Pay");
//            dgvReport.Columns.Add("Status", "Status");

//            dgvReport.Columns["EmployeeID"].Width = 60;
//            dgvReport.Columns["EmployeeName"].Width = 180;
//            dgvReport.Columns["PayPeriod"].Width = 150;
//            dgvReport.Columns["TotalHours"].Width = 100;
//            dgvReport.Columns["HourlyRate"].Width = 100;
//            dgvReport.Columns["GrossPay"].Width = 120;
//            dgvReport.Columns["TotalDeductions"].Width = 130;
//            dgvReport.Columns["NetPay"].Width = 120;
//            dgvReport.Columns["Status"].Width = 100;

//            string employeeFilter = GetEmployeeFilter();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                string query = $@"
//                    SELECT 
//                        e.EmployeeID,
//                        e.FullName AS EmployeeName,
//                        CONCAT(CONVERT(VARCHAR(10), p.PayPeriodStart, 101), ' - ', 
//                               CONVERT(VARCHAR(10), p.PayPeriodEnd, 101)) AS PayPeriod,
//                        p.TotalHoursWorked,
//                        p.HourlyRate,
//                        p.GrossPay,
//                        p.TotalDeductions,
//                        p.NetPay,
//                        p.PayrollStatus
//                    FROM Payroll p
//                    INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
//                    WHERE p.PayPeriodStart >= @FromDate 
//                      AND p.PayPeriodEnd <= @ToDate
//                      {employeeFilter}
//                    ORDER BY e.FullName, p.PayPeriodStart";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
//                    cmd.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);

//                    if (!string.IsNullOrEmpty(employeeFilter))
//                    {
//                        int employeeID = GetSelectedEmployeeID();
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                    }

//                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
//                    {
//                        currentReportData = new DataTable();
//                        adapter.Fill(currentReportData);
//                    }
//                }
//            }

//            dgvReport.Rows.Clear();
//            decimal totalGross = 0, totalDeductions = 0, totalNet = 0;
//            decimal totalHours = 0;

//            foreach (DataRow row in currentReportData.Rows)
//            {
//                dgvReport.Rows.Add(
//                    row["EmployeeID"],
//                    row["EmployeeName"],
//                    row["PayPeriod"],
//                    $"{row["TotalHoursWorked"]:F2}",
//                    $"₱{row["HourlyRate"]:F2}",
//                    $"₱{row["GrossPay"]:F2}",
//                    $"₱{row["TotalDeductions"]:F2}",
//                    $"₱{row["NetPay"]:F2}",
//                    row["PayrollStatus"]
//                );

//                totalHours += Convert.ToDecimal(row["TotalHoursWorked"]);
//                totalGross += Convert.ToDecimal(row["GrossPay"]);
//                totalDeductions += Convert.ToDecimal(row["TotalDeductions"]);
//                totalNet += Convert.ToDecimal(row["NetPay"]);
//            }

//            UpdatePayrollSummary(currentReportData.Rows.Count, totalHours, totalGross,
//                totalDeductions, totalNet);
//        }

//        private void GenerateAttendanceSummary()
//        {
//            dgvReport.Columns.Clear();

//            // Setup columns for Attendance Summary
//            dgvReport.Columns.Add("EmployeeID", "ID");
//            dgvReport.Columns.Add("EmployeeName", "Employee Name");
//            dgvReport.Columns.Add("Date", "Date");
//            dgvReport.Columns.Add("TimeIn", "Time In");
//            dgvReport.Columns.Add("TimeOut", "Time Out");
//            dgvReport.Columns.Add("HoursWorked", "Hours Worked");
//            dgvReport.Columns.Add("LateMinutes", "Late (mins)");
//            dgvReport.Columns.Add("Undertime", "Undertime (hrs)");
//            dgvReport.Columns.Add("Status", "Status");

//            dgvReport.Columns["EmployeeID"].Width = 60;
//            dgvReport.Columns["EmployeeName"].Width = 180;
//            dgvReport.Columns["Date"].Width = 100;
//            dgvReport.Columns["TimeIn"].Width = 100;
//            dgvReport.Columns["TimeOut"].Width = 100;
//            dgvReport.Columns["HoursWorked"].Width = 110;
//            dgvReport.Columns["LateMinutes"].Width = 100;
//            dgvReport.Columns["Undertime"].Width = 110;
//            dgvReport.Columns["Status"].Width = 120;

//            string employeeFilter = GetEmployeeFilter();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                string query = $@"
//                    SELECT 
//                        e.EmployeeID,
//                        e.FullName AS EmployeeName,
//                        a.AttendanceDate,
//                        a.TimeIn,
//                        a.TimeOut,
//                        a.TotalHoursWorked,
//                        ISNULL(a.LateMinutes, 0) AS LateMinutes,
//                        ISNULL(a.UndertimeHours, 0) AS UndertimeHours,
//                        a.Status
//                    FROM Attendance a
//                    INNER JOIN Employees e ON a.EmployeeID = e.EmployeeID
//                    WHERE a.AttendanceDate >= @FromDate 
//                      AND a.AttendanceDate <= @ToDate
//                      {employeeFilter}
//                    ORDER BY e.FullName, a.AttendanceDate";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
//                    cmd.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);

//                    if (!string.IsNullOrEmpty(employeeFilter))
//                    {
//                        int employeeID = GetSelectedEmployeeID();
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                    }

//                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
//                    {
//                        currentReportData = new DataTable();
//                        adapter.Fill(currentReportData);
//                    }
//                }
//            }

//            dgvReport.Rows.Clear();
//            decimal totalHours = 0;
//            int totalLateMinutes = 0;
//            decimal totalUndertime = 0;
//            int totalAbsences = 0;

//            foreach (DataRow row in currentReportData.Rows)
//            {
//                string timeIn = row["TimeIn"] != DBNull.Value
//                    ? Convert.ToDateTime(row["TimeIn"]).ToString("hh:mm tt")
//                    : "N/A";
//                string timeOut = row["TimeOut"] != DBNull.Value
//                    ? Convert.ToDateTime(row["TimeOut"]).ToString("hh:mm tt")
//                    : "N/A";

//                dgvReport.Rows.Add(
//                    row["EmployeeID"],
//                    row["EmployeeName"],
//                    Convert.ToDateTime(row["AttendanceDate"]).ToString("MM/dd/yyyy"),
//                    timeIn,
//                    timeOut,
//                    row["TotalHoursWorked"] != DBNull.Value ? $"{row["TotalHoursWorked"]:F2}" : "0.00",
//                    row["LateMinutes"],
//                    $"{row["UndertimeHours"]:F2}",
//                    row["Status"]
//                );

//                if (row["TotalHoursWorked"] != DBNull.Value)
//                    totalHours += Convert.ToDecimal(row["TotalHoursWorked"]);

//                totalLateMinutes += Convert.ToInt32(row["LateMinutes"]);
//                totalUndertime += Convert.ToDecimal(row["UndertimeHours"]);

//                if (row["Status"].ToString().Contains("Absent"))
//                    totalAbsences++;
//            }

//            UpdateAttendanceSummary(currentReportData.Rows.Count, totalHours,
//                totalLateMinutes, totalUndertime, totalAbsences);
//        }

//        private string GetEmployeeFilter()
//        {
//            if (cmbEmployee.SelectedIndex > 0 && cmbEmployee.SelectedItem != null)
//            {
//                string selectedName = cmbEmployee.SelectedItem.ToString();
//                if (selectedName != "All Employees")
//                {
//                    return "AND e.EmployeeID = @EmployeeID";
//                }
//            }
//            return string.Empty;
//        }

//        private int GetSelectedEmployeeID()
//        {
//            if (cmbEmployee.SelectedIndex > 0 && cmbEmployee.SelectedItem != null)
//            {
//                string selectedName = cmbEmployee.SelectedItem.ToString();
//                if (employeeMap.ContainsKey(selectedName))
//                {
//                    return employeeMap[selectedName];
//                }
//            }
//            return 0;
//        }

//        private string GetSelectedEmployeeName()
//        {
//            if (cmbEmployee.SelectedIndex > 0 && cmbEmployee.SelectedItem != null)
//            {
//                return cmbEmployee.SelectedItem.ToString();
//            }
//            return "All Employees";
//        }

//        private void UpdatePayrollSummary(int recordCount, decimal totalHours,
//            decimal totalGross, decimal totalDeductions, decimal totalNet)
//        {
//            lblSummaryDetails.Text = $"Records: {recordCount} | Total Hours: {totalHours:F2} | " +
//                $"Gross Pay: ₱{totalGross:N2} | Deductions: ₱{totalDeductions:N2} | " +
//                $"Net Pay: ₱{totalNet:N2}";
//        }

//        private void UpdateAttendanceSummary(int recordCount, decimal totalHours,
//            int totalLate, decimal totalUndertime, int totalAbsences)
//        {
//            lblSummaryDetails.Text = $"Records: {recordCount} | Total Hours: {totalHours:F2} | " +
//                $"Total Late: {totalLate} mins | Undertime: {totalUndertime:F2} hrs | " +
//                $"Absences: {totalAbsences}";
//        }

//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvReport.Rows.Count == 0)
//            {
//                MessageBox.Show("No data to export. Please generate a report first.",
//                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            SaveFileDialog sfd = new SaveFileDialog
//            {
//                Filter = "CSV Files (*.csv)|*.csv",
//                FileName = $"{cmbReportType.SelectedItem}_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
//            };

//            if (sfd.ShowDialog() == DialogResult.OK)
//            {
//                try
//                {
//                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
//                    {
//                        // Write headers
//                        for (int i = 0; i < dgvReport.Columns.Count; i++)
//                        {
//                            sw.Write(dgvReport.Columns[i].HeaderText);
//                            if (i < dgvReport.Columns.Count - 1) sw.Write(",");
//                        }
//                        sw.WriteLine();

//                        // Write data
//                        foreach (DataGridViewRow row in dgvReport.Rows)
//                        {
//                            for (int i = 0; i < row.Cells.Count; i++)
//                            {
//                                string value = row.Cells[i].Value?.ToString() ?? "";
//                                // Escape commas and quotes
//                                if (value.Contains(",") || value.Contains("\""))
//                                    value = $"\"{value.Replace("\"", "\"\"")}\"";

//                                sw.Write(value);
//                                if (i < row.Cells.Count - 1) sw.Write(",");
//                            }
//                            sw.WriteLine();
//                        }
//                    }

//                    MessageBox.Show("Report exported successfully!", "Export",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error exporting report: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }

//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            if (dgvReport.Rows.Count == 0)
//            {
//                MessageBox.Show("No data to print. Please generate a report first.",
//                    "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            printDoc = new PrintDocument();
//            printDoc.PrintPage += PrintDoc_PrintPage;

//            PrintDialog pd = new PrintDialog { Document = printDoc };

//            if (pd.ShowDialog() == DialogResult.OK)
//            {
//                try
//                {
//                    printDoc.Print();
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error printing report: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }

//        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
//        {
//            Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
//            Font headerFont = new Font("Segoe UI", 10, FontStyle.Bold);
//            Font dataFont = new Font("Segoe UI", 9);

//            int y = 50;
//            int x = 50;
//            int lineHeight = 25;

//            // Print title
//            string title = $"{cmbReportType.SelectedItem} Report";
//            e.Graphics.DrawString(title, titleFont, Brushes.Black, x, y);
//            y += 35;

//            // Print date range
//            string dateRange = $"Period: {dtpFrom.Value:MM/dd/yyyy} - {dtpTo.Value:MM/dd/yyyy}";
//            e.Graphics.DrawString(dateRange, dataFont, Brushes.Gray, x, y);
//            y += 25;

//            // Print employee
//            string employee = GetSelectedEmployeeName();
//            e.Graphics.DrawString($"Employee: {employee}", dataFont, Brushes.Gray, x, y);
//            y += 35;

//            // Print column headers
//            int colX = x;
//            int colWidth = 100;
//            foreach (DataGridViewColumn col in dgvReport.Columns)
//            {
//                e.Graphics.DrawString(col.HeaderText, headerFont, Brushes.Black, colX, y);
//                colX += colWidth;
//                if (colX > 700) break; // Prevent overflow
//            }
//            y += lineHeight;

//            // Draw line under headers
//            e.Graphics.DrawLine(Pens.Gray, x, y, colX, y);
//            y += 5;

//            // Print data (first page only for simplicity)
//            int maxRows = 25;
//            int rowCount = 0;
//            foreach (DataGridViewRow row in dgvReport.Rows)
//            {
//                if (rowCount++ >= maxRows) break;

//                colX = x;
//                foreach (DataGridViewCell cell in row.Cells)
//                {
//                    string value = cell.Value?.ToString() ?? "";
//                    if (value.Length > 15) value = value.Substring(0, 12) + "...";
//                    e.Graphics.DrawString(value, dataFont, Brushes.Black, colX, y);
//                    colX += colWidth;
//                    if (colX > 700) break;
//                }
//                y += 20;
//            }

//            // Print summary
//            y += 20;
//            e.Graphics.DrawString(lblSummaryDetails.Text, dataFont, Brushes.DarkBlue, x, y);
//        }

//        private void BtnPrintProof_Click(object sender, EventArgs e)
//        {
//            if (cmbEmployee.SelectedIndex <= 0)
//            {
//                MessageBox.Show("Please select a specific employee to print attendance proof.",
//                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            int employeeID = GetSelectedEmployeeID();
//            string employeeName = GetSelectedEmployeeName();

//            if (employeeID == 0)
//            {
//                MessageBox.Show("Invalid employee selection.", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }

//            Form proofForm = new Form
//            {
//                Text = $"Attendance Proof - {employeeName}",
//                Size = new Size(900, 600),
//                StartPosition = FormStartPosition.CenterParent
//            };

//            Guna.UI2.WinForms.Guna2DataGridView dgvProof = new Guna.UI2.WinForms.Guna2DataGridView
//            {
//                Dock = DockStyle.Fill,
//                ReadOnly = true,
//                RowHeadersVisible = false,
//                AllowUserToAddRows = false,
//                ColumnHeadersHeight = 40
//            };

//            dgvProof.Columns.Add("Date", "Date");
//            dgvProof.Columns.Add("TimeIn", "Time In");
//            dgvProof.Columns.Add("TimeOut", "Time Out");
//            dgvProof.Columns.Add("HoursWorked", "Hours Worked");
//            dgvProof.Columns.Add("Status", "Status");
//            dgvProof.Columns.Add("Remarks", "Remarks");

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = @"
//                        SELECT AttendanceDate, TimeIn, TimeOut, TotalHoursWorked, 
//                               Status, Remarks
//                        FROM Attendance
//                        WHERE EmployeeID = @EmployeeID
//                          AND AttendanceDate >= @FromDate
//                          AND AttendanceDate <= @ToDate
//                        ORDER BY AttendanceDate";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
//                        cmd.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                string date = reader.GetDateTime(0).ToString("MM/dd/yyyy");
//                                string timeIn = !reader.IsDBNull(1)
//                                    ? reader.GetDateTime(1).ToString("hh:mm tt")
//                                    : "N/A";
//                                string timeOut = !reader.IsDBNull(2)
//                                    ? reader.GetDateTime(2).ToString("hh:mm tt")
//                                    : "N/A";
//                                string hours = !reader.IsDBNull(3)
//                                    ? $"{reader.GetDecimal(3):F2}"
//                                    : "0.00";
//                                string status = reader.GetString(4);
//                                string remarks = !reader.IsDBNull(5)
//                                    ? reader.GetString(5)
//                                    : "";

//                                dgvProof.Rows.Add(date, timeIn, timeOut, hours, status, remarks);
//                            }
//                        }
//                    }
//                }

//                proofForm.Controls.Add(dgvProof);
//                proofForm.ShowDialog();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading attendance proof: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnBack_Click(object sender, EventArgs e)
//        {
//            this.Parent?.Controls.Remove(this);
//        }
//    }
//}


//working before configure the print button

//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Drawing.Printing;
//using System.IO;
//using System.Linq;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Reports : UserControl
//    {
//        // Use your existing connection string from your project
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";

//        private PrintDocument printDoc;
//        private DataTable currentReportData;

//        // Dictionary to map employee names to IDs
//        private Dictionary<string, int> employeeMap = new Dictionary<string, int>();

//        // Shift times (8:00 AM - 5:00 PM with 12:00 PM - 1:00 PM lunch break)
//        private readonly TimeSpan SHIFT_START = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan SHIFT_END = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan LUNCH_START = new TimeSpan(12, 0, 0);
//        private readonly TimeSpan LUNCH_END = new TimeSpan(13, 0, 0);
//        private readonly double LUNCH_DURATION_HOURS = 1.0;
//        private readonly int LUNCH_DURATION_MINUTES = 60;

//        public Reports()
//        {
//            InitializeComponent();
//            ConfigureDropdowns();
//            HookEvents();
//            LoadEmployees();
//            LoadReportTypes();
//            SetDefaultReportType();
//        }

//        private void ConfigureDropdowns()
//        {
//            // SiticoneDropdown has built-in search functionality
//            // No additional configuration needed - search works automatically when typing
//        }

//        private void HookEvents()
//        {
//            btnGenerate.Click += BtnGenerate_Click;
//            btnPrint.Click += BtnPrint_Click;
//            btnPrintProof.Click += BtnPrintProof_Click;
//            btnExport.Click += BtnExport_Click;
//            cmbReportType.SelectedIndexChanged += CmbReportType_SelectedIndexChanged;
//        }

//        private void LoadReportTypes()
//        {
//            cmbReportType.Items.Clear();
//            cmbReportType.Items.Add("Payroll Summary");
//            cmbReportType.Items.Add("Attendance Summary");
//        }

//        private void SetDefaultReportType()
//        {
//            if (cmbReportType.Items.Count > 0)
//                cmbReportType.SelectedIndex = 0;
//        }

//        private void LoadEmployees()
//        {
//            try
//            {
//                cmbEmployee.Items.Clear();
//                employeeMap.Clear();

//                // Add "All Employees" option
//                cmbEmployee.Items.Add("All Employees");

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = @"SELECT EmployeeID, FullName 
//                                   FROM Employees 
//                                   ORDER BY FullName";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int employeeID = reader.GetInt32(0);
//                            string fullName = reader.GetString(1);

//                            // Add employee name to dropdown
//                            cmbEmployee.Items.Add(fullName);

//                            // Map name to ID
//                            employeeMap[fullName] = employeeID;
//                        }
//                    }
//                }

//                if (cmbEmployee.Items.Count > 0)
//                    cmbEmployee.SelectedIndex = 0;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading employees: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void CmbReportType_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            // Enable/disable Print Proof button based on report type
//            if (cmbReportType.SelectedItem != null)
//            {
//                btnPrintProof.Enabled = cmbReportType.SelectedItem.ToString() == "Attendance Summary";
//            }
//        }

//        private void BtnGenerate_Click(object sender, EventArgs e)
//        {
//            if (cmbReportType.SelectedIndex == -1)
//            {
//                MessageBox.Show("Please select a report type.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            if (dtpFrom.Value > dtpTo.Value)
//            {
//                MessageBox.Show("'From' date cannot be later than 'To' date.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            Cursor = Cursors.WaitCursor;

//            try
//            {
//                if (cmbReportType.SelectedItem.ToString() == "Payroll Summary")
//                    GeneratePayrollSummary();
//                else
//                    GenerateAttendanceSummary();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error generating report: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            finally
//            {
//                Cursor = Cursors.Default;
//            }
//        }

//        private void GeneratePayrollSummary()
//        {
//            dgvReport.Columns.Clear();

//            // Setup columns for Payroll Summary
//            dgvReport.Columns.Add("EmployeeID", "ID");
//            dgvReport.Columns.Add("EmployeeName", "Employee Name");
//            dgvReport.Columns.Add("PayPeriod", "Pay Period");
//            dgvReport.Columns.Add("TotalHours", "Total Hours");
//            dgvReport.Columns.Add("HourlyRate", "Hourly Rate");
//            dgvReport.Columns.Add("GrossPay", "Gross Pay");
//            dgvReport.Columns.Add("TotalDeductions", "Total Deductions");
//            dgvReport.Columns.Add("NetPay", "Net Pay");
//            dgvReport.Columns.Add("Status", "Status");

//            dgvReport.Columns["EmployeeID"].Width = 60;
//            dgvReport.Columns["EmployeeName"].Width = 180;
//            dgvReport.Columns["PayPeriod"].Width = 150;
//            dgvReport.Columns["TotalHours"].Width = 100;
//            dgvReport.Columns["HourlyRate"].Width = 100;
//            dgvReport.Columns["GrossPay"].Width = 120;
//            dgvReport.Columns["TotalDeductions"].Width = 130;
//            dgvReport.Columns["NetPay"].Width = 120;
//            dgvReport.Columns["Status"].Width = 100;

//            string employeeFilter = GetEmployeeFilter();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                string query = $@"
//                    SELECT 
//                        e.EmployeeID,
//                        e.FullName AS EmployeeName,
//                        CONCAT(CONVERT(VARCHAR(10), p.PayPeriodStart, 101), ' - ', 
//                               CONVERT(VARCHAR(10), p.PayPeriodEnd, 101)) AS PayPeriod,
//                        p.TotalHoursWorked,
//                        p.HourlyRate,
//                        p.GrossPay,
//                        p.TotalDeductions,
//                        p.NetPay,
//                        p.PayrollStatus
//                    FROM Payroll p
//                    INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
//                    WHERE p.PayPeriodStart >= @FromDate 
//                      AND p.PayPeriodEnd <= @ToDate
//                      {employeeFilter}
//                    ORDER BY e.FullName, p.PayPeriodStart";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
//                    cmd.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);

//                    if (!string.IsNullOrEmpty(employeeFilter))
//                    {
//                        int employeeID = GetSelectedEmployeeID();
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                    }

//                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
//                    {
//                        currentReportData = new DataTable();
//                        adapter.Fill(currentReportData);
//                    }
//                }
//            }

//            dgvReport.Rows.Clear();
//            decimal totalGross = 0, totalDeductions = 0, totalNet = 0;
//            decimal totalHours = 0;

//            foreach (DataRow row in currentReportData.Rows)
//            {
//                dgvReport.Rows.Add(
//                    row["EmployeeID"],
//                    row["EmployeeName"],
//                    row["PayPeriod"],
//                    $"{row["TotalHoursWorked"]:F2}",
//                    $"₱{row["HourlyRate"]:F2}",
//                    $"₱{row["GrossPay"]:F2}",
//                    $"₱{row["TotalDeductions"]:F2}",
//                    $"₱{row["NetPay"]:F2}",
//                    row["PayrollStatus"]
//                );

//                totalHours += Convert.ToDecimal(row["TotalHoursWorked"]);
//                totalGross += Convert.ToDecimal(row["GrossPay"]);
//                totalDeductions += Convert.ToDecimal(row["TotalDeductions"]);
//                totalNet += Convert.ToDecimal(row["NetPay"]);
//            }

//            UpdatePayrollSummary(currentReportData.Rows.Count, totalHours, totalGross,
//                totalDeductions, totalNet);
//        }

//        private void GenerateAttendanceSummary()
//        {
//            dgvReport.Columns.Clear();

//            // Setup columns for Attendance Summary
//            dgvReport.Columns.Add("EmployeeID", "ID");
//            dgvReport.Columns.Add("EmployeeName", "Employee Name");
//            dgvReport.Columns.Add("Date", "Date");
//            dgvReport.Columns.Add("TimeIn", "Time In");
//            dgvReport.Columns.Add("TimeOut", "Time Out");
//            dgvReport.Columns.Add("HoursWorked", "Hours Worked");
//            dgvReport.Columns.Add("LateMinutes", "Late (mins)");
//            dgvReport.Columns.Add("Undertime", "Undertime (mins)");
//            dgvReport.Columns.Add("Status", "Status");

//            dgvReport.Columns["EmployeeID"].Width = 60;
//            dgvReport.Columns["EmployeeName"].Width = 180;
//            dgvReport.Columns["Date"].Width = 100;
//            dgvReport.Columns["TimeIn"].Width = 100;
//            dgvReport.Columns["TimeOut"].Width = 100;
//            dgvReport.Columns["HoursWorked"].Width = 110;
//            dgvReport.Columns["LateMinutes"].Width = 100;
//            dgvReport.Columns["Undertime"].Width = 110;
//            dgvReport.Columns["Status"].Width = 120;

//            string employeeFilter = GetEmployeeFilter();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                string query = $@"
//                    SELECT 
//                        e.EmployeeID,
//                        e.FullName AS EmployeeName,
//                        a.AttendanceDate,
//                        a.TimeIn,
//                        a.TimeOut,
//                        a.TotalHoursWorked,
//                        a.Status
//                    FROM Attendance a
//                    INNER JOIN Employees e ON a.EmployeeID = e.EmployeeID
//                    WHERE a.AttendanceDate >= @FromDate 
//                      AND a.AttendanceDate <= @ToDate
//                      {employeeFilter}
//                    ORDER BY e.FullName, a.AttendanceDate";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
//                    cmd.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);

//                    if (!string.IsNullOrEmpty(employeeFilter))
//                    {
//                        int employeeID = GetSelectedEmployeeID();
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                    }

//                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
//                    {
//                        currentReportData = new DataTable();
//                        adapter.Fill(currentReportData);
//                    }
//                }
//            }

//            dgvReport.Rows.Clear();
//            decimal totalHours = 0;
//            int totalLateMinutes = 0;
//            int totalUndertimeMinutes = 0;
//            int totalAbsences = 0;

//            // Calculate total days in the date range
//            int totalDays = (dtpTo.Value.Date - dtpFrom.Value.Date).Days + 1;

//            foreach (DataRow row in currentReportData.Rows)
//            {
//                DateTime? timeIn = row["TimeIn"] != DBNull.Value
//                    ? (DateTime?)Convert.ToDateTime(row["TimeIn"])
//                    : null;

//                DateTime? timeOut = row["TimeOut"] != DBNull.Value
//                    ? (DateTime?)Convert.ToDateTime(row["TimeOut"])
//                    : null;

//                // Calculate late minutes
//                int lateMinutes = 0;
//                if (timeIn.HasValue)
//                {
//                    TimeSpan actualTimeIn = timeIn.Value.TimeOfDay;
//                    if (actualTimeIn > SHIFT_START)
//                    {
//                        lateMinutes = (int)(actualTimeIn - SHIFT_START).TotalMinutes;
//                    }
//                }

//                // Calculate undertime minutes
//                int undertimeMinutes = 0;
//                if (timeOut.HasValue)
//                {
//                    TimeSpan actualTimeOut = timeOut.Value.TimeOfDay;
//                    if (actualTimeOut < SHIFT_END)
//                    {
//                        undertimeMinutes = (int)(SHIFT_END - actualTimeOut).TotalMinutes;
//                    }
//                }

//                // Calculate actual hours worked (excluding lunch break)
//                decimal hoursWorked = 0;
//                if (timeIn.HasValue && timeOut.HasValue)
//                {
//                    TimeSpan totalTime = timeOut.Value - timeIn.Value;
//                    hoursWorked = (decimal)totalTime.TotalHours;

//                    // Check if lunch break falls within work hours
//                    TimeSpan timeInSpan = timeIn.Value.TimeOfDay;
//                    TimeSpan timeOutSpan = timeOut.Value.TimeOfDay;

//                    // If employee was present during lunch break, subtract 1 hour
//                    if (timeInSpan <= LUNCH_START && timeOutSpan >= LUNCH_END)
//                    {
//                        hoursWorked -= (decimal)LUNCH_DURATION_HOURS;
//                    }

//                    // Ensure hours worked is not negative
//                    if (hoursWorked < 0) hoursWorked = 0;
//                }

//                string timeInDisplay = timeIn.HasValue
//                    ? timeIn.Value.ToString("hh:mm tt")
//                    : "N/A";

//                string timeOutDisplay = timeOut.HasValue
//                    ? timeOut.Value.ToString("hh:mm tt")
//                    : "N/A";

//                dgvReport.Rows.Add(
//                    row["EmployeeID"],
//                    row["EmployeeName"],
//                    Convert.ToDateTime(row["AttendanceDate"]).ToString("MM/dd/yyyy"),
//                    timeInDisplay,
//                    timeOutDisplay,
//                    $"{hoursWorked:F2}",
//                    lateMinutes,
//                    undertimeMinutes,
//                    row["Status"]
//                );

//                totalHours += hoursWorked;
//                totalLateMinutes += lateMinutes;
//                totalUndertimeMinutes += undertimeMinutes;

//                if (row["Status"].ToString().Contains("Absent"))
//                    totalAbsences++;
//            }

//            // Calculate absences: Total days in range minus actual attendance records
//            int actualAttendanceDays = currentReportData.Rows.Count;
//            totalAbsences = totalDays - actualAttendanceDays;

//            UpdateAttendanceSummary(currentReportData.Rows.Count, totalHours,
//                totalLateMinutes, totalUndertimeMinutes, totalAbsences, totalDays);
//        }

//        private string GetEmployeeFilter()
//        {
//            if (cmbEmployee.SelectedIndex > 0 && cmbEmployee.SelectedItem != null)
//            {
//                string selectedName = cmbEmployee.SelectedItem.ToString();
//                if (selectedName != "All Employees")
//                {
//                    return "AND e.EmployeeID = @EmployeeID";
//                }
//            }
//            return string.Empty;
//        }

//        private int GetSelectedEmployeeID()
//        {
//            if (cmbEmployee.SelectedIndex > 0 && cmbEmployee.SelectedItem != null)
//            {
//                string selectedName = cmbEmployee.SelectedItem.ToString();
//                if (employeeMap.ContainsKey(selectedName))
//                {
//                    return employeeMap[selectedName];
//                }
//            }
//            return 0;
//        }

//        private string GetSelectedEmployeeName()
//        {
//            if (cmbEmployee.SelectedIndex > 0 && cmbEmployee.SelectedItem != null)
//            {
//                return cmbEmployee.SelectedItem.ToString();
//            }
//            return "All Employees";
//        }

//        private void UpdatePayrollSummary(int recordCount, decimal totalHours,
//            decimal totalGross, decimal totalDeductions, decimal totalNet)
//        {
//            lblSummaryDetails.Text = $"Records: {recordCount} | Total Hours: {totalHours:F2} | " +
//                $"Gross Pay: ₱{totalGross:N2} | Deductions: ₱{totalDeductions:N2} | " +
//                $"Net Pay: ₱{totalNet:N2}";
//        }

//        private void UpdateAttendanceSummary(int recordCount, decimal totalHours,
//            int totalLateMinutes, int totalUndertimeMinutes, int totalAbsences, int totalDays)
//        {
//            lblSummaryDetails.Text = $"Records: {recordCount} | Total Days: {totalDays} | Total Hours: {totalHours:F2} | " +
//                $"Total Late: {totalLateMinutes} mins | Undertime: {totalUndertimeMinutes} mins | " +
//                $"Absences: {totalAbsences}";
//        }

//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvReport.Rows.Count == 0)
//            {
//                MessageBox.Show("No data to export. Please generate a report first.",
//                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            SaveFileDialog sfd = new SaveFileDialog
//            {
//                Filter = "CSV Files (*.csv)|*.csv",
//                FileName = $"{cmbReportType.SelectedItem}_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
//            };

//            if (sfd.ShowDialog() == DialogResult.OK)
//            {
//                try
//                {
//                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
//                    {
//                        // Write headers
//                        for (int i = 0; i < dgvReport.Columns.Count; i++)
//                        {
//                            sw.Write(dgvReport.Columns[i].HeaderText);
//                            if (i < dgvReport.Columns.Count - 1) sw.Write(",");
//                        }
//                        sw.WriteLine();

//                        // Write data
//                        foreach (DataGridViewRow row in dgvReport.Rows)
//                        {
//                            for (int i = 0; i < row.Cells.Count; i++)
//                            {
//                                string value = row.Cells[i].Value?.ToString() ?? "";
//                                // Escape commas and quotes
//                                if (value.Contains(",") || value.Contains("\""))
//                                    value = $"\"{value.Replace("\"", "\"\"")}\"";

//                                sw.Write(value);
//                                if (i < row.Cells.Count - 1) sw.Write(",");
//                            }
//                            sw.WriteLine();
//                        }
//                    }

//                    MessageBox.Show("Report exported successfully!", "Export",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error exporting report: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }

//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            if (dgvReport.Rows.Count == 0)
//            {
//                MessageBox.Show("No data to print. Please generate a report first.",
//                    "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            printDoc = new PrintDocument();
//            printDoc.PrintPage += PrintDoc_PrintPage;

//            PrintDialog pd = new PrintDialog { Document = printDoc };

//            if (pd.ShowDialog() == DialogResult.OK)
//            {
//                try
//                {
//                    printDoc.Print();
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error printing report: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }

//        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
//        {
//            Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
//            Font headerFont = new Font("Segoe UI", 10, FontStyle.Bold);
//            Font dataFont = new Font("Segoe UI", 9);

//            int y = 50;
//            int x = 50;
//            int lineHeight = 25;

//            // Print title
//            string title = $"{cmbReportType.SelectedItem} Report";
//            e.Graphics.DrawString(title, titleFont, Brushes.Black, x, y);
//            y += 35;

//            // Print date range
//            string dateRange = $"Period: {dtpFrom.Value:MM/dd/yyyy} - {dtpTo.Value:MM/dd/yyyy}";
//            e.Graphics.DrawString(dateRange, dataFont, Brushes.Gray, x, y);
//            y += 25;

//            // Print employee
//            string employee = GetSelectedEmployeeName();
//            e.Graphics.DrawString($"Employee: {employee}", dataFont, Brushes.Gray, x, y);
//            y += 35;

//            // Print column headers
//            int colX = x;
//            int colWidth = 100;
//            foreach (DataGridViewColumn col in dgvReport.Columns)
//            {
//                e.Graphics.DrawString(col.HeaderText, headerFont, Brushes.Black, colX, y);
//                colX += colWidth;
//                if (colX > 700) break; // Prevent overflow
//            }
//            y += lineHeight;

//            // Draw line under headers
//            e.Graphics.DrawLine(Pens.Gray, x, y, colX, y);
//            y += 5;

//            // Print data (first page only for simplicity)
//            int maxRows = 25;
//            int rowCount = 0;
//            foreach (DataGridViewRow row in dgvReport.Rows)
//            {
//                if (rowCount++ >= maxRows) break;

//                colX = x;
//                foreach (DataGridViewCell cell in row.Cells)
//                {
//                    string value = cell.Value?.ToString() ?? "";
//                    if (value.Length > 15) value = value.Substring(0, 12) + "...";
//                    e.Graphics.DrawString(value, dataFont, Brushes.Black, colX, y);
//                    colX += colWidth;
//                    if (colX > 700) break;
//                }
//                y += 20;
//            }

//            // Print summary
//            y += 20;
//            e.Graphics.DrawString(lblSummaryDetails.Text, dataFont, Brushes.DarkBlue, x, y);
//        }

//        private void BtnPrintProof_Click(object sender, EventArgs e)
//        {
//            if (cmbEmployee.SelectedIndex <= 0)
//            {
//                MessageBox.Show("Please select a specific employee to print attendance proof.",
//                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            int employeeID = GetSelectedEmployeeID();
//            string employeeName = GetSelectedEmployeeName();

//            if (employeeID == 0)
//            {
//                MessageBox.Show("Invalid employee selection.", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }

//            Form proofForm = new Form
//            {
//                Text = $"Attendance Proof - {employeeName}",
//                Size = new Size(900, 600),
//                StartPosition = FormStartPosition.CenterParent
//            };

//            Guna.UI2.WinForms.Guna2DataGridView dgvProof = new Guna.UI2.WinForms.Guna2DataGridView
//            {
//                Dock = DockStyle.Fill,
//                ReadOnly = true,
//                RowHeadersVisible = false,
//                AllowUserToAddRows = false,
//                ColumnHeadersHeight = 40
//            };

//            dgvProof.Columns.Add("Date", "Date");
//            dgvProof.Columns.Add("TimeIn", "Time In");
//            dgvProof.Columns.Add("TimeOut", "Time Out");
//            dgvProof.Columns.Add("HoursWorked", "Hours Worked");
//            dgvProof.Columns.Add("Status", "Status");
//            dgvProof.Columns.Add("Remarks", "Remarks");

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = @"
//                        SELECT AttendanceDate, TimeIn, TimeOut, TotalHoursWorked, 
//                               Status, Remarks
//                        FROM Attendance
//                        WHERE EmployeeID = @EmployeeID
//                          AND AttendanceDate >= @FromDate
//                          AND AttendanceDate <= @ToDate
//                        ORDER BY AttendanceDate";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
//                        cmd.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                string date = reader.GetDateTime(0).ToString("MM/dd/yyyy");
//                                string timeIn = !reader.IsDBNull(1)
//                                    ? reader.GetDateTime(1).ToString("hh:mm tt")
//                                    : "N/A";
//                                string timeOut = !reader.IsDBNull(2)
//                                    ? reader.GetDateTime(2).ToString("hh:mm tt")
//                                    : "N/A";
//                                string hours = !reader.IsDBNull(3)
//                                    ? $"{reader.GetDecimal(3):F2}"
//                                    : "0.00";
//                                string status = reader.GetString(4);
//                                string remarks = !reader.IsDBNull(5)
//                                    ? reader.GetString(5)
//                                    : "";

//                                dgvProof.Rows.Add(date, timeIn, timeOut, hours, status, remarks);
//                            }
//                        }
//                    }
//                }

//                proofForm.Controls.Add(dgvProof);
//                proofForm.ShowDialog();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading attendance proof: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnBack_Click(object sender, EventArgs e)
//        {
//            this.Parent?.Controls.Remove(this);
//        }
//    }
//}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class Reports : UserControl
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";

        // ── Company / System constants (same as AttendanceExportDialog) ──
        private const string COMPANY_NAME = "Jeff and Jess Hardware and Construction Supplies";
        private const string COMPANY_ADDRESS = "Block 1 Lot 7 EVR Road, Brgy. Lawang Pari, CSJDM, Bulacan";
        private const string SYSTEM_NAME = "Human Resource Management System";

        private PrintDocument printDoc;
        private DataTable currentReportData;

        private Dictionary<string, int> employeeMap = new Dictionary<string, int>();

        private readonly TimeSpan SHIFT_START = new TimeSpan(8, 0, 0);
        private readonly TimeSpan SHIFT_END = new TimeSpan(17, 0, 0);
        private readonly TimeSpan LUNCH_START = new TimeSpan(12, 0, 0);
        private readonly TimeSpan LUNCH_END = new TimeSpan(13, 0, 0);
        private readonly double LUNCH_DURATION_HOURS = 1.0;
        private readonly int LUNCH_DURATION_MINUTES = 60;

        // Tracks which page we're on during multi-page printing
        private int _printPageIndex = 0;
        private int _currentRowIndex = 0;   // persistent row cursor across pages
        private List<string[]> _printRows;
        private string[] _printHeaders;

        public Reports()
        {
            InitializeComponent();
            ConfigureDropdowns();
            HookEvents();
            LoadEmployees();
            LoadReportTypes();
            SetDefaultReportType();
        }

        private void ConfigureDropdowns() { }

        private void HookEvents()
        {
            btnGenerate.Click += BtnGenerate_Click;
            btnPrint.Click += BtnPrint_Click;
            btnExport.Click += BtnExport_Click;
            cmbReportType.SelectedIndexChanged += CmbReportType_SelectedIndexChanged;
        }

        private void LoadReportTypes()
        {
            cmbReportType.Items.Clear();
            cmbReportType.Items.Add("Payroll Summary");
            cmbReportType.Items.Add("Attendance Summary");
        }

        private void SetDefaultReportType()
        {
            if (cmbReportType.Items.Count > 0)
                cmbReportType.SelectedIndex = 0;
        }

        private void LoadEmployees()
        {
            try
            {
                cmbEmployee.Items.Clear();
                employeeMap.Clear();
                cmbEmployee.Items.Add("All Employees");

                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT EmployeeID, FullName FROM Employees ORDER BY FullName";
                    using (var cmd = new SqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string name = reader.GetString(1);
                            cmbEmployee.Items.Add(name);
                            employeeMap[name] = id;
                        }
                    }
                }

                if (cmbEmployee.Items.Count > 0)
                    cmbEmployee.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Report type changed — no additional UI toggling needed
        }

        // ─────────────────────────────────────────────────────────────
        //  GENERATE
        // ─────────────────────────────────────────────────────────────
        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a report type.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpFrom.Value > dtpTo.Value)
            {
                MessageBox.Show("'From' date cannot be later than 'To' date.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                if (cmbReportType.SelectedItem.ToString() == "Payroll Summary")
                    GeneratePayrollSummary();
                else
                    GenerateAttendanceSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void GeneratePayrollSummary()
        {
            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("EmployeeID", "ID");
            dgvReport.Columns.Add("EmployeeName", "Employee Name");
            dgvReport.Columns.Add("PayPeriod", "Pay Period");
            dgvReport.Columns.Add("TotalHours", "Total Hours");
            dgvReport.Columns.Add("HourlyRate", "Hourly Rate");
            dgvReport.Columns.Add("GrossPay", "Gross Pay");
            dgvReport.Columns.Add("TotalDeductions", "Total Deductions");
            dgvReport.Columns.Add("NetPay", "Net Pay");
            dgvReport.Columns.Add("Status", "Status");

            dgvReport.Columns["EmployeeID"].Width = 60;
            dgvReport.Columns["EmployeeName"].Width = 180;
            dgvReport.Columns["PayPeriod"].Width = 150;
            dgvReport.Columns["TotalHours"].Width = 100;
            dgvReport.Columns["HourlyRate"].Width = 100;
            dgvReport.Columns["GrossPay"].Width = 120;
            dgvReport.Columns["TotalDeductions"].Width = 130;
            dgvReport.Columns["NetPay"].Width = 120;
            dgvReport.Columns["Status"].Width = 100;

            string employeeFilter = GetEmployeeFilter();

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = $@"
                    SELECT e.EmployeeID,
                           e.FullName AS EmployeeName,
                           CONCAT(CONVERT(VARCHAR(10), p.PayPeriodStart, 101), ' - ',
                                  CONVERT(VARCHAR(10), p.PayPeriodEnd,   101)) AS PayPeriod,
                           p.TotalHoursWorked, p.HourlyRate, p.GrossPay,
                           p.TotalDeductions,  p.NetPay,     p.PayrollStatus
                    FROM Payroll p
                    INNER JOIN Employees e ON p.EmployeeID = e.EmployeeID
                    WHERE p.PayPeriodStart >= @FromDate
                      AND p.PayPeriodEnd   <= @ToDate
                      {employeeFilter}
                    ORDER BY e.FullName, p.PayPeriodStart";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
                    cmd.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);
                    if (!string.IsNullOrEmpty(employeeFilter))
                        cmd.Parameters.AddWithValue("@EmployeeID", GetSelectedEmployeeID());

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        currentReportData = new DataTable();
                        adapter.Fill(currentReportData);
                    }
                }
            }

            dgvReport.Rows.Clear();
            decimal totalGross = 0, totalDeductions = 0, totalNet = 0, totalHours = 0;

            foreach (DataRow row in currentReportData.Rows)
            {
                dgvReport.Rows.Add(
                    row["EmployeeID"],
                    row["EmployeeName"],
                    row["PayPeriod"],
                    $"{row["TotalHoursWorked"]:F2}",
                    $"₱{row["HourlyRate"]:F2}",
                    $"₱{row["GrossPay"]:F2}",
                    $"₱{row["TotalDeductions"]:F2}",
                    $"₱{row["NetPay"]:F2}",
                    row["PayrollStatus"]
                );
                totalHours += Convert.ToDecimal(row["TotalHoursWorked"]);
                totalGross += Convert.ToDecimal(row["GrossPay"]);
                totalDeductions += Convert.ToDecimal(row["TotalDeductions"]);
                totalNet += Convert.ToDecimal(row["NetPay"]);
            }

            UpdatePayrollSummary(currentReportData.Rows.Count, totalHours,
                totalGross, totalDeductions, totalNet);
        }

        private void GenerateAttendanceSummary()
        {
            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("EmployeeID", "ID");
            dgvReport.Columns.Add("EmployeeName", "Employee Name");
            dgvReport.Columns.Add("Date", "Date");
            dgvReport.Columns.Add("TimeIn", "Time In");
            dgvReport.Columns.Add("TimeOut", "Time Out");
            dgvReport.Columns.Add("HoursWorked", "Hours Worked");
            dgvReport.Columns.Add("LateMinutes", "Late (mins)");
            dgvReport.Columns.Add("Undertime", "Undertime (mins)");
            dgvReport.Columns.Add("Status", "Status");

            dgvReport.Columns["EmployeeID"].Width = 60;
            dgvReport.Columns["EmployeeName"].Width = 180;
            dgvReport.Columns["Date"].Width = 100;
            dgvReport.Columns["TimeIn"].Width = 100;
            dgvReport.Columns["TimeOut"].Width = 100;
            dgvReport.Columns["HoursWorked"].Width = 110;
            dgvReport.Columns["LateMinutes"].Width = 100;
            dgvReport.Columns["Undertime"].Width = 110;
            dgvReport.Columns["Status"].Width = 120;

            string employeeFilter = GetEmployeeFilter();

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = $@"
                    SELECT e.EmployeeID, e.FullName AS EmployeeName,
                           a.AttendanceDate, a.TimeIn, a.TimeOut,
                           a.TotalHoursWorked, a.Status
                    FROM Attendance a
                    INNER JOIN Employees e ON a.EmployeeID = e.EmployeeID
                    WHERE a.AttendanceDate >= @FromDate
                      AND a.AttendanceDate <= @ToDate
                      {employeeFilter}
                    ORDER BY e.FullName, a.AttendanceDate";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
                    cmd.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);
                    if (!string.IsNullOrEmpty(employeeFilter))
                        cmd.Parameters.AddWithValue("@EmployeeID", GetSelectedEmployeeID());

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        currentReportData = new DataTable();
                        adapter.Fill(currentReportData);
                    }
                }
            }

            dgvReport.Rows.Clear();
            decimal totalHours = 0;
            int totalLateMinutes = 0;
            int totalUndertime = 0;
            int totalDays = (dtpTo.Value.Date - dtpFrom.Value.Date).Days + 1;

            foreach (DataRow row in currentReportData.Rows)
            {
                DateTime? timeIn = row["TimeIn"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["TimeIn"]) : null;
                DateTime? timeOut = row["TimeOut"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["TimeOut"]) : null;

                int lateMinutes = 0;
                if (timeIn.HasValue && timeIn.Value.TimeOfDay > SHIFT_START)
                    lateMinutes = (int)(timeIn.Value.TimeOfDay - SHIFT_START).TotalMinutes;

                int undertimeMinutes = 0;
                if (timeOut.HasValue && timeOut.Value.TimeOfDay < SHIFT_END)
                    undertimeMinutes = (int)(SHIFT_END - timeOut.Value.TimeOfDay).TotalMinutes;

                decimal hoursWorked = 0;
                if (timeIn.HasValue && timeOut.HasValue)
                {
                    hoursWorked = (decimal)(timeOut.Value - timeIn.Value).TotalHours;
                    if (timeIn.Value.TimeOfDay <= LUNCH_START && timeOut.Value.TimeOfDay >= LUNCH_END)
                        hoursWorked -= (decimal)LUNCH_DURATION_HOURS;
                    if (hoursWorked < 0) hoursWorked = 0;
                }

                dgvReport.Rows.Add(
                    row["EmployeeID"],
                    row["EmployeeName"],
                    Convert.ToDateTime(row["AttendanceDate"]).ToString("MM/dd/yyyy"),
                    timeIn.HasValue ? timeIn.Value.ToString("hh:mm tt") : "N/A",
                    timeOut.HasValue ? timeOut.Value.ToString("hh:mm tt") : "N/A",
                    $"{hoursWorked:F2}",
                    lateMinutes,
                    undertimeMinutes,
                    row["Status"]
                );

                totalHours += hoursWorked;
                totalLateMinutes += lateMinutes;
                totalUndertime += undertimeMinutes;
            }

            int totalAbsences = totalDays - currentReportData.Rows.Count;
            UpdateAttendanceSummary(currentReportData.Rows.Count, totalHours,
                totalLateMinutes, totalUndertime, totalAbsences, totalDays);
        }

        // ─────────────────────────────────────────────────────────────
        //  HELPERS
        // ─────────────────────────────────────────────────────────────
        private string GetEmployeeFilter()
        {
            if (cmbEmployee.SelectedIndex > 0 && cmbEmployee.SelectedItem != null)
            {
                string name = cmbEmployee.SelectedItem.ToString();
                if (name != "All Employees") return "AND e.EmployeeID = @EmployeeID";
            }
            return string.Empty;
        }

        private int GetSelectedEmployeeID()
        {
            if (cmbEmployee.SelectedIndex > 0 && cmbEmployee.SelectedItem != null)
            {
                string name = cmbEmployee.SelectedItem.ToString();
                if (employeeMap.ContainsKey(name)) return employeeMap[name];
            }
            return 0;
        }

        private string GetSelectedEmployeeName()
        {
            if (cmbEmployee.SelectedIndex > 0 && cmbEmployee.SelectedItem != null)
                return cmbEmployee.SelectedItem.ToString();
            return "All Employees";
        }

        private void UpdatePayrollSummary(int count, decimal hours,
            decimal gross, decimal deductions, decimal net)
        {
            lblSummaryDetails.Text =
                $"Records: {count} | Total Hours: {hours:F2} | " +
                $"Gross Pay: ₱{gross:N2} | Deductions: ₱{deductions:N2} | Net Pay: ₱{net:N2}";
        }

        private void UpdateAttendanceSummary(int count, decimal hours,
            int lateMin, int undertimeMin, int absences, int totalDays)
        {
            lblSummaryDetails.Text =
                $"Records: {count} | Total Days: {totalDays} | Total Hours: {hours:F2} | " +
                $"Total Late: {lateMin} mins | Undertime: {undertimeMin} mins | Absences: {absences}";
        }

        // ─────────────────────────────────────────────────────────────
        //  EXPORT CSV  — proper quoted UTF-8 with company header block
        // ─────────────────────────────────────────────────────────────
        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to export. Please generate a report first.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string reportType = cmbReportType.SelectedItem?.ToString() ?? "Report";

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Save Report as CSV";
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.FileName = $"{reportType.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();

                    // ── Company / report header block ─────────────────
                    // Centred visually using space-padding to ~90 chars
                    const int csvWidth = 90;
                    string Centre(string text)
                    {
                        int pad = Math.Max(0, (csvWidth - text.Length) / 2);
                        return "\"" + new string(' ', pad) + text + "\"";
                    }

                    sb.AppendLine(Centre(COMPANY_NAME));
                    sb.AppendLine(Centre(COMPANY_ADDRESS));
                    sb.AppendLine(Centre(SYSTEM_NAME));
                    sb.AppendLine(Centre(reportType));
                    sb.AppendLine(Centre($"Period: {dtpFrom.Value:MMMM dd, yyyy} — {dtpTo.Value:MMMM dd, yyyy}"));
                    sb.AppendLine(Centre($"Employee: {GetSelectedEmployeeName()}"));
                    sb.AppendLine(Centre($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}"));
                    sb.AppendLine(); // blank separator row

                    // ── Column header row ────────────────────────────
                    var headerCells = new List<string>();
                    foreach (DataGridViewColumn col in dgvReport.Columns)
                        headerCells.Add($"\"{col.HeaderText}\"");
                    sb.AppendLine(string.Join(",", headerCells));

                    // ── Data rows ────────────────────────────────────
                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var cells = new List<string>();
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            string val = cell.Value?.ToString() ?? "";
                            // Escape quotes and wrap in quotes
                            val = val.Replace("\"", "\"\"");
                            cells.Add($"\"{val}\"");
                        }
                        sb.AppendLine(string.Join(",", cells));
                    }
                    sb.AppendLine();
                    sb.AppendLine(Centre(lblSummaryDetails.Text));

                    // Write with UTF-8 BOM so Excel opens correctly
                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));

                    var result = MessageBox.Show(
                        $"Report exported successfully!\n\nFile: {Path.GetFileName(sfd.FileName)}\n\nDo you want to open the file now?",
                        "Export Complete", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        try { System.Diagnostics.Process.Start(sfd.FileName); }
                        catch { /* silent — file exists, just can't open it */ }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting report: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to print. Please generate a report first.",
                    "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _printHeaders = BuildPrintHeaders();
            _printRows = BuildPrintRows();
            _printPageIndex = 0;
            _currentRowIndex = 0;

            printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.Landscape = true;
            printDoc.DefaultPageSettings.Margins =
                new System.Drawing.Printing.Margins(60, 60, 50, 50);
            printDoc.PrintPage += PrintDoc_PrintPage;

            // ── Build a custom preview form with a real toolbar ───────
            var previewForm = new Form
            {
                Text = $"Print Preview  —  {cmbReportType.SelectedItem} Report",
                WindowState = FormWindowState.Maximized,
                StartPosition = FormStartPosition.CenterScreen,
                MinimumSize = new Size(900, 600),
                BackColor = Color.FromArgb(45, 45, 48)
            };

            // Toolbar panel at the top
            var toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Color.FromArgb(37, 37, 38),
                Padding = new Padding(8, 6, 8, 6)
            };

            Button MakeBtn(string text, Color fill)
            {
                var b = new Button
                {
                    Text = text,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = fill,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    Size = new Size(130, 34),
                    Cursor = Cursors.Hand
                };
                b.FlatAppearance.BorderSize = 0;
                return b;
            }

            var btnPrintNow = MakeBtn("🖨  Print…", Color.FromArgb(0, 122, 204));
            var btnPageSetup = MakeBtn("⚙  Page Setup", Color.FromArgb(80, 80, 85));
            var btnClosePreview = MakeBtn("✕  Close", Color.FromArgb(196, 43, 28));
            btnPrintNow.Location = new Point(8, 7);
            btnPageSetup.Location = new Point(146, 7);
            btnClosePreview.Location = new Point(284, 7);

            toolbar.Controls.AddRange(new Control[] { btnPrintNow, btnPageSetup, btnClosePreview });

            // PrintPreviewControl (the actual canvas) fills the rest
            var previewCtrl = new PrintPreviewControl
            {
                Dock = DockStyle.Fill,
                Document = printDoc,
                Zoom = 1.0,
                BackColor = Color.FromArgb(45, 45, 48)
            };

            previewForm.Controls.Add(previewCtrl);
            previewForm.Controls.Add(toolbar);   // add after so it renders on top

            // ── Button handlers ──────────────────────────────────────
            btnPrintNow.Click += (s, ev) =>
            {
                // Reset page index so the document prints from page 1
                _printPageIndex = 0;
                using (var pd = new PrintDialog { Document = printDoc, UseEXDialog = true })
                {
                    if (pd.ShowDialog(previewForm) == DialogResult.OK)
                    {
                        _printPageIndex = 0;
                        _currentRowIndex = 0;
                        try { printDoc.Print(); }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Print error: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            };

            btnPageSetup.Click += (s, ev) =>
            {
                using (var ps = new PageSetupDialog { Document = printDoc })
                {
                    if (ps.ShowDialog(previewForm) == DialogResult.OK)
                    {
                        _printPageIndex = 0;
                        _currentRowIndex = 0;
                        previewCtrl.InvalidatePreview(); // re-render with new settings
                    }
                }
            };

            btnClosePreview.Click += (s, ev) => previewForm.Close();

            previewForm.ShowDialog(this);
        }

        // ── Header columns for print ──────────────────────────────────
        private string[] BuildPrintHeaders()
        {
            var list = new List<string>();
            foreach (DataGridViewColumn col in dgvReport.Columns)
                list.Add(col.HeaderText);
            return list.ToArray();
        }

        // ── Flat string rows for print ────────────────────────────────
        private List<string[]> BuildPrintRows()
        {
            var list = new List<string[]>();
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.IsNewRow) continue;
                var cells = new string[row.Cells.Count];
                for (int i = 0; i < row.Cells.Count; i++)
                    cells[i] = row.Cells[i].Value?.ToString() ?? "";
                list.Add(cells);
            }
            return list;
        }
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            var compBold = new Font("Segoe UI", 9, FontStyle.Bold);
            var compFont = new Font("Segoe UI", 9, FontStyle.Regular);
            var hdrFont = new Font("Segoe UI", 8, FontStyle.Bold);
            var dataFont = new Font("Segoe UI", 8, FontStyle.Regular);
            var footFont = new Font("Segoe UI", 7, FontStyle.Italic);

            int marginL = e.MarginBounds.Left;
            int marginR = e.MarginBounds.Right;
            int pageWidth = marginR - marginL;
            int y = e.MarginBounds.Top;

            // ── Proportional column widths keyed by report type ──────
            // Payroll:    ID | Name | PayPeriod | Hours | Rate | Gross | Deductions | Net | Status
            // Attendance: ID | Name | Date | In | Out | Hours | Late | Undertime | Status
            int cols = _printHeaders.Length;
            int[] colWidths;

            bool isPayroll = (cmbReportType.SelectedItem?.ToString() == "Payroll Summary");
            if (isPayroll && cols == 9)
            {
                // Ratios: ID  Name   PayPeriod  Hrs   Rate  Gross  Deduct  Net   Status
                double[] ratios = { 0.04, 0.14, 0.20, 0.07, 0.09, 0.11, 0.12, 0.10, 0.07 };
                colWidths = new int[cols];
                for (int i = 0; i < cols; i++)
                    colWidths[i] = (int)(pageWidth * ratios[i]);
            }
            else if (!isPayroll && cols == 9)
            {
                // ID  Name  Date  In  Out  Hrs  Late  Undertime  Status
                double[] ratios = { 0.05, 0.16, 0.09, 0.08, 0.08, 0.08, 0.08, 0.10, 0.10 };
                colWidths = new int[cols];
                for (int i = 0; i < cols; i++)
                    colWidths[i] = (int)(pageWidth * ratios[i]);
            }
            else
            {
                // Generic equal split
                colWidths = new int[cols];
                for (int i = 0; i < cols; i++)
                    colWidths[i] = pageWidth / cols;
            }

            // Compute X start position of each column
            int[] colX = new int[cols];
            colX[0] = marginL;
            for (int i = 1; i < cols; i++)
                colX[i] = colX[i - 1] + colWidths[i - 1];

            // ── Page 1 only: company header ──────────────────────────
            if (_printPageIndex == 0)
            {
                SizeF sz;

                sz = g.MeasureString(COMPANY_NAME, compBold);
                g.DrawString(COMPANY_NAME, compBold, Brushes.Black,
                    marginL + (pageWidth - sz.Width) / 2f, y);
                y += (int)sz.Height + 2;

                sz = g.MeasureString(COMPANY_ADDRESS, compFont);
                g.DrawString(COMPANY_ADDRESS, compFont, Brushes.DimGray,
                    marginL + (pageWidth - sz.Width) / 2f, y);
                y += (int)sz.Height + 2;

                sz = g.MeasureString(SYSTEM_NAME, compFont);
                g.DrawString(SYSTEM_NAME, compFont, Brushes.DimGray,
                    marginL + (pageWidth - sz.Width) / 2f, y);
                y += (int)sz.Height + 6;

                g.DrawLine(Pens.Gray, marginL, y, marginR, y);
                y += 6;

                string title = $"{cmbReportType.SelectedItem} Report";
                sz = g.MeasureString(title, titleFont);
                g.DrawString(title, titleFont, Brushes.Black,
                    marginL + (pageWidth - sz.Width) / 2f, y);
                y += (int)sz.Height + 4;

                string sub = $"Period: {dtpFrom.Value:MM/dd/yyyy} – {dtpTo.Value:MM/dd/yyyy}   |   Employee: {GetSelectedEmployeeName()}";
                sz = g.MeasureString(sub, compFont);
                g.DrawString(sub, compFont, Brushes.DimGray,
                    marginL + (pageWidth - sz.Width) / 2f, y);
                y += (int)sz.Height + 3;

                string gen = $"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}";
                sz = g.MeasureString(gen, compFont);
                g.DrawString(gen, compFont, Brushes.DimGray,
                    marginL + (pageWidth - sz.Width) / 2f, y);
                y += (int)sz.Height + 8;

                g.DrawLine(Pens.Gray, marginL, y, marginR, y);
                y += 8;
            }

            // ── Column header row ─────────────────────────────────────
            int hdrH = 22;
            g.FillRectangle(new SolidBrush(Color.FromArgb(94, 148, 255)),
                marginL, y, pageWidth, hdrH);

            var sf = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                Alignment = StringAlignment.Near
            };
            for (int c = 0; c < cols; c++)
            {
                g.DrawString(_printHeaders[c], hdrFont, Brushes.White,
                    new RectangleF(colX[c] + 3, y + 4, colWidths[c] - 6, hdrH - 4), sf);
            }
            y += hdrH;

            // Thin separator
            g.DrawLine(new Pen(Color.FromArgb(60, 100, 200)), marginL, y, marginR, y);
            y += 2;

            // ── Data rows ─────────────────────────────────────────────
            int rowH = 20;
            int bottomStop = e.MarginBounds.Bottom - 28;
            int rowsFit = (bottomStop - y) / rowH;

            // Track persistent row cursor across pages using field
            // _printPageIndex was incremented per-page; we store start in a helper
            int rowIdx = _currentRowIndex;
            int rowsDrawn = 0;

            while (rowIdx < _printRows.Count && rowsDrawn < rowsFit)
            {
                string[] row = _printRows[rowIdx];

                if (rowIdx % 2 == 1)
                    g.FillRectangle(new SolidBrush(Color.FromArgb(247, 248, 252)),
                        marginL, y, pageWidth, rowH);

                for (int c = 0; c < Math.Min(cols, row.Length); c++)
                {
                    g.DrawString(row[c], dataFont, Brushes.Black,
                        new RectangleF(colX[c] + 3, y + 3, colWidths[c] - 6, rowH - 3), sf);
                }

                g.DrawLine(new Pen(Color.FromArgb(220, 220, 225)),
                    marginL, y + rowH, marginR, y + rowH);

                y += rowH;
                rowIdx++;
                rowsDrawn++;
            }

            // ── Footer ────────────────────────────────────────────────
            int footY = e.MarginBounds.Bottom - 18;
            g.DrawLine(Pens.Gray, marginL, footY, marginR, footY);
            footY += 3;

            if (rowIdx >= _printRows.Count)
            {
                // Last page — summary left-aligned
                g.DrawString(lblSummaryDetails.Text, footFont, Brushes.DarkBlue,
                    new RectangleF(marginL, footY, pageWidth - 60, 14), sf);
            }

            string pageNum = $"Page {_printPageIndex + 1}";
            SizeF pnSz = g.MeasureString(pageNum, footFont);
            g.DrawString(pageNum, footFont, Brushes.Gray, marginR - pnSz.Width, footY);

            // Advance persistent cursor and decide more pages
            _currentRowIndex = rowIdx;
            if (rowIdx < _printRows.Count)
            {
                _printPageIndex++;
                e.HasMorePages = true;
            }
            else
            {
                _printPageIndex = 0;
                _currentRowIndex = 0;
                e.HasMorePages = false;
            }

            titleFont.Dispose(); compBold.Dispose(); compFont.Dispose();
            hdrFont.Dispose(); dataFont.Dispose(); footFont.Dispose();
        }

        // ─────────────────────────────────────────────────────────────
        //  PRINT PROOF
        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Parent?.Controls.Remove(this);
        }
    }
}