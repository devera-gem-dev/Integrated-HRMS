


//solid to boy gumagana ang datagrid view at may sariling modal form 
//wala lang proper count ng late, undertime at mali ang ss, pag ibig at philhealth computation

//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class PayrollDetailsModal : Form
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;";

//        private int employeeID;
//        private DateTime startDate;
//        private DateTime endDate;
//        private string currentStatus;

//        public PayrollDetailsModal(int empId, DateTime dateFrom, DateTime dateTo, string status)
//        {
//            InitializeComponent();

//            employeeID = empId;
//            startDate = dateFrom;
//            endDate = dateTo;
//            currentStatus = status;

//            LoadPayrollDetails();
//            ConfigureFormBasedOnStatus();
//        }

//        private void InitializeComponent()
//        {
//            this.SuspendLayout();

//            // Form properties
//            this.Text = "Payroll Details";
//            this.Size = new Size(600, 750);
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.FormBorderStyle = FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.MinimizeBox = false;
//            this.BackColor = Color.White;

//            int yPos = 20;
//            int leftMargin = 30;
//            int labelWidth = 180;
//            int valueLeft = leftMargin + labelWidth + 10;

//            // === EMPLOYEE INFORMATION SECTION ===
//            AddSectionHeader("EMPLOYEE INFORMATION", leftMargin, ref yPos);

//            lblEmployeeNoLabel = AddLabel("Employee No:", leftMargin, yPos);
//            lblEmployeeNo = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblFullNameLabel = AddLabel("Full Name:", leftMargin, yPos);
//            lblFullName = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblJobTitleLabel = AddLabel("Job Title:", leftMargin, yPos);
//            lblJobTitle = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblPayTypeLabel = AddLabel("Pay Type:", leftMargin, yPos);
//            lblPayType = AddValueLabel("Weekly", valueLeft, yPos);
//            yPos += 40;

//            // === ATTENDANCE SUMMARY SECTION ===
//            AddSectionHeader("ATTENDANCE SUMMARY", leftMargin, ref yPos);

//            lblDaysWorkedLabel = AddLabel("Days Worked:", leftMargin, yPos);
//            lblDaysWorked = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblNumberOfLateLabel = AddLabel("Number of Late:", leftMargin, yPos);
//            lblNumberOfLate = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblNumberOfUndertimeLabel = AddLabel("Number of Undertime:", leftMargin, yPos);
//            lblNumberOfUndertime = AddValueLabel("", valueLeft, yPos);
//            yPos += 40;

//            // === BASIC PAY SECTION ===
//            AddSectionHeader("BASIC PAY", leftMargin, ref yPos);

//            lblGrossPayLabel = AddLabel("Gross Pay:", leftMargin, yPos);
//            lblGrossPay = AddValueLabel("", valueLeft, yPos);
//            lblGrossPay.Font = new Font("Segoe UI", 11, FontStyle.Bold);
//            lblGrossPay.ForeColor = Color.FromArgb(22, 163, 74);
//            yPos += 40;

//            // === DEDUCTIONS BREAKDOWN SECTION ===
//            AddSectionHeader("DEDUCTIONS BREAKDOWN", leftMargin, ref yPos);

//            lblSSSLabel = AddLabel("SSS:", leftMargin, yPos);
//            lblSSS = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblPhilHealthLabel = AddLabel("PhilHealth:", leftMargin, yPos);
//            lblPhilHealth = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblPagIBIGLabel = AddLabel("Pag-IBIG:", leftMargin, yPos);
//            lblPagIBIG = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblMissingTimeLogsLabel = AddLabel("Missing Time Logs:", leftMargin, yPos);
//            lblMissingTimeLogs = AddValueLabel("Not computed", valueLeft, yPos);
//            lblMissingTimeLogs.ForeColor = Color.Gray;
//            yPos += 30;

//            lblTotalDeductionsLabel = AddLabel("Total Deductions:", leftMargin, yPos);
//            lblTotalDeductions = AddValueLabel("", valueLeft, yPos);
//            lblTotalDeductions.Font = new Font("Segoe UI", 10, FontStyle.Bold);
//            lblTotalDeductions.ForeColor = Color.FromArgb(220, 38, 38);
//            yPos += 40;

//            // === FINAL RESULT SECTION ===
//            AddSectionHeader("FINAL RESULT", leftMargin, ref yPos);

//            lblNetPayLabel = AddLabel("Net Pay:", leftMargin, yPos);
//            lblNetPay = AddValueLabel("", valueLeft, yPos);
//            lblNetPay.Font = new Font("Segoe UI", 14, FontStyle.Bold);
//            lblNetPay.ForeColor = Color.FromArgb(22, 101, 52);
//            yPos += 40;

//            lblPayrollPeriodLabel = AddLabel("Payroll Period:", leftMargin, yPos);
//            lblPayrollPeriod = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblPayrollStatusLabel = AddLabel("Payroll Status:", leftMargin, yPos);
//            lblPayrollStatus = AddValueLabel("", valueLeft, yPos);
//            yPos += 50;

//            // === BUTTONS ===
//            int buttonY = yPos;
//            int buttonWidth = 120;
//            int buttonHeight = 35;
//            int buttonSpacing = 10;

//            btnEdit = new Button
//            {
//                Text = "Edit",
//                Location = new Point(leftMargin, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(59, 130, 246),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnEdit.FlatAppearance.BorderSize = 0;
//            btnEdit.Click += BtnEdit_Click;
//            this.Controls.Add(btnEdit);

//            btnRecompute = new Button
//            {
//                Text = "Recompute",
//                Location = new Point(leftMargin + buttonWidth + buttonSpacing, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(168, 85, 247),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnRecompute.FlatAppearance.BorderSize = 0;
//            btnRecompute.Click += BtnRecompute_Click;
//            this.Controls.Add(btnRecompute);

//            btnPrintPayslip = new Button
//            {
//                Text = "Print Payslip",
//                Location = new Point(leftMargin + (buttonWidth + buttonSpacing) * 2, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(34, 197, 94),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnPrintPayslip.FlatAppearance.BorderSize = 0;
//            btnPrintPayslip.Click += BtnPrintPayslip_Click;
//            this.Controls.Add(btnPrintPayslip);

//            btnClose = new Button
//            {
//                Text = "Close",
//                Location = new Point(leftMargin + (buttonWidth + buttonSpacing) * 3, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(107, 114, 128),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnClose.FlatAppearance.BorderSize = 0;
//            btnClose.Click += BtnClose_Click;
//            this.Controls.Add(btnClose);

//            this.ResumeLayout(false);
//        }

//        // === HELPER METHODS FOR UI CREATION ===
//        private Label AddSectionHeader(string text, int x, ref int y)
//        {
//            Label header = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(500, 25),
//                Font = new Font("Segoe UI", 10, FontStyle.Bold),
//                ForeColor = Color.FromArgb(31, 41, 55),
//                BackColor = Color.FromArgb(243, 244, 246),
//                Padding = new Padding(5, 3, 0, 0)
//            };
//            this.Controls.Add(header);
//            y += 35;
//            return header;
//        }

//        private Label AddLabel(string text, int x, int y)
//        {
//            Label label = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(180, 20),
//                Font = new Font("Segoe UI", 9, FontStyle.Regular),
//                ForeColor = Color.FromArgb(75, 85, 99)
//            };
//            this.Controls.Add(label);
//            return label;
//        }

//        private Label AddValueLabel(string text, int x, int y)
//        {
//            Label label = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(300, 20),
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                ForeColor = Color.FromArgb(17, 24, 39)
//            };
//            this.Controls.Add(label);
//            return label;
//        }

//        // === CONTROLS ===
//        private Label lblEmployeeNoLabel, lblEmployeeNo;
//        private Label lblFullNameLabel, lblFullName;
//        private Label lblJobTitleLabel, lblJobTitle;
//        private Label lblPayTypeLabel, lblPayType;
//        private Label lblDaysWorkedLabel, lblDaysWorked;
//        private Label lblNumberOfLateLabel, lblNumberOfLate;
//        private Label lblNumberOfUndertimeLabel, lblNumberOfUndertime;
//        private Label lblGrossPayLabel, lblGrossPay;
//        private Label lblSSSLabel, lblSSS;
//        private Label lblPhilHealthLabel, lblPhilHealth;
//        private Label lblPagIBIGLabel, lblPagIBIG;
//        private Label lblMissingTimeLogsLabel, lblMissingTimeLogs;
//        private Label lblTotalDeductionsLabel, lblTotalDeductions;
//        private Label lblNetPayLabel, lblNetPay;
//        private Label lblPayrollPeriodLabel, lblPayrollPeriod;
//        private Label lblPayrollStatusLabel, lblPayrollStatus;
//        private Button btnEdit, btnRecompute, btnPrintPayslip, btnClose;

//        // === LOAD PAYROLL DETAILS ===
//        private void LoadPayrollDetails()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    // Get employee information
//                    string empQuery = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FullName,
//                            jr.JobTitle,
//                            jr.DailyRate
//                        FROM Employees e
//                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                        WHERE e.EmployeeID = @EmployeeID";

//                    string fullName = "";
//                    string jobTitle = "";
//                    decimal dailyRate = 500m;

//                    using (SqlCommand cmd = new SqlCommand(empQuery, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            if (reader.Read())
//                            {
//                                fullName = reader["FullName"].ToString();
//                                jobTitle = reader["JobTitle"] != DBNull.Value ? reader["JobTitle"].ToString() : "N/A";
//                                dailyRate = reader["DailyRate"] != DBNull.Value ? Convert.ToDecimal(reader["DailyRate"]) : 500m;
//                            }
//                        }
//                    }

//                    // Get attendance summary
//                    string attQuery = @"
//                        SELECT 
//                            COUNT(DISTINCT AttendanceDate) AS DaysWorked,
//                            SUM(CASE WHEN LateMinutes > 0 THEN 1 ELSE 0 END) AS NumberOfLate,
//                            SUM(CASE WHEN UndertimeHours > 0 THEN 1 ELSE 0 END) AS NumberOfUndertime,
//                            ISNULL(SUM(TotalHoursWorked), 0) AS TotalHoursWorked
//                        FROM Attendance
//                        WHERE EmployeeID = @EmployeeID
//                        AND AttendanceDate BETWEEN @StartDate AND @EndDate";

//                    int daysWorked = 0;
//                    int numberOfLate = 0;
//                    int numberOfUndertime = 0;
//                    decimal totalHoursWorked = 0;

//                    using (SqlCommand cmd = new SqlCommand(attQuery, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            if (reader.Read())
//                            {
//                                daysWorked = reader["DaysWorked"] != DBNull.Value ? Convert.ToInt32(reader["DaysWorked"]) : 0;
//                                numberOfLate = reader["NumberOfLate"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfLate"]) : 0;
//                                numberOfUndertime = reader["NumberOfUndertime"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfUndertime"]) : 0;
//                                totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value ? Convert.ToDecimal(reader["TotalHoursWorked"]) : 0;
//                            }
//                        }
//                    }

//                    // Calculate pay and deductions
//                    decimal grossPay = CalculateGrossPay(totalHoursWorked, dailyRate);
//                    decimal sss = CalculateSSS(grossPay);
//                    decimal philHealth = CalculatePhilHealth(grossPay);
//                    decimal pagIbig = CalculatePagIbig(grossPay);
//                    decimal totalDeductions = sss + philHealth + pagIbig;
//                    decimal netPay = grossPay - totalDeductions;

//                    // Populate UI
//                    lblEmployeeNo.Text = employeeID.ToString();
//                    lblFullName.Text = fullName;
//                    lblJobTitle.Text = jobTitle;
//                    lblDaysWorked.Text = daysWorked.ToString();
//                    lblNumberOfLate.Text = numberOfLate.ToString();
//                    lblNumberOfUndertime.Text = numberOfUndertime.ToString();
//                    lblGrossPay.Text = $"₱{grossPay:N2}";
//                    lblSSS.Text = $"₱{sss:N2}";
//                    lblPhilHealth.Text = $"₱{philHealth:N2}";
//                    lblPagIBIG.Text = $"₱{pagIbig:N2}";
//                    lblTotalDeductions.Text = $"₱{totalDeductions:N2}";
//                    lblNetPay.Text = $"₱{netPay:N2}";
//                    lblPayrollPeriod.Text = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";
//                    lblPayrollStatus.Text = currentStatus;

//                    // Style status label
//                    switch (currentStatus.ToLower())
//                    {
//                        case "draft":
//                            lblPayrollStatus.BackColor = Color.FromArgb(255, 243, 205);
//                            lblPayrollStatus.ForeColor = Color.FromArgb(133, 100, 4);
//                            break;
//                        case "generated":
//                            lblPayrollStatus.BackColor = Color.FromArgb(219, 234, 254);
//                            lblPayrollStatus.ForeColor = Color.FromArgb(30, 64, 175);
//                            break;
//                        case "released":
//                            lblPayrollStatus.BackColor = Color.FromArgb(220, 252, 231);
//                            lblPayrollStatus.ForeColor = Color.FromArgb(22, 101, 52);
//                            break;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading payroll details: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        // === CONFIGURE FORM BASED ON STATUS ===
//        private void ConfigureFormBasedOnStatus()
//        {
//            if (currentStatus.ToLower() == "released")
//            {
//                // Disable editing if Released
//                btnEdit.Enabled = false;
//                btnEdit.BackColor = Color.Gray;
//                btnRecompute.Enabled = false;
//                btnRecompute.BackColor = Color.Gray;
//            }
//            else if (currentStatus.ToLower() == "generated")
//            {
//                // Limited editing for Generated
//                btnEdit.Enabled = false;
//                btnEdit.BackColor = Color.Gray;
//            }
//            else if (currentStatus.ToLower() == "draft")
//            {
//                // Full editing for Draft
//                btnEdit.Enabled = true;
//                btnRecompute.Enabled = true;
//            }
//        }

//        // === CALCULATION METHODS ===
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

//            return Math.Round(wholeHoursPay + minutePay, 2);
//        }

//        private decimal CalculateSSS(decimal grossPay)
//        {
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
//            decimal monthlyGross = grossPay * 4;
//            decimal premium = monthlyGross * 0.025m;
//            if (premium < 500) premium = 500;
//            if (premium > 5000) premium = 5000;
//            return Math.Round(premium / 4, 2);
//        }

//        private decimal CalculatePagIbig(decimal grossPay)
//        {
//            decimal monthlyGross = grossPay * 4;
//            decimal contribution = monthlyGross * 0.02m;
//            if (contribution > 100) contribution = 100;
//            return Math.Round(contribution / 4, 2);
//        }

//        // === BUTTON EVENT HANDLERS ===
//        private void BtnEdit_Click(object sender, EventArgs e)
//        {
//            if (currentStatus.ToLower() != "draft")
//            {
//                MessageBox.Show("Editing is only allowed for Draft payroll.", "Edit Restricted",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Do you want to edit this payroll record?\n\n" +
//                "This will allow you to adjust attendance or deductions.",
//                "Confirm Edit",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                MessageBox.Show("Edit functionality will open an edit form.\n\n" +
//                    "This feature will be implemented next.",
//                    "Edit Mode", MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }

//        private void BtnRecompute_Click(object sender, EventArgs e)
//        {
//            if (currentStatus.ToLower() == "released")
//            {
//                MessageBox.Show("Cannot recompute released payroll.", "Recompute Restricted",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Recompute payroll for this employee?\n\n" +
//                "This will recalculate all values based on current attendance data.",
//                "Confirm Recompute",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                LoadPayrollDetails(); // Reload and recalculate
//                MessageBox.Show("Payroll has been recomputed successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }

//        private void BtnPrintPayslip_Click(object sender, EventArgs e)
//        {
//            MessageBox.Show("Printing payslip for:\n\n" +
//                $"Employee: {lblFullName.Text}\n" +
//                $"Period: {lblPayrollPeriod.Text}\n" +
//                $"Net Pay: {lblNetPay.Text}\n\n" +
//                "Print functionality will be implemented next.",
//                "Print Payslip", MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }

//        private void BtnClose_Click(object sender, EventArgs e)
//        {
//            this.Close();
//        }
//    }
//}






//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class PayrollDetailsModal : Form
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;";

//        private int employeeID;
//        private DateTime startDate;
//        private DateTime endDate;
//        private string currentStatus;

//        public PayrollDetailsModal(int empId, DateTime dateFrom, DateTime dateTo, string status)
//        {
//            InitializeComponent();

//            employeeID = empId;
//            startDate = dateFrom;
//            endDate = dateTo;
//            currentStatus = status;

//            LoadPayrollDetails();
//            ConfigureFormBasedOnStatus();
//        }

//        private void InitializeComponent()
//        {
//            this.SuspendLayout();

//            // Form properties
//            this.Text = "Payroll Details";
//            this.Size = new Size(600, 750);
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.FormBorderStyle = FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.MinimizeBox = false;
//            this.BackColor = Color.White;

//            int yPos = 20;
//            int leftMargin = 30;
//            int labelWidth = 180;
//            int valueLeft = leftMargin + labelWidth + 10;

//            // === EMPLOYEE INFORMATION SECTION ===
//            AddSectionHeader("EMPLOYEE INFORMATION", leftMargin, ref yPos);

//            lblEmployeeNoLabel = AddLabel("Employee No:", leftMargin, yPos);
//            lblEmployeeNo = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblFullNameLabel = AddLabel("Full Name:", leftMargin, yPos);
//            lblFullName = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblJobTitleLabel = AddLabel("Job Title:", leftMargin, yPos);
//            lblJobTitle = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblPayTypeLabel = AddLabel("Pay Type:", leftMargin, yPos);
//            lblPayType = AddValueLabel("Weekly", valueLeft, yPos);
//            yPos += 40;

//            // === ATTENDANCE SUMMARY SECTION ===
//            AddSectionHeader("ATTENDANCE SUMMARY", leftMargin, ref yPos);

//            lblDaysWorkedLabel = AddLabel("Days Worked:", leftMargin, yPos);
//            lblDaysWorked = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblNumberOfLateLabel = AddLabel("Number of Late:", leftMargin, yPos);
//            lblNumberOfLate = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblNumberOfUndertimeLabel = AddLabel("Number of Undertime:", leftMargin, yPos);
//            lblNumberOfUndertime = AddValueLabel("", valueLeft, yPos);
//            yPos += 40;

//            // === BASIC PAY SECTION ===
//            AddSectionHeader("BASIC PAY", leftMargin, ref yPos);

//            lblGrossPayLabel = AddLabel("Gross Pay:", leftMargin, yPos);
//            lblGrossPay = AddValueLabel("", valueLeft, yPos);
//            lblGrossPay.Font = new Font("Segoe UI", 11, FontStyle.Bold);
//            lblGrossPay.ForeColor = Color.FromArgb(22, 163, 74);
//            yPos += 40;

//            // === DEDUCTIONS BREAKDOWN SECTION ===
//            AddSectionHeader("DEDUCTIONS BREAKDOWN", leftMargin, ref yPos);

//            lblSSSLabel = AddLabel("SSS:", leftMargin, yPos);
//            lblSSS = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblPhilHealthLabel = AddLabel("PhilHealth:", leftMargin, yPos);
//            lblPhilHealth = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblPagIBIGLabel = AddLabel("Pag-IBIG:", leftMargin, yPos);
//            lblPagIBIG = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblMissingTimeLogsLabel = AddLabel("Missing Time Logs:", leftMargin, yPos);
//            lblMissingTimeLogs = AddValueLabel("Not computed", valueLeft, yPos);
//            lblMissingTimeLogs.ForeColor = Color.Gray;
//            yPos += 30;

//            lblTotalDeductionsLabel = AddLabel("Total Deductions:", leftMargin, yPos);
//            lblTotalDeductions = AddValueLabel("", valueLeft, yPos);
//            lblTotalDeductions.Font = new Font("Segoe UI", 10, FontStyle.Bold);
//            lblTotalDeductions.ForeColor = Color.FromArgb(220, 38, 38);
//            yPos += 40;

//            // === FINAL RESULT SECTION ===
//            AddSectionHeader("FINAL RESULT", leftMargin, ref yPos);

//            lblNetPayLabel = AddLabel("Net Pay:", leftMargin, yPos);
//            lblNetPay = AddValueLabel("", valueLeft, yPos);
//            lblNetPay.Font = new Font("Segoe UI", 14, FontStyle.Bold);
//            lblNetPay.ForeColor = Color.FromArgb(22, 101, 52);
//            yPos += 40;

//            lblPayrollPeriodLabel = AddLabel("Payroll Period:", leftMargin, yPos);
//            lblPayrollPeriod = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            lblPayrollStatusLabel = AddLabel("Payroll Status:", leftMargin, yPos);
//            lblPayrollStatus = AddValueLabel("", valueLeft, yPos);
//            yPos += 50;

//            // === BUTTONS ===
//            int buttonY = yPos;
//            int buttonWidth = 120;
//            int buttonHeight = 35;
//            int buttonSpacing = 10;

//            btnEdit = new Button
//            {
//                Text = "Edit",
//                Location = new Point(leftMargin, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(59, 130, 246),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnEdit.FlatAppearance.BorderSize = 0;
//            btnEdit.Click += BtnEdit_Click;
//            this.Controls.Add(btnEdit);

//            btnRecompute = new Button
//            {
//                Text = "Recompute",
//                Location = new Point(leftMargin + buttonWidth + buttonSpacing, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(168, 85, 247),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnRecompute.FlatAppearance.BorderSize = 0;
//            btnRecompute.Click += BtnRecompute_Click;
//            this.Controls.Add(btnRecompute);

//            btnPrintPayslip = new Button
//            {
//                Text = "Print Payslip",
//                Location = new Point(leftMargin + (buttonWidth + buttonSpacing) * 2, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(34, 197, 94),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnPrintPayslip.FlatAppearance.BorderSize = 0;
//            btnPrintPayslip.Click += BtnPrintPayslip_Click;
//            this.Controls.Add(btnPrintPayslip);

//            btnClose = new Button
//            {
//                Text = "Close",
//                Location = new Point(leftMargin + (buttonWidth + buttonSpacing) * 3, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(107, 114, 128),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnClose.FlatAppearance.BorderSize = 0;
//            btnClose.Click += BtnClose_Click;
//            this.Controls.Add(btnClose);

//            this.ResumeLayout(false);
//        }

//        // === HELPER METHODS FOR UI CREATION ===
//        private Label AddSectionHeader(string text, int x, ref int y)
//        {
//            Label header = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(500, 25),
//                Font = new Font("Segoe UI", 10, FontStyle.Bold),
//                ForeColor = Color.FromArgb(31, 41, 55),
//                BackColor = Color.FromArgb(243, 244, 246),
//                Padding = new Padding(5, 3, 0, 0)
//            };
//            this.Controls.Add(header);
//            y += 35;
//            return header;
//        }

//        private Label AddLabel(string text, int x, int y)
//        {
//            Label label = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(180, 20),
//                Font = new Font("Segoe UI", 9, FontStyle.Regular),
//                ForeColor = Color.FromArgb(75, 85, 99)
//            };
//            this.Controls.Add(label);
//            return label;
//        }

//        private Label AddValueLabel(string text, int x, int y)
//        {
//            Label label = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(300, 20),
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                ForeColor = Color.FromArgb(17, 24, 39)
//            };
//            this.Controls.Add(label);
//            return label;
//        }

//        // === CONTROLS ===
//        private Label lblEmployeeNoLabel, lblEmployeeNo;
//        private Label lblFullNameLabel, lblFullName;
//        private Label lblJobTitleLabel, lblJobTitle;
//        private Label lblPayTypeLabel, lblPayType;
//        private Label lblDaysWorkedLabel, lblDaysWorked;
//        private Label lblNumberOfLateLabel, lblNumberOfLate;
//        private Label lblNumberOfUndertimeLabel, lblNumberOfUndertime;
//        private Label lblGrossPayLabel, lblGrossPay;
//        private Label lblSSSLabel, lblSSS;
//        private Label lblPhilHealthLabel, lblPhilHealth;
//        private Label lblPagIBIGLabel, lblPagIBIG;
//        private Label lblMissingTimeLogsLabel, lblMissingTimeLogs;
//        private Label lblTotalDeductionsLabel, lblTotalDeductions;
//        private Label lblNetPayLabel, lblNetPay;
//        private Label lblPayrollPeriodLabel, lblPayrollPeriod;
//        private Label lblPayrollStatusLabel, lblPayrollStatus;
//        private Button btnEdit, btnRecompute, btnPrintPayslip, btnClose;

//        // === LOAD PAYROLL DETAILS ===
//        private void LoadPayrollDetails()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    // Get employee information
//                    string empQuery = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FullName,
//                            jr.JobTitle,
//                            jr.DailyRate
//                        FROM Employees e
//                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                        WHERE e.EmployeeID = @EmployeeID";

//                    string fullName = "";
//                    string jobTitle = "";
//                    decimal dailyRate = 500m;

//                    using (SqlCommand cmd = new SqlCommand(empQuery, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            if (reader.Read())
//                            {
//                                fullName = reader["FullName"].ToString();
//                                jobTitle = reader["JobTitle"] != DBNull.Value ? reader["JobTitle"].ToString() : "N/A";
//                                dailyRate = reader["DailyRate"] != DBNull.Value ? Convert.ToDecimal(reader["DailyRate"]) : 500m;
//                            }
//                        }
//                    }

//                    // Get attendance summary
//                    string attQuery = @"
//                        SELECT 
//                            COUNT(DISTINCT AttendanceDate) AS DaysWorked,
//                            SUM(CASE WHEN LateMinutes > 0 THEN 1 ELSE 0 END) AS NumberOfLate,
//                            SUM(CASE WHEN UndertimeHours > 0 THEN 1 ELSE 0 END) AS NumberOfUndertime,
//                            ISNULL(SUM(TotalHoursWorked), 0) AS TotalHoursWorked
//                        FROM Attendance
//                        WHERE EmployeeID = @EmployeeID
//                        AND AttendanceDate BETWEEN @StartDate AND @EndDate";

//                    int daysWorked = 0;
//                    int numberOfLate = 0;
//                    int numberOfUndertime = 0;
//                    decimal totalHoursWorked = 0;

//                    using (SqlCommand cmd = new SqlCommand(attQuery, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            if (reader.Read())
//                            {
//                                daysWorked = reader["DaysWorked"] != DBNull.Value ? Convert.ToInt32(reader["DaysWorked"]) : 0;
//                                numberOfLate = reader["NumberOfLate"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfLate"]) : 0;
//                                numberOfUndertime = reader["NumberOfUndertime"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfUndertime"]) : 0;
//                                totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value ? Convert.ToDecimal(reader["TotalHoursWorked"]) : 0;
//                            }
//                        }
//                    }

//                    // Calculate pay and deductions
//                    decimal grossPay = CalculateGrossPay(totalHoursWorked, dailyRate);
//                    decimal sss = CalculateSSS(grossPay);
//                    decimal philHealth = CalculatePhilHealth(grossPay);
//                    decimal pagIbig = CalculatePagIbig(grossPay);
//                    decimal totalDeductions = sss + philHealth + pagIbig;
//                    decimal netPay = grossPay - totalDeductions;

//                    // Populate UI
//                    lblEmployeeNo.Text = employeeID.ToString();
//                    lblFullName.Text = fullName;
//                    lblJobTitle.Text = jobTitle;
//                    lblDaysWorked.Text = daysWorked.ToString();
//                    lblNumberOfLate.Text = numberOfLate.ToString();
//                    lblNumberOfUndertime.Text = numberOfUndertime.ToString();
//                    lblGrossPay.Text = $"₱{grossPay:N2}";
//                    lblSSS.Text = $"₱{sss:N2}";
//                    lblPhilHealth.Text = $"₱{philHealth:N2}";
//                    lblPagIBIG.Text = $"₱{pagIbig:N2}";
//                    lblTotalDeductions.Text = $"₱{totalDeductions:N2}";
//                    lblNetPay.Text = $"₱{netPay:N2}";
//                    lblPayrollPeriod.Text = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";
//                    lblPayrollStatus.Text = currentStatus;

//                    // Style status label
//                    switch (currentStatus.ToLower())
//                    {
//                        case "draft":
//                            lblPayrollStatus.BackColor = Color.FromArgb(255, 243, 205);
//                            lblPayrollStatus.ForeColor = Color.FromArgb(133, 100, 4);
//                            break;
//                        case "generated":
//                            lblPayrollStatus.BackColor = Color.FromArgb(219, 234, 254);
//                            lblPayrollStatus.ForeColor = Color.FromArgb(30, 64, 175);
//                            break;
//                        case "released":
//                            lblPayrollStatus.BackColor = Color.FromArgb(220, 252, 231);
//                            lblPayrollStatus.ForeColor = Color.FromArgb(22, 101, 52);
//                            break;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading payroll details: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        // === CONFIGURE FORM BASED ON STATUS ===
//        private void ConfigureFormBasedOnStatus()
//        {
//            if (currentStatus.ToLower() == "released")
//            {
//                // Disable editing if Released
//                btnEdit.Enabled = false;
//                btnEdit.BackColor = Color.Gray;
//                btnRecompute.Enabled = false;
//                btnRecompute.BackColor = Color.Gray;
//            }
//            else if (currentStatus.ToLower() == "generated")
//            {
//                // Limited editing for Generated
//                btnEdit.Enabled = false;
//                btnEdit.BackColor = Color.Gray;
//            }
//            else if (currentStatus.ToLower() == "draft")
//            {
//                // Full editing for Draft
//                btnEdit.Enabled = true;
//                btnRecompute.Enabled = true;
//            }
//        }

//        // === CALCULATION METHODS ===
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

//            return Math.Round(wholeHoursPay + minutePay, 2);
//        }

//        private decimal CalculateSSS(decimal grossPay)
//        {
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
//            decimal monthlyGross = grossPay * 4;
//            decimal premium = monthlyGross * 0.025m;
//            if (premium < 500) premium = 500;
//            if (premium > 5000) premium = 5000;
//            return Math.Round(premium / 4, 2);
//        }
//        private decimal CalculatePagIbig(decimal grossPay)
//        {
//            decimal monthlyGross = grossPay * 4;
//            decimal contribution = monthlyGross * 0.02m;
//            if (contribution > 100) contribution = 100;
//            return Math.Round(contribution / 4, 2);
//        }
//        private void BtnEdit_Click(object sender, EventArgs e)
//        {
//            if (currentStatus.ToLower() != "draft")
//            {
//                MessageBox.Show("Editing is only allowed for Draft payroll.", "Edit Restricted",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Do you want to edit this payroll record?\n\n" +
//                "This will allow you to adjust attendance or deductions.",
//                "Confirm Edit",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                MessageBox.Show("Edit functionality will open an edit form.\n\n" +
//                    "This feature will be implemented next.",
//                    "Edit Mode", MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }
//        private void BtnRecompute_Click(object sender, EventArgs e)
//        {
//            if (currentStatus.ToLower() == "released")
//            {
//                MessageBox.Show("Cannot recompute released payroll.", "Recompute Restricted",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Recompute payroll for this employee?\n\n" +
//                "This will recalculate all values based on current attendance data.",
//                "Confirm Recompute",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                LoadPayrollDetails();
//                MessageBox.Show("Payroll has been recomputed successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }
//        private void BtnPrintPayslip_Click(object sender, EventArgs e)
//        {
//            MessageBox.Show("Printing payslip for:\n\n" +
//                $"Employee: {lblFullName.Text}\n" +
//                $"Period: {lblPayrollPeriod.Text}\n" +
//                $"Net Pay: {lblNetPay.Text}\n\n" +
//                "Print functionality will be implemented next.",
//                "Print Payslip", MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }
//        private void BtnClose_Click(object sender, EventArgs e)
//        {
//            this.Close();
//        }
//    }
//}


//working pero may lumalabas na error laod payroll detailes
//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class PayrollDetailsModal : Form
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;MultipleActiveResultSets=True;";

//        private int employeeID;
//        private DateTime startDate;
//        private DateTime endDate;
//        private string currentStatus;
//        private int? payrollID; // Track if this is an existing payroll record
//        private bool isFormLoaded = false;

//        public PayrollDetailsModal(int empId, DateTime dateFrom, DateTime dateTo, string status)
//        {
//            InitializeComponent();

//            employeeID = empId;
//            startDate = dateFrom;
//            endDate = dateTo;
//            currentStatus = status;

//            // Check if payroll record exists
//            payrollID = GetExistingPayrollID();

//            LoadPayrollDetails();
//            ConfigureFormBasedOnStatus();
//            isFormLoaded = true;
//        }

//        private int? GetExistingPayrollID()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = @"SELECT PayrollID FROM Payroll 
//                                   WHERE EmployeeID = @EmployeeID 
//                                   AND PayPeriodStart = @StartDate 
//                                   AND PayPeriodEnd = @EndDate";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        object result = cmd.ExecuteScalar();
//                        return result != null ? (int?)Convert.ToInt32(result) : null;
//                    }
//                }
//            }
//            catch
//            {
//                return null;
//            }
//        }

//        private void InitializeComponent()
//        {
//            this.SuspendLayout();

//            // Form properties
//            this.Text = "Payroll Details";
//            this.Size = new Size(580, 750);
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.FormBorderStyle = FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.MinimizeBox = false;
//            this.BackColor = Color.White;
//            this.FormClosing += PayrollDetailsModal_FormClosing;

//            int yPos = 15;
//            int leftMargin = 25;
//            int labelWidth = 160;
//            int valueLeft = leftMargin + labelWidth + 10;

//            // === EMPLOYEE INFORMATION SECTION ===
//            AddSectionHeader("EMPLOYEE INFORMATION", leftMargin, ref yPos);

//            lblEmployeeNoLabel = AddLabel("Employee No:", leftMargin, yPos);
//            lblEmployeeNo = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblFullNameLabel = AddLabel("Full Name:", leftMargin, yPos);
//            lblFullName = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblJobTitleLabel = AddLabel("Job Title:", leftMargin, yPos);
//            lblJobTitle = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblDailyRateLabel = AddLabel("Daily Rate:", leftMargin, yPos);
//            lblDailyRate = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            // === ATTENDANCE SUMMARY SECTION ===
//            AddSectionHeader("ATTENDANCE SUMMARY", leftMargin, ref yPos);

//            lblDaysWorkedLabel = AddLabel("Days Worked:", leftMargin, yPos);
//            lblDaysWorked = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblTotalHoursLabel = AddLabel("Total Hours:", leftMargin, yPos);
//            lblTotalHours = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblNumberOfLateLabel = AddLabel("Number of Late:", leftMargin, yPos);
//            lblNumberOfLate = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblNumberOfUndertimeLabel = AddLabel("Number of Undertime:", leftMargin, yPos);
//            lblNumberOfUndertime = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblMissingTimeLogsCountLabel = AddLabel("Missing Time Logs:", leftMargin, yPos);
//            lblMissingTimeLogsCount = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            // === EARNINGS SECTION ===
//            AddSectionHeader("EARNINGS", leftMargin, ref yPos);

//            lblBasePayLabel = AddLabel("Base Pay:", leftMargin, yPos);
//            lblBasePay = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblGrossPayLabel = AddLabel("Gross Pay:", leftMargin, yPos);
//            lblGrossPay = AddValueLabel("", valueLeft, yPos);
//            lblGrossPay.Font = new Font("Segoe UI", 9, FontStyle.Bold);
//            lblGrossPay.ForeColor = Color.FromArgb(22, 163, 74);
//            yPos += 30;

//            // === DEDUCTIONS BREAKDOWN SECTION ===
//            AddSectionHeader("DEDUCTIONS BREAKDOWN", leftMargin, ref yPos);

//            lblSSSLabel = AddLabel("SSS:", leftMargin, yPos);
//            lblSSS = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblPhilHealthLabel = AddLabel("PhilHealth:", leftMargin, yPos);
//            lblPhilHealth = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblPagIBIGLabel = AddLabel("Pag-IBIG:", leftMargin, yPos);
//            lblPagIBIG = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblMissingTimeLogsPenaltyLabel = AddLabel("Missing Log Penalty:", leftMargin, yPos);
//            lblMissingTimeLogsPenalty = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblViolationDeductionsLabel = AddLabel("Violation Deductions:", leftMargin, yPos);
//            txtViolationDeductions = new TextBox
//            {
//                Location = new Point(valueLeft, yPos - 2),
//                Size = new Size(120, 20),
//                Font = new Font("Segoe UI", 8),
//                Text = "0.00"
//            };
//            this.Controls.Add(txtViolationDeductions);
//            yPos += 22;

//            lblViolationRemarksLabel = AddLabel("Violation Remarks:", leftMargin, yPos);
//            txtViolationRemarks = new TextBox
//            {
//                Location = new Point(valueLeft, yPos - 2),
//                Size = new Size(300, 20),
//                Font = new Font("Segoe UI", 8),
//                MaxLength = 500
//            };
//            this.Controls.Add(txtViolationRemarks);
//            yPos += 22;

//            lblTotalDeductionsLabel = AddLabel("Total Deductions:", leftMargin, yPos);
//            lblTotalDeductions = AddValueLabel("", valueLeft, yPos);
//            lblTotalDeductions.Font = new Font("Segoe UI", 9, FontStyle.Bold);
//            lblTotalDeductions.ForeColor = Color.FromArgb(220, 38, 38);
//            yPos += 30;

//            // === FINAL RESULT SECTION ===
//            AddSectionHeader("NET PAY", leftMargin, ref yPos);

//            lblNetPayLabel = AddLabel("Net Pay:", leftMargin, yPos);
//            lblNetPay = AddValueLabel("", valueLeft, yPos);
//            lblNetPay.Font = new Font("Segoe UI", 12, FontStyle.Bold);
//            lblNetPay.ForeColor = Color.FromArgb(22, 101, 52);
//            yPos += 28;

//            lblPayrollPeriodLabel = AddLabel("Payroll Period:", leftMargin, yPos);
//            lblPayrollPeriod = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblPayrollStatusLabel = AddLabel("Payroll Status:", leftMargin, yPos);
//            lblPayrollStatus = AddValueLabel("", valueLeft, yPos);
//            lblPayrollStatus.AutoSize = false;
//            lblPayrollStatus.Size = new Size(100, 22);
//            lblPayrollStatus.TextAlign = ContentAlignment.MiddleCenter;
//            yPos += 35;

//            // === BUTTONS ===
//            int buttonY = yPos;
//            int buttonWidth = 110;
//            int buttonHeight = 32;
//            int buttonSpacing = 8;

//            btnSave = new Button
//            {
//                Text = "Save",
//                Location = new Point(leftMargin, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(34, 197, 94),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 8, FontStyle.Bold),
//                Cursor = Cursors.Hand,
//                Visible = false
//            };
//            btnSave.FlatAppearance.BorderSize = 0;
//            btnSave.Click += BtnSave_Click;
//            this.Controls.Add(btnSave);

//            btnRecompute = new Button
//            {
//                Text = "Recompute",
//                Location = new Point(leftMargin + buttonWidth + buttonSpacing, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(168, 85, 247),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 8, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnRecompute.FlatAppearance.BorderSize = 0;
//            btnRecompute.Click += BtnRecompute_Click;
//            this.Controls.Add(btnRecompute);

//            btnPrintPayslip = new Button
//            {
//                Text = "Print Payslip",
//                Location = new Point(leftMargin + (buttonWidth + buttonSpacing) * 2, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(59, 130, 246),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 8, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnPrintPayslip.FlatAppearance.BorderSize = 0;
//            btnPrintPayslip.Click += BtnPrintPayslip_Click;
//            this.Controls.Add(btnPrintPayslip);

//            btnClose = new Button
//            {
//                Text = "Close",
//                Location = new Point(leftMargin + (buttonWidth + buttonSpacing) * 3, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(107, 114, 128),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 8, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnClose.FlatAppearance.BorderSize = 0;
//            btnClose.Click += BtnClose_Click;
//            this.Controls.Add(btnClose);

//            this.ResumeLayout(false);
//        }

//        // === HELPER METHODS FOR UI CREATION ===
//        private Label AddSectionHeader(string text, int x, ref int y)
//        {
//            Label header = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(500, 20),
//                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
//                ForeColor = Color.FromArgb(31, 41, 55),
//                BackColor = Color.FromArgb(243, 244, 246),
//                Padding = new Padding(4, 2, 0, 0)
//            };
//            this.Controls.Add(header);
//            y += 26;
//            return header;
//        }

//        private Label AddLabel(string text, int x, int y)
//        {
//            Label label = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(160, 18),
//                Font = new Font("Segoe UI", 8, FontStyle.Regular),
//                ForeColor = Color.FromArgb(75, 85, 99)
//            };
//            this.Controls.Add(label);
//            return label;
//        }

//        private Label AddValueLabel(string text, int x, int y)
//        {
//            Label label = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(300, 18),
//                Font = new Font("Segoe UI", 8, FontStyle.Bold),
//                ForeColor = Color.FromArgb(17, 24, 39)
//            };
//            this.Controls.Add(label);
//            return label;
//        }

//        // === CONTROLS ===
//        private Label lblEmployeeNoLabel, lblEmployeeNo;
//        private Label lblFullNameLabel, lblFullName;
//        private Label lblJobTitleLabel, lblJobTitle;
//        private Label lblDailyRateLabel, lblDailyRate;
//        private Label lblDaysWorkedLabel, lblDaysWorked;
//        private Label lblTotalHoursLabel, lblTotalHours;
//        private Label lblNumberOfLateLabel, lblNumberOfLate;
//        private Label lblNumberOfUndertimeLabel, lblNumberOfUndertime;
//        private Label lblMissingTimeLogsCountLabel, lblMissingTimeLogsCount;
//        private Label lblBasePayLabel, lblBasePay;
//        private Label lblGrossPayLabel, lblGrossPay;
//        private Label lblSSSLabel, lblSSS;
//        private Label lblPhilHealthLabel, lblPhilHealth;
//        private Label lblPagIBIGLabel, lblPagIBIG;
//        private Label lblMissingTimeLogsPenaltyLabel, lblMissingTimeLogsPenalty;
//        private Label lblViolationDeductionsLabel;
//        private TextBox txtViolationDeductions;
//        private Label lblViolationRemarksLabel;
//        private TextBox txtViolationRemarks;
//        private Label lblTotalDeductionsLabel, lblTotalDeductions;
//        private Label lblNetPayLabel, lblNetPay;
//        private Label lblPayrollPeriodLabel, lblPayrollPeriod;
//        private Label lblPayrollStatusLabel, lblPayrollStatus;
//        private Button btnSave, btnRecompute, btnPrintPayslip, btnClose;

//        // Store calculation values
//        private decimal calculatedGrossPay;
//        private decimal calculatedSSS;
//        private decimal calculatedPhilHealth;
//        private decimal calculatedPagIbig;
//        private decimal calculatedMissingLogPenalty;
//        private decimal calculatedBasePay;
//        private int calculatedDaysWorked;
//        private decimal storedDailyRate;

//        // === LOAD PAYROLL DETAILS ===
//        private void LoadPayrollDetails()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    // Get employee information
//                    string empQuery = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FullName,
//                            jr.JobTitle,
//                            jr.DailyRate
//                        FROM Employees e
//                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                        WHERE e.EmployeeID = @EmployeeID";

//                    string fullName = "";
//                    string jobTitle = "";
//                    decimal dailyRate = 500m;

//                    using (SqlCommand cmd = new SqlCommand(empQuery, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            if (reader.Read())
//                            {
//                                fullName = reader["FullName"].ToString();
//                                jobTitle = reader["JobTitle"] != DBNull.Value ? reader["JobTitle"].ToString() : "N/A";
//                                dailyRate = reader["DailyRate"] != DBNull.Value ? Convert.ToDecimal(reader["DailyRate"]) : 500m;
//                            }
//                        }
//                    }

//                    storedDailyRate = dailyRate;

//                    // Check if payroll record exists in database
//                    if (payrollID.HasValue)
//                    {
//                        LoadExistingPayrollRecord(conn, fullName, jobTitle, dailyRate);
//                    }
//                    else
//                    {
//                        CalculateNewPayroll(conn, fullName, jobTitle, dailyRate);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading payroll details: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void LoadExistingPayrollRecord(SqlConnection conn, string fullName, string jobTitle, decimal dailyRate)
//        {
//            string query = @"SELECT * FROM Payroll WHERE PayrollID = @PayrollID";

//            // Store values first
//            decimal totalHoursWorked = 0;
//            decimal violationDeductions = 0;
//            string violationRemarks = "";
//            decimal totalDeductions = 0;
//            decimal netPay = 0;

//            using (SqlCommand cmd = new SqlCommand(query, conn))
//            {
//                cmd.Parameters.AddWithValue("@PayrollID", payrollID.Value);
//                using (SqlDataReader reader = cmd.ExecuteReader())
//                {
//                    if (reader.Read())
//                    {
//                        totalHoursWorked = Convert.ToDecimal(reader["TotalHoursWorked"]);
//                        calculatedGrossPay = Convert.ToDecimal(reader["GrossPay"]);
//                        calculatedSSS = Convert.ToDecimal(reader["SSSDeduction"]);
//                        calculatedPhilHealth = Convert.ToDecimal(reader["PhilHealthDeduction"]);
//                        calculatedPagIbig = Convert.ToDecimal(reader["PagIBIGDeduction"]);
//                        violationDeductions = Convert.ToDecimal(reader["ViolationDeductions"]);
//                        violationRemarks = reader["ViolationRemarks"]?.ToString() ?? "";
//                        totalDeductions = Convert.ToDecimal(reader["TotalDeductions"]);
//                        netPay = Convert.ToDecimal(reader["NetPay"]);
//                        currentStatus = reader["PayrollStatus"]?.ToString() ?? "Draft";
//                    }
//                } // Reader is now closed
//            }

//            // Now it's safe to call GetAttendanceData
//            GetAttendanceData(conn, out calculatedDaysWorked, out int numberOfLate,
//                            out int numberOfUndertime, out int totalMissingTimeLogs);

//            calculatedMissingLogPenalty = totalMissingTimeLogs * 50m;
//            calculatedBasePay = dailyRate * calculatedDaysWorked;

//            PopulateUI(fullName, jobTitle, dailyRate, calculatedDaysWorked, totalHoursWorked,
//                     numberOfLate, numberOfUndertime, totalMissingTimeLogs,
//                     violationDeductions, violationRemarks, totalDeductions, netPay);
//        }

//        private void CalculateNewPayroll(SqlConnection conn, string fullName, string jobTitle, decimal dailyRate)
//        {
//            // Get attendance summary
//            GetAttendanceData(conn, out int daysWorked, out int numberOfLate,
//                            out int numberOfUndertime, out int totalMissingTimeLogs,
//                            out decimal totalHoursWorked);

//            calculatedDaysWorked = daysWorked;

//            // Calculate base pay (Daily Rate x Days Worked)
//            calculatedBasePay = dailyRate * daysWorked;

//            // Calculate gross pay from hours worked
//            calculatedGrossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

//            // Calculate monthly salary for statutory calculations (26 working days)
//            decimal monthlySalary = dailyRate * 26m;

//            // Determine which week of the month (1-4)
//            int weekNumber = DetermineWeekOfMonth(startDate, endDate);
//            bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

//            // Calculate monthly contributions
//            decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
//            decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//            decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

//            // Divide into weekly with centavo adjustment
//            calculatedSSS = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek);
//            calculatedPhilHealth = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek);
//            calculatedPagIbig = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek);

//            // Calculate missing time log penalty (₱50 per missing log)
//            calculatedMissingLogPenalty = totalMissingTimeLogs * 50m;

//            decimal totalDeductions = calculatedSSS + calculatedPhilHealth + calculatedPagIbig + calculatedMissingLogPenalty;
//            decimal netPay = calculatedGrossPay - totalDeductions;

//            PopulateUI(fullName, jobTitle, dailyRate, daysWorked, totalHoursWorked,
//                     numberOfLate, numberOfUndertime, totalMissingTimeLogs,
//                     0, "", totalDeductions, netPay);
//        }

//        private void GetAttendanceData(SqlConnection conn, out int daysWorked, out int numberOfLate,
//                                      out int numberOfUndertime, out int totalMissingTimeLogs)
//        {
//            decimal totalHours;
//            GetAttendanceData(conn, out daysWorked, out numberOfLate, out numberOfUndertime,
//                            out totalMissingTimeLogs, out totalHours);
//        }

//        private void GetAttendanceData(SqlConnection conn, out int daysWorked, out int numberOfLate,
//                                      out int numberOfUndertime, out int totalMissingTimeLogs,
//                                      out decimal totalHoursWorked)
//        {
//            string attQuery = @"
//                SELECT 
//                    COUNT(DISTINCT AttendanceDate) AS DaysWorked,
//                    SUM(CASE WHEN IsLate = 1 THEN 1 ELSE 0 END) AS NumberOfLate,
//                    SUM(CASE WHEN IsUndertime = 1 THEN 1 ELSE 0 END) AS NumberOfUndertime,
//                    ISNULL(SUM(ISNULL(MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs,
//                    ISNULL(SUM(TotalHoursWorked), 0) AS TotalHoursWorked
//                FROM Attendance
//                WHERE EmployeeID = @EmployeeID
//                AND AttendanceDate BETWEEN @StartDate AND @EndDate";

//            using (SqlCommand cmd = new SqlCommand(attQuery, conn))
//            {
//                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                cmd.Parameters.AddWithValue("@StartDate", startDate);
//                cmd.Parameters.AddWithValue("@EndDate", endDate);

//                using (SqlDataReader reader = cmd.ExecuteReader())
//                {
//                    if (reader.Read())
//                    {
//                        daysWorked = reader["DaysWorked"] != DBNull.Value ? Convert.ToInt32(reader["DaysWorked"]) : 0;
//                        numberOfLate = reader["NumberOfLate"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfLate"]) : 0;
//                        numberOfUndertime = reader["NumberOfUndertime"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfUndertime"]) : 0;
//                        totalMissingTimeLogs = reader["TotalMissingTimeLogs"] != DBNull.Value ? Convert.ToInt32(reader["TotalMissingTimeLogs"]) : 0;
//                        totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value ? Convert.ToDecimal(reader["TotalHoursWorked"]) : 0;
//                    }
//                    else
//                    {
//                        daysWorked = 0;
//                        numberOfLate = 0;
//                        numberOfUndertime = 0;
//                        totalMissingTimeLogs = 0;
//                        totalHoursWorked = 0;
//                    }
//                }
//            }
//        }

//        private void PopulateUI(string fullName, string jobTitle, decimal dailyRate,
//                               int daysWorked, decimal totalHoursWorked,
//                               int numberOfLate, int numberOfUndertime, int totalMissingTimeLogs,
//                               decimal violationDeductions, string violationRemarks,
//                               decimal totalDeductions, decimal netPay)
//        {
//            lblEmployeeNo.Text = employeeID.ToString();
//            lblFullName.Text = fullName;
//            lblJobTitle.Text = jobTitle;
//            lblDailyRate.Text = $"₱{dailyRate:N2}";
//            lblDaysWorked.Text = daysWorked.ToString();
//            lblTotalHours.Text = FormatHours(totalHoursWorked);
//            lblNumberOfLate.Text = numberOfLate.ToString();
//            lblNumberOfUndertime.Text = numberOfUndertime.ToString();
//            lblMissingTimeLogsCount.Text = totalMissingTimeLogs.ToString();

//            // Style missing time logs count
//            lblMissingTimeLogsCount.ForeColor = totalMissingTimeLogs > 0
//                ? Color.FromArgb(220, 38, 38)
//                : Color.FromArgb(22, 163, 74);

//            lblBasePay.Text = $"₱{calculatedBasePay:N2} ({dailyRate:N2} × {daysWorked} days)";
//            lblGrossPay.Text = $"₱{calculatedGrossPay:N2}";
//            lblSSS.Text = $"₱{calculatedSSS:N2}";
//            lblPhilHealth.Text = $"₱{calculatedPhilHealth:N2}";
//            lblPagIBIG.Text = $"₱{calculatedPagIbig:N2}";
//            lblMissingTimeLogsPenalty.Text = $"₱{calculatedMissingLogPenalty:N2}";

//            // Style penalty
//            lblMissingTimeLogsPenalty.ForeColor = calculatedMissingLogPenalty > 0
//                ? Color.FromArgb(220, 38, 38)
//                : Color.FromArgb(107, 114, 128);

//            txtViolationDeductions.Text = violationDeductions.ToString("N2");
//            txtViolationRemarks.Text = violationRemarks;

//            lblTotalDeductions.Text = $"₱{totalDeductions:N2}";
//            lblNetPay.Text = $"₱{netPay:N2}";
//            lblPayrollPeriod.Text = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";
//            lblPayrollStatus.Text = currentStatus;

//            // Style status label
//            switch (currentStatus.ToLower())
//            {
//                case "draft":
//                    lblPayrollStatus.BackColor = Color.FromArgb(255, 243, 205);
//                    lblPayrollStatus.ForeColor = Color.FromArgb(133, 100, 4);
//                    break;
//                case "generated":
//                    lblPayrollStatus.BackColor = Color.FromArgb(219, 234, 254);
//                    lblPayrollStatus.ForeColor = Color.FromArgb(30, 64, 175);
//                    break;
//                case "released":
//                    lblPayrollStatus.BackColor = Color.FromArgb(220, 252, 231);
//                    lblPayrollStatus.ForeColor = Color.FromArgb(22, 101, 52);
//                    break;
//            }
//        }

//        private string FormatHours(decimal hours)
//        {
//            int wholeHours = (int)hours;
//            int minutes = (int)((hours - wholeHours) * 60);
//            return $"{wholeHours}h {minutes}m";
//        }

//        // === CONFIGURE FORM BASED ON STATUS ===
//        private void ConfigureFormBasedOnStatus()
//        {
//            if (currentStatus.ToLower() == "released")
//            {
//                // Released: Everything is locked
//                txtViolationDeductions.ReadOnly = true;
//                txtViolationRemarks.ReadOnly = true;
//                btnSave.Visible = false;
//                btnRecompute.Enabled = false;
//                btnRecompute.BackColor = Color.Gray;
//            }
//            else if (currentStatus.ToLower() == "generated")
//            {
//                // Generated: Can only edit violations
//                txtViolationDeductions.ReadOnly = false;
//                txtViolationRemarks.ReadOnly = false;
//                btnSave.Visible = true;
//                btnRecompute.Enabled = false;
//                btnRecompute.BackColor = Color.Gray;
//            }
//            else if (currentStatus.ToLower() == "draft")
//            {
//                // Draft: Everything editable
//                txtViolationDeductions.ReadOnly = false;
//                txtViolationRemarks.ReadOnly = false;
//                btnSave.Visible = true;
//                btnRecompute.Enabled = true;
//            }

//            // Add text changed event for auto-calculation
//            txtViolationDeductions.TextChanged += TxtViolationDeductions_TextChanged;
//        }

//        private void TxtViolationDeductions_TextChanged(object sender, EventArgs e)
//        {
//            RecalculateTotals();
//        }

//        private void RecalculateTotals()
//        {
//            decimal violationDeductions = 0;
//            if (decimal.TryParse(txtViolationDeductions.Text, out violationDeductions))
//            {
//                decimal totalDeductions = calculatedSSS + calculatedPhilHealth +
//                                         calculatedPagIbig + calculatedMissingLogPenalty + violationDeductions;
//                decimal netPay = calculatedGrossPay - totalDeductions;

//                lblTotalDeductions.Text = $"₱{totalDeductions:N2}";
//                lblNetPay.Text = $"₱{netPay:N2}";
//            }
//        }

//        // === CALCULATION METHODS ===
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

//            return Math.Round(wholeHoursPay + minutePay, 2);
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
//            if (baseSalary < 10000m) baseSalary = 10000m;
//            else if (baseSalary > 100000m) baseSalary = 100000m;
//            return Math.Round(baseSalary * 0.025m, 2);
//        }

//        private decimal CalculateMonthlyPagIbigEmployeeShare(decimal monthlySalary)
//        {
//            decimal baseSalary = monthlySalary;
//            if (baseSalary > 10000m) baseSalary = 10000m;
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

//        private int DetermineWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            int dayOfMonth = startDate.Day;
//            if (dayOfMonth <= 7) return 1;
//            else if (dayOfMonth <= 14) return 2;
//            else if (dayOfMonth <= 21) return 3;
//            else return 4;
//        }

//        private bool IsFinalWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            int lastDayOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);
//            DateTime lastDate = new DateTime(endDate.Year, endDate.Month, lastDayOfMonth);
//            return endDate >= lastDate;
//        }

//        // === BUTTON EVENT HANDLERS ===
//        private void BtnSave_Click(object sender, EventArgs e)
//        {
//            if (!isFormLoaded) return;

//            try
//            {
//                decimal violationDeductions = 0;
//                if (!decimal.TryParse(txtViolationDeductions.Text, out violationDeductions))
//                {
//                    MessageBox.Show("Please enter a valid violation deduction amount.", "Invalid Input",
//                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                    return;
//                }

//                string violationRemarks = txtViolationRemarks.Text.Trim();

//                decimal totalDeductions = calculatedSSS + calculatedPhilHealth +
//                                         calculatedPagIbig + calculatedMissingLogPenalty + violationDeductions;
//                decimal netPay = calculatedGrossPay - totalDeductions;

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    if (payrollID.HasValue)
//                    {
//                        // Update existing record
//                        string updateQuery = @"
//                            UPDATE Payroll SET
//                                ViolationDeductions = @ViolationDeductions,
//                                ViolationRemarks = @ViolationRemarks,
//                                TotalDeductions = @TotalDeductions,
//                                NetPay = @NetPay
//                            WHERE PayrollID = @PayrollID";

//                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@ViolationDeductions", violationDeductions);
//                            cmd.Parameters.AddWithValue("@ViolationRemarks", (object)violationRemarks ?? DBNull.Value);
//                            cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
//                            cmd.Parameters.AddWithValue("@NetPay", netPay);
//                            cmd.Parameters.AddWithValue("@PayrollID", payrollID.Value);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }
//                    else
//                    {
//                        // Insert new record
//                        string insertQuery = @"
//                            INSERT INTO Payroll (EmployeeID, PayPeriodStart, PayPeriodEnd, TotalHoursWorked,
//                                               HourlyRate, GrossPay, SSSDeduction, PhilHealthDeduction,
//                                               PagIBIGDeduction, ViolationDeductions, ViolationRemarks,
//                                               TotalDeductions, NetPay, PayrollStatus)
//                            VALUES (@EmployeeID, @PayPeriodStart, @PayPeriodEnd, @TotalHoursWorked,
//                                   @HourlyRate, @GrossPay, @SSSDeduction, @PhilHealthDeduction,
//                                   @PagIBIGDeduction, @ViolationDeductions, @ViolationRemarks,
//                                   @TotalDeductions, @NetPay, @PayrollStatus);
//                            SELECT CAST(SCOPE_IDENTITY() as int);";

//                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
//                        {
//                            decimal hourlyRate = storedDailyRate / 8m;
//                            decimal totalHours = calculatedGrossPay / hourlyRate;

//                            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                            cmd.Parameters.AddWithValue("@PayPeriodStart", startDate);
//                            cmd.Parameters.AddWithValue("@PayPeriodEnd", endDate);
//                            cmd.Parameters.AddWithValue("@TotalHoursWorked", totalHours);
//                            cmd.Parameters.AddWithValue("@HourlyRate", hourlyRate);
//                            cmd.Parameters.AddWithValue("@GrossPay", calculatedGrossPay);
//                            cmd.Parameters.AddWithValue("@SSSDeduction", calculatedSSS);
//                            cmd.Parameters.AddWithValue("@PhilHealthDeduction", calculatedPhilHealth);
//                            cmd.Parameters.AddWithValue("@PagIBIGDeduction", calculatedPagIbig);
//                            cmd.Parameters.AddWithValue("@ViolationDeductions", violationDeductions);
//                            cmd.Parameters.AddWithValue("@ViolationRemarks", (object)violationRemarks ?? DBNull.Value);
//                            cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
//                            cmd.Parameters.AddWithValue("@NetPay", netPay);
//                            cmd.Parameters.AddWithValue("@PayrollStatus", currentStatus);

//                            payrollID = (int)cmd.ExecuteScalar();
//                        }
//                    }
//                }

//                MessageBox.Show("Payroll details saved successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error saving payroll: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnRecompute_Click(object sender, EventArgs e)
//        {
//            if (!isFormLoaded) return;

//            if (currentStatus.ToLower() == "released")
//            {
//                MessageBox.Show("Cannot recompute released payroll.", "Recompute Restricted",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Recompute payroll for this employee?\n\n" +
//                "This will recalculate all values based on current attendance data.",
//                "Confirm Recompute",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                LoadPayrollDetails();
//                MessageBox.Show("Payroll has been recomputed successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }

//        private void BtnPrintPayslip_Click(object sender, EventArgs e)
//        {
//            MessageBox.Show($"Printing payslip for:\n\n" +
//                $"Employee: {lblFullName.Text}\n" +
//                $"Period: {lblPayrollPeriod.Text}\n" +
//                $"Net Pay: {lblNetPay.Text}\n\n" +
//                "Print functionality will be implemented next.",
//                "Print Payslip", MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }

//        private void BtnClose_Click(object sender, EventArgs e)
//        {
//            this.DialogResult = DialogResult.OK;
//            this.Close();
//        }

//        private void PayrollDetailsModal_FormClosing(object sender, FormClosingEventArgs e)
//        {
//            //// Prevent multiple closing events
//            //if (!isFormLoaded) return;

//            //this.DialogResult = DialogResult.OK;
//        }
//    }
//}

//working before refactores that has adjustment deductions
//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class PayrollDetailsModal : Form
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;MultipleActiveResultSets=True;";

//        private int employeeID;
//        private DateTime startDate;
//        private DateTime endDate;
//        private string currentStatus;
//        private int? payrollID; // Track if this is an existing payroll record
//        private bool isFormLoaded = false;

//        public PayrollDetailsModal(int empId, DateTime dateFrom, DateTime dateTo, string status)
//        {
//            InitializeComponent();

//            employeeID = empId;
//            startDate = dateFrom;
//            endDate = dateTo;
//            currentStatus = status;

//            // Check if payroll record exists
//            payrollID = GetExistingPayrollID();

//            LoadPayrollDetails();
//            ConfigureFormBasedOnStatus();
//            isFormLoaded = true;
//        }

//        private int? GetExistingPayrollID()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = @"SELECT PayrollID FROM Payroll 
//                                   WHERE EmployeeID = @EmployeeID 
//                                   AND PayPeriodStart = @StartDate 
//                                   AND PayPeriodEnd = @EndDate";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        cmd.Parameters.AddWithValue("@StartDate", startDate);
//                        cmd.Parameters.AddWithValue("@EndDate", endDate);

//                        object result = cmd.ExecuteScalar();
//                        return result != null ? (int?)Convert.ToInt32(result) : null;
//                    }
//                }
//            }
//            catch
//            {
//                return null;
//            }
//        }

//        private void InitializeComponent()
//        {
//            this.SuspendLayout();

//            // Form properties
//            this.Text = "Payroll Details";
//            this.Size = new Size(580, 750);
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.FormBorderStyle = FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.MinimizeBox = false;
//            this.BackColor = Color.White;
//            this.FormClosing += PayrollDetailsModal_FormClosing;

//            int yPos = 15;
//            int leftMargin = 25;
//            int labelWidth = 160;
//            int valueLeft = leftMargin + labelWidth + 10;

//            // === EMPLOYEE INFORMATION SECTION ===
//            AddSectionHeader("EMPLOYEE INFORMATION", leftMargin, ref yPos);

//            lblEmployeeNoLabel = AddLabel("Employee No:", leftMargin, yPos);
//            lblEmployeeNo = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblFullNameLabel = AddLabel("Full Name:", leftMargin, yPos);
//            lblFullName = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblJobTitleLabel = AddLabel("Job Title:", leftMargin, yPos);
//            lblJobTitle = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblDailyRateLabel = AddLabel("Daily Rate:", leftMargin, yPos);
//            lblDailyRate = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            // === ATTENDANCE SUMMARY SECTION ===
//            AddSectionHeader("ATTENDANCE SUMMARY", leftMargin, ref yPos);

//            lblDaysWorkedLabel = AddLabel("Days Worked:", leftMargin, yPos);
//            lblDaysWorked = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblTotalHoursLabel = AddLabel("Total Hours:", leftMargin, yPos);
//            lblTotalHours = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblNumberOfLateLabel = AddLabel("Number of Late:", leftMargin, yPos);
//            lblNumberOfLate = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblNumberOfUndertimeLabel = AddLabel("Number of Undertime:", leftMargin, yPos);
//            lblNumberOfUndertime = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblMissingTimeLogsCountLabel = AddLabel("Missing Time Logs:", leftMargin, yPos);
//            lblMissingTimeLogsCount = AddValueLabel("", valueLeft, yPos);
//            yPos += 30;

//            // === EARNINGS SECTION ===
//            AddSectionHeader("EARNINGS", leftMargin, ref yPos);

//            lblBasePayLabel = AddLabel("Base Pay:", leftMargin, yPos);
//            lblBasePay = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblGrossPayLabel = AddLabel("Gross Pay:", leftMargin, yPos);
//            lblGrossPay = AddValueLabel("", valueLeft, yPos);
//            lblGrossPay.Font = new Font("Segoe UI", 9, FontStyle.Bold);
//            lblGrossPay.ForeColor = Color.FromArgb(22, 163, 74);
//            yPos += 30;

//            // === DEDUCTIONS BREAKDOWN SECTION ===
//            AddSectionHeader("DEDUCTIONS BREAKDOWN", leftMargin, ref yPos);

//            lblSSSLabel = AddLabel("SSS:", leftMargin, yPos);
//            lblSSS = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblPhilHealthLabel = AddLabel("PhilHealth:", leftMargin, yPos);
//            lblPhilHealth = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblPagIBIGLabel = AddLabel("Pag-IBIG:", leftMargin, yPos);
//            lblPagIBIG = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblMissingTimeLogsPenaltyLabel = AddLabel("Missing Log Penalty:", leftMargin, yPos);
//            lblMissingTimeLogsPenalty = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblViolationDeductionsLabel = AddLabel("Violation Deductions:", leftMargin, yPos);
//            txtViolationDeductions = new TextBox
//            {
//                Location = new Point(valueLeft, yPos - 2),
//                Size = new Size(120, 20),
//                Font = new Font("Segoe UI", 8),
//                Text = "0.00"
//            };
//            this.Controls.Add(txtViolationDeductions);
//            yPos += 22;

//            lblViolationRemarksLabel = AddLabel("Violation Remarks:", leftMargin, yPos);
//            txtViolationRemarks = new TextBox
//            {
//                Location = new Point(valueLeft, yPos - 2),
//                Size = new Size(300, 20),
//                Font = new Font("Segoe UI", 8),
//                MaxLength = 500
//            };
//            this.Controls.Add(txtViolationRemarks);
//            yPos += 22;

//            lblTotalDeductionsLabel = AddLabel("Total Deductions:", leftMargin, yPos);
//            lblTotalDeductions = AddValueLabel("", valueLeft, yPos);
//            lblTotalDeductions.Font = new Font("Segoe UI", 9, FontStyle.Bold);
//            lblTotalDeductions.ForeColor = Color.FromArgb(220, 38, 38);
//            yPos += 30;

//            // === FINAL RESULT SECTION ===
//            AddSectionHeader("NET PAY", leftMargin, ref yPos);

//            lblNetPayLabel = AddLabel("Net Pay:", leftMargin, yPos);
//            lblNetPay = AddValueLabel("", valueLeft, yPos);
//            lblNetPay.Font = new Font("Segoe UI", 12, FontStyle.Bold);
//            lblNetPay.ForeColor = Color.FromArgb(22, 101, 52);
//            yPos += 28;

//            lblPayrollPeriodLabel = AddLabel("Payroll Period:", leftMargin, yPos);
//            lblPayrollPeriod = AddValueLabel("", valueLeft, yPos);
//            yPos += 22;

//            lblPayrollStatusLabel = AddLabel("Payroll Status:", leftMargin, yPos);
//            lblPayrollStatus = AddValueLabel("", valueLeft, yPos);
//            lblPayrollStatus.AutoSize = false;
//            lblPayrollStatus.Size = new Size(100, 22);
//            lblPayrollStatus.TextAlign = ContentAlignment.MiddleCenter;
//            yPos += 35;

//            // === BUTTONS ===
//            int buttonY = yPos;
//            int buttonWidth = 110;
//            int buttonHeight = 32;
//            int buttonSpacing = 8;

//            btnSave = new Button
//            {
//                Text = "Save",
//                Location = new Point(leftMargin, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(34, 197, 94),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 8, FontStyle.Bold),
//                Cursor = Cursors.Hand,
//                Visible = false
//            };
//            btnSave.FlatAppearance.BorderSize = 0;
//            btnSave.Click += BtnSave_Click;
//            this.Controls.Add(btnSave);

//            btnRecompute = new Button
//            {
//                Text = "Recompute",
//                Location = new Point(leftMargin + buttonWidth + buttonSpacing, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(168, 85, 247),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 8, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnRecompute.FlatAppearance.BorderSize = 0;
//            btnRecompute.Click += BtnRecompute_Click;
//            this.Controls.Add(btnRecompute);

//            btnPrintPayslip = new Button
//            {
//                Text = "Print Payslip",
//                Location = new Point(leftMargin + (buttonWidth + buttonSpacing) * 2, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(59, 130, 246),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 8, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnPrintPayslip.FlatAppearance.BorderSize = 0;
//            btnPrintPayslip.Click += BtnPrintPayslip_Click;
//            this.Controls.Add(btnPrintPayslip);

//            btnClose = new Button
//            {
//                Text = "Close",
//                Location = new Point(leftMargin + (buttonWidth + buttonSpacing) * 3, buttonY),
//                Size = new Size(buttonWidth, buttonHeight),
//                BackColor = Color.FromArgb(107, 114, 128),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 8, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnClose.FlatAppearance.BorderSize = 0;
//            btnClose.Click += BtnClose_Click;
//            this.Controls.Add(btnClose);

//            this.ResumeLayout(false);
//        }

//        // === HELPER METHODS FOR UI CREATION ===
//        private Label AddSectionHeader(string text, int x, ref int y)
//        {
//            Label header = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(500, 20),
//                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
//                ForeColor = Color.FromArgb(31, 41, 55),
//                BackColor = Color.FromArgb(243, 244, 246),
//                Padding = new Padding(4, 2, 0, 0)
//            };
//            this.Controls.Add(header);
//            y += 26;
//            return header;
//        }

//        private Label AddLabel(string text, int x, int y)
//        {
//            Label label = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(160, 18),
//                Font = new Font("Segoe UI", 8, FontStyle.Regular),
//                ForeColor = Color.FromArgb(75, 85, 99)
//            };
//            this.Controls.Add(label);
//            return label;
//        }

//        private Label AddValueLabel(string text, int x, int y)
//        {
//            Label label = new Label
//            {
//                Text = text,
//                Location = new Point(x, y),
//                Size = new Size(300, 18),
//                Font = new Font("Segoe UI", 8, FontStyle.Bold),
//                ForeColor = Color.FromArgb(17, 24, 39)
//            };
//            this.Controls.Add(label);
//            return label;
//        }

//        // === CONTROLS ===
//        private Label lblEmployeeNoLabel, lblEmployeeNo;
//        private Label lblFullNameLabel, lblFullName;
//        private Label lblJobTitleLabel, lblJobTitle;
//        private Label lblDailyRateLabel, lblDailyRate;
//        private Label lblDaysWorkedLabel, lblDaysWorked;
//        private Label lblTotalHoursLabel, lblTotalHours;
//        private Label lblNumberOfLateLabel, lblNumberOfLate;
//        private Label lblNumberOfUndertimeLabel, lblNumberOfUndertime;
//        private Label lblMissingTimeLogsCountLabel, lblMissingTimeLogsCount;
//        private Label lblBasePayLabel, lblBasePay;
//        private Label lblGrossPayLabel, lblGrossPay;
//        private Label lblSSSLabel, lblSSS;
//        private Label lblPhilHealthLabel, lblPhilHealth;
//        private Label lblPagIBIGLabel, lblPagIBIG;
//        private Label lblMissingTimeLogsPenaltyLabel, lblMissingTimeLogsPenalty;
//        private Label lblViolationDeductionsLabel;
//        private TextBox txtViolationDeductions;
//        private Label lblViolationRemarksLabel;
//        private TextBox txtViolationRemarks;
//        private Label lblTotalDeductionsLabel, lblTotalDeductions;
//        private Label lblNetPayLabel, lblNetPay;
//        private Label lblPayrollPeriodLabel, lblPayrollPeriod;
//        private Label lblPayrollStatusLabel, lblPayrollStatus;
//        private Button btnSave, btnRecompute, btnPrintPayslip, btnClose;

//        // Store calculation values
//        private decimal calculatedGrossPay;
//        private decimal calculatedSSS;
//        private decimal calculatedPhilHealth;
//        private decimal calculatedPagIbig;
//        private decimal calculatedMissingLogPenalty;
//        private decimal calculatedBasePay;
//        private int calculatedDaysWorked;
//        private decimal storedDailyRate;

//        // === LOAD PAYROLL DETAILS ===
//        private void LoadPayrollDetails()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    // Get employee information
//                    string empQuery = @"
//                        SELECT 
//                            e.EmployeeID,
//                            e.FullName,
//                            jr.JobTitle,
//                            jr.DailyRate
//                        FROM Employees e
//                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                        WHERE e.EmployeeID = @EmployeeID";

//                    string fullName = "";
//                    string jobTitle = "";
//                    decimal dailyRate = 500m;

//                    using (SqlCommand cmd = new SqlCommand(empQuery, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            if (reader.Read())
//                            {
//                                fullName = reader["FullName"].ToString();
//                                jobTitle = reader["JobTitle"] != DBNull.Value ? reader["JobTitle"].ToString() : "N/A";
//                                dailyRate = reader["DailyRate"] != DBNull.Value ? Convert.ToDecimal(reader["DailyRate"]) : 500m;
//                            }
//                        }
//                    }

//                    storedDailyRate = dailyRate;

//                    // Check if payroll record exists in database
//                    if (payrollID.HasValue)
//                    {
//                        LoadExistingPayrollRecord(conn, fullName, jobTitle, dailyRate);
//                    }
//                    else
//                    {
//                        CalculateNewPayroll(conn, fullName, jobTitle, dailyRate);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading payroll details: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void LoadExistingPayrollRecord(SqlConnection conn, string fullName, string jobTitle, decimal dailyRate)
//        {
//            string query = @"SELECT * FROM Payroll WHERE PayrollID = @PayrollID";

//            // Store values first
//            decimal totalHoursWorked = 0;
//            decimal violationDeductions = 0;
//            string violationRemarks = "";
//            decimal totalDeductions = 0;
//            decimal netPay = 0;

//            using (SqlCommand cmd = new SqlCommand(query, conn))
//            {
//                cmd.Parameters.AddWithValue("@PayrollID", payrollID.Value);
//                using (SqlDataReader reader = cmd.ExecuteReader())
//                {
//                    if (reader.Read())
//                    {
//                        totalHoursWorked = Convert.ToDecimal(reader["TotalHoursWorked"]);
//                        calculatedGrossPay = Convert.ToDecimal(reader["GrossPay"]);
//                        calculatedSSS = Convert.ToDecimal(reader["SSSDeduction"]);
//                        calculatedPhilHealth = Convert.ToDecimal(reader["PhilHealthDeduction"]);
//                        calculatedPagIbig = Convert.ToDecimal(reader["PagIBIGDeduction"]);
//                        violationDeductions = Convert.ToDecimal(reader["ViolationDeductions"]);
//                        violationRemarks = reader["ViolationRemarks"]?.ToString() ?? "";
//                        totalDeductions = Convert.ToDecimal(reader["TotalDeductions"]);
//                        netPay = Convert.ToDecimal(reader["NetPay"]);
//                        currentStatus = reader["PayrollStatus"]?.ToString() ?? "Draft";
//                    }
//                } // Reader is now closed
//            }

//            // Now it's safe to call GetAttendanceData
//            GetAttendanceData(conn, out calculatedDaysWorked, out int numberOfLate,
//                            out int numberOfUndertime, out int totalMissingTimeLogs);

//            calculatedMissingLogPenalty = totalMissingTimeLogs * 50m;
//            calculatedBasePay = dailyRate * calculatedDaysWorked;

//            PopulateUI(fullName, jobTitle, dailyRate, calculatedDaysWorked, totalHoursWorked,
//                     numberOfLate, numberOfUndertime, totalMissingTimeLogs,
//                     violationDeductions, violationRemarks, totalDeductions, netPay);
//        }

//        private void CalculateNewPayroll(SqlConnection conn, string fullName, string jobTitle, decimal dailyRate)
//        {
//            // Get attendance summary
//            GetAttendanceData(conn, out int daysWorked, out int numberOfLate,
//                            out int numberOfUndertime, out int totalMissingTimeLogs,
//                            out decimal totalHoursWorked);

//            calculatedDaysWorked = daysWorked;

//            // Calculate base pay (Daily Rate x Days Worked)
//            calculatedBasePay = dailyRate * daysWorked;

//            // Calculate gross pay from hours worked
//            calculatedGrossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

//            // Calculate monthly salary for statutory calculations (26 working days)
//            decimal monthlySalary = dailyRate * 26m;

//            // Determine which week of the month (1-4)
//            int weekNumber = DetermineWeekOfMonth(startDate, endDate);
//            bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

//            // Calculate monthly contributions
//            decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
//            decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//            decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

//            // Divide into weekly with centavo adjustment
//            calculatedSSS = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek);
//            calculatedPhilHealth = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek);
//            calculatedPagIbig = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek);

//            // Calculate missing time log penalty (₱50 per missing log)
//            calculatedMissingLogPenalty = totalMissingTimeLogs * 50m;

//            decimal totalDeductions = calculatedSSS + calculatedPhilHealth + calculatedPagIbig + calculatedMissingLogPenalty;
//            decimal netPay = calculatedGrossPay - totalDeductions;

//            PopulateUI(fullName, jobTitle, dailyRate, daysWorked, totalHoursWorked,
//                     numberOfLate, numberOfUndertime, totalMissingTimeLogs,
//                     0, "", totalDeductions, netPay);
//        }

//        private void GetAttendanceData(SqlConnection conn, out int daysWorked, out int numberOfLate,
//                                      out int numberOfUndertime, out int totalMissingTimeLogs)
//        {
//            decimal totalHours;
//            GetAttendanceData(conn, out daysWorked, out numberOfLate, out numberOfUndertime,
//                            out totalMissingTimeLogs, out totalHours);
//        }

//        private void GetAttendanceData(SqlConnection conn, out int daysWorked, out int numberOfLate,
//                                      out int numberOfUndertime, out int totalMissingTimeLogs,
//                                      out decimal totalHoursWorked)
//        {
//            string attQuery = @"
//                SELECT 
//                    COUNT(DISTINCT AttendanceDate) AS DaysWorked,
//                    SUM(CASE WHEN IsLate = 1 THEN 1 ELSE 0 END) AS NumberOfLate,
//                    SUM(CASE WHEN IsUndertime = 1 THEN 1 ELSE 0 END) AS NumberOfUndertime,
//                    ISNULL(SUM(ISNULL(MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs,
//                    ISNULL(SUM(TotalHoursWorked), 0) AS TotalHoursWorked
//                FROM Attendance
//                WHERE EmployeeID = @EmployeeID
//                AND AttendanceDate BETWEEN @StartDate AND @EndDate";

//            using (SqlCommand cmd = new SqlCommand(attQuery, conn))
//            {
//                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                cmd.Parameters.AddWithValue("@StartDate", startDate);
//                cmd.Parameters.AddWithValue("@EndDate", endDate);

//                using (SqlDataReader reader = cmd.ExecuteReader())
//                {
//                    if (reader.Read())
//                    {
//                        daysWorked = reader["DaysWorked"] != DBNull.Value ? Convert.ToInt32(reader["DaysWorked"]) : 0;
//                        numberOfLate = reader["NumberOfLate"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfLate"]) : 0;
//                        numberOfUndertime = reader["NumberOfUndertime"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfUndertime"]) : 0;
//                        totalMissingTimeLogs = reader["TotalMissingTimeLogs"] != DBNull.Value ? Convert.ToInt32(reader["TotalMissingTimeLogs"]) : 0;
//                        totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value ? Convert.ToDecimal(reader["TotalHoursWorked"]) : 0;
//                    }
//                    else
//                    {
//                        daysWorked = 0;
//                        numberOfLate = 0;
//                        numberOfUndertime = 0;
//                        totalMissingTimeLogs = 0;
//                        totalHoursWorked = 0;
//                    }
//                }
//            }
//        }

//        private void PopulateUI(string fullName, string jobTitle, decimal dailyRate,
//                               int daysWorked, decimal totalHoursWorked,
//                               int numberOfLate, int numberOfUndertime, int totalMissingTimeLogs,
//                               decimal violationDeductions, string violationRemarks,
//                               decimal totalDeductions, decimal netPay)
//        {
//            lblEmployeeNo.Text = employeeID.ToString();
//            lblFullName.Text = fullName;
//            lblJobTitle.Text = jobTitle;
//            lblDailyRate.Text = $"₱{dailyRate:N2}";
//            lblDaysWorked.Text = daysWorked.ToString();
//            lblTotalHours.Text = FormatHours(totalHoursWorked);
//            lblNumberOfLate.Text = numberOfLate.ToString();
//            lblNumberOfUndertime.Text = numberOfUndertime.ToString();
//            lblMissingTimeLogsCount.Text = totalMissingTimeLogs.ToString();

//            // Style missing time logs count
//            lblMissingTimeLogsCount.ForeColor = totalMissingTimeLogs > 0
//                ? Color.FromArgb(220, 38, 38)
//                : Color.FromArgb(22, 163, 74);

//            lblBasePay.Text = $"₱{calculatedBasePay:N2} ({dailyRate:N2} × {daysWorked} days)";
//            lblGrossPay.Text = $"₱{calculatedGrossPay:N2}";
//            lblSSS.Text = $"₱{calculatedSSS:N2}";
//            lblPhilHealth.Text = $"₱{calculatedPhilHealth:N2}";
//            lblPagIBIG.Text = $"₱{calculatedPagIbig:N2}";
//            lblMissingTimeLogsPenalty.Text = $"₱{calculatedMissingLogPenalty:N2}";

//            // Style penalty
//            lblMissingTimeLogsPenalty.ForeColor = calculatedMissingLogPenalty > 0
//                ? Color.FromArgb(220, 38, 38)
//                : Color.FromArgb(107, 114, 128);

//            txtViolationDeductions.Text = violationDeductions.ToString("N2");
//            txtViolationRemarks.Text = violationRemarks;

//            lblTotalDeductions.Text = $"₱{totalDeductions:N2}";
//            lblNetPay.Text = $"₱{netPay:N2}";
//            lblPayrollPeriod.Text = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";
//            lblPayrollStatus.Text = currentStatus;

//            // Style status label
//            switch (currentStatus.ToLower())
//            {
//                case "draft":
//                    lblPayrollStatus.BackColor = Color.FromArgb(255, 243, 205);
//                    lblPayrollStatus.ForeColor = Color.FromArgb(133, 100, 4);
//                    break;
//                case "generated":
//                    lblPayrollStatus.BackColor = Color.FromArgb(219, 234, 254);
//                    lblPayrollStatus.ForeColor = Color.FromArgb(30, 64, 175);
//                    break;
//                case "released":
//                    lblPayrollStatus.BackColor = Color.FromArgb(220, 252, 231);
//                    lblPayrollStatus.ForeColor = Color.FromArgb(22, 101, 52);
//                    break;
//            }
//        }

//        private string FormatHours(decimal hours)
//        {
//            int wholeHours = (int)hours;
//            int minutes = (int)((hours - wholeHours) * 60);
//            return $"{wholeHours}h {minutes}m";
//        }

//        // === CONFIGURE FORM BASED ON STATUS ===
//        private void ConfigureFormBasedOnStatus()
//        {
//            if (currentStatus.ToLower() == "released")
//            {
//                // Released: Everything is locked
//                txtViolationDeductions.ReadOnly = true;
//                txtViolationRemarks.ReadOnly = true;
//                btnSave.Visible = false;
//                btnRecompute.Enabled = false;
//                btnRecompute.BackColor = Color.Gray;
//            }
//            else if (currentStatus.ToLower() == "generated")
//            {
//                // Generated: Can only edit violations
//                txtViolationDeductions.ReadOnly = false;
//                txtViolationRemarks.ReadOnly = false;
//                btnSave.Visible = true;
//                btnRecompute.Enabled = false;
//                btnRecompute.BackColor = Color.Gray;
//            }
//            else if (currentStatus.ToLower() == "draft")
//            {
//                // Draft: Everything editable
//                txtViolationDeductions.ReadOnly = false;
//                txtViolationRemarks.ReadOnly = false;
//                btnSave.Visible = true;
//                btnRecompute.Enabled = true;
//            }

//            // Add text changed event for auto-calculation
//            txtViolationDeductions.TextChanged += TxtViolationDeductions_TextChanged;
//        }

//        private void TxtViolationDeductions_TextChanged(object sender, EventArgs e)
//        {
//            RecalculateTotals();
//        }

//        private void RecalculateTotals()
//        {
//            decimal violationDeductions = 0;
//            if (decimal.TryParse(txtViolationDeductions.Text, out violationDeductions))
//            {
//                decimal totalDeductions = calculatedSSS + calculatedPhilHealth +
//                                         calculatedPagIbig + calculatedMissingLogPenalty + violationDeductions;
//                decimal netPay = calculatedGrossPay - totalDeductions;

//                lblTotalDeductions.Text = $"₱{totalDeductions:N2}";
//                lblNetPay.Text = $"₱{netPay:N2}";
//            }
//        }

//        // === CALCULATION METHODS ===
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

//            return Math.Round(wholeHoursPay + minutePay, 2);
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
//            if (baseSalary < 10000m) baseSalary = 10000m;
//            else if (baseSalary > 100000m) baseSalary = 100000m;
//            return Math.Round(baseSalary * 0.025m, 2);
//        }

//        private decimal CalculateMonthlyPagIbigEmployeeShare(decimal monthlySalary)
//        {
//            decimal baseSalary = monthlySalary;
//            if (baseSalary > 10000m) baseSalary = 10000m;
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

//        private int DetermineWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            int dayOfMonth = startDate.Day;
//            if (dayOfMonth <= 7) return 1;
//            else if (dayOfMonth <= 14) return 2;
//            else if (dayOfMonth <= 21) return 3;
//            else return 4;
//        }

//        private bool IsFinalWeekOfMonth(DateTime startDate, DateTime endDate)
//        {
//            int lastDayOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);
//            DateTime lastDate = new DateTime(endDate.Year, endDate.Month, lastDayOfMonth);
//            return endDate >= lastDate;
//        }

//        // === BUTTON EVENT HANDLERS ===
//        private void BtnSave_Click(object sender, EventArgs e)
//        {
//            if (!isFormLoaded) return;

//            try
//            {
//                decimal violationDeductions = 0;
//                if (!decimal.TryParse(txtViolationDeductions.Text, out violationDeductions))
//                {
//                    MessageBox.Show("Please enter a valid violation deduction amount.", "Invalid Input",
//                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                    return;
//                }

//                string violationRemarks = txtViolationRemarks.Text.Trim();

//                decimal totalDeductions = calculatedSSS + calculatedPhilHealth +
//                                         calculatedPagIbig + calculatedMissingLogPenalty + violationDeductions;
//                decimal netPay = calculatedGrossPay - totalDeductions;

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    if (payrollID.HasValue)
//                    {
//                        // Update existing record
//                        string updateQuery = @"
//                            UPDATE Payroll SET
//                                ViolationDeductions = @ViolationDeductions,
//                                ViolationRemarks = @ViolationRemarks,
//                                TotalDeductions = @TotalDeductions,
//                                NetPay = @NetPay
//                            WHERE PayrollID = @PayrollID";

//                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@ViolationDeductions", violationDeductions);
//                            cmd.Parameters.AddWithValue("@ViolationRemarks", (object)violationRemarks ?? DBNull.Value);
//                            cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
//                            cmd.Parameters.AddWithValue("@NetPay", netPay);
//                            cmd.Parameters.AddWithValue("@PayrollID", payrollID.Value);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }
//                    else
//                    {
//                        // Insert new record
//                        string insertQuery = @"
//                            INSERT INTO Payroll (EmployeeID, PayPeriodStart, PayPeriodEnd, TotalHoursWorked,
//                                               HourlyRate, GrossPay, SSSDeduction, PhilHealthDeduction,
//                                               PagIBIGDeduction, ViolationDeductions, ViolationRemarks,
//                                               TotalDeductions, NetPay, PayrollStatus)
//                            VALUES (@EmployeeID, @PayPeriodStart, @PayPeriodEnd, @TotalHoursWorked,
//                                   @HourlyRate, @GrossPay, @SSSDeduction, @PhilHealthDeduction,
//                                   @PagIBIGDeduction, @ViolationDeductions, @ViolationRemarks,
//                                   @TotalDeductions, @NetPay, @PayrollStatus);
//                            SELECT CAST(SCOPE_IDENTITY() as int);";

//                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
//                        {
//                            decimal hourlyRate = storedDailyRate / 8m;
//                            decimal totalHours = calculatedGrossPay / hourlyRate;

//                            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                            cmd.Parameters.AddWithValue("@PayPeriodStart", startDate);
//                            cmd.Parameters.AddWithValue("@PayPeriodEnd", endDate);
//                            cmd.Parameters.AddWithValue("@TotalHoursWorked", totalHours);
//                            cmd.Parameters.AddWithValue("@HourlyRate", hourlyRate);
//                            cmd.Parameters.AddWithValue("@GrossPay", calculatedGrossPay);
//                            cmd.Parameters.AddWithValue("@SSSDeduction", calculatedSSS);
//                            cmd.Parameters.AddWithValue("@PhilHealthDeduction", calculatedPhilHealth);
//                            cmd.Parameters.AddWithValue("@PagIBIGDeduction", calculatedPagIbig);
//                            cmd.Parameters.AddWithValue("@ViolationDeductions", violationDeductions);
//                            cmd.Parameters.AddWithValue("@ViolationRemarks", (object)violationRemarks ?? DBNull.Value);
//                            cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
//                            cmd.Parameters.AddWithValue("@NetPay", netPay);
//                            cmd.Parameters.AddWithValue("@PayrollStatus", currentStatus);

//                            payrollID = (int)cmd.ExecuteScalar();
//                        }
//                    }
//                }

//                MessageBox.Show("Payroll details saved successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error saving payroll: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnRecompute_Click(object sender, EventArgs e)
//        {
//            if (!isFormLoaded) return;

//            if (currentStatus.ToLower() == "released")
//            {
//                MessageBox.Show("Cannot recompute released payroll.", "Recompute Restricted",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult result = MessageBox.Show(
//                "Recompute payroll for this employee?\n\n" +
//                "This will recalculate all values based on current attendance data.",
//                "Confirm Recompute",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                LoadPayrollDetails();
//                MessageBox.Show("Payroll has been recomputed successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }

//        private void BtnPrintPayslip_Click(object sender, EventArgs e)
//        {
//            MessageBox.Show($"Printing payslip for:\n\n" +
//                $"Employee: {lblFullName.Text}\n" +
//                $"Period: {lblPayrollPeriod.Text}\n" +
//                $"Net Pay: {lblNetPay.Text}\n\n" +
//                "Print functionality will be implemented next.",
//                "Print Payslip", MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }

//        private void BtnClose_Click(object sender, EventArgs e)
//        {
//            this.DialogResult = DialogResult.OK;
//            this.Close();
//        }

//        private void PayrollDetailsModal_FormClosing(object sender, FormClosingEventArgs e)
//        {
//            //// Prevent multiple closing events
//            //if (!isFormLoaded) return;

//            //this.DialogResult = DialogResult.OK;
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
    public partial class PayrollDetailsModal : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
      Integrated Security=True;MultipleActiveResultSets=True;";

        private int employeeID;
        private DateTime startDate;
        private DateTime endDate;
        private string currentStatus;
        private int? payrollID;
        private bool isFormLoaded = false;

        public PayrollDetailsModal(int empId, DateTime dateFrom, DateTime dateTo, string status)
        {
            InitializeComponent();

            employeeID = empId;
            startDate = dateFrom;
            endDate = dateTo;
            currentStatus = status;

            payrollID = GetExistingPayrollID();

            LoadPayrollDetails();
            ConfigureFormBasedOnStatus();
            isFormLoaded = true;
        }

        private int? GetExistingPayrollID()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT PayrollID FROM Payroll 
                                   WHERE EmployeeID = @EmployeeID 
                                   AND PayPeriodStart = @StartDate 
                                   AND PayPeriodEnd = @EndDate";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate);

                        object result = cmd.ExecuteScalar();
                        return result != null ? (int?)Convert.ToInt32(result) : null;
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.Text = "Payroll Details";
            this.Size = new Size(580, 750);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            int yPos = 15;
            int leftMargin = 25;
            int labelWidth = 160;
            int valueLeft = leftMargin + labelWidth + 10;

            // === EMPLOYEE INFORMATION SECTION ===
            AddSectionHeader("EMPLOYEE INFORMATION", leftMargin, ref yPos);

            lblEmployeeNoLabel = AddLabel("Employee No:", leftMargin, yPos);
            lblEmployeeNo = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblFullNameLabel = AddLabel("Full Name:", leftMargin, yPos);
            lblFullName = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblJobTitleLabel = AddLabel("Job Title:", leftMargin, yPos);
            lblJobTitle = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblDailyRateLabel = AddLabel("Daily Rate:", leftMargin, yPos);
            lblDailyRate = AddValueLabel("", valueLeft, yPos);
            yPos += 30;

            // === ATTENDANCE SUMMARY SECTION ===
            AddSectionHeader("ATTENDANCE SUMMARY", leftMargin, ref yPos);

            lblDaysWorkedLabel = AddLabel("Days Worked:", leftMargin, yPos);
            lblDaysWorked = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblTotalHoursLabel = AddLabel("Total Hours:", leftMargin, yPos);
            lblTotalHours = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblNumberOfLateLabel = AddLabel("Number of Late:", leftMargin, yPos);
            lblNumberOfLate = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblNumberOfUndertimeLabel = AddLabel("Number of Undertime:", leftMargin, yPos);
            lblNumberOfUndertime = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblMissingTimeLogsCountLabel = AddLabel("Missing Time Logs:", leftMargin, yPos);
            lblMissingTimeLogsCount = AddValueLabel("", valueLeft, yPos);
            yPos += 30;

            // === EARNINGS SECTION ===
            AddSectionHeader("EARNINGS", leftMargin, ref yPos);

            lblBasePayLabel = AddLabel("Base Pay:", leftMargin, yPos);
            lblBasePay = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblGrossPayLabel = AddLabel("Gross Pay:", leftMargin, yPos);
            lblGrossPay = AddValueLabel("", valueLeft, yPos);
            lblGrossPay.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblGrossPay.ForeColor = Color.FromArgb(22, 163, 74);
            yPos += 30;

            // === DEDUCTIONS BREAKDOWN SECTION ===
            AddSectionHeader("DEDUCTIONS BREAKDOWN", leftMargin, ref yPos);

            lblSSSLabel = AddLabel("SSS:", leftMargin, yPos);
            lblSSS = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblPhilHealthLabel = AddLabel("PhilHealth:", leftMargin, yPos);
            lblPhilHealth = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblPagIBIGLabel = AddLabel("Pag-IBIG:", leftMargin, yPos);
            lblPagIBIG = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblMissingTimeLogsPenaltyLabel = AddLabel("Missing Log Penalty:", leftMargin, yPos);
            lblMissingTimeLogsPenalty = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblAdjustmentDeductionsLabel = AddLabel("Adjustment Deductions:", leftMargin, yPos);
            txtAdjustmentDeductions = new TextBox
            {
                Location = new Point(valueLeft, yPos - 2),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 8),
                Text = "0.00"
            };
            this.Controls.Add(txtAdjustmentDeductions);
            yPos += 22;

            lblAdjustmentRemarksLabel = AddLabel("Adjustment Remarks:", leftMargin, yPos);
            txtAdjustmentRemarks = new TextBox
            {
                Location = new Point(valueLeft, yPos - 2),
                Size = new Size(300, 20),
                Font = new Font("Segoe UI", 8),
                MaxLength = 500
            };
            this.Controls.Add(txtAdjustmentRemarks);
            yPos += 22;

            lblTotalDeductionsLabel = AddLabel("Total Deductions:", leftMargin, yPos);
            lblTotalDeductions = AddValueLabel("", valueLeft, yPos);
            lblTotalDeductions.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTotalDeductions.ForeColor = Color.FromArgb(220, 38, 38);
            yPos += 30;

            // === FINAL RESULT SECTION ===
            AddSectionHeader("NET PAY", leftMargin, ref yPos);

            lblNetPayLabel = AddLabel("Net Pay:", leftMargin, yPos);
            lblNetPay = AddValueLabel("", valueLeft, yPos);
            lblNetPay.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblNetPay.ForeColor = Color.FromArgb(22, 101, 52);
            yPos += 28;

            lblPayrollPeriodLabel = AddLabel("Payroll Period:", leftMargin, yPos);
            lblPayrollPeriod = AddValueLabel("", valueLeft, yPos);
            yPos += 22;

            lblPayrollStatusLabel = AddLabel("Payroll Status:", leftMargin, yPos);
            lblPayrollStatus = AddValueLabel("", valueLeft, yPos);
            lblPayrollStatus.AutoSize = false;
            lblPayrollStatus.Size = new Size(100, 22);
            lblPayrollStatus.TextAlign = ContentAlignment.MiddleCenter;
            yPos += 35;

            // === BUTTONS ===
            int buttonY = yPos;
            int buttonWidth = 110;
            int buttonHeight = 32;
            int buttonSpacing = 8;

            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(leftMargin, buttonY),
                Size = new Size(buttonWidth, buttonHeight),
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnRecompute = new Button
            {
                Text = "Recompute",
                Location = new Point(leftMargin + buttonWidth + buttonSpacing, buttonY),
                Size = new Size(buttonWidth, buttonHeight),
                BackColor = Color.FromArgb(168, 85, 247),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRecompute.FlatAppearance.BorderSize = 0;
            btnRecompute.Click += BtnRecompute_Click;
            this.Controls.Add(btnRecompute);

            btnPrintPayslip = new Button
            {
                Text = "Print Payslip",
                Location = new Point(leftMargin + (buttonWidth + buttonSpacing) * 2, buttonY),
                Size = new Size(buttonWidth, buttonHeight),
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPrintPayslip.FlatAppearance.BorderSize = 0;
            btnPrintPayslip.Click += BtnPrintPayslip_Click;
            this.Controls.Add(btnPrintPayslip);

            btnClose = new Button
            {
                Text = "Close",
                Location = new Point(leftMargin + (buttonWidth + buttonSpacing) * 3, buttonY),
                Size = new Size(buttonWidth, buttonHeight),
                BackColor = Color.FromArgb(107, 114, 128),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += BtnClose_Click;
            this.Controls.Add(btnClose);

            this.ResumeLayout(false);
        }

        // === HELPER METHODS FOR UI CREATION ===
        private Label AddSectionHeader(string text, int x, ref int y)
        {
            Label header = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(500, 20),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 41, 55),
                BackColor = Color.FromArgb(243, 244, 246),
                Padding = new Padding(4, 2, 0, 0)
            };
            this.Controls.Add(header);
            y += 26;
            return header;
        }

        private Label AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(160, 18),
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                ForeColor = Color.FromArgb(75, 85, 99)
            };
            this.Controls.Add(label);
            return label;
        }

        private Label AddValueLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(300, 18),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39)
            };
            this.Controls.Add(label);
            return label;
        }

        // === CONTROLS ===
        private Label lblEmployeeNoLabel, lblEmployeeNo;
        private Label lblFullNameLabel, lblFullName;
        private Label lblJobTitleLabel, lblJobTitle;
        private Label lblDailyRateLabel, lblDailyRate;
        private Label lblDaysWorkedLabel, lblDaysWorked;
        private Label lblTotalHoursLabel, lblTotalHours;
        private Label lblNumberOfLateLabel, lblNumberOfLate;
        private Label lblNumberOfUndertimeLabel, lblNumberOfUndertime;
        private Label lblMissingTimeLogsCountLabel, lblMissingTimeLogsCount;
        private Label lblBasePayLabel, lblBasePay;
        private Label lblGrossPayLabel, lblGrossPay;
        private Label lblSSSLabel, lblSSS;
        private Label lblPhilHealthLabel, lblPhilHealth;
        private Label lblPagIBIGLabel, lblPagIBIG;
        private Label lblMissingTimeLogsPenaltyLabel, lblMissingTimeLogsPenalty;
        private Label lblAdjustmentDeductionsLabel;
        private TextBox txtAdjustmentDeductions;
        private Label lblAdjustmentRemarksLabel;
        private TextBox txtAdjustmentRemarks;
        private Label lblTotalDeductionsLabel, lblTotalDeductions;
        private Label lblNetPayLabel, lblNetPay;
        private Label lblPayrollPeriodLabel, lblPayrollPeriod;
        private Label lblPayrollStatusLabel, lblPayrollStatus;
        private Button btnSave, btnRecompute, btnPrintPayslip, btnClose;

        // Store calculation values
        private decimal calculatedGrossPay;
        private decimal calculatedSSS;
        private decimal calculatedPhilHealth;
        private decimal calculatedPagIbig;
        private decimal calculatedMissingLogPenalty;
        private decimal calculatedBasePay;
        private int calculatedDaysWorked;
        private decimal storedDailyRate;

        // === LOAD PAYROLL DETAILS ===
        private void LoadPayrollDetails()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get employee information
                    string empQuery = @"
                        SELECT 
                            e.EmployeeID,
                            e.FullName,
                            jr.JobTitle,
                            jr.DailyRate
                        FROM Employees e
                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
                        WHERE e.EmployeeID = @EmployeeID";

                    string fullName = "";
                    string jobTitle = "";
                    decimal dailyRate = 500m;

                    using (SqlCommand cmd = new SqlCommand(empQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                fullName = reader["FullName"].ToString();
                                jobTitle = reader["JobTitle"] != DBNull.Value ? reader["JobTitle"].ToString() : "N/A";
                                dailyRate = reader["DailyRate"] != DBNull.Value ? Convert.ToDecimal(reader["DailyRate"]) : 500m;
                            }
                        }
                    }

                    storedDailyRate = dailyRate;

                    // Check if payroll record exists in database
                    if (payrollID.HasValue)
                    {
                        LoadExistingPayrollRecord(conn, fullName, jobTitle, dailyRate);
                    }
                    else
                    {
                        CalculateNewPayroll(conn, fullName, jobTitle, dailyRate);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading payroll details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadExistingPayrollRecord(SqlConnection conn, string fullName, string jobTitle, decimal dailyRate)
        {
            string query = @"SELECT * FROM Payroll WHERE PayrollID = @PayrollID";

            decimal totalHoursWorked = 0;
            decimal adjustmentDeductions = 0;
            string adjustmentRemarks = "";
            decimal totalDeductions = 0;
            decimal netPay = 0;

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@PayrollID", payrollID.Value);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        totalHoursWorked = Convert.ToDecimal(reader["TotalHoursWorked"]);
                        calculatedGrossPay = Convert.ToDecimal(reader["GrossPay"]);
                        calculatedSSS = Convert.ToDecimal(reader["SSSDeduction"]);
                        calculatedPhilHealth = Convert.ToDecimal(reader["PhilHealthDeduction"]);
                        calculatedPagIbig = Convert.ToDecimal(reader["PagIBIGDeduction"]);
                        adjustmentDeductions = Convert.ToDecimal(reader["AdjustmentDeductions"]);
                        adjustmentRemarks = reader["AdjustmentRemarks"]?.ToString() ?? "";
                        totalDeductions = Convert.ToDecimal(reader["TotalDeductions"]);
                        netPay = Convert.ToDecimal(reader["NetPay"]);
                        currentStatus = reader["PayrollStatus"]?.ToString() ?? "Draft";
                    }
                }
            }

            GetAttendanceData(conn, out calculatedDaysWorked, out int numberOfLate,
                            out int numberOfUndertime, out int totalMissingTimeLogs);

            calculatedMissingLogPenalty = totalMissingTimeLogs * 50m;
            calculatedBasePay = dailyRate * calculatedDaysWorked;

            PopulateUI(fullName, jobTitle, dailyRate, calculatedDaysWorked, totalHoursWorked,
                     numberOfLate, numberOfUndertime, totalMissingTimeLogs,
                     adjustmentDeductions, adjustmentRemarks, totalDeductions, netPay);
        }

        private void CalculateNewPayroll(SqlConnection conn, string fullName, string jobTitle, decimal dailyRate)
        {
            GetAttendanceData(conn, out int daysWorked, out int numberOfLate,
                            out int numberOfUndertime, out int totalMissingTimeLogs,
                            out decimal totalHoursWorked);

            calculatedDaysWorked = daysWorked;
            calculatedBasePay = dailyRate * daysWorked;
            calculatedGrossPay = CalculateGrossPay(totalHoursWorked, dailyRate);

            decimal monthlySalary = dailyRate * 26m;
            int weekNumber = DetermineWeekOfMonth(startDate, endDate);
            bool isFinalWeek = IsFinalWeekOfMonth(startDate, endDate);

            decimal monthlySss = CalculateMonthlySSSEmployeeShare(monthlySalary);
            decimal monthlyPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
            decimal monthlyPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

            calculatedSSS = DivideIntoWeeks(monthlySss, weekNumber, isFinalWeek);
            calculatedPhilHealth = DivideIntoWeeks(monthlyPhilHealth, weekNumber, isFinalWeek);
            calculatedPagIbig = DivideIntoWeeks(monthlyPagIbig, weekNumber, isFinalWeek);
            calculatedMissingLogPenalty = totalMissingTimeLogs * 50m;

            decimal totalDeductions = calculatedSSS + calculatedPhilHealth + calculatedPagIbig + calculatedMissingLogPenalty;
            decimal netPay = calculatedGrossPay - totalDeductions;

            PopulateUI(fullName, jobTitle, dailyRate, daysWorked, totalHoursWorked,
                     numberOfLate, numberOfUndertime, totalMissingTimeLogs,
                     0, "", totalDeductions, netPay);
        }

        private void GetAttendanceData(SqlConnection conn, out int daysWorked, out int numberOfLate,
                                      out int numberOfUndertime, out int totalMissingTimeLogs)
        {
            decimal totalHours;
            GetAttendanceData(conn, out daysWorked, out numberOfLate, out numberOfUndertime,
                            out totalMissingTimeLogs, out totalHours);
        }

        private void GetAttendanceData(SqlConnection conn, out int daysWorked, out int numberOfLate,
                                      out int numberOfUndertime, out int totalMissingTimeLogs,
                                      out decimal totalHoursWorked)
        {
            string attQuery = @"
                SELECT 
                    COUNT(DISTINCT AttendanceDate) AS DaysWorked,
                    SUM(CASE WHEN IsLate = 1 THEN 1 ELSE 0 END) AS NumberOfLate,
                    SUM(CASE WHEN IsUndertime = 1 THEN 1 ELSE 0 END) AS NumberOfUndertime,
                    ISNULL(SUM(ISNULL(MissingTimeLogs, 0)), 0) AS TotalMissingTimeLogs,
                    ISNULL(SUM(TotalHoursWorked), 0) AS TotalHoursWorked
                FROM Attendance
                WHERE EmployeeID = @EmployeeID
                AND AttendanceDate BETWEEN @StartDate AND @EndDate";

            using (SqlCommand cmd = new SqlCommand(attQuery, conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        daysWorked = reader["DaysWorked"] != DBNull.Value ? Convert.ToInt32(reader["DaysWorked"]) : 0;
                        numberOfLate = reader["NumberOfLate"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfLate"]) : 0;
                        numberOfUndertime = reader["NumberOfUndertime"] != DBNull.Value ? Convert.ToInt32(reader["NumberOfUndertime"]) : 0;
                        totalMissingTimeLogs = reader["TotalMissingTimeLogs"] != DBNull.Value ? Convert.ToInt32(reader["TotalMissingTimeLogs"]) : 0;
                        totalHoursWorked = reader["TotalHoursWorked"] != DBNull.Value ? Convert.ToDecimal(reader["TotalHoursWorked"]) : 0;
                    }
                    else
                    {
                        daysWorked = 0;
                        numberOfLate = 0;
                        numberOfUndertime = 0;
                        totalMissingTimeLogs = 0;
                        totalHoursWorked = 0;
                    }
                }
            }
        }

        private void PopulateUI(string fullName, string jobTitle, decimal dailyRate,
                               int daysWorked, decimal totalHoursWorked,
                               int numberOfLate, int numberOfUndertime, int totalMissingTimeLogs,
                               decimal adjustmentDeductions, string adjustmentRemarks,
                               decimal totalDeductions, decimal netPay)
        {
            lblEmployeeNo.Text = employeeID.ToString();
            lblFullName.Text = fullName;
            lblJobTitle.Text = jobTitle;
            lblDailyRate.Text = $"₱{dailyRate:N2}";
            lblDaysWorked.Text = daysWorked.ToString();
            lblTotalHours.Text = FormatHours(totalHoursWorked);
            lblNumberOfLate.Text = numberOfLate.ToString();
            lblNumberOfUndertime.Text = numberOfUndertime.ToString();
            lblMissingTimeLogsCount.Text = totalMissingTimeLogs.ToString();

            lblMissingTimeLogsCount.ForeColor = totalMissingTimeLogs > 0
                ? Color.FromArgb(220, 38, 38)
                : Color.FromArgb(22, 163, 74);

            lblBasePay.Text = $"₱{calculatedBasePay:N2} ({dailyRate:N2} × {daysWorked} days)";
            lblGrossPay.Text = $"₱{calculatedGrossPay:N2}";
            lblSSS.Text = $"₱{calculatedSSS:N2}";
            lblPhilHealth.Text = $"₱{calculatedPhilHealth:N2}";
            lblPagIBIG.Text = $"₱{calculatedPagIbig:N2}";
            lblMissingTimeLogsPenalty.Text = $"₱{calculatedMissingLogPenalty:N2}";

            lblMissingTimeLogsPenalty.ForeColor = calculatedMissingLogPenalty > 0
                ? Color.FromArgb(220, 38, 38)
                : Color.FromArgb(107, 114, 128);

            txtAdjustmentDeductions.Text = adjustmentDeductions.ToString("N2");
            txtAdjustmentRemarks.Text = adjustmentRemarks;

            lblTotalDeductions.Text = $"₱{totalDeductions:N2}";
            lblNetPay.Text = $"₱{netPay:N2}";
            lblPayrollPeriod.Text = $"{startDate:MMM dd} - {endDate:MMM dd, yyyy}";
            lblPayrollStatus.Text = currentStatus;

            switch (currentStatus.ToLower())
            {
                case "draft":
                    lblPayrollStatus.BackColor = Color.FromArgb(255, 243, 205);
                    lblPayrollStatus.ForeColor = Color.FromArgb(133, 100, 4);
                    break;
                case "generated":
                    lblPayrollStatus.BackColor = Color.FromArgb(219, 234, 254);
                    lblPayrollStatus.ForeColor = Color.FromArgb(30, 64, 175);
                    break;
                case "released":
                    lblPayrollStatus.BackColor = Color.FromArgb(220, 252, 231);
                    lblPayrollStatus.ForeColor = Color.FromArgb(22, 101, 52);
                    break;
            }
        }

        private string FormatHours(decimal hours)
        {
            int wholeHours = (int)hours;
            int minutes = (int)((hours - wholeHours) * 60);
            return $"{wholeHours}h {minutes}m";
        }

        // === CONFIGURE FORM BASED ON STATUS ===
        private void ConfigureFormBasedOnStatus()
        {
            if (currentStatus.ToLower() == "released")
            {
                txtAdjustmentDeductions.ReadOnly = true;
                txtAdjustmentRemarks.ReadOnly = true;
                btnSave.Visible = false;
                btnRecompute.Enabled = false;
                btnRecompute.BackColor = Color.Gray;
            }
            else if (currentStatus.ToLower() == "generated")
            {
                txtAdjustmentDeductions.ReadOnly = false;
                txtAdjustmentRemarks.ReadOnly = false;
                btnSave.Visible = true;
                btnRecompute.Enabled = false;
                btnRecompute.BackColor = Color.Gray;
            }
            else if (currentStatus.ToLower() == "draft")
            {
                txtAdjustmentDeductions.ReadOnly = false;
                txtAdjustmentRemarks.ReadOnly = false;
                btnSave.Visible = true;
                btnRecompute.Enabled = true;
            }

            txtAdjustmentDeductions.TextChanged += TxtAdjustmentDeductions_TextChanged;
        }

        private void TxtAdjustmentDeductions_TextChanged(object sender, EventArgs e)
        {
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            decimal adjustmentDeductions = 0;
            if (decimal.TryParse(txtAdjustmentDeductions.Text, out adjustmentDeductions))
            {
                decimal totalDeductions = calculatedSSS + calculatedPhilHealth +
                                         calculatedPagIbig + calculatedMissingLogPenalty + adjustmentDeductions;
                decimal netPay = calculatedGrossPay - totalDeductions;

                lblTotalDeductions.Text = $"₱{totalDeductions:N2}";
                lblNetPay.Text = $"₱{netPay:N2}";
            }
        }

        // === CALCULATION METHODS ===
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

            return Math.Round(wholeHoursPay + minutePay, 2);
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
            if (baseSalary < 10000m) baseSalary = 10000m;
            else if (baseSalary > 100000m) baseSalary = 100000m;
            return Math.Round(baseSalary * 0.025m, 2);
        }

        private decimal CalculateMonthlyPagIbigEmployeeShare(decimal monthlySalary)
        {
            decimal baseSalary = monthlySalary;
            if (baseSalary > 10000m) baseSalary = 10000m;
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

        private int DetermineWeekOfMonth(DateTime startDate, DateTime endDate)
        {
            int dayOfMonth = startDate.Day;
            if (dayOfMonth <= 7) return 1;
            else if (dayOfMonth <= 14) return 2;
            else if (dayOfMonth <= 21) return 3;
            else return 4;
        }

        private bool IsFinalWeekOfMonth(DateTime startDate, DateTime endDate)
        {
            int lastDayOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);
            DateTime lastDate = new DateTime(endDate.Year, endDate.Month, lastDayOfMonth);
            return endDate >= lastDate;
        }

        // === BUTTON EVENT HANDLERS ===
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;

            try
            {
                decimal adjustmentDeductions = 0;
                if (!decimal.TryParse(txtAdjustmentDeductions.Text, out adjustmentDeductions))
                {
                    MessageBox.Show("Please enter a valid adjustment deduction amount.", "Invalid Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string adjustmentRemarks = txtAdjustmentRemarks.Text.Trim();

                decimal totalDeductions = calculatedSSS + calculatedPhilHealth +
                                         calculatedPagIbig + calculatedMissingLogPenalty + adjustmentDeductions;
                decimal netPay = calculatedGrossPay - totalDeductions;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    if (payrollID.HasValue)
                    {
                        // Update existing record
                        string updateQuery = @"
                            UPDATE Payroll SET
                                AdjustmentDeductions = @AdjustmentDeductions,
                                AdjustmentRemarks = @AdjustmentRemarks,
                                TotalDeductions = @TotalDeductions,
                                NetPay = @NetPay
                            WHERE PayrollID = @PayrollID";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@AdjustmentDeductions", adjustmentDeductions);
                            cmd.Parameters.AddWithValue("@AdjustmentRemarks", (object)adjustmentRemarks ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
                            cmd.Parameters.AddWithValue("@NetPay", netPay);
                            cmd.Parameters.AddWithValue("@PayrollID", payrollID.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Insert new record with current status
                        string insertQuery = @"
                            INSERT INTO Payroll (EmployeeID, PayPeriodStart, PayPeriodEnd, TotalHoursWorked,
                                               HourlyRate, GrossPay, SSSDeduction, PhilHealthDeduction,
                                               PagIBIGDeduction, AdjustmentDeductions, AdjustmentRemarks,
                                               TotalDeductions, NetPay, PayrollStatus, GeneratedDate)
                            VALUES (@EmployeeID, @PayPeriodStart, @PayPeriodEnd, @TotalHoursWorked,
                                   @HourlyRate, @GrossPay, @SSSDeduction, @PhilHealthDeduction,
                                   @PagIBIGDeduction, @AdjustmentDeductions, @AdjustmentRemarks,
                                   @TotalDeductions, @NetPay, @PayrollStatus, @GeneratedDate);
                            SELECT CAST(SCOPE_IDENTITY() as int);";

                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                        {
                            decimal hourlyRate = storedDailyRate / 8m;
                            decimal totalHours = calculatedGrossPay / hourlyRate;

                            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                            cmd.Parameters.AddWithValue("@PayPeriodStart", startDate);
                            cmd.Parameters.AddWithValue("@PayPeriodEnd", endDate);
                            cmd.Parameters.AddWithValue("@TotalHoursWorked", totalHours);
                            cmd.Parameters.AddWithValue("@HourlyRate", hourlyRate);
                            cmd.Parameters.AddWithValue("@GrossPay", calculatedGrossPay);
                            cmd.Parameters.AddWithValue("@SSSDeduction", calculatedSSS);
                            cmd.Parameters.AddWithValue("@PhilHealthDeduction", calculatedPhilHealth);
                            cmd.Parameters.AddWithValue("@PagIBIGDeduction", calculatedPagIbig);
                            cmd.Parameters.AddWithValue("@AdjustmentDeductions", adjustmentDeductions);
                            cmd.Parameters.AddWithValue("@AdjustmentRemarks", (object)adjustmentRemarks ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@TotalDeductions", totalDeductions);
                            cmd.Parameters.AddWithValue("@NetPay", netPay);
                            cmd.Parameters.AddWithValue("@PayrollStatus", currentStatus);
                            cmd.Parameters.AddWithValue("@GeneratedDate", DateTime.Now);

                            payrollID = (int)cmd.ExecuteScalar();
                        }
                    }
                }

                MessageBox.Show("Payroll details saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Set DialogResult to OK so parent form knows to refresh
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving payroll: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRecompute_Click(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;

            if (currentStatus.ToLower() == "released")
            {
                MessageBox.Show("Cannot recompute released payroll.", "Recompute Restricted",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Recompute payroll for this employee?\n\n" +
                "This will recalculate all values based on current attendance data.",
                "Confirm Recompute",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoadPayrollDetails();
                MessageBox.Show("Payroll has been recomputed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnPrintPayslip_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Printing payslip for:\n\n" +
                $"Employee: {lblFullName.Text}\n" +
                $"Period: {lblPayrollPeriod.Text}\n" +
                $"Net Pay: {lblNetPay.Text}\n\n" +
                "Print functionality will be implemented next.",
                "Print Payslip", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            // Simply close the form without setting DialogResult
            // DialogResult will remain as None unless explicitly set (e.g., in BtnSave_Click)
            this.Close();
        }
    }
}