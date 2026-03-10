//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class StatutoryContributionsSummary : Form
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;MultipleActiveResultSets=True;";

//        private DataGridView dgvSummary;
//        private Panel detailPanel;
//        private ComboBox cboMonth;
//        private ComboBox cboYear;
//        private Button btnLoad;
//        private Button btnExport;
//        private Button btnClose;
//        private Label lblTitle;
//        private Label lblTotals;
//        private Panel headerPanel;
//        private Panel contentPanel;
//        private Panel footerPanel;
//        private Label lblStatus;
//        private Label lblDetailTitle;
//        private Label lblDetailInfo;

//        // Detail labels
//        private Label lblDetailEmployee;
//        private Label lblDetailSalary;
//        private Label lblDetailSSS;
//        private Label lblDetailPhilHealth;
//        private Label lblDetailPagIbig;
//        private Label lblDetailTotal;
//        private Label lblDetailExpected;
//        private Label lblDetailVariance;

//        public StatutoryContributionsSummary()
//        {
//            InitializeComponent();
//            LoadMonthsAndYears();
//        }

//        private void InitializeComponent()
//        {
//            this.Text = "Monthly Statutory Contributions Summary";
//            this.Size = new Size(1400, 800);
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.FormBorderStyle = FormBorderStyle.Sizable;
//            this.BackColor = Color.White;
//            this.MinimumSize = new Size(1200, 600);

//            // Header Panel
//            headerPanel = new Panel
//            {
//                Dock = DockStyle.Top,
//                Height = 100,
//                BackColor = Color.FromArgb(41, 128, 185)
//            };

//            lblTitle = new Label
//            {
//                Text = "Monthly Statutory Contributions",
//                Font = new Font("Segoe UI", 20, FontStyle.Bold),
//                ForeColor = Color.White,
//                AutoSize = true,
//                Location = new Point(25, 20)
//            };

//            Label lblSubtitle = new Label
//            {
//                Text = "Track SSS, PhilHealth, and Pag-IBIG contributions by employee and pay period",
//                Font = new Font("Segoe UI", 10),
//                ForeColor = Color.FromArgb(236, 240, 241),
//                AutoSize = true,
//                Location = new Point(25, 58)
//            };

//            headerPanel.Controls.Add(lblTitle);
//            headerPanel.Controls.Add(lblSubtitle);

//            // Filter Panel
//            Panel filterPanel = new Panel
//            {
//                Dock = DockStyle.Top,
//                Height = 80,
//                BackColor = Color.White,
//                Padding = new Padding(25, 15, 25, 15)
//            };

//            Label lblMonth = new Label
//            {
//                Text = "Select Month:",
//                Location = new Point(25, 25),
//                AutoSize = true,
//                Font = new Font("Segoe UI", 10, FontStyle.Regular),
//                ForeColor = Color.FromArgb(52, 73, 94)
//            };

//            cboMonth = new ComboBox
//            {
//                Location = new Point(130, 22),
//                Width = 150,
//                DropDownStyle = ComboBoxStyle.DropDownList,
//                Font = new Font("Segoe UI", 10)
//            };

//            Label lblYear = new Label
//            {
//                Text = "Year:",
//                Location = new Point(300, 25),
//                AutoSize = true,
//                Font = new Font("Segoe UI", 10, FontStyle.Regular),
//                ForeColor = Color.FromArgb(52, 73, 94)
//            };

//            cboYear = new ComboBox
//            {
//                Location = new Point(345, 22),
//                Width = 100,
//                DropDownStyle = ComboBoxStyle.DropDownList,
//                Font = new Font("Segoe UI", 10)
//            };

//            btnLoad = new Button
//            {
//                Text = "📊 Load Summary",
//                Location = new Point(465, 20),
//                Size = new Size(140, 38),
//                BackColor = Color.FromArgb(52, 152, 219),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 10, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnLoad.FlatAppearance.BorderSize = 0;
//            btnLoad.Click += BtnLoad_Click;

//            btnExport = new Button
//            {
//                Text = "📥 Export",
//                Location = new Point(620, 20),
//                Size = new Size(110, 38),
//                BackColor = Color.FromArgb(46, 204, 113),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 10, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnExport.FlatAppearance.BorderSize = 0;
//            btnExport.Click += BtnExport_Click;

//            btnClose = new Button
//            {
//                Text = "✕ Close",
//                Location = new Point(745, 20),
//                Size = new Size(100, 38),
//                BackColor = Color.FromArgb(231, 76, 60),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Font = new Font("Segoe UI", 10, FontStyle.Bold),
//                Cursor = Cursors.Hand
//            };
//            btnClose.FlatAppearance.BorderSize = 0;
//            btnClose.Click += (s, e) => this.Close();

//            filterPanel.Controls.Add(lblMonth);
//            filterPanel.Controls.Add(cboMonth);
//            filterPanel.Controls.Add(lblYear);
//            filterPanel.Controls.Add(cboYear);
//            filterPanel.Controls.Add(btnLoad);
//            filterPanel.Controls.Add(btnExport);
//            filterPanel.Controls.Add(btnClose);

//            // Main Content Panel with Split Container
//            contentPanel = new Panel
//            {
//                Dock = DockStyle.Fill,
//                Padding = new Padding(0)
//            };

//            // Create split container for list and details
//            SplitContainer splitContainer = new SplitContainer
//            {
//                Dock = DockStyle.Fill,
//                Orientation = Orientation.Horizontal,
//                SplitterDistance = 400,
//                FixedPanel = FixedPanel.Panel2,
//                IsSplitterFixed = false,
//                BorderStyle = BorderStyle.None
//            };

//            // Top Panel - Employee List
//            Panel listPanel = new Panel
//            {
//                Dock = DockStyle.Fill,
//                Padding = new Padding(25, 10, 25, 10),
//                BackColor = Color.White
//            };

//            Label lblListTitle = new Label
//            {
//                Text = "Employees",
//                Font = new Font("Segoe UI", 12, FontStyle.Bold),
//                ForeColor = Color.FromArgb(52, 73, 94),
//                AutoSize = true,
//                Location = new Point(0, 0)
//            };
//            listPanel.Controls.Add(lblListTitle);

//            dgvSummary = new DataGridView
//            {
//                Location = new Point(0, 35),
//                Size = new Size(listPanel.Width - 50, listPanel.Height - 45),
//                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
//                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
//                ReadOnly = true,
//                AllowUserToAddRows = false,
//                AllowUserToDeleteRows = false,
//                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
//                MultiSelect = false,
//                BackgroundColor = Color.White,
//                BorderStyle = BorderStyle.None,
//                ColumnHeadersHeight = 45,
//                RowTemplate = { Height = 40 },
//                Font = new Font("Segoe UI", 10),
//                GridColor = Color.FromArgb(189, 195, 199)
//            };

//            dgvSummary.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
//            dgvSummary.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
//            dgvSummary.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
//            dgvSummary.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
//            dgvSummary.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
//            dgvSummary.EnableHeadersVisualStyles = false;

//            dgvSummary.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
//            dgvSummary.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
//            dgvSummary.DefaultCellStyle.SelectionForeColor = Color.White;
//            dgvSummary.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);
//            dgvSummary.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
//            dgvSummary.RowHeadersVisible = false;

//            InitializeGridColumns();

//            listPanel.Controls.Add(dgvSummary);
//            splitContainer.Panel1.Controls.Add(listPanel);

//            // Bottom Panel - Detail View
//            detailPanel = new Panel
//            {
//                Dock = DockStyle.Fill,
//                BackColor = Color.FromArgb(250, 250, 250),
//                Padding = new Padding(25, 15, 25, 15),
//                BorderStyle = BorderStyle.None
//            };

//            lblDetailTitle = new Label
//            {
//                Text = "Contribution Details",
//                Font = new Font("Segoe UI", 14, FontStyle.Bold),
//                ForeColor = Color.FromArgb(52, 73, 94),
//                AutoSize = true,
//                Location = new Point(0, 0)
//            };
//            detailPanel.Controls.Add(lblDetailTitle);

//            lblDetailInfo = new Label
//            {
//                Text = "Select an employee to view detailed breakdown",
//                Font = new Font("Segoe UI", 10),
//                ForeColor = Color.FromArgb(127, 140, 141),
//                AutoSize = true,
//                Location = new Point(0, 35)
//            };
//            detailPanel.Controls.Add(lblDetailInfo);

//            InitializeDetailPanel();

//            splitContainer.Panel2.Controls.Add(detailPanel);
//            contentPanel.Controls.Add(splitContainer);

//            // Footer Panel
//            footerPanel = new Panel
//            {
//                Dock = DockStyle.Bottom,
//                Height = 70,
//                BackColor = Color.FromArgb(236, 240, 241),
//                Padding = new Padding(25, 15, 25, 15)
//            };

//            lblTotals = new Label
//            {
//                Text = "Select month and year, then click 'Load Summary' to view contributions.",
//                Font = new Font("Segoe UI", 11, FontStyle.Bold),
//                ForeColor = Color.FromArgb(52, 73, 94),
//                AutoSize = false,
//                Size = new Size(1300, 25),
//                Location = new Point(25, 10)
//            };

//            lblStatus = new Label
//            {
//                Text = "Status: Ready",
//                Font = new Font("Segoe UI", 9),
//                ForeColor = Color.FromArgb(127, 140, 141),
//                AutoSize = false,
//                Size = new Size(1300, 20),
//                Location = new Point(25, 38)
//            };

//            footerPanel.Controls.Add(lblTotals);
//            footerPanel.Controls.Add(lblStatus);

//            this.Controls.Add(contentPanel);
//            this.Controls.Add(footerPanel);
//            this.Controls.Add(filterPanel);
//            this.Controls.Add(headerPanel);
//        }

//        private void InitializeGridColumns()
//        {
//            dgvSummary.Columns.Clear();

//            // Simplified grid - only essential columns
//            dgvSummary.Columns.Add("EmployeeID", "ID");
//            dgvSummary.Columns.Add("FullName", "Employee Name");
//            dgvSummary.Columns.Add("MonthlySalary", "Monthly Salary");
//            dgvSummary.Columns.Add("TotalSSS", "SSS Total");
//            dgvSummary.Columns.Add("TotalPhilHealth", "PhilHealth Total");
//            dgvSummary.Columns.Add("TotalPagIbig", "Pag-IBIG Total");
//            dgvSummary.Columns.Add("GrandTotal", "Total Deductions");
//            dgvSummary.Columns.Add("Status", "Status");

//            // Set AutoSizeMode first to None for manual control
//            dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

//            // Set specific column widths with proper sizing
//            dgvSummary.Columns["EmployeeID"].Width = 70;
//            dgvSummary.Columns["EmployeeID"].MinimumWidth = 70;
//            dgvSummary.Columns["EmployeeID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

//            dgvSummary.Columns["FullName"].Width = 180;
//            dgvSummary.Columns["FullName"].MinimumWidth = 180;
//            dgvSummary.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
//            dgvSummary.Columns["FullName"].FillWeight = 100;

//            dgvSummary.Columns["MonthlySalary"].Width = 150;
//            dgvSummary.Columns["MonthlySalary"].MinimumWidth = 150;
//            dgvSummary.Columns["MonthlySalary"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

//            dgvSummary.Columns["TotalSSS"].Width = 130;
//            dgvSummary.Columns["TotalSSS"].MinimumWidth = 130;
//            dgvSummary.Columns["TotalSSS"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

//            dgvSummary.Columns["TotalPhilHealth"].Width = 150;
//            dgvSummary.Columns["TotalPhilHealth"].MinimumWidth = 150;
//            dgvSummary.Columns["TotalPhilHealth"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

//            dgvSummary.Columns["TotalPagIbig"].Width = 140;
//            dgvSummary.Columns["TotalPagIbig"].MinimumWidth = 140;
//            dgvSummary.Columns["TotalPagIbig"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

//            dgvSummary.Columns["GrandTotal"].Width = 160;
//            dgvSummary.Columns["GrandTotal"].MinimumWidth = 160;
//            dgvSummary.Columns["GrandTotal"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

//            dgvSummary.Columns["Status"].Width = 180;
//            dgvSummary.Columns["Status"].MinimumWidth = 150;
//            dgvSummary.Columns["Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
//            dgvSummary.Columns["Status"].FillWeight = 50;

//            // Format number columns with proper alignment and padding
//            foreach (DataGridViewColumn col in dgvSummary.Columns)
//            {
//                if (col.Name != "EmployeeID" && col.Name != "FullName" && col.Name != "Status")
//                {
//                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
//                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
//                }
//                else if (col.Name == "EmployeeID")
//                {
//                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
//                }
//                else
//                {
//                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
//                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
//                }
//            }

//            dgvSummary.CellFormatting += DgvSummary_CellFormatting;
//            dgvSummary.SelectionChanged += DgvSummary_SelectionChanged;
//        }

//        private void InitializeDetailPanel()
//        {
//            int yPos = 70;
//            int labelWidth = 120;
//            int valueWidth = 150;
//            int xLabel = 25;
//            int xValue = xLabel + labelWidth + 10;
//            int spacing = 35;

//            // Create detail cards
//            CreateDetailCard("Employee:", ref lblDetailEmployee, xLabel, ref yPos, labelWidth, valueWidth);
//            CreateDetailCard("Monthly Salary:", ref lblDetailSalary, xLabel, ref yPos, labelWidth, valueWidth);

//            yPos += 10; // Extra spacing before contributions

//            // Week breakdown cards
//            int cardX = 25;
//            int cardWidth = 280;
//            int cardSpacing = 20;

//            for (int week = 1; week <= 4; week++)
//            {
//                CreateWeekCard(week, cardX, 180, cardWidth);
//                cardX += cardWidth + cardSpacing;
//            }

//            // Summary section
//            yPos = 370;
//            CreateSummaryCard("Total SSS:", ref lblDetailSSS, xLabel, ref yPos, labelWidth, valueWidth);
//            CreateSummaryCard("Total PhilHealth:", ref lblDetailPhilHealth, xLabel, ref yPos, labelWidth, valueWidth);
//            CreateSummaryCard("Total Pag-IBIG:", ref lblDetailPagIbig, xLabel, ref yPos, labelWidth, valueWidth);
//            CreateSummaryCard("Total Deductions:", ref lblDetailTotal, xLabel, ref yPos, labelWidth, valueWidth);

//            yPos += 10;
//            CreateSummaryCard("Expected Total:", ref lblDetailExpected, xLabel, ref yPos, labelWidth, valueWidth);
//            CreateSummaryCard("Variance:", ref lblDetailVariance, xLabel, ref yPos, labelWidth, valueWidth);
//        }

//        private void CreateDetailCard(string labelText, ref Label valueLabel, int x, ref int y, int labelW, int valueW)
//        {
//            Label label = new Label
//            {
//                Text = labelText,
//                Font = new Font("Segoe UI", 10, FontStyle.Regular),
//                ForeColor = Color.FromArgb(127, 140, 141),
//                AutoSize = true,
//                Location = new Point(x, y)
//            };
//            detailPanel.Controls.Add(label);

//            valueLabel = new Label
//            {
//                Text = "—",
//                Font = new Font("Segoe UI", 10, FontStyle.Bold),
//                ForeColor = Color.FromArgb(52, 73, 94),
//                AutoSize = true,
//                Location = new Point(x + labelW + 10, y)
//            };
//            detailPanel.Controls.Add(valueLabel);

//            y += 30;
//        }

//        private void CreateSummaryCard(string labelText, ref Label valueLabel, int x, ref int y, int labelW, int valueW)
//        {
//            Label label = new Label
//            {
//                Text = labelText,
//                Font = new Font("Segoe UI", 10, FontStyle.Bold),
//                ForeColor = Color.FromArgb(52, 73, 94),
//                AutoSize = true,
//                Location = new Point(x, y)
//            };
//            detailPanel.Controls.Add(label);

//            valueLabel = new Label
//            {
//                Text = "—",
//                Font = new Font("Segoe UI", 11, FontStyle.Bold),
//                ForeColor = Color.FromArgb(41, 128, 185),
//                AutoSize = true,
//                Location = new Point(x + labelW + 10, y)
//            };
//            detailPanel.Controls.Add(valueLabel);

//            y += 35;
//        }

//        private void CreateWeekCard(int weekNum, int x, int y, int width)
//        {
//            Panel weekPanel = new Panel
//            {
//                Location = new Point(x, y),
//                Size = new Size(width, 160),
//                BackColor = Color.White,
//                BorderStyle = BorderStyle.FixedSingle
//            };

//            Label lblWeek = new Label
//            {
//                Text = $"Week {weekNum}",
//                Font = new Font("Segoe UI", 11, FontStyle.Bold),
//                ForeColor = Color.FromArgb(52, 73, 94),
//                AutoSize = true,
//                Location = new Point(15, 15),
//                Tag = $"WeekTitle{weekNum}"
//            };
//            weekPanel.Controls.Add(lblWeek);

//            int itemY = 50;
//            CreateWeekItem(weekPanel, "SSS:", $"Week{weekNum}SSS", 15, ref itemY);
//            CreateWeekItem(weekPanel, "PhilHealth:", $"Week{weekNum}PhilHealth", 15, ref itemY);
//            CreateWeekItem(weekPanel, "Pag-IBIG:", $"Week{weekNum}PagIbig", 15, ref itemY);

//            detailPanel.Controls.Add(weekPanel);
//        }

//        private void CreateWeekItem(Panel parent, string label, string tag, int x, ref int y)
//        {
//            Label lblItem = new Label
//            {
//                Text = label,
//                Font = new Font("Segoe UI", 9),
//                ForeColor = Color.FromArgb(127, 140, 141),
//                AutoSize = true,
//                Location = new Point(x, y)
//            };
//            parent.Controls.Add(lblItem);

//            Label lblValue = new Label
//            {
//                Text = "₱0.00",
//                Font = new Font("Segoe UI", 9, FontStyle.Bold),
//                ForeColor = Color.FromArgb(52, 73, 94),
//                AutoSize = true,
//                Location = new Point(x + 110, y),
//                Tag = tag
//            };
//            parent.Controls.Add(lblValue);

//            y += 28;
//        }

//        private void DgvSummary_SelectionChanged(object sender, EventArgs e)
//        {
//            if (dgvSummary.SelectedRows.Count == 0) return;

//            DataGridViewRow row = dgvSummary.SelectedRows[0];
//            int employeeId = Convert.ToInt32(row.Cells["EmployeeID"].Value);

//            LoadEmployeeDetails(employeeId);
//        }

//        private void LoadEmployeeDetails(int employeeId)
//        {
//            try
//            {
//                if (cboMonth.SelectedIndex < 0 || cboYear.SelectedIndex < 0) return;

//                int month = cboMonth.SelectedIndex + 1;
//                int year = Convert.ToInt32(cboYear.SelectedItem);

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    // Get employee info
//                    string empQuery = @"
//                        SELECT e.FullName, jr.DailyRate
//                        FROM Employees e
//                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                        WHERE e.EmployeeID = @EmployeeID";

//                    string empName = "";
//                    decimal dailyRate = 500m;

//                    using (SqlCommand cmd = new SqlCommand(empQuery, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            if (reader.Read())
//                            {
//                                empName = reader["FullName"].ToString();
//                                dailyRate = reader["DailyRate"] != DBNull.Value ?
//                                    Convert.ToDecimal(reader["DailyRate"]) : 500m;
//                            }
//                        }
//                    }

//                    lblDetailEmployee.Text = empName;
//                    decimal monthlySalary = dailyRate * 26m;
//                    lblDetailSalary.Text = $"₱{monthlySalary:N2}";

//                    // Get weekly breakdown
//                    string payrollQuery = @"
//                        SELECT PayPeriodStart, SSSDeduction, PhilHealthDeduction, PagIBIGDeduction
//                        FROM Payroll
//                        WHERE EmployeeID = @EmployeeID
//                        AND YEAR(PayPeriodStart) = @Year
//                        AND MONTH(PayPeriodStart) = @Month
//                        AND (PayrollStatus = 'Generated' OR PayrollStatus = 'Released')
//                        ORDER BY PayPeriodStart";

//                    decimal[] sssWeeks = new decimal[4];
//                    decimal[] philHealthWeeks = new decimal[4];
//                    decimal[] pagIbigWeeks = new decimal[4];

//                    using (SqlCommand cmd = new SqlCommand(payrollQuery, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
//                        cmd.Parameters.AddWithValue("@Year", year);
//                        cmd.Parameters.AddWithValue("@Month", month);

//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                DateTime startDate = Convert.ToDateTime(reader["PayPeriodStart"]);
//                                int weekNum = DetermineWeekOfMonth(startDate) - 1;

//                                sssWeeks[weekNum] = Convert.ToDecimal(reader["SSSDeduction"]);
//                                philHealthWeeks[weekNum] = Convert.ToDecimal(reader["PhilHealthDeduction"]);
//                                pagIbigWeeks[weekNum] = Convert.ToDecimal(reader["PagIBIGDeduction"]);
//                            }
//                        }
//                    }

//                    // Update week panels
//                    for (int i = 0; i < 4; i++)
//                    {
//                        UpdateWeekValue($"Week{i + 1}SSS", sssWeeks[i]);
//                        UpdateWeekValue($"Week{i + 1}PhilHealth", philHealthWeeks[i]);
//                        UpdateWeekValue($"Week{i + 1}PagIbig", pagIbigWeeks[i]);
//                    }

//                    // Update totals
//                    decimal totalSSS = sssWeeks.Sum();
//                    decimal totalPhilHealth = philHealthWeeks.Sum();
//                    decimal totalPagIbig = pagIbigWeeks.Sum();
//                    decimal grandTotal = totalSSS + totalPhilHealth + totalPagIbig;

//                    lblDetailSSS.Text = $"₱{totalSSS:N2}";
//                    lblDetailPhilHealth.Text = $"₱{totalPhilHealth:N2}";
//                    lblDetailPagIbig.Text = $"₱{totalPagIbig:N2}";
//                    lblDetailTotal.Text = $"₱{grandTotal:N2}";
//                    lblDetailTotal.ForeColor = Color.FromArgb(41, 128, 185);

//                    // Calculate expected
//                    decimal expectedSSS = CalculateMonthlySSSEmployeeShare(monthlySalary);
//                    decimal expectedPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//                    decimal expectedPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);
//                    decimal expectedTotal = expectedSSS + expectedPhilHealth + expectedPagIbig;

//                    lblDetailExpected.Text = $"₱{expectedTotal:N2}";

//                    decimal variance = grandTotal - expectedTotal;
//                    if (Math.Abs(variance) < 0.01m)
//                    {
//                        lblDetailVariance.Text = "Perfect Match ✓";
//                        lblDetailVariance.ForeColor = Color.FromArgb(39, 174, 96);
//                    }
//                    else if (variance > 0)
//                    {
//                        lblDetailVariance.Text = $"+₱{variance:N2} (Over)";
//                        lblDetailVariance.ForeColor = Color.FromArgb(230, 126, 34);
//                    }
//                    else
//                    {
//                        lblDetailVariance.Text = $"-₱{Math.Abs(variance):N2} (Under)";
//                        lblDetailVariance.ForeColor = Color.FromArgb(231, 76, 60);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                lblDetailInfo.Text = $"Error loading details: {ex.Message}";
//            }
//        }

//        private void UpdateWeekValue(string tag, decimal value)
//        {
//            foreach (Control panel in detailPanel.Controls)
//            {
//                if (panel is Panel)
//                {
//                    foreach (Control ctrl in panel.Controls)
//                    {
//                        if (ctrl is Label lbl && lbl.Tag?.ToString() == tag)
//                        {
//                            lbl.Text = $"₱{value:N2}";
//                            lbl.ForeColor = value > 0 ? Color.FromArgb(52, 73, 94) : Color.FromArgb(189, 195, 199);
//                            break;
//                        }
//                    }
//                }
//            }
//        }

//        private void DgvSummary_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            string columnName = dgvSummary.Columns[e.ColumnIndex].Name;

//            // Highlight status
//            if (columnName == "Status" && e.Value != null)
//            {
//                string status = e.Value.ToString();
//                DataGridViewCell cell = dgvSummary.Rows[e.RowIndex].Cells[e.ColumnIndex];

//                if (status == "Perfect Match")
//                {
//                    cell.Style.BackColor = Color.FromArgb(212, 239, 223);
//                    cell.Style.ForeColor = Color.FromArgb(39, 174, 96);
//                    cell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
//                }
//                else if (status.Contains("Over"))
//                {
//                    cell.Style.BackColor = Color.FromArgb(254, 237, 216);
//                    cell.Style.ForeColor = Color.FromArgb(230, 126, 34);
//                    cell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
//                }
//                else if (status.Contains("Under"))
//                {
//                    cell.Style.BackColor = Color.FromArgb(252, 229, 229);
//                    cell.Style.ForeColor = Color.FromArgb(231, 76, 60);
//                    cell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
//                }
//            }
//        }

//        private void LoadMonthsAndYears()
//        {
//            string[] months = { "January", "February", "March", "April", "May", "June",
//                              "July", "August", "September", "October", "November", "December" };
//            cboMonth.Items.AddRange(months);
//            cboMonth.SelectedIndex = DateTime.Now.Month - 1;

//            for (int i = 0; i < 5; i++)
//            {
//                cboYear.Items.Add(DateTime.Now.Year - i);
//            }
//            cboYear.SelectedIndex = 0;
//        }

//        private void BtnLoad_Click(object sender, EventArgs e)
//        {
//            if (cboMonth.SelectedIndex < 0 || cboYear.SelectedIndex < 0)
//            {
//                MessageBox.Show("Please select both month and year.", "Selection Required",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            int month = cboMonth.SelectedIndex + 1;
//            int year = Convert.ToInt32(cboYear.SelectedItem);

//            lblStatus.Text = "Status: Loading data...";
//            lblStatus.Refresh();

//            LoadContributionsSummary(month, year);
//        }

//        private void LoadContributionsSummary(int month, int year)
//        {
//            try
//            {
//                dgvSummary.Rows.Clear();

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string employeeQuery = @"
//                        SELECT e.EmployeeID, e.FullName, jr.DailyRate
//                        FROM Employees e
//                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
//                        WHERE e.EmploymentStatus = 'Active'
//                        ORDER BY e.FullName";

//                    List<EmployeeContribution> employees = new List<EmployeeContribution>();

//                    using (SqlCommand cmd = new SqlCommand(employeeQuery, conn))
//                    {
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                employees.Add(new EmployeeContribution
//                                {
//                                    EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
//                                    FullName = reader["FullName"].ToString(),
//                                    DailyRate = reader["DailyRate"] != DBNull.Value ?
//                                        Convert.ToDecimal(reader["DailyRate"]) : 500m
//                                });
//                            }
//                        }
//                    }

//                    // For each employee, get their weekly contributions
//                    foreach (var emp in employees)
//                    {
//                        LoadEmployeeWeeklyContributions(conn, emp, month, year);
//                    }

//                    // Display summary
//                    decimal grandTotalSSS = 0, grandTotalPhilHealth = 0, grandTotalPagIbig = 0;
//                    int employeesWithData = 0;

//                    foreach (var emp in employees)
//                    {
//                        decimal monthlySalary = emp.DailyRate * 26m;
//                        decimal expectedSSS = CalculateMonthlySSSEmployeeShare(monthlySalary);
//                        decimal expectedPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
//                        decimal expectedPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

//                        decimal totalSSS = emp.Week1SSS + emp.Week2SSS + emp.Week3SSS + emp.Week4SSS;
//                        decimal totalPhilHealth = emp.Week1PhilHealth + emp.Week2PhilHealth + emp.Week3PhilHealth + emp.Week4PhilHealth;
//                        decimal totalPagIbig = emp.Week1PagIbig + emp.Week2PagIbig + emp.Week3PagIbig + emp.Week4PagIbig;

//                        // Only show employees who have at least one week of data
//                        if (totalSSS > 0 || totalPhilHealth > 0 || totalPagIbig > 0)
//                        {
//                            decimal grandTotal = totalSSS + totalPhilHealth + totalPagIbig;
//                            decimal expectedTotal = expectedSSS + expectedPhilHealth + expectedPagIbig;
//                            decimal variance = grandTotal - expectedTotal;

//                            string status;
//                            if (Math.Abs(variance) < 0.01m)
//                                status = "Perfect Match";
//                            else if (variance > 0)
//                                status = $"+₱{variance:N2} Over";
//                            else
//                                status = $"-₱{Math.Abs(variance):N2} Under";

//                            dgvSummary.Rows.Add(
//                                emp.EmployeeID,
//                                emp.FullName,
//                                $"₱{monthlySalary:N2}",
//                                $"₱{totalSSS:N2}",
//                                $"₱{totalPhilHealth:N2}",
//                                $"₱{totalPagIbig:N2}",
//                                $"₱{grandTotal:N2}",
//                                status
//                            );

//                            grandTotalSSS += totalSSS;
//                            grandTotalPhilHealth += totalPhilHealth;
//                            grandTotalPagIbig += totalPagIbig;
//                            employeesWithData++;
//                        }
//                    }

//                    lblTotals.Text = $"📊 {employeesWithData} Employees  |  " +
//                                   $"SSS: ₱{grandTotalSSS:N2}  |  " +
//                                   $"PhilHealth: ₱{grandTotalPhilHealth:N2}  |  " +
//                                   $"Pag-IBIG: ₱{grandTotalPagIbig:N2}  |  " +
//                                   $"Total: ₱{(grandTotalSSS + grandTotalPhilHealth + grandTotalPagIbig):N2}";

//                    lblStatus.Text = $"Status: Loaded {employeesWithData} employees for {cboMonth.Text} {year}";

//                    if (dgvSummary.Rows.Count > 0)
//                    {
//                        dgvSummary.Rows[0].Selected = true;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading contributions summary: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                lblStatus.Text = "Status: Error loading data";
//            }
//        }

//        private void LoadEmployeeWeeklyContributions(SqlConnection conn, EmployeeContribution emp, int month, int year)
//        {
//            string query = @"
//                SELECT PayPeriodStart, PayPeriodEnd, SSSDeduction, PhilHealthDeduction, PagIBIGDeduction
//                FROM Payroll
//                WHERE EmployeeID = @EmployeeID
//                AND YEAR(PayPeriodStart) = @Year
//                AND MONTH(PayPeriodStart) = @Month
//                AND (PayrollStatus = 'Generated' OR PayrollStatus = 'Released')
//                ORDER BY PayPeriodStart";

//            using (SqlCommand cmd = new SqlCommand(query, conn))
//            {
//                cmd.Parameters.AddWithValue("@EmployeeID", emp.EmployeeID);
//                cmd.Parameters.AddWithValue("@Year", year);
//                cmd.Parameters.AddWithValue("@Month", month);

//                using (SqlDataReader reader = cmd.ExecuteReader())
//                {
//                    while (reader.Read())
//                    {
//                        DateTime startDate = Convert.ToDateTime(reader["PayPeriodStart"]);
//                        int weekOfMonth = DetermineWeekOfMonth(startDate);

//                        decimal sss = Convert.ToDecimal(reader["SSSDeduction"]);
//                        decimal philHealth = Convert.ToDecimal(reader["PhilHealthDeduction"]);
//                        decimal pagIbig = Convert.ToDecimal(reader["PagIBIGDeduction"]);

//                        switch (weekOfMonth)
//                        {
//                            case 1:
//                                emp.Week1SSS = sss;
//                                emp.Week1PhilHealth = philHealth;
//                                emp.Week1PagIbig = pagIbig;
//                                break;
//                            case 2:
//                                emp.Week2SSS = sss;
//                                emp.Week2PhilHealth = philHealth;
//                                emp.Week2PagIbig = pagIbig;
//                                break;
//                            case 3:
//                                emp.Week3SSS = sss;
//                                emp.Week3PhilHealth = philHealth;
//                                emp.Week3PagIbig = pagIbig;
//                                break;
//                            case 4:
//                                emp.Week4SSS = sss;
//                                emp.Week4PhilHealth = philHealth;
//                                emp.Week4PagIbig = pagIbig;
//                                break;
//                        }
//                    }
//                }
//            }
//        }

//        private int DetermineWeekOfMonth(DateTime startDate)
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

//        private void BtnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvSummary.Rows.Count == 0)
//            {
//                MessageBox.Show("No data to export. Please load the summary first.", "Export",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            SaveFileDialog saveDialog = new SaveFileDialog
//            {
//                Filter = "CSV Files|*.csv",
//                Title = "Export Contributions Summary",
//                FileName = $"Contributions_{cboMonth.Text}_{cboYear.Text}.csv"
//            };

//            if (saveDialog.ShowDialog() == DialogResult.OK)
//            {
//                try
//                {
//                    System.Text.StringBuilder sb = new System.Text.StringBuilder();

//                    // Headers
//                    sb.AppendLine("Employee ID,Employee Name,Monthly Salary,SSS Total,PhilHealth Total,Pag-IBIG Total,Total Deductions,Status");

//                    // Data
//                    foreach (DataGridViewRow row in dgvSummary.Rows)
//                    {
//                        for (int i = 0; i < row.Cells.Count; i++)
//                        {
//                            string value = row.Cells[i].Value?.ToString().Replace(",", "") ?? "";
//                            sb.Append(value);
//                            if (i < row.Cells.Count - 1)
//                                sb.Append(",");
//                        }
//                        sb.AppendLine();
//                    }

//                    System.IO.File.WriteAllText(saveDialog.FileName, sb.ToString());

//                    MessageBox.Show("Data exported successfully!", "Export Complete",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);

//                    lblStatus.Text = $"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}";
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error exporting data: {ex.Message}", "Export Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }

//        private class EmployeeContribution
//        {
//            public int EmployeeID { get; set; }
//            public string FullName { get; set; }
//            public decimal DailyRate { get; set; }

//            public decimal Week1SSS { get; set; }
//            public decimal Week1PhilHealth { get; set; }
//            public decimal Week1PagIbig { get; set; }

//            public decimal Week2SSS { get; set; }
//            public decimal Week2PhilHealth { get; set; }
//            public decimal Week2PagIbig { get; set; }

//            public decimal Week3SSS { get; set; }
//            public decimal Week3PhilHealth { get; set; }
//            public decimal Week3PagIbig { get; set; }

//            public decimal Week4SSS { get; set; }
//            public decimal Week4PhilHealth { get; set; }
//            public decimal Week4PagIbig { get; set; }
//        }
//    }
//}










using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class StatutoryContributionsSummary : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
      Integrated Security=True;MultipleActiveResultSets=True;";

        private DataGridView dgvSummary;
        private Panel detailPanel;
        private ComboBox cboMonth;
        private ComboBox cboYear;
        private Button btnLoad;
        private Button btnExport;
        private Button btnClose;
        private Label lblTitle;
        private Label lblTotals;
        private Panel headerPanel;
        private Panel contentPanel;
        private Panel footerPanel;
        private Label lblStatus;
        private Label lblDetailTitle;
        private Label lblDetailInfo;

        // Detail labels
        private Label lblDetailEmployee;
        private Label lblDetailSalary;
        private Label lblDetailSSS;
        private Label lblDetailPhilHealth;
        private Label lblDetailPagIbig;
        private Label lblDetailTotal;
        private Label lblDetailExpected;
        private Label lblDetailVariance;

        public StatutoryContributionsSummary()
        {
            InitializeComponent();
            LoadMonthsAndYears();
        }

        private void InitializeComponent()
        {
            this.Text = "Monthly Statutory Contributions Summary";
            this.Size = new Size(1400, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.BackColor = Color.White;
            this.MinimumSize = new Size(1200, 600);

            // Header Panel
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(41, 128, 185)
            };

            lblTitle = new Label
            {
                Text = "Monthly Statutory Contributions",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(25, 20)
            };

            Label lblSubtitle = new Label
            {
                Text = "Track SSS, PhilHealth, and Pag-IBIG contributions by employee and pay period",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(236, 240, 241),
                AutoSize = true,
                Location = new Point(25, 58)
            };

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);

            // Filter Panel
            Panel filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.White,
                Padding = new Padding(25, 15, 25, 15)
            };

            Label lblMonth = new Label
            {
                Text = "Select Month:",
                Location = new Point(25, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            cboMonth = new ComboBox
            {
                Location = new Point(130, 22),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            Label lblYear = new Label
            {
                Text = "Year:",
                Location = new Point(300, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            cboYear = new ComboBox
            {
                Location = new Point(345, 22),
                Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            btnLoad = new Button
            {
                Text = "📊 Load Summary",
                Location = new Point(465, 20),
                Size = new Size(140, 38),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.Click += BtnLoad_Click;

            btnExport = new Button
            {
                Text = "📥 Export",
                Location = new Point(620, 20),
                Size = new Size(110, 38),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += BtnExport_Click;

            btnClose = new Button
            {
                Text = "✕ Close",
                Location = new Point(745, 20),
                Size = new Size(100, 38),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); }; 

            filterPanel.Controls.Add(lblMonth);
            filterPanel.Controls.Add(cboMonth);
            filterPanel.Controls.Add(lblYear);
            filterPanel.Controls.Add(cboYear);
            filterPanel.Controls.Add(btnLoad);
            filterPanel.Controls.Add(btnExport);
            filterPanel.Controls.Add(btnClose);

            // Main Content Panel with Split Container
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0)
            };

            // Create split container for list and details
            SplitContainer splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 400,
                FixedPanel = FixedPanel.Panel2,
                IsSplitterFixed = false,
                BorderStyle = BorderStyle.None
            };

            // Top Panel - Employee List
            Panel listPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 10, 25, 10),
                BackColor = Color.White
            };

            Label lblListTitle = new Label
            {
                Text = "Employees",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(0, 0)
            };
            listPanel.Controls.Add(lblListTitle);

            dgvSummary = new DataGridView
            {
                Location = new Point(0, 35),
                Size = new Size(listPanel.Width - 50, listPanel.Height - 45),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ColumnHeadersHeight = 45,
                RowTemplate = { Height = 40 },
                Font = new Font("Segoe UI", 10),
                GridColor = Color.FromArgb(189, 195, 199)
            };

            dgvSummary.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvSummary.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSummary.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvSummary.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvSummary.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvSummary.EnableHeadersVisualStyles = false;

            dgvSummary.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvSummary.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvSummary.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvSummary.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);
            dgvSummary.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSummary.RowHeadersVisible = false;

            InitializeGridColumns();

            listPanel.Controls.Add(dgvSummary);
            splitContainer.Panel1.Controls.Add(listPanel);

            // Bottom Panel - Detail View
            detailPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 250, 250),
                Padding = new Padding(25, 15, 25, 15),
                BorderStyle = BorderStyle.None
            };

            lblDetailTitle = new Label
            {
                Text = "Contribution Details",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(0, 0)
            };
            detailPanel.Controls.Add(lblDetailTitle);

            lblDetailInfo = new Label
            {
                Text = "Select an employee to view detailed breakdown",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                Location = new Point(0, 35)
            };
            detailPanel.Controls.Add(lblDetailInfo);

            InitializeDetailPanel();

            splitContainer.Panel2.Controls.Add(detailPanel);
            contentPanel.Controls.Add(splitContainer);

            // Footer Panel
            footerPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(236, 240, 241),
                Padding = new Padding(25, 15, 25, 15)
            };

            lblTotals = new Label
            {
                Text = "Select month and year, then click 'Load Summary' to view contributions.",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = false,
                Size = new Size(1300, 25),
                Location = new Point(25, 10)
            };

            lblStatus = new Label
            {
                Text = "Status: Ready",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = false,
                Size = new Size(1300, 20),
                Location = new Point(25, 38)
            };

            footerPanel.Controls.Add(lblTotals);
            footerPanel.Controls.Add(lblStatus);

            this.Controls.Add(contentPanel);
            this.Controls.Add(footerPanel);
            this.Controls.Add(filterPanel);
            this.Controls.Add(headerPanel);
        }

        private void InitializeGridColumns()
        {
            dgvSummary.Columns.Clear();

            // Simplified grid - only essential columns
            dgvSummary.Columns.Add("EmployeeID", "ID");
            dgvSummary.Columns.Add("FullName", "Employee Name");
            dgvSummary.Columns.Add("MonthlySalary", "Monthly Salary");
            dgvSummary.Columns.Add("TotalSSS", "SSS Total");
            dgvSummary.Columns.Add("TotalPhilHealth", "PhilHealth Total");
            dgvSummary.Columns.Add("TotalPagIbig", "Pag-IBIG Total");
            dgvSummary.Columns.Add("GrandTotal", "Total Deductions");
            dgvSummary.Columns.Add("Status", "Status");

            // Set AutoSizeMode first to None for manual control
            dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            // Set specific column widths with proper sizing
            dgvSummary.Columns["EmployeeID"].Width = 70;
            dgvSummary.Columns["EmployeeID"].MinimumWidth = 70;
            dgvSummary.Columns["EmployeeID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            dgvSummary.Columns["FullName"].Width = 180;
            dgvSummary.Columns["FullName"].MinimumWidth = 180;
            dgvSummary.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvSummary.Columns["FullName"].FillWeight = 100;

            dgvSummary.Columns["MonthlySalary"].Width = 150;
            dgvSummary.Columns["MonthlySalary"].MinimumWidth = 150;
            dgvSummary.Columns["MonthlySalary"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            dgvSummary.Columns["TotalSSS"].Width = 130;
            dgvSummary.Columns["TotalSSS"].MinimumWidth = 130;
            dgvSummary.Columns["TotalSSS"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            dgvSummary.Columns["TotalPhilHealth"].Width = 150;
            dgvSummary.Columns["TotalPhilHealth"].MinimumWidth = 150;
            dgvSummary.Columns["TotalPhilHealth"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            dgvSummary.Columns["TotalPagIbig"].Width = 140;
            dgvSummary.Columns["TotalPagIbig"].MinimumWidth = 140;
            dgvSummary.Columns["TotalPagIbig"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            dgvSummary.Columns["GrandTotal"].Width = 160;
            dgvSummary.Columns["GrandTotal"].MinimumWidth = 160;
            dgvSummary.Columns["GrandTotal"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            dgvSummary.Columns["Status"].Width = 180;
            dgvSummary.Columns["Status"].MinimumWidth = 150;
            dgvSummary.Columns["Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvSummary.Columns["Status"].FillWeight = 50;

            // Format number columns with proper alignment and padding
            foreach (DataGridViewColumn col in dgvSummary.Columns)
            {
                if (col.Name != "EmployeeID" && col.Name != "FullName" && col.Name != "Status")
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (col.Name == "EmployeeID")
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                }
            }

            dgvSummary.CellFormatting += DgvSummary_CellFormatting;
            dgvSummary.SelectionChanged += DgvSummary_SelectionChanged;
        }

        private void InitializeDetailPanel()
        {
            int yPos = 70;
            int labelWidth = 120;
            int valueWidth = 150;
            int xLabel = 25;
            int xValue = xLabel + labelWidth + 10;
            int spacing = 35;

            // Create detail cards
            CreateDetailCard("Employee:", ref lblDetailEmployee, xLabel, ref yPos, labelWidth, valueWidth);
            CreateDetailCard("Monthly Salary:", ref lblDetailSalary, xLabel, ref yPos, labelWidth, valueWidth);

            yPos += 10; // Extra spacing before contributions

            // Week breakdown cards
            int cardX = 25;
            int cardWidth = 280;
            int cardSpacing = 20;

            for (int week = 1; week <= 4; week++)
            {
                CreateWeekCard(week, cardX, 180, cardWidth);
                cardX += cardWidth + cardSpacing;
            }

            // Summary section
            yPos = 370;
            CreateSummaryCard("Total SSS:", ref lblDetailSSS, xLabel, ref yPos, labelWidth, valueWidth);
            CreateSummaryCard("Total PhilHealth:", ref lblDetailPhilHealth, xLabel, ref yPos, labelWidth, valueWidth);
            CreateSummaryCard("Total Pag-IBIG:", ref lblDetailPagIbig, xLabel, ref yPos, labelWidth, valueWidth);
            CreateSummaryCard("Total Deductions:", ref lblDetailTotal, xLabel, ref yPos, labelWidth, valueWidth);

            yPos += 10;
            CreateSummaryCard("Expected Total:", ref lblDetailExpected, xLabel, ref yPos, labelWidth, valueWidth);
            CreateSummaryCard("Variance:", ref lblDetailVariance, xLabel, ref yPos, labelWidth, valueWidth);
        }

        private void CreateDetailCard(string labelText, ref Label valueLabel, int x, ref int y, int labelW, int valueW)
        {
            Label label = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                Location = new Point(x, y)
            };
            detailPanel.Controls.Add(label);

            valueLabel = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(x + labelW + 10, y)
            };
            detailPanel.Controls.Add(valueLabel);

            y += 30;
        }

        private void CreateSummaryCard(string labelText, ref Label valueLabel, int x, ref int y, int labelW, int valueW)
        {
            Label label = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(x, y)
            };
            detailPanel.Controls.Add(label);

            valueLabel = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                AutoSize = true,
                Location = new Point(x + labelW + 10, y)
            };
            detailPanel.Controls.Add(valueLabel);

            y += 35;
        }

        private void CreateWeekCard(int weekNum, int x, int y, int width)
        {
            Panel weekPanel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, 160),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblWeek = new Label
            {
                Text = $"Week {weekNum}",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(15, 15),
                Tag = $"WeekTitle{weekNum}"
            };
            weekPanel.Controls.Add(lblWeek);

            int itemY = 50;
            CreateWeekItem(weekPanel, "SSS:", $"Week{weekNum}SSS", 15, ref itemY);
            CreateWeekItem(weekPanel, "PhilHealth:", $"Week{weekNum}PhilHealth", 15, ref itemY);
            CreateWeekItem(weekPanel, "Pag-IBIG:", $"Week{weekNum}PagIbig", 15, ref itemY);

            detailPanel.Controls.Add(weekPanel);
        }

        private void CreateWeekItem(Panel parent, string label, string tag, int x, ref int y)
        {
            Label lblItem = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                Location = new Point(x, y)
            };
            parent.Controls.Add(lblItem);

            Label lblValue = new Label
            {
                Text = "₱0.00",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(x + 110, y),
                Tag = tag
            };
            parent.Controls.Add(lblValue);

            y += 28;
        }

        private void DgvSummary_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSummary.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvSummary.SelectedRows[0];
            int employeeId = Convert.ToInt32(row.Cells["EmployeeID"].Value);

            LoadEmployeeDetails(employeeId);
        }

        private void LoadEmployeeDetails(int employeeId)
        {
            try
            {
                if (cboMonth.SelectedIndex < 0 || cboYear.SelectedIndex < 0) return;

                int month = cboMonth.SelectedIndex + 1;
                int year = Convert.ToInt32(cboYear.SelectedItem);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get employee info
                    string empQuery = @"
                        SELECT e.FullName, jr.DailyRate
                        FROM Employees e
                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
                        WHERE e.EmployeeID = @EmployeeID";

                    string empName = "";
                    decimal dailyRate = 500m;

                    using (SqlCommand cmd = new SqlCommand(empQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                empName = reader["FullName"].ToString();
                                dailyRate = reader["DailyRate"] != DBNull.Value ?
                                    Convert.ToDecimal(reader["DailyRate"]) : 500m;
                            }
                        }
                    }

                    lblDetailEmployee.Text = empName;
                    decimal monthlySalary = dailyRate * 26m;
                    lblDetailSalary.Text = $"₱{monthlySalary:N2}";

                    // Get weekly breakdown
                    string payrollQuery = @"
                        SELECT PayPeriodStart, SSSDeduction, PhilHealthDeduction, PagIBIGDeduction
                        FROM Payroll
                        WHERE EmployeeID = @EmployeeID
                        AND YEAR(PayPeriodStart) = @Year
                        AND MONTH(PayPeriodStart) = @Month
                        AND (PayrollStatus = 'Generated' OR PayrollStatus = 'Released')
                        ORDER BY PayPeriodStart";

                    decimal[] sssWeeks = new decimal[4];
                    decimal[] philHealthWeeks = new decimal[4];
                    decimal[] pagIbigWeeks = new decimal[4];

                    using (SqlCommand cmd = new SqlCommand(payrollQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                        cmd.Parameters.AddWithValue("@Year", year);
                        cmd.Parameters.AddWithValue("@Month", month);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime startDate = Convert.ToDateTime(reader["PayPeriodStart"]);
                                int weekNum = DetermineWeekOfMonth(startDate) - 1;

                                sssWeeks[weekNum] = Convert.ToDecimal(reader["SSSDeduction"]);
                                philHealthWeeks[weekNum] = Convert.ToDecimal(reader["PhilHealthDeduction"]);
                                pagIbigWeeks[weekNum] = Convert.ToDecimal(reader["PagIBIGDeduction"]);
                            }
                        }
                    }

                    // Update week panels
                    for (int i = 0; i < 4; i++)
                    {
                        UpdateWeekValue($"Week{i + 1}SSS", sssWeeks[i]);
                        UpdateWeekValue($"Week{i + 1}PhilHealth", philHealthWeeks[i]);
                        UpdateWeekValue($"Week{i + 1}PagIbig", pagIbigWeeks[i]);
                    }

                    // Update totals
                    decimal totalSSS = sssWeeks.Sum();
                    decimal totalPhilHealth = philHealthWeeks.Sum();
                    decimal totalPagIbig = pagIbigWeeks.Sum();
                    decimal grandTotal = totalSSS + totalPhilHealth + totalPagIbig;

                    lblDetailSSS.Text = $"₱{totalSSS:N2}";
                    lblDetailPhilHealth.Text = $"₱{totalPhilHealth:N2}";
                    lblDetailPagIbig.Text = $"₱{totalPagIbig:N2}";
                    lblDetailTotal.Text = $"₱{grandTotal:N2}";
                    lblDetailTotal.ForeColor = Color.FromArgb(41, 128, 185);

                    // Calculate expected
                    decimal expectedSSS = CalculateMonthlySSSEmployeeShare(monthlySalary);
                    decimal expectedPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
                    decimal expectedPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);
                    decimal expectedTotal = expectedSSS + expectedPhilHealth + expectedPagIbig;

                    lblDetailExpected.Text = $"₱{expectedTotal:N2}";

                    decimal variance = grandTotal - expectedTotal;
                    if (Math.Abs(variance) < 0.01m)
                    {
                        lblDetailVariance.Text = "Perfect Match ✓";
                        lblDetailVariance.ForeColor = Color.FromArgb(39, 174, 96);
                    }
                    else if (variance > 0)
                    {
                        lblDetailVariance.Text = $"+₱{variance:N2} (Over)";
                        lblDetailVariance.ForeColor = Color.FromArgb(230, 126, 34);
                    }
                    else
                    {
                        lblDetailVariance.Text = $"-₱{Math.Abs(variance):N2} (Under)";
                        lblDetailVariance.ForeColor = Color.FromArgb(231, 76, 60);
                    }
                }
            }
            catch (Exception ex)
            {
                lblDetailInfo.Text = $"Error loading details: {ex.Message}";
            }
        }

        private void UpdateWeekValue(string tag, decimal value)
        {
            foreach (Control panel in detailPanel.Controls)
            {
                if (panel is Panel)
                {
                    foreach (Control ctrl in panel.Controls)
                    {
                        if (ctrl is Label lbl && lbl.Tag?.ToString() == tag)
                        {
                            lbl.Text = $"₱{value:N2}";
                            lbl.ForeColor = value > 0 ? Color.FromArgb(52, 73, 94) : Color.FromArgb(189, 195, 199);
                            break;
                        }
                    }
                }
            }
        }

        private void DgvSummary_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string columnName = dgvSummary.Columns[e.ColumnIndex].Name;

            // Highlight status
            if (columnName == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                DataGridViewCell cell = dgvSummary.Rows[e.RowIndex].Cells[e.ColumnIndex];

                if (status == "Perfect Match")
                {
                    cell.Style.BackColor = Color.FromArgb(212, 239, 223);
                    cell.Style.ForeColor = Color.FromArgb(39, 174, 96);
                    cell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (status.Contains("Over"))
                {
                    cell.Style.BackColor = Color.FromArgb(254, 237, 216);
                    cell.Style.ForeColor = Color.FromArgb(230, 126, 34);
                    cell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (status.Contains("Under"))
                {
                    cell.Style.BackColor = Color.FromArgb(252, 229, 229);
                    cell.Style.ForeColor = Color.FromArgb(231, 76, 60);
                    cell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
            }
        }

        private void LoadMonthsAndYears()
        {
            string[] months = { "January", "February", "March", "April", "May", "June",
                              "July", "August", "September", "October", "November", "December" };
            cboMonth.Items.AddRange(months);
            cboMonth.SelectedIndex = DateTime.Now.Month - 1;

            for (int i = 0; i < 5; i++)
            {
                cboYear.Items.Add(DateTime.Now.Year - i);
            }
            cboYear.SelectedIndex = 0;
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            if (cboMonth.SelectedIndex < 0 || cboYear.SelectedIndex < 0)
            {
                MessageBox.Show("Please select both month and year.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int month = cboMonth.SelectedIndex + 1;
            int year = Convert.ToInt32(cboYear.SelectedItem);

            lblStatus.Text = "Status: Loading data...";
            lblStatus.Refresh();

            LoadContributionsSummary(month, year);
        }

        private void LoadContributionsSummary(int month, int year)
        {
            try
            {
                dgvSummary.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string employeeQuery = @"
                        SELECT e.EmployeeID, e.FullName, jr.DailyRate
                        FROM Employees e
                        LEFT JOIN JobRoles jr ON e.JobRoleID = jr.JobRoleID
                        WHERE e.EmploymentStatus = 'Active'
                        ORDER BY e.FullName";

                    List<EmployeeContribution> employees = new List<EmployeeContribution>();

                    using (SqlCommand cmd = new SqlCommand(employeeQuery, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                employees.Add(new EmployeeContribution
                                {
                                    EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                                    FullName = reader["FullName"].ToString(),
                                    DailyRate = reader["DailyRate"] != DBNull.Value ?
                                        Convert.ToDecimal(reader["DailyRate"]) : 500m
                                });
                            }
                        }
                    }

                    // For each employee, get their weekly contributions
                    foreach (var emp in employees)
                    {
                        LoadEmployeeWeeklyContributions(conn, emp, month, year);
                    }

                    // Display summary
                    decimal grandTotalSSS = 0, grandTotalPhilHealth = 0, grandTotalPagIbig = 0;
                    int employeesWithData = 0;

                    foreach (var emp in employees)
                    {
                        decimal monthlySalary = emp.DailyRate * 26m;
                        decimal expectedSSS = CalculateMonthlySSSEmployeeShare(monthlySalary);
                        decimal expectedPhilHealth = CalculateMonthlyPhilHealthEmployeeShare(monthlySalary);
                        decimal expectedPagIbig = CalculateMonthlyPagIbigEmployeeShare(monthlySalary);

                        decimal totalSSS = emp.Week1SSS + emp.Week2SSS + emp.Week3SSS + emp.Week4SSS;
                        decimal totalPhilHealth = emp.Week1PhilHealth + emp.Week2PhilHealth + emp.Week3PhilHealth + emp.Week4PhilHealth;
                        decimal totalPagIbig = emp.Week1PagIbig + emp.Week2PagIbig + emp.Week3PagIbig + emp.Week4PagIbig;

                        // Only show employees who have at least one week of data
                        if (totalSSS > 0 || totalPhilHealth > 0 || totalPagIbig > 0)
                        {
                            decimal grandTotal = totalSSS + totalPhilHealth + totalPagIbig;
                            decimal expectedTotal = expectedSSS + expectedPhilHealth + expectedPagIbig;
                            decimal variance = grandTotal - expectedTotal;

                            string status;
                            if (Math.Abs(variance) < 0.01m)
                                status = "Perfect Match";
                            else if (variance > 0)
                                status = $"+₱{variance:N2} Over";
                            else
                                status = $"-₱{Math.Abs(variance):N2} Under";

                            dgvSummary.Rows.Add(
                                emp.EmployeeID,
                                emp.FullName,
                                $"₱{monthlySalary:N2}",
                                $"₱{totalSSS:N2}",
                                $"₱{totalPhilHealth:N2}",
                                $"₱{totalPagIbig:N2}",
                                $"₱{grandTotal:N2}",
                                status
                            );

                            grandTotalSSS += totalSSS;
                            grandTotalPhilHealth += totalPhilHealth;
                            grandTotalPagIbig += totalPagIbig;
                            employeesWithData++;
                        }
                    }

                    lblTotals.Text = $"📊 {employeesWithData} Employees  |  " +
                                   $"SSS: ₱{grandTotalSSS:N2}  |  " +
                                   $"PhilHealth: ₱{grandTotalPhilHealth:N2}  |  " +
                                   $"Pag-IBIG: ₱{grandTotalPagIbig:N2}  |  " +
                                   $"Total: ₱{(grandTotalSSS + grandTotalPhilHealth + grandTotalPagIbig):N2}";

                    lblStatus.Text = $"Status: Loaded {employeesWithData} employees for {cboMonth.Text} {year}";

                    if (dgvSummary.Rows.Count > 0)
                    {
                        dgvSummary.Rows[0].Selected = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading contributions summary: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Status: Error loading data";
            }
        }

        private void LoadEmployeeWeeklyContributions(SqlConnection conn, EmployeeContribution emp, int month, int year)
        {
            string query = @"
                SELECT PayPeriodStart, PayPeriodEnd, SSSDeduction, PhilHealthDeduction, PagIBIGDeduction
                FROM Payroll
                WHERE EmployeeID = @EmployeeID
                AND YEAR(PayPeriodStart) = @Year
                AND MONTH(PayPeriodStart) = @Month
                AND (PayrollStatus = 'Generated' OR PayrollStatus = 'Released')
                ORDER BY PayPeriodStart";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", emp.EmployeeID);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Month", month);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime startDate = Convert.ToDateTime(reader["PayPeriodStart"]);
                        int weekOfMonth = DetermineWeekOfMonth(startDate);

                        decimal sss = Convert.ToDecimal(reader["SSSDeduction"]);
                        decimal philHealth = Convert.ToDecimal(reader["PhilHealthDeduction"]);
                        decimal pagIbig = Convert.ToDecimal(reader["PagIBIGDeduction"]);

                        switch (weekOfMonth)
                        {
                            case 1:
                                emp.Week1SSS = sss;
                                emp.Week1PhilHealth = philHealth;
                                emp.Week1PagIbig = pagIbig;
                                break;
                            case 2:
                                emp.Week2SSS = sss;
                                emp.Week2PhilHealth = philHealth;
                                emp.Week2PagIbig = pagIbig;
                                break;
                            case 3:
                                emp.Week3SSS = sss;
                                emp.Week3PhilHealth = philHealth;
                                emp.Week3PagIbig = pagIbig;
                                break;
                            case 4:
                                emp.Week4SSS = sss;
                                emp.Week4PhilHealth = philHealth;
                                emp.Week4PagIbig = pagIbig;
                                break;
                        }
                    }
                }
            }
        }

        private int DetermineWeekOfMonth(DateTime startDate)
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

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvSummary.Rows.Count == 0)
            {
                MessageBox.Show("No data to export. Please load the summary first.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv",
                Title = "Export Contributions Summary",
                FileName = $"Contributions_{cboMonth.Text}_{cboYear.Text}.csv"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();

                    // Headers
                    sb.AppendLine("Employee ID,Employee Name,Monthly Salary,SSS Total,PhilHealth Total,Pag-IBIG Total,Total Deductions,Status");

                    // Data
                    foreach (DataGridViewRow row in dgvSummary.Rows)
                    {
                        for (int i = 0; i < row.Cells.Count; i++)
                        {
                            string value = row.Cells[i].Value?.ToString().Replace(",", "") ?? "";
                            sb.Append(value);
                            if (i < row.Cells.Count - 1)
                                sb.Append(",");
                        }
                        sb.AppendLine();
                    }

                    System.IO.File.WriteAllText(saveDialog.FileName, sb.ToString());

                    MessageBox.Show("Data exported successfully!", "Export Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    lblStatus.Text = $"Status: Exported to {System.IO.Path.GetFileName(saveDialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting data: {ex.Message}", "Export Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private class EmployeeContribution
        {
            public int EmployeeID { get; set; }
            public string FullName { get; set; }
            public decimal DailyRate { get; set; }

            public decimal Week1SSS { get; set; }
            public decimal Week1PhilHealth { get; set; }
            public decimal Week1PagIbig { get; set; }

            public decimal Week2SSS { get; set; }
            public decimal Week2PhilHealth { get; set; }
            public decimal Week2PagIbig { get; set; }

            public decimal Week3SSS { get; set; }
            public decimal Week3PhilHealth { get; set; }
            public decimal Week3PagIbig { get; set; }

            public decimal Week4SSS { get; set; }
            public decimal Week4PhilHealth { get; set; }
            public decimal Week4PagIbig { get; set; }
        }
    }
}