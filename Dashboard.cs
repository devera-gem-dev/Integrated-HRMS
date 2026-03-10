//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Siticone_hrms.Services;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Dashboard : UserControl
//    {
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;MultipleActiveResultSets=True;";

//        private JeffnJessHRMgmtSystem parentForm;
//        private bool isDarkMode = false;
//        private ContextMenuStrip contextMenu;
//        private DynamicQuarterHolidayService holidayService;
//        private System.Windows.Forms.Timer autoRefreshTimer;

//        public Dashboard()
//        {
//            InitializeComponent();
//            InitializeContextMenu();
//            holidayService = new DynamicQuarterHolidayService(connectionString);
//            InitializeAutoRefreshTimer();
//        }

//        private void InitializeAutoRefreshTimer()
//        {
//            autoRefreshTimer = new System.Windows.Forms.Timer();
//            autoRefreshTimer.Interval = 5000; // 5 seconds - Real-time monitoring
//            autoRefreshTimer.Tick += AutoRefreshTimer_Tick;
//        }

//        private async void AutoRefreshTimer_Tick(object sender, EventArgs e)
//        {
//            // Refresh attendance data automatically every 5 seconds
//            LoadStatistics();
//            LoadTodayAttendance();

//            // Update the last refresh indicator if it exists
//            UpdateLastRefreshTime();
//        }

//        private void UpdateLastRefreshTime()
//        {
//            if (lblLastRefresh != null)
//            {
//                lblLastRefresh.Text = $"Last updated: {DateTime.Now:hh:mm:ss tt}";
//            }
//        }

//        private void InitializeContextMenu()
//        {
//            contextMenu = new ContextMenuStrip();
//            contextMenu.Font = new Font("Segoe UI", 10F);

//            ToolStripMenuItem themeMenuItem = new ToolStripMenuItem();
//            themeMenuItem.Text = "🌙 Switch to Dark Mode";
//            themeMenuItem.Name = "themeToggle";
//            themeMenuItem.Click += ThemeMenuItem_Click;

//            ToolStripSeparator separator = new ToolStripSeparator();

//            ToolStripMenuItem signOutMenuItem = new ToolStripMenuItem();
//            signOutMenuItem.Text = "🚪 Sign Out";
//            signOutMenuItem.Click += SignOutMenuItem_Click;

//            contextMenu.Items.Add(themeMenuItem);
//            contextMenu.Items.Add(separator);
//            contextMenu.Items.Add(signOutMenuItem);

//            this.ContextMenuStrip = contextMenu;
//        }

//        private void ThemeMenuItem_Click(object sender, EventArgs e)
//        {
//            isDarkMode = !isDarkMode;
//            ApplyTheme();

//            ToolStripMenuItem menuItem = contextMenu.Items["themeToggle"] as ToolStripMenuItem;
//            if (menuItem != null)
//            {
//                menuItem.Text = isDarkMode ? "☀️ Switch to Light Mode" : "🌙 Switch to Dark Mode";
//            }
//        }

//        private void ApplyTheme()
//        {
//            if (isDarkMode)
//            {
//                this.BackColor = Color.FromArgb(45, 45, 48);
//                ApplyDarkModeToControls(this.Controls);
//                dgvAttendance.BackgroundColor = Color.FromArgb(30, 30, 30);
//                dgvAttendance.DefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
//                dgvAttendance.DefaultCellStyle.ForeColor = Color.White;
//                dgvAttendance.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
//                dgvAttendance.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
//                dgvAttendance.GridColor = Color.FromArgb(80, 80, 80);
//            }
//            else
//            {
//                this.BackColor = Color.White;
//                ApplyLightModeToControls(this.Controls);
//                dgvAttendance.BackgroundColor = Color.White;
//                dgvAttendance.DefaultCellStyle.BackColor = Color.White;
//                dgvAttendance.DefaultCellStyle.ForeColor = Color.Black;
//                dgvAttendance.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
//                dgvAttendance.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
//                dgvAttendance.GridColor = Color.FromArgb(200, 200, 200);
//            }

//            StyleDataGridView();
//        }

//        private void ApplyDarkModeToControls(Control.ControlCollection controls)
//        {
//            foreach (Control control in controls)
//            {
//                if (control is Panel panel)
//                {
//                    if (!panel.Name.StartsWith("iconPanel") &&
//                        !panel.Name.Contains("Card") &&
//                        panel.BackColor != Color.FromArgb(52, 152, 219) &&
//                        panel.BackColor != Color.FromArgb(46, 204, 113) &&
//                        panel.BackColor != Color.FromArgb(231, 76, 60) &&
//                        panel.BackColor != Color.FromArgb(241, 196, 15) &&
//                        panel.BackColor != Color.FromArgb(155, 89, 182))
//                    {
//                        panel.BackColor = Color.FromArgb(60, 60, 60);
//                    }
//                }
//                else if (control is Label label && !label.Name.Contains("Value"))
//                {
//                    if (!IsLabelOnColoredBackground(label))
//                    {
//                        label.ForeColor = Color.White;
//                    }
//                }
//                else if (control is TextBox textBox)
//                {
//                    textBox.BackColor = Color.FromArgb(60, 60, 60);
//                    textBox.ForeColor = Color.White;
//                }

//                if (control.HasChildren)
//                {
//                    ApplyDarkModeToControls(control.Controls);
//                }
//            }
//        }

//        private void ApplyLightModeToControls(Control.ControlCollection controls)
//        {
//            foreach (Control control in controls)
//            {
//                if (control is Panel panel)
//                {
//                    if (!panel.Name.StartsWith("iconPanel") &&
//                        !panel.Name.Contains("Card") &&
//                        panel.BackColor != Color.FromArgb(52, 152, 219) &&
//                        panel.BackColor != Color.FromArgb(46, 204, 113) &&
//                        panel.BackColor != Color.FromArgb(231, 76, 60) &&
//                        panel.BackColor != Color.FromArgb(241, 196, 15) &&
//                        panel.BackColor != Color.FromArgb(155, 89, 182))
//                    {
//                        panel.BackColor = Color.White;
//                    }
//                }
//                else if (control is Label label && !label.Name.Contains("Value"))
//                {
//                    if (!IsLabelOnColoredBackground(label))
//                    {
//                        label.ForeColor = Color.Black;
//                    }
//                }
//                else if (control is TextBox textBox)
//                {
//                    textBox.BackColor = Color.White;
//                    textBox.ForeColor = Color.Black;
//                }

//                if (control.HasChildren)
//                {
//                    ApplyLightModeToControls(control.Controls);
//                }
//            }
//        }

//        private bool IsLabelOnColoredBackground(Label label)
//        {
//            Control parent = label.Parent;
//            while (parent != null)
//            {
//                if (parent is Panel panel)
//                {
//                    if (panel.Name.StartsWith("iconPanel") || panel.Name.Contains("Card"))
//                    {
//                        return true;
//                    }
//                }
//                parent = parent.Parent;
//            }
//            return false;
//        }

//        private void SignOutMenuItem_Click(object sender, EventArgs e)
//        {
//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to sign out?",
//                "Confirm Sign Out",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                if (parentForm != null)
//                {
//                    parentForm.Close();
//                }
//                else
//                {
//                    Form mainForm = this.FindForm();
//                    if (mainForm != null)
//                    {
//                        mainForm.Close();
//                    }
//                }
//            }
//        }

//        private async void Dashboard_Load(object sender, EventArgs e)
//        {
//            parentForm = this.FindForm() as JeffnJessHRMgmtSystem;
//            LoadDashboardData();
//            UpdateDateTime();
//            AddIconSymbols();
//            await LoadCurrentQuarterHolidaysAsync();
//            LoadUpcomingBirthdays();

//            // Start auto-refresh timer
//            autoRefreshTimer.Start();
//        }

//        private void AddIconSymbols()
//        {
//            Label iconEmp = new Label
//            {
//                Text = "👥",
//                Font = new Font("Segoe UI", 20F),
//                ForeColor = Color.White,
//                AutoSize = false,
//                Size = new Size(50, 50),
//                TextAlign = ContentAlignment.MiddleCenter
//            };
//            iconPanelEmployees.Controls.Add(iconEmp);

//            Label iconPresent = new Label
//            {
//                Text = "✓",
//                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
//                ForeColor = Color.White,
//                AutoSize = false,
//                Size = new Size(50, 50),
//                TextAlign = ContentAlignment.MiddleCenter
//            };
//            iconPanelPresent.Controls.Add(iconPresent);

//            Label iconAbsent = new Label
//            {
//                Text = "✗",
//                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
//                ForeColor = Color.White,
//                AutoSize = false,
//                Size = new Size(50, 50),
//                TextAlign = ContentAlignment.MiddleCenter
//            };
//            iconPanelAbsent.Controls.Add(iconAbsent);

//            Label iconLate = new Label
//            {
//                Text = "⏰",
//                Font = new Font("Segoe UI", 20F),
//                ForeColor = Color.White,
//                AutoSize = false,
//                Size = new Size(50, 50),
//                TextAlign = ContentAlignment.MiddleCenter
//            };
//            iconPanelLate.Controls.Add(iconLate);

//            Label iconOnTime = new Label
//            {
//                Text = "⭐",
//                Font = new Font("Segoe UI", 20F),
//                ForeColor = Color.White,
//                AutoSize = false,
//                Size = new Size(50, 50),
//                TextAlign = ContentAlignment.MiddleCenter
//            };
//            iconPanelOnTime.Controls.Add(iconOnTime);
//        }

//        private void LoadUpcomingBirthdays()
//        {
//            try
//            {
//                List<EmployeeBirthday> birthdays = GetUpcomingBirthdays();
//                flpBirthdays.Controls.Clear();

//                if (birthdays.Count == 0)
//                {
//                    Label noBirthdays = new Label
//                    {
//                        Text = "No upcoming birthdays",
//                        Font = new Font("Segoe UI", 10F),
//                        ForeColor = Color.Gray,
//                        AutoSize = true,
//                        Padding = new Padding(10)
//                    };
//                    flpBirthdays.Controls.Add(noBirthdays);
//                }
//                else
//                {
//                    foreach (var birthday in birthdays)
//                    {
//                        AddBirthdayItem(birthday);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading birthdays: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private List<EmployeeBirthday> GetUpcomingBirthdays()
//        {
//            List<EmployeeBirthday> birthdays = new List<EmployeeBirthday>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query = @"SELECT EmployeeID, FullName, DateOfBirth 
//                                   FROM Employees 
//                                   WHERE DateOfBirth IS NOT NULL 
//                                   AND EmploymentStatus = 'Active'
//                                   ORDER BY FullName";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        using (SqlDataReader reader = cmd.ExecuteReader())
//                        {
//                            while (reader.Read())
//                            {
//                                DateTime dob = Convert.ToDateTime(reader["DateOfBirth"]);
//                                birthdays.Add(new EmployeeBirthday
//                                {
//                                    EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
//                                    FullName = reader["FullName"].ToString(),
//                                    DateOfBirth = dob
//                                });
//                            }
//                        }
//                    }
//                }

//                DateTime today = DateTime.Now;
//                foreach (var birthday in birthdays)
//                {
//                    DateTime nextBirthday = new DateTime(today.Year, birthday.DateOfBirth.Month, birthday.DateOfBirth.Day);
//                    if (nextBirthday < today)
//                    {
//                        nextBirthday = nextBirthday.AddYears(1);
//                    }
//                    birthday.NextBirthday = nextBirthday;
//                    birthday.DaysUntil = (nextBirthday - today).Days;
//                }

//                var grouped = birthdays.GroupBy(b => b.NextBirthday.Month).OrderBy(g => g.Key);

//                List<EmployeeBirthday> result = new List<EmployeeBirthday>();
//                int currentMonth = today.Month;

//                var currentMonthBirthdays = birthdays.Where(b => b.NextBirthday.Month == currentMonth).OrderBy(b => b.NextBirthday.Day).ToList();

//                if (currentMonthBirthdays.Count > 0)
//                {
//                    result = currentMonthBirthdays;
//                }
//                else
//                {
//                    foreach (var group in grouped)
//                    {
//                        if (group.Key > currentMonth || (group.Key < currentMonth && today.Year != group.First().NextBirthday.Year))
//                        {
//                            result = group.OrderBy(b => b.NextBirthday.Day).ToList();
//                            break;
//                        }
//                    }

//                    if (result.Count == 0 && grouped.Any())
//                    {
//                        result = grouped.First().OrderBy(b => b.NextBirthday.Day).ToList();
//                    }
//                }

//                return result;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error getting birthdays: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return new List<EmployeeBirthday>();
//            }
//        }

//        private void AddBirthdayItem(EmployeeBirthday birthday)
//        {
//            Panel birthdayPanel = new Panel
//            {
//                Width = flpBirthdays.Width - 30,
//                Height = 70,
//                BackColor = Color.FromArgb(250, 251, 252),
//                Margin = new Padding(5),
//                Padding = new Padding(10)
//            };

//            Label lblDate = new Label
//            {
//                Text = birthday.NextBirthday.ToString("MMM dd"),
//                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
//                ForeColor = Color.FromArgb(155, 89, 182),
//                Location = new Point(10, 10),
//                AutoSize = true
//            };

//            Label lblName = new Label
//            {
//                Text = birthday.FullName,
//                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
//                ForeColor = Color.FromArgb(64, 64, 64),
//                Location = new Point(10, 30),
//                AutoSize = true,
//                MaximumSize = new Size(180, 0)
//            };

//            int age = DateTime.Now.Year - birthday.DateOfBirth.Year;
//            if (birthday.NextBirthday > DateTime.Now)
//            {
//                age++;
//            }

//            Label lblAge = new Label
//            {
//                Text = $"Turning {age}",
//                Font = new Font("Segoe UI", 8F),
//                ForeColor = Color.Gray,
//                Location = new Point(10, 50),
//                AutoSize = true
//            };

//            Label lblDaysUntil = new Label
//            {
//                Text = birthday.DaysUntil == 0 ? "TODAY! 🎉" : $"{birthday.DaysUntil} day{(birthday.DaysUntil != 1 ? "s" : "")}",
//                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
//                ForeColor = birthday.DaysUntil == 0 ? Color.FromArgb(231, 76, 60) : Color.FromArgb(155, 89, 182),
//                Location = new Point(birthdayPanel.Width - 80, 25),
//                AutoSize = true
//            };

//            birthdayPanel.Controls.Add(lblDate);
//            birthdayPanel.Controls.Add(lblName);
//            birthdayPanel.Controls.Add(lblAge);
//            birthdayPanel.Controls.Add(lblDaysUntil);

//            flpBirthdays.Controls.Add(birthdayPanel);
//        }

//        private int GetCurrentQuarter()
//        {
//            int month = DateTime.Now.Month;
//            return (month - 1) / 3 + 1;
//        }

//        private string GetQuarterName(int quarter, int year)
//        {
//            return $"Q{quarter} {year}";
//        }

//        private string GetQuarterMonthRange(int quarter)
//        {
//            switch (quarter)
//            {
//                case 1:
//                    return "January - March";
//                case 2:
//                    return "April - June";
//                case 3:
//                    return "July - September";
//                case 4:
//                    return "October - December";
//                default:
//                    return "";
//            }
//        }

//        private async Task LoadCurrentQuarterHolidaysAsync()
//        {
//            try
//            {
//                DateTime today = DateTime.Now;
//                int currentYear = today.Year;

//                // Determine which quarter to display
//                int displayQuarter = GetQuarterToDisplay(today);
//                int displayYear = currentYear;

//                // If we're displaying Q1 of next year
//                if (displayQuarter == 1 && GetCurrentQuarter() == 4 && IsLastDayOfQuarter(today))
//                {
//                    displayYear++;
//                }

//                System.Diagnostics.Debug.WriteLine($"📅 Loading holidays for Q{displayQuarter} {displayYear}");

//                // Update subtitle
//                lblHolidaysSubtitle.Text = $"{GetQuarterName(displayQuarter, displayYear)} - {GetQuarterMonthRange(displayQuarter)}";

//                flpHolidays.Controls.Clear();

//                // Get all holidays for the year
//                var allHolidays = GetHardcodedPhilippineHolidays(displayYear);

//                // Filter by display quarter
//                var quarterHolidays = allHolidays.Where(h => GetQuarter(h.Date.Month) == displayQuarter).ToList();

//                // Filter out past holidays only if we're in the current quarter
//                var displayHolidays = quarterHolidays;
//                if (displayQuarter == GetCurrentQuarter() && displayYear == currentYear)
//                {
//                    displayHolidays = quarterHolidays.Where(h => h.Date.Date >= today.Date).ToList();
//                }

//                if (displayHolidays.Count == 0)
//                {
//                    Label noHolidays = new Label
//                    {
//                        Text = "No upcoming holidays this quarter",
//                        Font = new Font("Segoe UI", 10F),
//                        ForeColor = Color.Gray,
//                        AutoSize = true,
//                        Padding = new Padding(10)
//                    };
//                    flpHolidays.Controls.Add(noHolidays);
//                }
//                else
//                {
//                    foreach (var holiday in displayHolidays)
//                    {
//                        AddHolidayItem(holiday);
//                    }
//                }

//                System.Diagnostics.Debug.WriteLine($"✓ Loaded {displayHolidays.Count} holidays for Q{displayQuarter}");

//                await Task.CompletedTask;
//            }
//            catch (Exception ex)
//            {
//                flpHolidays.Controls.Clear();
//                Label error = new Label
//                {
//                    Text = "Error loading holidays",
//                    Font = new Font("Segoe UI", 10F),
//                    ForeColor = Color.Red,
//                    AutoSize = true,
//                    Padding = new Padding(10)
//                };
//                flpHolidays.Controls.Add(error);
//                System.Diagnostics.Debug.WriteLine($"❌ Error: {ex.Message}");
//            }
//        }

//        /// <summary>
//        /// Determines which quarter to display based on current date
//        /// If it's the last day of a quarter, show next quarter
//        /// </summary>
//        private int GetQuarterToDisplay(DateTime date)
//        {
//            int currentQuarter = GetCurrentQuarter();

//            if (IsLastDayOfQuarter(date))
//            {
//                // Show next quarter
//                return currentQuarter == 4 ? 1 : currentQuarter + 1;
//            }

//            return currentQuarter;
//        }

//        /// <summary>
//        /// Checks if the given date is the last day of its quarter
//        /// </summary>
//        private bool IsLastDayOfQuarter(DateTime date)
//        {
//            int quarter = GetCurrentQuarter();
//            DateTime lastDayOfQuarter;

//            switch (quarter)
//            {
//                case 1:
//                    lastDayOfQuarter = new DateTime(date.Year, 3, 31);
//                    break;
//                case 2:
//                    lastDayOfQuarter = new DateTime(date.Year, 6, 30);
//                    break;
//                case 3:
//                    lastDayOfQuarter = new DateTime(date.Year, 9, 30);
//                    break;
//                case 4:
//                    lastDayOfQuarter = new DateTime(date.Year, 12, 31);
//                    break;
//                default:
//                    return false;
//            }

//            return date.Date == lastDayOfQuarter.Date;
//        }

//        private int GetQuarter(int month)
//        {
//            return (month - 1) / 3 + 1;
//        }

//        private List<HolidayInfo> GetHardcodedPhilippineHolidays(int year)
//        {
//            var holidays = new List<HolidayInfo>();

//            // Q1 Holidays (January - March)
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 2, 17), Name = "Chinese New Year", IsRegularHoliday = false, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 2, 25), Name = "EDSA People Power", IsRegularHoliday = false, IsLocalHoliday = false });

//            // Q2 Holidays (April - June)
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 4, 2), Name = "Maundy Thursday", IsRegularHoliday = true, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 4, 3), Name = "Good Friday", IsRegularHoliday = true, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 4, 4), Name = "Black Saturday", IsRegularHoliday = false, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 4, 9), Name = "Araw ng Kagitingan", IsRegularHoliday = true, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 5, 1), Name = "Labor Day", IsRegularHoliday = true, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 6, 12), Name = "Independence Day", IsRegularHoliday = true, IsLocalHoliday = false });

//            // Q3 Holidays (July - September)
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 8, 21), Name = "Ninoy Aquino Day", IsRegularHoliday = false, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 8, 31), Name = "National Heroes Day", IsRegularHoliday = true, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 9, 10), Name = "SJDM City Day", IsRegularHoliday = false, IsLocalHoliday = true });

//            // Q4 Holidays (October - December)
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 11, 1), Name = "All Saints' Day", IsRegularHoliday = false, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 11, 2), Name = "All Souls' Day", IsRegularHoliday = false, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 11, 30), Name = "Bonifacio Day", IsRegularHoliday = true, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 12, 8), Name = "Immaculate Conception", IsRegularHoliday = false, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 12, 24), Name = "Christmas Eve", IsRegularHoliday = false, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 12, 25), Name = "Christmas Day", IsRegularHoliday = true, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 12, 30), Name = "Rizal Day", IsRegularHoliday = true, IsLocalHoliday = false });
//            holidays.Add(new HolidayInfo { Date = new DateTime(year, 12, 31), Name = "Last Day of the Year", IsRegularHoliday = false, IsLocalHoliday = false });

//            return holidays.OrderBy(h => h.Date).ToList();
//        }

//        private void AddHolidayItem(HolidayInfo holiday)
//        {
//            Panel holidayPanel = new Panel
//            {
//                Width = flpHolidays.Width - 35,
//                Height = 70,
//                BackColor = Color.FromArgb(250, 251, 252),
//                Margin = new Padding(5),
//                Padding = new Padding(10)
//            };

//            bool isPast = holiday.Date.Date < DateTime.Now.Date;
//            Color dateColor = isPast ? Color.Gray : (holiday.IsRegularHoliday ? Color.FromArgb(231, 76, 60) : Color.FromArgb(52, 152, 219));
//            Color nameColor = isPast ? Color.Gray : Color.FromArgb(64, 64, 64);

//            Label lblDate = new Label
//            {
//                Text = holiday.Date.ToString("MMM dd"),
//                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
//                ForeColor = dateColor,
//                Location = new Point(10, 10),
//                AutoSize = true
//            };

//            Label lblName = new Label
//            {
//                Text = holiday.Name,
//                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
//                ForeColor = nameColor,
//                Location = new Point(10, 30),
//                AutoSize = true,
//                MaximumSize = new Size(150, 0)
//            };

//            Label lblType = new Label
//            {
//                Text = holiday.IsLocalHoliday ? "Local Holiday" : (holiday.IsRegularHoliday ? "Regular Holiday" : "Special Holiday"),
//                Font = new Font("Segoe UI", 8F),
//                ForeColor = Color.Gray,
//                Location = new Point(10, 50),
//                AutoSize = true
//            };

//            int daysUntil = (holiday.Date - DateTime.Now).Days;
//            string daysText = "";
//            Color daysColor = Color.FromArgb(52, 152, 219);

//            if (isPast)
//            {
//                daysText = "Past";
//                daysColor = Color.Gray;
//            }
//            else if (daysUntil == 0)
//            {
//                daysText = "TODAY";
//                daysColor = Color.FromArgb(231, 76, 60);
//            }
//            else
//            {
//                daysText = $"{daysUntil} day{(daysUntil != 1 ? "s" : "")}";
//            }

//            Label lblDaysUntil = new Label
//            {
//                Text = daysText,
//                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
//                ForeColor = daysColor,
//                Location = new Point(holidayPanel.Width - 70, 25),
//                AutoSize = true
//            };

//            holidayPanel.Controls.Add(lblDate);
//            holidayPanel.Controls.Add(lblName);
//            holidayPanel.Controls.Add(lblType);
//            holidayPanel.Controls.Add(lblDaysUntil);

//            flpHolidays.Controls.Add(holidayPanel);
//        }

//        private void LoadDashboardData()
//        {
//            try
//            {
//                LoadStatistics();
//                LoadTodayAttendance();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading dashboard data: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void LoadStatistics()
//        {
//            int totalEmployees = GetTotalEmployees();
//            int presentToday = GetPresentToday();
//            int absentToday = GetAbsentToday();
//            int lateToday = GetLateToday();
//            int onTimeToday = GetOnTimeToday();

//            lblTotalEmployeesValue.Text = totalEmployees.ToString();
//            lblPresentValue.Text = presentToday.ToString();
//            lblAbsentValue.Text = absentToday.ToString();
//            lblLateValue.Text = lateToday.ToString();
//            lblOnTimeValue.Text = onTimeToday.ToString();
//        }

//        private int GetTotalEmployees()
//        {
//            int count = 0;
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = "SELECT COUNT(*) FROM Employees WHERE EmploymentStatus = 'Active'";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        count = (int)cmd.ExecuteScalar();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error getting total employees: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            return count;
//        }

//        private int GetPresentToday()
//        {
//            int count = 0;
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = @"SELECT COUNT(DISTINCT EmployeeID) 
//                                   FROM Attendance 
//                                   WHERE CAST(AttendanceDate AS DATE) = CAST(GETDATE() AS DATE)
//                                   AND Status IN ('Present', 'Late', 'Undertime')";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        count = (int)cmd.ExecuteScalar();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error getting present count: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            return count;
//        }

//        private int GetAbsentToday()
//        {
//            return GetTotalEmployees() - GetPresentToday();
//        }

//        private int GetLateToday()
//        {
//            int count = 0;
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = @"SELECT COUNT(*) 
//                                   FROM Attendance 
//                                   WHERE CAST(AttendanceDate AS DATE) = CAST(GETDATE() AS DATE)
//                                   AND IsLate = 1";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        count = (int)cmd.ExecuteScalar();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error getting late count: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            return count;
//        }

//        private int GetOnTimeToday()
//        {
//            return GetPresentToday() - GetLateToday();
//        }

//        private void LoadTodayAttendance()
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = @"SELECT 
//                                a.EmployeeID AS [Employee ID],
//                                e.FullName AS [Employee Name],
//                                CONVERT(VARCHAR, a.TimeIn, 108) AS [Time In],
//                                CONVERT(VARCHAR, a.TimeOut, 108) AS [Time Out],
//                                CASE 
//                                    WHEN a.TimeOut IS NULL THEN 'In Progress'
//                                    ELSE CAST(CAST(a.TotalHoursWorked AS INT) AS VARCHAR) + 'h ' + 
//                                         CAST(CAST((a.TotalHoursWorked - CAST(a.TotalHoursWorked AS INT)) * 60 AS INT) AS VARCHAR) + 'm'
//                                END AS [Hours Worked],
//                                a.Status
//                            FROM Attendance a
//                            INNER JOIN Employees e ON a.EmployeeID = e.EmployeeID
//                            WHERE CAST(a.AttendanceDate AS DATE) = CAST(GETDATE() AS DATE)
//                            ORDER BY a.TimeIn DESC";

//                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
//                    {
//                        DataTable dt = new DataTable();
//                        adapter.Fill(dt);
//                        dgvAttendance.DataSource = dt;

//                        if (dt.Rows.Count > 0)
//                        {
//                            StyleDataGridView();
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error loading today's attendance: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void StyleDataGridView()
//        {
//            if (dgvAttendance.Columns.Count > 0)
//            {
//                dgvAttendance.Columns["Employee ID"].Width = 100;
//                dgvAttendance.Columns["Employee Name"].Width = 200;
//                dgvAttendance.Columns["Time In"].Width = 120;
//                dgvAttendance.Columns["Time Out"].Width = 120;
//                dgvAttendance.Columns["Hours Worked"].Width = 120;
//                dgvAttendance.Columns["Status"].Width = 100;

//                foreach (DataGridViewRow row in dgvAttendance.Rows)
//                {
//                    if (row.Cells["Status"].Value != null)
//                    {
//                        string status = row.Cells["Status"].Value.ToString();

//                        switch (status.ToLower())
//                        {
//                            case "late":
//                                row.Cells["Status"].Style.BackColor = Color.FromArgb(255, 243, 205);
//                                row.Cells["Status"].Style.ForeColor = Color.FromArgb(241, 196, 15);
//                                break;
//                            case "undertime":
//                                row.Cells["Status"].Style.BackColor = Color.FromArgb(255, 235, 235);
//                                row.Cells["Status"].Style.ForeColor = Color.FromArgb(231, 76, 60);
//                                break;
//                            case "present":
//                                row.Cells["Status"].Style.BackColor = Color.FromArgb(230, 247, 236);
//                                row.Cells["Status"].Style.ForeColor = Color.FromArgb(46, 204, 113);
//                                break;
//                            case "absent":
//                                row.Cells["Status"].Style.BackColor = Color.FromArgb(245, 245, 245);
//                                row.Cells["Status"].Style.ForeColor = Color.FromArgb(149, 165, 166);
//                                break;
//                        }
//                    }
//                }
//            }
//        }

//        private void UpdateDateTime()
//        {
//            lblDateTime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm tt");
//        }

//        private void timerDateTime_Tick(object sender, EventArgs e)
//        {
//            UpdateDateTime();
//        }

//        private void txtSearchAttendance_TextChanged(object sender, EventArgs e)
//        {
//            string searchText = txtSearchAttendance.Text.ToLower();

//            if (dgvAttendance.DataSource is DataTable dt)
//            {
//                DataView dv = dt.DefaultView;
//                dv.RowFilter = $"[Employee Name] LIKE '%{searchText}%' OR [Employee ID] LIKE '%{searchText}%'";
//            }
//        }

//        private void btnRefreshAttendance_Click(object sender, EventArgs e)
//        {
//            LoadStatistics();
//            LoadTodayAttendance();
//            UpdateLastRefreshTime();

//            // Visual feedback
//            btnRefreshAttendance.Text = "✓ Refreshed";
//            System.Windows.Forms.Timer resetTimer = new System.Windows.Forms.Timer();
//            resetTimer.Interval = 1500;
//            resetTimer.Tick += (s, args) =>
//            {
//                btnRefreshAttendance.Text = "🔄 Refresh";
//                resetTimer.Stop();
//                resetTimer.Dispose();
//            };
//            resetTimer.Start();
//        }

//        //protected override void Dispose(bool disposing)
//        //{
//        //    if (disposing)
//        //    {
//        //        if (components != null)
//        //            components.Dispose();

//        //        if (autoRefreshTimer != null)
//        //        {
//        //            autoRefreshTimer.Stop();
//        //            autoRefreshTimer.Dispose();
//        //        }
//        //    }
//        //    base.Dispose(disposing);
//        //}

//        public async void RefreshDashboard()
//        {
//            LoadDashboardData();
//            await LoadCurrentQuarterHolidaysAsync();
//            LoadUpcomingBirthdays();
//        }
//    }

//    [Obsolete("Use Services.Holiday instead")]
//    public class Holiday
//    {
//        public DateTime Date { get; set; }
//        public string Name { get; set; }
//        public bool IsRegularHoliday { get; set; }
//        public bool IsLocalHoliday { get; set; }
//    }

//    public class HolidayInfo
//    {
//        public DateTime Date { get; set; }
//        public string Name { get; set; }
//        public bool IsRegularHoliday { get; set; }
//        public bool IsLocalHoliday { get; set; }
//    }

//    public class EmployeeBirthday
//    {
//        public int EmployeeID { get; set; }
//        public string FullName { get; set; }
//        public DateTime DateOfBirth { get; set; }
//        public DateTime NextBirthday { get; set; }
//        public int DaysUntil { get; set; }
//    }
//}





using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class Dashboard : UserControl
    {
        private readonly string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            @"Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;" +
            @"Integrated Security=True;MultipleActiveResultSets=True;";

        private System.Windows.Forms.Timer autoRefreshTimer;
        private DataTable fullAttendanceTable;
        private DateTime selectedDate = DateTime.Today;   // single selected date for attendance
        private string currentWeekFrom = "";
        private string currentWeekTo = "";
        private List<DaySlot> weeklySlots = new List<DaySlot>();

        public Dashboard()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.ResizeRedraw, true);
            InitAutoRefresh();
            SetChartWeekDefaults();
        }

        // ── LOAD ─────────────────────────────────────────────────────────────
        private async void Dashboard_Load(object sender, EventArgs e)
        {
            UpdateClock();
            LoadStatCards(selectedDate);
            LoadAttendanceTable(selectedDate);
            BuildWeeklyChart();
            LoadHolidays();
            LoadBirthdays();
            autoRefreshTimer.Start();
            await Task.CompletedTask;
        }

        // ── CLOCK ────────────────────────────────────────────────────────────
        private void timerClock_Tick(object sender, EventArgs e) => UpdateClock();
        private void UpdateClock()
        {
            var now = DateTime.Now;
            lblDateTime.Text = now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
        }

        // ── AUTO-REFRESH ─────────────────────────────────────────────────────
        private void InitAutoRefresh()
        {
            autoRefreshTimer = new System.Windows.Forms.Timer { Interval = 30000 }; // 30s
            autoRefreshTimer.Tick += (s, e) =>
            {
                LoadStatCards(selectedDate);
                LoadAttendanceTable(selectedDate);
                lblLastRefresh.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
            };
        }

        // ── DATE PICKER (attendance date selection) ───────────────────────────
        private void dtpAttendanceDate_ValueChanged(object sender, EventArgs e)
        {
            selectedDate = dtpAttendanceDate.Value.Date;
            LoadStatCards(selectedDate);
            LoadAttendanceTable(selectedDate);
            UpdateAttendanceDateLabel();
        }

        private void UpdateAttendanceDateLabel()
        {
            bool isToday = selectedDate == DateTime.Today;
            lblAttDateDisplay.Text = isToday
                ? $"Today  —  {selectedDate:dddd, MMMM dd, yyyy}"
                : selectedDate.ToString("dddd, MMMM dd, yyyy");
            lblAttDateDisplay.ForeColor = isToday
                ? Color.FromArgb(46, 204, 113)
                : Color.FromArgb(94, 148, 255);
        }

        // ── STAT CARDS ───────────────────────────────────────────────────────
        private void LoadStatCards(DateTime date)
        {
            string dateParam = date.ToString("yyyy-MM-dd");
            int total = DbScalar("SELECT COUNT(*) FROM Employees WHERE EmploymentStatus='Active'");
            int present = DbScalarParam(
                "SELECT COUNT(DISTINCT EmployeeID) FROM Attendance WHERE CAST(AttendanceDate AS DATE)=@d AND TimeIn IS NOT NULL",
                "@d", dateParam);
            int late = DbScalarParam(
                "SELECT COUNT(*) FROM Attendance WHERE CAST(AttendanceDate AS DATE)=@d AND TimeIn IS NOT NULL AND CAST(TimeIn AS TIME)>'08:00:00' AND CAST(TimeIn AS TIME)<='09:00:00'",
                "@d", dateParam);
            int onTime = DbScalarParam(
                "SELECT COUNT(*) FROM Attendance WHERE CAST(AttendanceDate AS DATE)=@d AND TimeIn IS NOT NULL AND CAST(TimeIn AS TIME)>='07:00:00' AND CAST(TimeIn AS TIME)<='08:00:00'",
                "@d", dateParam);
            int absent = Math.Max(0, total - present);

            lblValTotal.Text = total.ToString();
            lblValPresent.Text = present.ToString();
            lblValAbsent.Text = absent.ToString();
            lblValLate.Text = late.ToString();
            lblValOnTime.Text = onTime.ToString();
        }

        // ── STAT CARD CLICK → filter grid ────────────────────────────────────
        private string currentStatusFilter = ""; // "", "Present", "Late", "Absent"

        private void CardPanel_Click(object sender, EventArgs e)
        {
            if (!(sender is Panel card)) return;
            string status = card.Tag?.ToString() ?? "";

            // Toggle: clicking same card again clears filter
            if (currentStatusFilter == status)
            {
                currentStatusFilter = "";
            }
            else
            {
                currentStatusFilter = status;
            }

            // Highlight active card
            HighlightActiveCard(currentStatusFilter);
            ApplyTableFilter(txtSearch.Text, currentStatusFilter);
        }

        private void HighlightActiveCard(string status)
        {
            foreach (var kv in statCards)
            {
                bool active = kv.Key == status && !string.IsNullOrEmpty(status);
                kv.Value.BackColor = active ? Color.FromArgb(245, 248, 255) : Color.White;
            }
        }

        // statCards populated in designer: Tag → Panel
        private Dictionary<string, Panel> statCards = new Dictionary<string, Panel>();

        // ── ATTENDANCE TABLE ─────────────────────────────────────────────────
        private void LoadAttendanceTable(DateTime date)
        {
            currentStatusFilter = "";
            HighlightActiveCard("");
            string sql = @"
                SELECT
                    a.EmployeeID                            AS [Emp ID],
                    e.FullName                              AS [Employee Name],
                    CONVERT(VARCHAR,a.TimeIn, 108)          AS [Time In],
                    CONVERT(VARCHAR,a.TimeOut,108)          AS [Time Out],
                    CASE WHEN a.TimeOut IS NULL THEN 'In Progress'
                         ELSE CAST(CAST(a.TotalHoursWorked AS INT) AS VARCHAR)+'h '+
                              CAST(CAST((a.TotalHoursWorked-CAST(a.TotalHoursWorked AS INT))*60 AS INT) AS VARCHAR)+'m'
                    END AS [Hours Worked],
                    a.Status
                FROM Attendance a
                INNER JOIN Employees e ON a.EmployeeID=e.EmployeeID
                WHERE CAST(a.AttendanceDate AS DATE)=@d
                ORDER BY a.TimeIn DESC";
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@d", date.ToString("yyyy-MM-dd"));
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    fullAttendanceTable = dt;
                    ApplyTableFilter("", "");
                }
            }
            catch (Exception ex) { ShowDbError("attendance", ex); }
        }

        private void ApplyTableFilter(string search, string statusFilter)
        {
            if (fullAttendanceTable == null) return;
            var q = search.Trim().ToLower();

            var filters = new List<string>();
            if (!string.IsNullOrEmpty(statusFilter))
            {
                if (statusFilter == "Absent")
                    filters.Add("[Status]='Absent'");
                else if (statusFilter == "Present")
                    filters.Add("([Status]='Present' OR [Status]='In Progress')");
                else
                    filters.Add($"[Status]='{statusFilter}'");
            }
            if (!string.IsNullOrEmpty(q))
                filters.Add($"[Employee Name] LIKE '%{q}%'");

            fullAttendanceTable.DefaultView.RowFilter = string.Join(" AND ", filters);
            dgvAttendance.DataSource = fullAttendanceTable.DefaultView.ToTable();
            StyleGrid();

            // Update grid title to reflect filter
            string title = string.IsNullOrEmpty(statusFilter)
                ? "All Employees"
                : statusFilter + " Employees";
            lblGridTitle.Text = title + $"  ({dgvAttendance.Rows.Count})";
        }

        private void StyleGrid()
        {
            if (dgvAttendance.Columns.Count == 0) return;
            foreach (DataGridViewRow row in dgvAttendance.Rows)
            {
                var cell = row.Cells["Status"];
                if (cell?.Value == null) continue;
                switch (cell.Value.ToString().ToLower())
                {
                    case "present": cell.Style.BackColor = Color.FromArgb(230, 249, 238); cell.Style.ForeColor = Color.FromArgb(39, 174, 96); break;
                    case "late": cell.Style.BackColor = Color.FromArgb(254, 250, 230); cell.Style.ForeColor = Color.FromArgb(212, 160, 23); break;
                    case "absent": cell.Style.BackColor = Color.FromArgb(253, 236, 234); cell.Style.ForeColor = Color.FromArgb(192, 57, 43); break;
                    case "in progress": cell.Style.BackColor = Color.FromArgb(238, 242, 255); cell.Style.ForeColor = Color.FromArgb(94, 148, 255); break;
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) =>
            ApplyTableFilter(txtSearch.Text, currentStatusFilter);

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStatCards(selectedDate);
            LoadAttendanceTable(selectedDate);
            lblLastRefresh.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
            btnRefresh.Text = "✓  Refreshed";
            var t = new System.Windows.Forms.Timer { Interval = 1500 };
            t.Tick += (s, _) => { btnRefresh.Text = "↺  Refresh"; t.Stop(); t.Dispose(); };
            t.Start();
        }

        // ── CHART DATE RANGE ─────────────────────────────────────────────────
        private void SetChartWeekDefaults()
        {
            var today = DateTime.Today;
            int diff = (int)today.DayOfWeek;
            var sun = today.AddDays(-diff);
            currentWeekFrom = sun.ToString("yyyy-MM-dd");
            currentWeekTo = sun.AddDays(6).ToString("yyyy-MM-dd");
        }

        private void btnApplyRange_Click(object sender, EventArgs e) => ApplyChartRange();

        private void ApplyChartRange()
        {
            var from = dtpFrom.Value.Date;
            var to = dtpTo.Value.Date;
            if (from > to) { MessageBox.Show("Start date must be ≤ end date."); return; }
            currentWeekFrom = from.ToString("yyyy-MM-dd");
            currentWeekTo = to.ToString("yyyy-MM-dd");
            int wk = GetWeekNumber(from);
            string badge = $"{from:MMM d} – {to:MMM d, yyyy}  ·  Week {wk}";
            lblChartRangeBadge.Text = badge;
            BuildWeeklyChart();
        }

        private static int GetWeekNumber(DateTime d)
        {
            int day = (int)d.DayOfWeek; if (day == 0) day = 7;
            var thu = d.AddDays(4 - day);
            return (int)Math.Ceiling(((thu - new DateTime(thu.Year, 1, 1)).TotalDays + 1) / 7.0);
        }

        // ── CHARTS ───────────────────────────────────────────────────────────
        private void BuildWeeklyChart()
        {
            if (string.IsNullOrEmpty(currentWeekFrom)) return;
            weeklySlots = FetchWeeklySlots(DateTime.Parse(currentWeekFrom), DateTime.Parse(currentWeekTo));
            pnlDonut.Invalidate();
            pnlBarChart.Invalidate();
        }

        private List<DaySlot> FetchWeeklySlots(DateTime from, DateTime to)
        {
            var result = new List<DaySlot>();
            var days = new List<DateTime>();
            for (var d = from; d <= to; d = d.AddDays(1)) days.Add(d);

            // Build holiday set — but only treat as holiday if NO attendance records exist that day
            var holidayDates = GetHardcodedHolidays(from.Year)
                               .Concat(GetHardcodedHolidays(to.Year))
                               .Select(h => h.Date.Date).ToHashSet();

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand(@"
                        SELECT a.AttendanceDate, a.Status, COUNT(*) AS Cnt
                        FROM Attendance a
                        WHERE a.AttendanceDate BETWEEN @from AND @to
                        GROUP BY a.AttendanceDate, a.Status", conn);
                    cmd.Parameters.AddWithValue("@from", from);
                    cmd.Parameters.AddWithValue("@to", to);
                    var lookup = new Dictionary<DateTime, Dictionary<string, int>>();
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            var dt2 = Convert.ToDateTime(r["AttendanceDate"]).Date;
                            var st = r["Status"].ToString();
                            var cn = Convert.ToInt32(r["Cnt"]);
                            if (!lookup.ContainsKey(dt2)) lookup[dt2] = new Dictionary<string, int>();
                            lookup[dt2][st] = cn;
                        }

                    foreach (var day in days)
                    {
                        bool hasAttendance = lookup.ContainsKey(day.Date);
                        // Only mark as holiday if it IS a holiday date AND no attendance records
                        bool isHol = holidayDates.Contains(day.Date) && !hasAttendance;
                        int p = 0, l = 0, a2 = 0;
                        if (!isHol && hasAttendance)
                        {
                            lookup[day.Date].TryGetValue("Present", out p);
                            lookup[day.Date].TryGetValue("Late", out l);
                            lookup[day.Date].TryGetValue("Absent", out a2);
                        }
                        result.Add(new DaySlot { Date = day, Present = p, Late = l, Absent = a2, IsHoliday = isHol });
                    }
                }
            }
            catch
            {
                foreach (var day in days)
                    result.Add(new DaySlot { Date = day, IsHoliday = holidayDates.Contains(day.Date) });
            }
            return result;
        }

        // ── DONUT CHART ───────────────────────────────────────────────────────
        private void pnlDonut_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            int totalP = weeklySlots.Sum(d => d.Present);
            int totalL = weeklySlots.Sum(d => d.Late);
            int totalA = weeklySlots.Sum(d => d.Absent);
            int totalH = weeklySlots.Count(d => d.IsHoliday) * Math.Max(1,
                DbScalar("SELECT COUNT(*) FROM Employees WHERE EmploymentStatus='Active'"));

            var slices = new[]
            {
                new { Label="Present", Count=totalP, C=Color.FromArgb(46,204,113) },
                new { Label="Late",    Count=totalL, C=Color.FromArgb(241,196,15) },
                new { Label="Absent",  Count=totalA, C=Color.FromArgb(231,76,60)  },
                new { Label="Holiday", Count=totalH, C=Color.FromArgb(94,148,255) },
            };
            int total = slices.Sum(s => s.Count); if (total == 0) total = 1;

            int r1 = Math.Max(30, Math.Min(pnlDonut.Width / 2 - 8, pnlDonut.Height / 2 - 8));
            int r2 = (int)(r1 * 0.56f);
            int cx = r1 + 8, cy = pnlDonut.Height / 2;

            float angle = -90f;
            foreach (var sl in slices)
            {
                float sweep = Math.Max(0.5f, (float)sl.Count / total * 360f);
                using (var br = new SolidBrush(sl.C))
                    g.FillPie(br, cx - r1, cy - r1, r1 * 2, r1 * 2, angle, sweep);
                angle += sweep;
            }
            using (var br = new SolidBrush(Color.White))
                g.FillEllipse(br, cx - r2, cy - r2, r2 * 2, r2 * 2);

            using (var fN = new Font("Segoe UI", 13f, FontStyle.Bold))
            using (var fS = new Font("Segoe UI", 7f))
            using (var bD = new SolidBrush(Color.FromArgb(26, 26, 26)))
            using (var bG = new SolidBrush(Color.FromArgb(122, 128, 153)))
            {
                string num = (totalP + totalL).ToString();
                var s1 = g.MeasureString(num, fN);
                var s2 = g.MeasureString("present", fS);
                g.DrawString(num, fN, bD, cx - s1.Width / 2, cy - s1.Height / 2 - 4);
                g.DrawString("present", fS, bG, cx - s2.Width / 2, cy + 6);
            }

            // Legend
            int lx = cx + r1 + 16, ly = cy - slices.Length * 30 / 2;
            using (var fL = new Font("Segoe UI", 8.5f))
            using (var fV = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var bG = new SolidBrush(Color.FromArgb(122, 128, 153)))
            using (var bD = new SolidBrush(Color.FromArgb(26, 26, 26)))
            {
                foreach (var sl in slices)
                {
                    using (var br = new SolidBrush(sl.C))
                        g.FillRectangle(br, lx, ly + 4, 10, 10);
                    g.DrawString(sl.Label, fL, bG, lx + 14, ly);
                    int pct = (int)Math.Round((double)sl.Count / total * 100);
                    g.DrawString($"{sl.Count}  ({pct}%)", fV, bD, lx + 14, ly + 14);
                    ly += 30;
                }
            }
        }

        // ── BAR CHART ─────────────────────────────────────────────────────────
        private void pnlBarChart_Paint(object sender, PaintEventArgs e)
        {
            if (weeklySlots == null || weeklySlots.Count == 0) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            int n = weeklySlots.Count;
            int padL = 10, padR = 10, padT = 22, padB = 34;
            int barArea = pnlBarChart.Width - padL - padR;
            int barH = pnlBarChart.Height - padT - padB;
            int barW = Math.Max(8, barArea / n - 6);
            int gap = n > 1 ? (barArea - barW * n) / (n - 1) : 0;
            int totEmp = Math.Max(1, DbScalar("SELECT COUNT(*) FROM Employees WHERE EmploymentStatus='Active'"));

            using (var fLbl = new Font("Segoe UI", 7.5f))
            using (var fPct = new Font("Segoe UI", 7f, FontStyle.Bold))
            using (var bGr = new SolidBrush(Color.FromArgb(122, 128, 153)))
            {
                for (int i = 0; i < n; i++)
                {
                    var day = weeklySlots[i];
                    int x = padL + i * (barW + gap);

                    using (var br = new SolidBrush(Color.FromArgb(238, 242, 248)))
                        g.FillRectangle(br, x, padT, barW, barH);

                    if (day.IsHoliday)
                    {
                        using (var br = new SolidBrush(Color.FromArgb(221, 232, 244)))
                            g.FillRectangle(br, x, padT, barW, barH);
                        using (var fH = new Font("Segoe UI", 7f, FontStyle.Bold))
                        using (var bB = new SolidBrush(Color.FromArgb(94, 148, 255)))
                        { var sz = g.MeasureString("H", fH); g.DrawString("H", fH, bB, x + barW / 2f - sz.Width / 2, padT + barH / 2f - sz.Height / 2); }
                    }
                    else
                    {
                        int att = day.Present + day.Late;
                        int rate = (int)Math.Round((double)att / totEmp * 100);
                        int pxTot = Math.Max(att > 0 ? 4 : 0, (int)((double)att / totEmp * barH));
                        int pxL = (int)((double)day.Late / totEmp * barH);
                        int pxP = Math.Max(0, pxTot - pxL);
                        int top = padT + barH - pxTot;

                        if (pxP > 0) using (var br = new SolidBrush(Color.FromArgb(46, 204, 113))) g.FillRectangle(br, x, top, barW, pxP);
                        if (pxL > 0) using (var br = new SolidBrush(Color.FromArgb(241, 196, 15))) g.FillRectangle(br, x, top + pxP, barW, pxL);

                        if (att > 0)
                        {
                            var rc = rate >= 87 ? Color.FromArgb(46, 204, 113) : rate >= 62 ? Color.FromArgb(241, 196, 15) : Color.FromArgb(231, 76, 60);
                            using (var bR = new SolidBrush(rc))
                            { var sz = g.MeasureString(rate + "%", fPct); g.DrawString(rate + "%", fPct, bR, x + barW / 2f - sz.Width / 2, top - 15); }
                        }
                    }

                    var szD = g.MeasureString(day.Date.ToString("ddd"), fLbl);
                    var szN = g.MeasureString(day.Date.Day.ToString(), fLbl);
                    g.DrawString(day.Date.ToString("ddd"), fLbl, bGr, x + barW / 2f - szD.Width / 2, padT + barH + 3);
                    g.DrawString(day.Date.Day.ToString(), fLbl, bGr, x + barW / 2f - szN.Width / 2, padT + barH + 14);
                }
            }
        }

        // ── HOLIDAYS ─────────────────────────────────────────────────────────
        private void LoadHolidays()
        {
            flpHolidays.Controls.Clear();
            var today = DateTime.Today;
            // Only show FUTURE holidays (strictly > today to exclude already-passed)
            var list = GetHardcodedHolidays(today.Year)
                       .Concat(GetHardcodedHolidays(today.Year + 1))
                       .Where(h => h.Date.Date >= today)   // >= keeps today, remove = for strictly future
                       .OrderBy(h => h.Date)
                       .Take(7).ToList();

            if (!list.Any())
            {
                flpHolidays.Controls.Add(new Label
                {
                    Text = "No upcoming holidays",
                    ForeColor = Color.FromArgb(122, 128, 153),
                    Font = new Font("Segoe UI", 9f),
                    AutoSize = true,
                    Padding = new Padding(8)
                });
                return;
            }
            foreach (var h in list) AddHolidayItem(h, today);
        }

        private void AddHolidayItem(HolidayInfo h, DateTime today)
        {
            int daysUntil = (h.Date.Date - today).Days;
            var dateColor = h.IsRegularHoliday ? Color.FromArgb(231, 76, 60) : Color.FromArgb(94, 148, 255);
            string daysText = daysUntil == 0 ? "TODAY" : daysUntil + "d";

            int pw = flpHolidays.ClientSize.Width - 10;
            if (pw < 10) pw = 260;

            var pnl = new Panel { Width = pw, Height = 56, BackColor = Color.White, Margin = new Padding(0, 0, 0, 1) };
            pnl.Paint += (s, ev) =>
                ev.Graphics.DrawLine(new Pen(Color.FromArgb(240, 241, 243)), 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);

            // Date badge
            var badge = new Panel { Width = 42, Height = 42, Location = new Point(10, 7), BackColor = Color.FromArgb(245, 246, 250) };
            badge.Paint += (s, ev) =>
            {
                badge.Region = RoundedRegion(badge, 6);
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                string mon = h.Date.ToString("MMM").ToUpper();
                string day2 = h.Date.Day.ToString();
                using (var fm = new Font("Segoe UI", 6.5f, FontStyle.Bold))
                using (var fd = new Font("Segoe UI", 13f, FontStyle.Bold))
                using (var br = new SolidBrush(dateColor))
                {
                    var sm = ev.Graphics.MeasureString(mon, fm);
                    var sd = ev.Graphics.MeasureString(day2, fd);
                    ev.Graphics.DrawString(mon, fm, br, 21 - sm.Width / 2, 4);
                    ev.Graphics.DrawString(day2, fd, br, 21 - sd.Width / 2, 16);
                }
            };

            pnl.Controls.Add(badge);
            pnl.Controls.Add(new Label
            {
                Text = h.Name,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 55, 70),
                BackColor = Color.Transparent,
                Location = new Point(60, 8),
                AutoSize = false,
                Size = new Size(pw - 120, 18)
            });
            string typeStr = h.IsLocalHoliday ? "Local Holiday"
                           : h.IsRegularHoliday ? "Regular Holiday" : "Special Holiday";
            pnl.Controls.Add(new Label
            {
                Text = typeStr,
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.FromArgb(150, 155, 175),
                BackColor = Color.Transparent,
                Location = new Point(60, 28),
                AutoSize = true
            });

            var lblD = new Label
            {
                Text = daysText,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = daysUntil == 0 ? Color.FromArgb(231, 76, 60) : Color.FromArgb(122, 128, 153),
                BackColor = Color.Transparent,
                AutoSize = true
            };
            pnl.Controls.Add(lblD);
            lblD.Location = new Point(pw - lblD.PreferredWidth - 10, 20);
            flpHolidays.Controls.Add(pnl);
        }

        // ── BIRTHDAYS ────────────────────────────────────────────────────────
        private void LoadBirthdays()
        {
            flpBirthdays.Controls.Clear();
            var today = DateTime.Today;
            var list = FetchBirthdays(today);
            if (!list.Any())
            {
                flpBirthdays.Controls.Add(new Label
                {
                    Text = "No upcoming birthdays",
                    ForeColor = Color.FromArgb(122, 128, 153),
                    Font = new Font("Segoe UI", 9f),
                    AutoSize = true,
                    Padding = new Padding(8)
                });
                return;
            }
            foreach (var b in list) AddBirthdayItem(b);
        }

        private List<EmployeeBirthday> FetchBirthdays(DateTime today)
        {
            var result = new List<EmployeeBirthday>();
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var rdr = new SqlCommand(
                        "SELECT EmployeeID,FullName,DateOfBirth FROM Employees WHERE DateOfBirth IS NOT NULL AND EmploymentStatus='Active'", conn).ExecuteReader())
                        while (rdr.Read())
                        {
                            var dob = Convert.ToDateTime(rdr["DateOfBirth"]);
                            DateTime next;
                            try { next = new DateTime(today.Year, dob.Month, dob.Day); }
                            catch { next = new DateTime(today.Year, dob.Month, 28); }
                            if (next.Date < today) next = next.AddYears(1);
                            result.Add(new EmployeeBirthday
                            {
                                EmployeeID = Convert.ToInt32(rdr["EmployeeID"]),
                                FullName = rdr["FullName"].ToString(),
                                DateOfBirth = dob,
                                NextBirthday = next,
                                DaysUntil = (next.Date - today).Days
                            });
                        }
                }
            }
            catch (Exception ex) { ShowDbError("birthdays", ex); }
            return result.OrderBy(b => b.DaysUntil).Take(5).ToList();
        }

        private void AddBirthdayItem(EmployeeBirthday b)
        {
            int pw = flpBirthdays.ClientSize.Width - 10;
            if (pw < 10) pw = 260;

            var pnl = new Panel { Width = pw, Height = 54, BackColor = Color.White, Margin = new Padding(0, 0, 0, 1) };
            pnl.Paint += (s, ev) =>
                ev.Graphics.DrawLine(new Pen(Color.FromArgb(240, 241, 243)), 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);

            var av = new Panel { Width = 36, Height = 36, Location = new Point(10, 9) };
            av.Paint += (s, ev) =>
            {
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(Color.FromArgb(155, 89, 182))) ev.Graphics.FillEllipse(br, 0, 0, 35, 35);
                string ini = new string(b.FullName.Split(' ').Where(p => p.Length > 0).Select(p => p[0]).Take(2).ToArray());
                using (var f = new Font("Segoe UI", 11f, FontStyle.Bold)) using (var br = new SolidBrush(Color.White))
                { var sz = ev.Graphics.MeasureString(ini, f); ev.Graphics.DrawString(ini, f, br, 18 - sz.Width / 2, 18 - sz.Height / 2); }
            };
            pnl.Controls.Add(av);
            pnl.Controls.Add(new Label
            {
                Text = b.FullName,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 55, 70),
                BackColor = Color.Transparent,
                Location = new Point(52, 8),
                AutoSize = false,
                Size = new Size(pw - 130, 16)
            });
            int age = b.NextBirthday.Year - b.DateOfBirth.Year;
            pnl.Controls.Add(new Label
            {
                Text = $"{b.NextBirthday:MMM dd} · Turning {age}",
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.FromArgb(150, 155, 175),
                BackColor = Color.Transparent,
                Location = new Point(52, 27),
                AutoSize = true
            });

            string daysText = b.DaysUntil == 0 ? "TODAY! 🎉" : $"{b.DaysUntil}d";
            var daysColor = b.DaysUntil == 0 ? Color.FromArgb(231, 76, 60) : Color.FromArgb(155, 89, 182);
            var lblD = new Label
            {
                Text = daysText,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = daysColor,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            pnl.Controls.Add(lblD);
            lblD.Location = new Point(pw - lblD.PreferredWidth - 10, 20);
            flpBirthdays.Controls.Add(pnl);
        }

        // ── PH HOLIDAYS LIST ─────────────────────────────────────────────────
        private List<HolidayInfo> GetHardcodedHolidays(int yr) => new List<HolidayInfo>
        {
            new HolidayInfo{Date=new DateTime(yr,1,1),  Name="New Year's Day",       IsRegularHoliday=true},
            new HolidayInfo{Date=new DateTime(yr,2,25), Name="EDSA People Power",     IsRegularHoliday=false},
            new HolidayInfo{Date=new DateTime(yr,4,9),  Name="Araw ng Kagitingan",    IsRegularHoliday=true},
            new HolidayInfo{Date=new DateTime(yr,5,1),  Name="Labor Day",             IsRegularHoliday=true},
            new HolidayInfo{Date=new DateTime(yr,6,12), Name="Independence Day",      IsRegularHoliday=true},
            new HolidayInfo{Date=new DateTime(yr,8,21), Name="Ninoy Aquino Day",      IsRegularHoliday=false},
            new HolidayInfo{Date=new DateTime(yr,8,25), Name="National Heroes Day",   IsRegularHoliday=true},
            new HolidayInfo{Date=new DateTime(yr,9,10), Name="SJDM City Day",         IsRegularHoliday=false, IsLocalHoliday=true},
            new HolidayInfo{Date=new DateTime(yr,11,1), Name="All Saints' Day",       IsRegularHoliday=false},
            new HolidayInfo{Date=new DateTime(yr,11,2), Name="All Souls' Day",        IsRegularHoliday=false},
            new HolidayInfo{Date=new DateTime(yr,11,30),Name="Bonifacio Day",         IsRegularHoliday=true},
            new HolidayInfo{Date=new DateTime(yr,12,8), Name="Immaculate Conception", IsRegularHoliday=false},
            new HolidayInfo{Date=new DateTime(yr,12,24),Name="Christmas Eve",         IsRegularHoliday=false},
            new HolidayInfo{Date=new DateTime(yr,12,25),Name="Christmas Day",         IsRegularHoliday=true},
            new HolidayInfo{Date=new DateTime(yr,12,30),Name="Rizal Day",             IsRegularHoliday=true},
            new HolidayInfo{Date=new DateTime(yr,12,31),Name="Last Day of the Year",  IsRegularHoliday=false},
        };

        // ── DB HELPERS ───────────────────────────────────────────────────────
        private int DbScalar(string sql)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                { conn.Open(); var r = new SqlCommand(sql, conn).ExecuteScalar(); return r == null || r == DBNull.Value ? 0 : Convert.ToInt32(r); }
            }
            catch { return 0; }
        }

        private int DbScalarParam(string sql, string param, object value)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue(param, value);
                    var r = cmd.ExecuteScalar();
                    return r == null || r == DBNull.Value ? 0 : Convert.ToInt32(r);
                }
            }
            catch { return 0; }
        }

        private static Region RoundedRegion(Control c, int r)
        {
            var gp = new GraphicsPath();
            gp.AddArc(0, 0, r * 2, r * 2, 180, 90);
            gp.AddArc(c.Width - r * 2, 0, r * 2, r * 2, 270, 90);
            gp.AddArc(c.Width - r * 2, c.Height - r * 2, r * 2, r * 2, 0, 90);
            gp.AddArc(0, c.Height - r * 2, r * 2, r * 2, 90, 90);
            gp.CloseFigure();
            return new Region(gp);
        }

        private static void ShowDbError(string ctx, Exception ex) =>
            MessageBox.Show($"Error loading {ctx}: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public void RefreshDashboard()
        {
            LoadStatCards(selectedDate);
            LoadAttendanceTable(selectedDate);
            BuildWeeklyChart();
            LoadHolidays();
            LoadBirthdays();
        }
    }

    public class DaySlot
    {
        public DateTime Date { get; set; }
        public int Present { get; set; }
        public int Late { get; set; }
        public int Absent { get; set; }
        public bool IsHoliday { get; set; }
    }
    public class HolidayInfo
    {
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public bool IsRegularHoliday { get; set; }
        public bool IsLocalHoliday { get; set; }
    }
    public class EmployeeBirthday
    {
        public int EmployeeID { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime NextBirthday { get; set; }
        public int DaysUntil { get; set; }
    }
}