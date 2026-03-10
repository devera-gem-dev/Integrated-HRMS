//using System;
//using System.Data.SqlClient;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class AttendanceRecord : UserControl
//    {
//        private readonly string connectionString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True";

//        public AttendanceRecord()
//        {
//            InitializeComponent();
//        }

//        private void AttendanceRecord_Load(object sender, EventArgs e)
//        {
//            datePicker.Value = DateTime.Today;
//            InitializeGridColumns();
//            LoadAttendanceDataFromDb(datePicker.Value);
//        }

//        // ================= GRID SETUP =================
//        private void InitializeGridColumns()
//        {
//            dgvAttendance.Columns.Clear();

//            dgvAttendance.Columns.Add("EmployeeID", "Employee ID");
//            dgvAttendance.Columns.Add("EmployeeName", "Employee Name");
//            dgvAttendance.Columns.Add("TimeIn", "Time In");
//            dgvAttendance.Columns.Add("TimeOut", "Time Out");
//            dgvAttendance.Columns.Add("TotalHoursWorked", "Hours");
//            dgvAttendance.Columns.Add("Status", "Status");
//            dgvAttendance.Columns.Add("Remarks", "Remarks");

//            dgvAttendance.Columns.Add(new DataGridViewButtonColumn
//            {
//                Name = "Edit",
//                Text = "Edit",
//                UseColumnTextForButtonValue = true
//            });

//            dgvAttendance.Columns.Add(new DataGridViewButtonColumn
//            {
//                Name = "Delete",
//                Text = "Delete",
//                UseColumnTextForButtonValue = true
//            });
//        }

//        // ================= LOAD DATA =================
//        private void LoadAttendanceDataFromDb(DateTime date)
//        {
//            if (dgvAttendance.Columns.Count == 0)
//                InitializeGridColumns();

//            dgvAttendance.Rows.Clear();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string query = @"
//                    SELECT e.EmployeeID, e.FullName,
//                           a.TimeIn, a.TimeOut,
//                           a.TotalHoursWorked, a.Status, a.Remarks
//                    FROM Employees e
//                    LEFT JOIN Attendance a
//                        ON e.EmployeeID = a.EmployeeID
//                       AND a.AttendanceDate = @date
//                    ORDER BY e.EmployeeID";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@date", date.Date);

//                    using (SqlDataReader r = cmd.ExecuteReader())
//                    {
//                        while (r.Read())
//                        {
//                            dgvAttendance.Rows.Add(
//                                r["EmployeeID"],
//                                r["FullName"],
//                                r["TimeIn"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeIn"]).ToString("hh:mm tt"),
//                                r["TimeOut"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeOut"]).ToString("hh:mm tt"),
//                                r["TotalHoursWorked"] == DBNull.Value ? "0" : r["TotalHoursWorked"].ToString(),
//                                r["Status"] == DBNull.Value ? "Absent" : r["Status"].ToString(),
//                                r["Remarks"] == DBNull.Value ? "" : r["Remarks"].ToString(),
//                                "Edit",
//                                "Delete"
//                            );
//                        }
//                    }
//                }
//            }
//        }

//        // ================= CELL CLICK =================
//        private void dgvAttendance_CellClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            int empId = Convert.ToInt32(dgvAttendance.Rows[e.RowIndex].Cells["EmployeeID"].Value);
//            string empName = dgvAttendance.Rows[e.RowIndex].Cells["EmployeeName"].Value.ToString();
//            DateTime date = datePicker.Value;

//            string status = dgvAttendance.Rows[e.RowIndex].Cells["Status"].Value?.ToString() ?? "Absent";
//            string remarks = dgvAttendance.Rows[e.RowIndex].Cells["Remarks"].Value?.ToString() ?? "";

//            DateTime? timeIn = DateTime.TryParse(
//                dgvAttendance.Rows[e.RowIndex].Cells["TimeIn"].Value?.ToString(),
//                out DateTime tin) ? tin : (DateTime?)null;

//            DateTime? timeOut = DateTime.TryParse(
//                dgvAttendance.Rows[e.RowIndex].Cells["TimeOut"].Value?.ToString(),
//                out DateTime tout) ? tout : (DateTime?)null;

//            string columnName = dgvAttendance.Columns[e.ColumnIndex].Name;

//            if (columnName == "Edit")
//            {
//                using (AttendanceEditForm editForm =
//                    new AttendanceEditForm(empId, empName, date, status, remarks, timeIn, timeOut))
//                {
//                    if (editForm.ShowDialog() == DialogResult.OK)
//                    {
//                        UpdateAttendanceRecord(
//                            empId,
//                            date,
//                            editForm.NewTimeIn,
//                            editForm.NewTimeOut,
//                            editForm.TotalHoursWorked,
//                            editForm.NewStatus,
//                            editForm.NewRemarks
//                        );

//                        LoadAttendanceDataFromDb(date);
//                    }
//                }
//            }

//            if (columnName == "Delete")
//            {
//                if (MessageBox.Show("Delete this attendance record?",
//                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
//                {
//                    DeleteAttendanceRecord(empId, date);
//                    LoadAttendanceDataFromDb(date);
//                }
//            }
//        }


//        // ================= UPDATE / INSERT =================
//        private void UpdateAttendanceRecord(
//     int empId,
//     DateTime date,
//     DateTime? timeIn,
//     DateTime? timeOut,
//     double totalHours,
//     string status,
//     string remarks)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string query = @"
//IF EXISTS (SELECT 1 FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date)
//BEGIN
//    UPDATE Attendance
//    SET TimeIn=@timeIn,
//        TimeOut=@timeOut,
//        TotalHoursWorked=@hours,
//        Status=@status,
//        Remarks=@remarks,
//        IsManuallyEdited = 1,
//        LastModifiedAt = GETDATE()
//    WHERE EmployeeID=@id AND AttendanceDate=@date
//END
//ELSE
//BEGIN
//    INSERT INTO Attendance
//    (EmployeeID, AttendanceDate, TimeIn, TimeOut, TotalHoursWorked, Status, Remarks, IsManuallyEdited)
//    VALUES
//    (@id, @date, @timeIn, @timeOut, @hours, @status, @remarks, 1)
//END";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);

//                    // ===== SAFE PARAMETER ASSIGNMENTS (C# 7.3) =====
//                    if (timeIn.HasValue)
//                        cmd.Parameters.AddWithValue("@timeIn", timeIn.Value);
//                    else
//                        cmd.Parameters.AddWithValue("@timeIn", DBNull.Value);

//                    if (timeOut.HasValue)
//                        cmd.Parameters.AddWithValue("@timeOut", timeOut.Value);
//                    else
//                        cmd.Parameters.AddWithValue("@timeOut", DBNull.Value);

//                    cmd.Parameters.AddWithValue("@hours", totalHours);

//                    if (string.IsNullOrWhiteSpace(status))
//                        cmd.Parameters.AddWithValue("@status", "Absent");
//                    else
//                        cmd.Parameters.AddWithValue("@status", status);

//                    if (string.IsNullOrWhiteSpace(remarks))
//                        cmd.Parameters.AddWithValue("@remarks", DBNull.Value);
//                    else
//                        cmd.Parameters.AddWithValue("@remarks", remarks);

//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }



//        // ================= DELETE =================
//        private void DeleteAttendanceRecord(int empId, DateTime date)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                using (SqlCommand cmd = new SqlCommand(
//                    "DELETE FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date", conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);
//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }

//        private void datePicker_ValueChanged(object sender, EventArgs e)
//        {
//            LoadAttendanceDataFromDb(datePicker.Value);
//        }

//        private void btnRefresh_Click(object sender, EventArgs e)
//        {
//            LoadAttendanceDataFromDb(datePicker.Value);
//        }

//        private void btnExport_Click(object sender, EventArgs e)
//        {
//            MessageBox.Show("Export feature coming soon.");
//        }
//    }
//}







//Gumagana pero walang functions

//using System;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class AttendanceRecord : UserControl
//    {
//        private readonly string connectionString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;
//              AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;
//              Integrated Security=True;";

//        private readonly string iconFolderPath =
//            @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\Properties";

//        private const int ICON_SIZE = 20;

//        public AttendanceRecord()
//        {
//            InitializeComponent();

//            Load += AttendanceRecord_Load;
//            datePicker.ValueChanged += datePicker_ValueChanged;
//            btnRefresh.Click += btnRefresh_Click;
//            btnExport.Click += btnExport_Click;

//            dgvAttendance.CellMouseClick += dgvAttendance_CellMouseClick;
//            dgvAttendance.DataError += (s, e) => e.ThrowException = false;
//        }

//        // ===================== LOAD =====================
//        private void AttendanceRecord_Load(object sender, EventArgs e)
//        {
//            InitializeAttendanceGrid();

//            datePicker.ValueChanged -= datePicker_ValueChanged;
//            datePicker.Value = DateTime.Today;
//            datePicker.ValueChanged += datePicker_ValueChanged;

//            LoadAttendanceDataFromDb(datePicker.Value);
//        }

//        // ===================== GRID =====================
//        private void InitializeAttendanceGrid()
//        {
//            dgvAttendance.Columns.Clear();
//            dgvAttendance.AutoGenerateColumns = false;
//            dgvAttendance.AllowUserToAddRows = false;
//            dgvAttendance.RowTemplate.Height = 34;
//            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
//            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

//            // TEXT COLUMNS
//            dgvAttendance.Columns.Add(CreateTextColumn("EmployeeID", "ID", 30));
//            dgvAttendance.Columns.Add(CreateTextColumn("EmployeeName", "Name", 150));
//            dgvAttendance.Columns.Add(CreateTextColumn("TimeIn", "Time In", 60));
//            dgvAttendance.Columns.Add(CreateTextColumn("TimeOut", "Time Out", 60));
//            dgvAttendance.Columns.Add(CreateTextColumn("TotalHoursWorked", "TotalHoursWorked", 150));
//            dgvAttendance.Columns.Add(CreateTextColumn("Status", "Status", 100));
//            dgvAttendance.Columns.Add(CreateTextColumn("Remarks", "Remarks", 230));

//            // ICON COLUMNS (20px)
//            dgvAttendance.Columns.Add(CreateIconColumn("AddCol", "addstatic.png"));
//            dgvAttendance.Columns.Add(CreateIconColumn("UpdateCol", "updfirst.png"));
//            dgvAttendance.Columns.Add(CreateIconColumn("DeleteCol", "delfirst.png"));
//            dgvAttendance.Columns.Add(CreateIconColumn("InfoCol", "infostatic.png"));
//        }


//        private DataGridViewTextBoxColumn CreateTextColumn(string name, string header, int width)
//        {
//            return new DataGridViewTextBoxColumn
//            {
//                Name = name,
//                HeaderText = header,
//                Width = width,
//                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
//                SortMode = DataGridViewColumnSortMode.NotSortable
//            };
//        }

//        // ===================== ICON COLUMN HELPER =====================
//        private DataGridViewImageColumn CreateIconColumn(string name, string iconFile)
//        {
//            var col = new DataGridViewImageColumn
//            {
//                Name = name,
//                HeaderText = "",
//                Width = ICON_SIZE,
//                MinimumWidth = ICON_SIZE,
//                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
//                ImageLayout = DataGridViewImageCellLayout.Zoom,
//                Image = LoadAndResizeIcon(iconFile),
//                SortMode = DataGridViewColumnSortMode.NotSortable,
//                Resizable = DataGridViewTriState.False
//            };
//            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            col.HeaderCell.Style.Padding = new Padding(0);
//            return col;
//        }

//        // ===================== DATA =====================
//        private void LoadAttendanceDataFromDb(DateTime date)
//        {
//            dgvAttendance.Rows.Clear();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string query = @"
//SELECT e.EmployeeID, e.FullName,
//       a.TimeIn, a.TimeOut,
//       a.TotalHoursWorked, a.Status, a.Remarks
//FROM Employees e
//LEFT JOIN Attendance a
//    ON e.EmployeeID = a.EmployeeID
//   AND a.AttendanceDate = @date
//ORDER BY e.EmployeeID";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@date", date.Date);

//                    using (SqlDataReader r = cmd.ExecuteReader())
//                    {
//                        while (r.Read())
//                        {
//                            dgvAttendance.Rows.Add(
//                                r["EmployeeID"],
//                                r["FullName"],
//                                r["TimeIn"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeIn"]).ToString("hh:mm tt"),
//                                r["TimeOut"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeOut"]).ToString("hh:mm tt"),
//                                r["TotalHoursWorked"] == DBNull.Value ? "0" : r["TotalHoursWorked"].ToString(),
//                                r["Status"] == DBNull.Value ? "Absent" : r["Status"].ToString(),
//                                r["Remarks"] == DBNull.Value ? "" : r["Remarks"].ToString(),
//                                LoadAndResizeIcon("addstatic.png"),
//                                LoadAndResizeIcon("updfirst.png"),
//                                LoadAndResizeIcon("delfirst.png"),
//                                LoadAndResizeIcon("infostatic.png")
//                            );
//                        }
//                    }
//                }
//            }
//        }

//        // ===================== ICON CLICK =====================
//        private void dgvAttendance_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
//        {
//            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

//            var row = dgvAttendance.Rows[e.RowIndex];
//            string col = dgvAttendance.Columns[e.ColumnIndex].Name;

//            int empId = Convert.ToInt32(row.Cells["EmployeeID"].Value);
//            string empName = row.Cells["EmployeeName"].Value.ToString();
//            DateTime date = datePicker.Value;

//            switch (col)
//            {
//                case "AddCol":
//                    SwapIcon(row, col, "addsecond.png", "addstatic.png");
//                    new AttendanceEditForm(empId, empName, date, "", "", null, null).ShowDialog();
//                    break;

//                case "UpdateCol":
//                    SwapIcon(row, col, "updsecond.png", "updfirst.png");
//                    new AttendanceEditForm(empId, empName, date, "", "", null, null).ShowDialog();
//                    break;

//                case "DeleteCol":
//                    SwapIcon(row, col, "delsecond.png", "delfirst.png");
//                    if (MessageBox.Show("Delete this attendance record?",
//                        "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
//                    {
//                        DeleteAttendanceRecord(empId, date);
//                        LoadAttendanceDataFromDb(date);
//                    }
//                    break;

//                case "InfoCol":
//                    SwapIcon(row, col, "infosecond.png", "infostatic.png");
//                    MessageBox.Show("Attendance information");
//                    break;
//            }
//        }

//        private void SwapIcon(DataGridViewRow row, string col, string active, string normal)
//        {
//            row.Cells[col].Value = LoadAndResizeIcon(active);
//            Application.DoEvents();
//            row.Cells[col].Value = LoadAndResizeIcon(normal);
//        }

//        // ===================== ICON LOADER =====================
//        private Image LoadAndResizeIcon(string fileName)
//        {
//            string path = Path.Combine(iconFolderPath, fileName);
//            Bitmap bmp = new Bitmap(ICON_SIZE, ICON_SIZE);

//            using (Graphics g = Graphics.FromImage(bmp))
//            {
//                g.Clear(Color.Transparent);
//                if (File.Exists(path))
//                {
//                    using (Image img = Image.FromFile(path))
//                        g.DrawImage(img, 0, 0, ICON_SIZE, ICON_SIZE);
//                }
//            }
//            return bmp;
//        }

//        // ===================== DELETE =====================
//        private void DeleteAttendanceRecord(int empId, DateTime date)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                using (SqlCommand cmd =
//                    new SqlCommand("DELETE FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date", conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);
//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }

//        private void datePicker_ValueChanged(object sender, EventArgs e) => LoadAttendanceDataFromDb(datePicker.Value);
//        private void btnRefresh_Click(object sender, EventArgs e) => LoadAttendanceDataFromDb(datePicker.Value);
//        private void btnExport_Click(object sender, EventArgs e) => MessageBox.Show("Export feature coming soon.");
//    }
//}


//Working 

//using System;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Windows.Forms;
//using ClosedXML;    

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class AttendanceRecord : UserControl
//    {

//        private readonly string connectionString =
//     @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;";



//        private readonly string iconFolderPath =
//            @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\Properties";

//        private const int ICON_SIZE = 20;

//        public AttendanceRecord()
//        {
//            InitializeComponent();

//            Load += AttendanceRecord_Load;
//            datePicker.ValueChanged += datePicker_ValueChanged;
//            btnRefresh.Click += btnRefresh_Click;
//            btnExport.Click += btnExport_Click;

//            dgvAttendance.CellMouseClick += dgvAttendance_CellMouseClick;
//            dgvAttendance.DataError += (s, e) => e.ThrowException = false;
//        }

//        // ===================== LOAD =====================
//        private void AttendanceRecord_Load(object sender, EventArgs e)
//        {
//            InitializeAttendanceGrid();

//            datePicker.ValueChanged -= datePicker_ValueChanged;
//            datePicker.Value = DateTime.Today;
//            datePicker.ValueChanged += datePicker_ValueChanged;

//            LoadAttendanceDataFromDb(datePicker.Value);
//        }

//        // ===================== GRID =====================
//        private void InitializeAttendanceGrid()
//        {
//            dgvAttendance.Columns.Clear();
//            dgvAttendance.AutoGenerateColumns = false;
//            dgvAttendance.AllowUserToAddRows = false;
//            dgvAttendance.RowTemplate.Height = 45;
//            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
//            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

//            // TEXT COLUMNS
//            dgvAttendance.Columns.Add(CreateTextColumn("EmployeeID", "ID", 60));
//            dgvAttendance.Columns.Add(CreateTextColumn("EmployeeName", "Name", 180));
//            dgvAttendance.Columns.Add(CreateTextColumn("TimeIn", "Time In", 70));
//            dgvAttendance.Columns.Add(CreateTextColumn("TimeOut", "Time Out", 70));
//            dgvAttendance.Columns.Add(CreateTextColumn("TotalHoursWorked", "TotalHoursWorked", 150));
//            dgvAttendance.Columns.Add(CreateTextColumn("Status", "Status", 150));
//            dgvAttendance.Columns.Add(CreateTextColumn("Remarks", "Remarks", 330));

//            // ICON COLUMNS (20px)

//            dgvAttendance.Columns.Add(CreateIconColumn("UpdateCol", "updfirst.png"));
//            dgvAttendance.Columns.Add(CreateIconColumn("DeleteCol", "delfirst.png"));
//            dgvAttendance.Columns.Add(CreateIconColumn("InfoCol", "infostatic.png"));
//        }


//        private DataGridViewTextBoxColumn CreateTextColumn(string name, string header, int width)
//        {
//            return new DataGridViewTextBoxColumn
//            {
//                Name = name,
//                HeaderText = header,
//                Width = width,
//                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
//                SortMode = DataGridViewColumnSortMode.NotSortable
//            };
//        }

//        // ===================== ICON COLUMN HELPER =====================
//        private DataGridViewImageColumn CreateIconColumn(string name, string iconFile)
//        {
//            var col = new DataGridViewImageColumn
//            {
//                Name = name,
//                HeaderText = "",
//                Width = ICON_SIZE,
//                MinimumWidth = ICON_SIZE,
//                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
//                ImageLayout = DataGridViewImageCellLayout.Zoom,
//                Image = LoadAndResizeIcon(iconFile),
//                SortMode = DataGridViewColumnSortMode.NotSortable,
//                Resizable = DataGridViewTriState.False
//            };
//            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            col.HeaderCell.Style.Padding = new Padding(0);
//            return col;
//        }
//        private void UpdateAttendanceRecord(
//    int empId,
//    DateTime date,
//    DateTime? timeIn,
//    DateTime? timeOut,
//    decimal totalHoursWorked,
//    bool isManuallyEdited,
//    string status,
//    string remarks,
//    string editReason)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string sql = @"
//IF EXISTS (SELECT 1 FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date)
//BEGIN
//    UPDATE Attendance SET
//        TimeIn=@timeIn,
//        TimeOut=@timeOut,
//        TotalHoursWorked=@totalHoursWorked,
//        Status=@status,
//        Remarks=@remarks,
//        EditReason=@editReason,
//        IsManuallyEdited=@isManuallyEdited,
//        LastModifiedAt=GETDATE()
//    WHERE EmployeeID=@id AND AttendanceDate=@date
//END
//ELSE
//BEGIN
//    INSERT INTO Attendance
//    (EmployeeID, AttendanceDate, TimeIn, TimeOut, TotalHoursWorked, Status, Remarks, IsManuallyEdited)
//    VALUES
//    (@id, @date, @timeIn, @timeOut, @totalHoursWorked, @status, @remarks, @isManuallyEdited)
//END";

//                using (SqlCommand cmd = new SqlCommand(sql, conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);
//                    cmd.Parameters.AddWithValue("@timeIn", (object)timeIn ?? DBNull.Value);
//                    cmd.Parameters.AddWithValue("@timeOut", (object)timeOut ?? DBNull.Value);
//                    cmd.Parameters.AddWithValue("@status", status);
//                    cmd.Parameters.AddWithValue("@remarks", remarks);
//                    cmd.Parameters.AddWithValue("@editReason", editReason ?? "");
//                    cmd.Parameters.AddWithValue("@totalHoursWorked", totalHoursWorked);
//                    cmd.Parameters.AddWithValue("@isManuallyEdited", isManuallyEdited);
//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }

//        // ===================== DATA =====================
//        private void LoadAttendanceDataFromDb(DateTime date)
//        {
//            dgvAttendance.Rows.Clear();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string query = @"
//SELECT e.EmployeeID, e.FullName,
//       a.TimeIn, a.TimeOut,
//       a.TotalHoursWorked, a.Status, a.Remarks
//FROM Employees e
//LEFT JOIN Attendance a
//    ON e.EmployeeID = a.EmployeeID
//   AND a.AttendanceDate = @date
//ORDER BY e.EmployeeID";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@date", date.Date);

//                    using (SqlDataReader r = cmd.ExecuteReader())
//                    {
//                        while (r.Read())
//                        {
//                            dgvAttendance.Rows.Add(
//                                r["EmployeeID"],
//                                r["FullName"],
//                                r["TimeIn"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeIn"]).ToString("hh:mm tt"),
//                                r["TimeOut"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeOut"]).ToString("hh:mm tt"),
//                                r["TotalHoursWorked"] == DBNull.Value ? "0" : r["TotalHoursWorked"].ToString(),
//                                r["Status"] == DBNull.Value ? "Absent" : r["Status"].ToString(),
//                                r["Remarks"] == DBNull.Value ? "" : r["Remarks"].ToString(),
//                                //LoadAndResizeIcon("addstatic.png"),
//                                LoadAndResizeIcon("updfirst.png"),
//                                LoadAndResizeIcon("delfirst.png"),
//                                LoadAndResizeIcon("infostatic.png")
//                            );
//                        }
//                    }
//                }
//            }
//        }

//        // ===================== ICON CLICK =====================
//        private void dgvAttendance_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
//        {
//            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

//            var row = dgvAttendance.Rows[e.RowIndex];
//            string colName = dgvAttendance.Columns[e.ColumnIndex].Name;

//            int empId = Convert.ToInt32(row.Cells["EmployeeID"].Value);
//            string empName = row.Cells["EmployeeName"].Value.ToString();
//            DateTime date = datePicker.Value;

//            if (colName == "UpdateCol")
//                HandleUpdateAttendance(row, empId, empName, date);

//            else if (colName == "DeleteCol")
//                HandleDeleteAttendance(row, empId, date);

//            else if (colName == "InfoCol")
//                HandleInfoAttendance(row, empId, date);
//        }


//        private void SwapIcon(DataGridViewRow row, string col, string active, string normal)
//        {
//            row.Cells[col].Value = LoadAndResizeIcon(active);
//            Application.DoEvents();
//            row.Cells[col].Value = LoadAndResizeIcon(normal);
//        }

//        // ===================== ICON LOADER =====================
//        private Image LoadAndResizeIcon(string fileName)
//        {
//            string path = Path.Combine(iconFolderPath, fileName);
//            Bitmap bmp = new Bitmap(ICON_SIZE, ICON_SIZE);

//            using (Graphics g = Graphics.FromImage(bmp))
//            {
//                g.Clear(Color.Transparent);
//                if (File.Exists(path))
//                {
//                    using (Image img = Image.FromFile(path))
//                        g.DrawImage(img, 0, 0, ICON_SIZE, ICON_SIZE);
//                }
//            }
//            return bmp;
//        }

//        // ===================== DELETE =====================
//        private void DeleteAttendanceRecord(int empId, DateTime date)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                using (SqlCommand cmd =
//                    new SqlCommand("DELETE FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date", conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);
//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }
//        private void HandleInfoAttendance(DataGridViewRow row, int empId, DateTime date)
//        {
//            SwapIcon(row, "InfoCol", "infosecond.png", "infostatic.png");

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string sql = @"
//SELECT EditReason, LastModifiedAt, IsManuallyEdited
//FROM Attendance
//WHERE EmployeeID=@id AND AttendanceDate=@date";

//                using (SqlCommand cmd = new SqlCommand(sql, conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);

//                    using (SqlDataReader r = cmd.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            MessageBox.Show(
//                                $"Edited: {(bool)r["IsManuallyEdited"]}\n" +
//                                $"Last Modified: {r["LastModifiedAt"]}\n" +
//                                $"Reason: {r["EditReason"]}",
//                                "Attendance Info",
//                                MessageBoxButtons.OK,
//                                MessageBoxIcon.Information);
//                        }
//                    }
//                }
//            }
//        }

//        private void HandleDeleteAttendance(DataGridViewRow row, int empId, DateTime date)
//        {
//            SwapIcon(row, "DeleteCol", "delsecond.png", "delfirst.png");

//            if (MessageBox.Show(
//                "Delete this attendance record?",
//                "Confirm Delete",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning) != DialogResult.Yes)
//                return;

//            DeleteAttendanceRecord(empId, date);
//            LoadAttendanceDataFromDb(date);
//        }

//        private void HandleUpdateAttendance(DataGridViewRow row, int empId, string empName, DateTime date)
//        {
//            SwapIcon(row, "UpdateCol", "updsecond.png", "updfirst.png");

//            using (var frm = new AttendanceEditForm(
//    empId,
//    empName,
//    date,
//    row.Cells["Status"].Value?.ToString() ?? "Absent",
//    row.Cells["Remarks"].Value?.ToString() ?? "",
//    ParseTime(row.Cells["TimeIn"].Value),
//    ParseTime(row.Cells["TimeOut"].Value)))

//            {
//                if (frm.ShowDialog() == DialogResult.OK)
//                {
//                    UpdateAttendanceRecord(
//    empId,
//    date,
//    frm.NewTimeIn,
//    frm.NewTimeOut,
//    (decimal)frm.TotalHoursWorked,   
//    frm.IsManuallyEdited,           
//    frm.NewStatus,
//    frm.NewRemarks,
//    frm.EditReason
//);



//                    LoadAttendanceDataFromDb(date);
//                }
//            }
//        }

//        private DateTime? ParseTime(object cellValue)
//        {
//            if (cellValue == null) return null;
//            if (DateTime.TryParse(cellValue.ToString(), out DateTime dt))
//                return dt;
//            return null;
//        }

//        private void datePicker_ValueChanged(object sender, EventArgs e) => LoadAttendanceDataFromDb(datePicker.Value);
//        private void btnRefresh_Click(object sender, EventArgs e) => LoadAttendanceDataFromDb(datePicker.Value);
//        private void btnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvAttendance.Rows.Count == 0)
//            {
//                MessageBox.Show("No attendance data to export.");
//                return;
//            }

//            if (MessageBox.Show(
//                "Export attendance data to Excel?",
//                "Export",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question) != DialogResult.Yes)
//                return;

//            ExportAttendanceToExcel();
//        }
//        private void ExportAttendanceToExcel()
//        {
//            using (SaveFileDialog sfd = new SaveFileDialog())
//            {
//                sfd.Filter = "CSV File (*.csv)|*.csv";
//                sfd.FileName = $"Attendance_{datePicker.Value:yyyyMMdd}.csv";

//                if (sfd.ShowDialog() != DialogResult.OK)
//                    return;

//                using (var writer = new StreamWriter(sfd.FileName))
//                {
//                    // === HEADER ===
//                    for (int c = 0; c < dgvAttendance.Columns.Count; c++)
//                    {
//                        if (dgvAttendance.Columns[c] is DataGridViewImageColumn)
//                            continue;

//                        writer.Write(dgvAttendance.Columns[c].HeaderText);

//                        if (c < dgvAttendance.Columns.Count - 1)
//                            writer.Write(",");
//                    }
//                    writer.WriteLine();

//                    // === ROWS ===
//                    foreach (DataGridViewRow row in dgvAttendance.Rows)
//                    {
//                        if (row.IsNewRow) continue;

//                        for (int c = 0; c < row.Cells.Count; c++)
//                        {
//                            if (row.Cells[c].OwningColumn is DataGridViewImageColumn)
//                                continue;

//                            string value = row.Cells[c].Value?.ToString() ?? "";
//                            value = value.Replace("\"", "\"\""); // escape quotes

//                            writer.Write($"\"{value}\"");

//                            if (c < row.Cells.Count - 1)
//                                writer.Write(",");
//                        }
//                        writer.WriteLine();
//                    }
//                }

//                MessageBox.Show(
//                    "Attendance exported successfully.\n\n(Open with Excel)",
//                    "Export Complete",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);
//            }
//        }



//    }
//}


//working code before insert the checkbox

//using System;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Windows.Forms;
//using ClosedXML;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class AttendanceRecord : UserControl
//    {

//        private readonly string connectionString =
//     @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;";



//        private readonly string iconFolderPath =
//            @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\Properties";

//        private const int ICON_SIZE = 20;

//        public AttendanceRecord()
//        {
//            InitializeComponent();

//            Load += AttendanceRecord_Load;
//            datePicker.ValueChanged += datePicker_ValueChanged;
//            btnRefresh.Click += btnRefresh_Click;
//            btnExport.Click += btnExport_Click;

//            dgvAttendance.CellMouseClick += dgvAttendance_CellMouseClick;
//            dgvAttendance.DataError += (s, e) => e.ThrowException = false;
//        }

//        // ===================== LOAD =====================
//        private void AttendanceRecord_Load(object sender, EventArgs e)
//        {
//            InitializeAttendanceGrid();

//            datePicker.ValueChanged -= datePicker_ValueChanged;
//            datePicker.Value = DateTime.Today;
//            datePicker.ValueChanged += datePicker_ValueChanged;

//            LoadAttendanceDataFromDb(datePicker.Value);
//        }

//        // ===================== GRID =====================
//        private void InitializeAttendanceGrid()
//        {
//            dgvAttendance.Columns.Clear();
//            dgvAttendance.AutoGenerateColumns = false;
//            dgvAttendance.AllowUserToAddRows = false;
//            dgvAttendance.RowTemplate.Height = 45;
//            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
//            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

//            // TEXT COLUMNS
//            dgvAttendance.Columns.Add(CreateTextColumn("EmployeeID", "ID", 60));
//            dgvAttendance.Columns.Add(CreateTextColumn("EmployeeName", "Name", 180));
//            dgvAttendance.Columns.Add(CreateTextColumn("TimeIn", "Time In", 70));
//            dgvAttendance.Columns.Add(CreateTextColumn("TimeOut", "Time Out", 70));
//            dgvAttendance.Columns.Add(CreateTextColumn("TotalHoursWorked", "TotalHoursWorked", 150));
//            dgvAttendance.Columns.Add(CreateTextColumn("Status", "Status", 150));
//            dgvAttendance.Columns.Add(CreateTextColumn("Remarks", "Remarks", 330));

//            // ICON COLUMNS (20px)

//            dgvAttendance.Columns.Add(CreateIconColumn("UpdateCol", "updfirst.png"));
//            dgvAttendance.Columns.Add(CreateIconColumn("DeleteCol", "delfirst.png"));
//            dgvAttendance.Columns.Add(CreateIconColumn("InfoCol", "infostatic.png"));
//        }


//        private DataGridViewTextBoxColumn CreateTextColumn(string name, string header, int width)
//        {
//            return new DataGridViewTextBoxColumn
//            {
//                Name = name,
//                HeaderText = header,
//                Width = width,
//                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
//                SortMode = DataGridViewColumnSortMode.NotSortable
//            };
//        }

//        // ===================== ICON COLUMN HELPER =====================
//        private DataGridViewImageColumn CreateIconColumn(string name, string iconFile)
//        {
//            var col = new DataGridViewImageColumn
//            {
//                Name = name,
//                HeaderText = "",
//                Width = ICON_SIZE,
//                MinimumWidth = ICON_SIZE,
//                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
//                ImageLayout = DataGridViewImageCellLayout.Zoom,
//                Image = LoadAndResizeIcon(iconFile),
//                SortMode = DataGridViewColumnSortMode.NotSortable,
//                Resizable = DataGridViewTriState.False
//            };
//            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            col.HeaderCell.Style.Padding = new Padding(0);
//            return col;
//        }
//        private void UpdateAttendanceRecord(
//    int empId,
//    DateTime date,
//    DateTime? timeIn,
//    DateTime? timeOut,
//    decimal totalHoursWorked,
//    bool isManuallyEdited,
//    string status,
//    string remarks,
//    string editReason)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string sql = @"
//IF EXISTS (SELECT 1 FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date)
//BEGIN
//    UPDATE Attendance SET
//        TimeIn=@timeIn,
//        TimeOut=@timeOut,
//        TotalHoursWorked=@totalHoursWorked,
//        Status=@status,
//        Remarks=@remarks,
//        EditReason=@editReason,
//        IsManuallyEdited=@isManuallyEdited,
//        LastModifiedAt=GETDATE()
//    WHERE EmployeeID=@id AND AttendanceDate=@date
//END
//ELSE
//BEGIN
//    INSERT INTO Attendance
//    (EmployeeID, AttendanceDate, TimeIn, TimeOut, TotalHoursWorked, Status, Remarks, IsManuallyEdited)
//    VALUES
//    (@id, @date, @timeIn, @timeOut, @totalHoursWorked, @status, @remarks, @isManuallyEdited)
//END";

//                using (SqlCommand cmd = new SqlCommand(sql, conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);
//                    cmd.Parameters.AddWithValue("@timeIn", (object)timeIn ?? DBNull.Value);
//                    cmd.Parameters.AddWithValue("@timeOut", (object)timeOut ?? DBNull.Value);
//                    cmd.Parameters.AddWithValue("@status", status);
//                    cmd.Parameters.AddWithValue("@remarks", remarks);
//                    cmd.Parameters.AddWithValue("@editReason", editReason ?? "");
//                    cmd.Parameters.AddWithValue("@totalHoursWorked", totalHoursWorked);
//                    cmd.Parameters.AddWithValue("@isManuallyEdited", isManuallyEdited);
//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }

//        // ===================== DATA =====================
//        private void LoadAttendanceDataFromDb(DateTime date)
//        {
//            dgvAttendance.Rows.Clear();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string query = @"
//SELECT e.EmployeeID, e.FullName,
//       a.TimeIn, a.TimeOut,
//       a.TotalHoursWorked, a.Status, a.Remarks
//FROM Employees e
//LEFT JOIN Attendance a
//    ON e.EmployeeID = a.EmployeeID
//   AND a.AttendanceDate = @date
//ORDER BY e.EmployeeID";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@date", date.Date);

//                    using (SqlDataReader r = cmd.ExecuteReader())
//                    {
//                        while (r.Read())
//                        {
//                            dgvAttendance.Rows.Add(
//                                r["EmployeeID"],
//                                r["FullName"],
//                                r["TimeIn"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeIn"]).ToString("hh:mm tt"),
//                                r["TimeOut"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeOut"]).ToString("hh:mm tt"),
//                                r["TotalHoursWorked"] == DBNull.Value ? "0" : r["TotalHoursWorked"].ToString(),
//                                r["Status"] == DBNull.Value ? "Absent" : r["Status"].ToString(),
//                                r["Remarks"] == DBNull.Value ? "" : r["Remarks"].ToString(),
//                                //LoadAndResizeIcon("addstatic.png"),
//                                LoadAndResizeIcon("updfirst.png"),
//                                LoadAndResizeIcon("delfirst.png"),
//                                LoadAndResizeIcon("infostatic.png")
//                            );
//                        }
//                    }
//                }
//            }
//        }

//        // ===================== ICON CLICK =====================
//        private void dgvAttendance_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
//        {
//            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

//            var row = dgvAttendance.Rows[e.RowIndex];
//            string colName = dgvAttendance.Columns[e.ColumnIndex].Name;

//            int empId = Convert.ToInt32(row.Cells["EmployeeID"].Value);
//            string empName = row.Cells["EmployeeName"].Value.ToString();
//            DateTime date = datePicker.Value;

//            if (colName == "UpdateCol")
//                HandleUpdateAttendance(row, empId, empName, date);

//            else if (colName == "DeleteCol")
//                HandleDeleteAttendance(row, empId, date);

//            else if (colName == "InfoCol")
//                HandleInfoAttendance(row, empId, date);
//        }


//        private void SwapIcon(DataGridViewRow row, string col, string active, string normal)
//        {
//            row.Cells[col].Value = LoadAndResizeIcon(active);
//            Application.DoEvents();
//            row.Cells[col].Value = LoadAndResizeIcon(normal);
//        }

//        // ===================== ICON LOADER =====================
//        private Image LoadAndResizeIcon(string fileName)
//        {
//            string path = Path.Combine(iconFolderPath, fileName);
//            Bitmap bmp = new Bitmap(ICON_SIZE, ICON_SIZE);

//            using (Graphics g = Graphics.FromImage(bmp))
//            {
//                g.Clear(Color.Transparent);
//                if (File.Exists(path))
//                {
//                    using (Image img = Image.FromFile(path))
//                        g.DrawImage(img, 0, 0, ICON_SIZE, ICON_SIZE);
//                }
//            }
//            return bmp;
//        }

//        // ===================== DELETE =====================
//        private void DeleteAttendanceRecord(int empId, DateTime date)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                using (SqlCommand cmd =
//                    new SqlCommand("DELETE FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date", conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);
//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }
//        private void HandleInfoAttendance(DataGridViewRow row, int empId, DateTime date)
//        {
//            SwapIcon(row, "InfoCol", "infosecond.png", "infostatic.png");

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string sql = @"
//SELECT EditReason, LastModifiedAt, IsManuallyEdited
//FROM Attendance
//WHERE EmployeeID=@id AND AttendanceDate=@date";

//                using (SqlCommand cmd = new SqlCommand(sql, conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);

//                    using (SqlDataReader r = cmd.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            MessageBox.Show(
//                                $"Edited: {(bool)r["IsManuallyEdited"]}\n" +
//                                $"Last Modified: {r["LastModifiedAt"]}\n" +
//                                $"Reason: {r["EditReason"]}",
//                                "Attendance Info",
//                                MessageBoxButtons.OK,
//                                MessageBoxIcon.Information);
//                        }
//                    }
//                }
//            }
//        }

//        private void HandleDeleteAttendance(DataGridViewRow row, int empId, DateTime date)
//        {
//            SwapIcon(row, "DeleteCol", "delsecond.png", "delfirst.png");

//            if (MessageBox.Show(
//                "Delete this attendance record?",
//                "Confirm Delete",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning) != DialogResult.Yes)
//                return;

//            DeleteAttendanceRecord(empId, date);
//            LoadAttendanceDataFromDb(date);
//        }

//        private void HandleUpdateAttendance(DataGridViewRow row, int empId, string empName, DateTime date)
//        {
//            SwapIcon(row, "UpdateCol", "updsecond.png", "updfirst.png");

//            using (var frm = new AttendanceEditForm(
//    empId,
//    empName,
//    date,
//    row.Cells["Status"].Value?.ToString() ?? "Absent",
//    row.Cells["Remarks"].Value?.ToString() ?? "",
//    ParseTime(row.Cells["TimeIn"].Value),
//    ParseTime(row.Cells["TimeOut"].Value)))

//            {
//                if (frm.ShowDialog() == DialogResult.OK)
//                {
//                    UpdateAttendanceRecord(
//    empId,
//    date,
//    frm.NewTimeIn,
//    frm.NewTimeOut,
//    (decimal)frm.TotalHoursWorked,
//    frm.IsManuallyEdited,
//    frm.NewStatus,
//    frm.NewRemarks,
//    frm.EditReason
//);



//                    LoadAttendanceDataFromDb(date);
//                }
//            }
//        }

//        private DateTime? ParseTime(object cellValue)
//        {
//            if (cellValue == null) return null;
//            if (DateTime.TryParse(cellValue.ToString(), out DateTime dt))
//                return dt;
//            return null;
//        }

//        private void datePicker_ValueChanged(object sender, EventArgs e) => LoadAttendanceDataFromDb(datePicker.Value);
//        private void btnRefresh_Click(object sender, EventArgs e) => LoadAttendanceDataFromDb(datePicker.Value);
//        private void btnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvAttendance.Rows.Count == 0)
//            {
//                MessageBox.Show("No attendance data to export.");
//                return;
//            }

//            if (MessageBox.Show(
//                "Export attendance data to Excel?",
//                "Export",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question) != DialogResult.Yes)
//                return;

//            ExportAttendanceToExcel();
//        }
//        private void ExportAttendanceToExcel()
//        {
//            using (SaveFileDialog sfd = new SaveFileDialog())
//            {
//                sfd.Filter = "CSV File (*.csv)|*.csv";
//                sfd.FileName = $"Attendance_{datePicker.Value:yyyyMMdd}.csv";

//                if (sfd.ShowDialog() != DialogResult.OK)
//                    return;

//                using (var writer = new StreamWriter(sfd.FileName))
//                {
//                    // === HEADER ===
//                    for (int c = 0; c < dgvAttendance.Columns.Count; c++)
//                    {
//                        if (dgvAttendance.Columns[c] is DataGridViewImageColumn)
//                            continue;

//                        writer.Write(dgvAttendance.Columns[c].HeaderText);

//                        if (c < dgvAttendance.Columns.Count - 1)
//                            writer.Write(",");
//                    }
//                    writer.WriteLine();

//                    // === ROWS ===
//                    foreach (DataGridViewRow row in dgvAttendance.Rows)
//                    {
//                        if (row.IsNewRow) continue;

//                        for (int c = 0; c < row.Cells.Count; c++)
//                        {
//                            if (row.Cells[c].OwningColumn is DataGridViewImageColumn)
//                                continue;

//                            string value = row.Cells[c].Value?.ToString() ?? "";
//                            value = value.Replace("\"", "\"\""); // escape quotes

//                            writer.Write($"\"{value}\"");

//                            if (c < row.Cells.Count - 1)
//                                writer.Write(",");
//                        }
//                        writer.WriteLine();
//                    }
//                }

//                MessageBox.Show(
//                    "Attendance exported successfully.\n\n(Open with Excel)",
//                    "Export Complete",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);
//            }
//        }

//        private void datePicker_ValueChanged_1(object sender, EventArgs e)
//        {

//        }

//        private void btnRefresh_Click_1(object sender, EventArgs e)
//        {

//        }

//        private void btnExport_Click_1(object sender, EventArgs e)
//        {

//        }
//    }
//}




//working before edited the export function

//using System;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Windows.Forms;
//using ClosedXML;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class AttendanceRecord : UserControl
//    {

//        private readonly string connectionString =
//     @"Data Source=(LocalDB)\MSSQLLocalDB;
//      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
//      Integrated Security=True;";



//        private readonly string iconFolderPath =
//            @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\Properties";

//        private const int ICON_SIZE = 20;

//        public AttendanceRecord()
//        {
//            InitializeComponent();

//            Load += AttendanceRecord_Load;
//            datePicker.ValueChanged += datePicker_ValueChanged;
//            btnRefresh.Click += btnRefresh_Click;
//            btnExport.Click += btnExport_Click;

//            dgvAttendance.CellMouseClick += dgvAttendance_CellMouseClick;
//            dgvAttendance.DataError += (s, e) => e.ThrowException = false;
//        }

//        // ===================== LOAD =====================
//        private void AttendanceRecord_Load(object sender, EventArgs e)
//        {
//            InitializeAttendanceGrid();

//            datePicker.ValueChanged -= datePicker_ValueChanged;
//            datePicker.Value = DateTime.Today;
//            datePicker.ValueChanged += datePicker_ValueChanged;

//            LoadAttendanceDataFromDb(datePicker.Value);
//        }

//        // ===================== GRID =====================
//        private void InitializeAttendanceGrid()
//        {
//            dgvAttendance.Columns.Clear();
//            dgvAttendance.AutoGenerateColumns = false;
//            dgvAttendance.AllowUserToAddRows = false;
//            dgvAttendance.RowTemplate.Height = 45;
//            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
//            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

//            // TEXT COLUMNS
//            dgvAttendance.Columns.Add(CreateTextColumn("EmployeeID", "ID", 60));
//            dgvAttendance.Columns.Add(CreateTextColumn("EmployeeName", "Name", 180));
//            dgvAttendance.Columns.Add(CreateTextColumn("TimeIn", "Time In", 70));
//            dgvAttendance.Columns.Add(CreateTextColumn("TimeOut", "Time Out", 70));
//            dgvAttendance.Columns.Add(CreateTextColumn("TotalHoursWorked", "TotalHoursWorked", 150));
//            dgvAttendance.Columns.Add(CreateTextColumn("Status", "Status", 150));
//            dgvAttendance.Columns.Add(CreateTextColumn("Remarks", "Remarks", 330));

//            // ICON COLUMNS (20px)

//            dgvAttendance.Columns.Add(CreateIconColumn("UpdateCol", "updfirst.png"));
//            dgvAttendance.Columns.Add(CreateIconColumn("DeleteCol", "delfirst.png"));
//            dgvAttendance.Columns.Add(CreateIconColumn("InfoCol", "infostatic.png"));
//        }


//        private DataGridViewTextBoxColumn CreateTextColumn(string name, string header, int width)
//        {
//            return new DataGridViewTextBoxColumn
//            {
//                Name = name,
//                HeaderText = header,
//                Width = width,
//                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
//                SortMode = DataGridViewColumnSortMode.NotSortable
//            };
//        }

//        // ===================== ICON COLUMN HELPER =====================
//        private DataGridViewImageColumn CreateIconColumn(string name, string iconFile)
//        {
//            var col = new DataGridViewImageColumn
//            {
//                Name = name,
//                HeaderText = "",
//                Width = ICON_SIZE,
//                MinimumWidth = ICON_SIZE,
//                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
//                ImageLayout = DataGridViewImageCellLayout.Zoom,
//                Image = LoadAndResizeIcon(iconFile),
//                SortMode = DataGridViewColumnSortMode.NotSortable,
//                Resizable = DataGridViewTriState.False
//            };
//            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            col.HeaderCell.Style.Padding = new Padding(0);
//            return col;
//        }

//        // ===================== UPDATE ATTENDANCE (WITH CHECKBOXES) =====================
//        private void UpdateAttendanceRecord(
//            int empId,
//            DateTime date,
//            DateTime? timeIn,
//            DateTime? timeOut,
//            decimal totalHoursWorked,
//            bool isManuallyEdited,
//            string status,
//            string remarks,
//            string editReason,
//            bool isLate,
//            bool isUndertime,
//            int missingTimeLogs)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string sql = @"
//IF EXISTS (SELECT 1 FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date)
//BEGIN
//    UPDATE Attendance SET
//        TimeIn=@timeIn,
//        TimeOut=@timeOut,
//        TotalHoursWorked=@totalHoursWorked,
//        Status=@status,
//        Remarks=@remarks,
//        EditReason=@editReason,
//        IsManuallyEdited=@isManuallyEdited,
//        IsLate=@isLate,
//        IsUndertime=@isUndertime,
//        MissingTimeLogs=@missingTimeLogs,
//        LastModifiedAt=GETDATE()
//    WHERE EmployeeID=@id AND AttendanceDate=@date
//END
//ELSE
//BEGIN
//    INSERT INTO Attendance
//    (EmployeeID, AttendanceDate, TimeIn, TimeOut, TotalHoursWorked, Status, Remarks, 
//     IsManuallyEdited, IsLate, IsUndertime, MissingTimeLogs)
//    VALUES
//    (@id, @date, @timeIn, @timeOut, @totalHoursWorked, @status, @remarks, 
//     @isManuallyEdited, @isLate, @isUndertime, @missingTimeLogs)
//END";

//                using (SqlCommand cmd = new SqlCommand(sql, conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);
//                    cmd.Parameters.AddWithValue("@timeIn", (object)timeIn ?? DBNull.Value);
//                    cmd.Parameters.AddWithValue("@timeOut", (object)timeOut ?? DBNull.Value);
//                    cmd.Parameters.AddWithValue("@status", status);
//                    cmd.Parameters.AddWithValue("@remarks", remarks);
//                    cmd.Parameters.AddWithValue("@editReason", editReason ?? "");
//                    cmd.Parameters.AddWithValue("@totalHoursWorked", totalHoursWorked);
//                    cmd.Parameters.AddWithValue("@isManuallyEdited", isManuallyEdited);
//                    cmd.Parameters.AddWithValue("@isLate", isLate);
//                    cmd.Parameters.AddWithValue("@isUndertime", isUndertime);
//                    cmd.Parameters.AddWithValue("@missingTimeLogs", missingTimeLogs);
//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }

//        // ===================== DATA =====================
//        private void LoadAttendanceDataFromDb(DateTime date)
//        {
//            dgvAttendance.Rows.Clear();

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string query = @"
//SELECT e.EmployeeID, e.FullName,
//       a.TimeIn, a.TimeOut,
//       a.TotalHoursWorked, a.Status, a.Remarks
//FROM Employees e
//LEFT JOIN Attendance a
//    ON e.EmployeeID = a.EmployeeID
//   AND a.AttendanceDate = @date
//WHERE e.EmploymentStatus NOT IN ('Terminated', 'Resigned', 'Deceased')
//ORDER BY e.EmployeeID";

//                using (SqlCommand cmd = new SqlCommand(query, conn))
//                {
//                    cmd.Parameters.AddWithValue("@date", date.Date);

//                    using (SqlDataReader r = cmd.ExecuteReader())
//                    {
//                        while (r.Read())
//                        {
//                            dgvAttendance.Rows.Add(
//                                r["EmployeeID"],
//                                r["FullName"],
//                                r["TimeIn"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeIn"]).ToString("hh:mm tt"),
//                                r["TimeOut"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeOut"]).ToString("hh:mm tt"),
//                                r["TotalHoursWorked"] == DBNull.Value ? "0" : r["TotalHoursWorked"].ToString(),
//                                r["Status"] == DBNull.Value ? "Absent" : r["Status"].ToString(),
//                                r["Remarks"] == DBNull.Value ? "" : r["Remarks"].ToString(),
//                                LoadAndResizeIcon("updfirst.png"),
//                                LoadAndResizeIcon("delfirst.png"),
//                                LoadAndResizeIcon("infostatic.png")
//                            );
//                        }
//                    }
//                }
//            }
//        }
//        // ===================== ICON CLICK =====================
//        private void dgvAttendance_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
//        {
//            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

//            var row = dgvAttendance.Rows[e.RowIndex];
//            string colName = dgvAttendance.Columns[e.ColumnIndex].Name;

//            int empId = Convert.ToInt32(row.Cells["EmployeeID"].Value);
//            string empName = row.Cells["EmployeeName"].Value.ToString();
//            DateTime date = datePicker.Value;

//            if (colName == "UpdateCol")
//                HandleUpdateAttendance(row, empId, empName, date);

//            else if (colName == "DeleteCol")
//                HandleDeleteAttendance(row, empId, date);

//            else if (colName == "InfoCol")
//                HandleInfoAttendance(row, empId, date);
//        }


//        private void SwapIcon(DataGridViewRow row, string col, string active, string normal)
//        {
//            row.Cells[col].Value = LoadAndResizeIcon(active);
//            Application.DoEvents();
//            row.Cells[col].Value = LoadAndResizeIcon(normal);
//        }

//        // ===================== ICON LOADER =====================
//        private Image LoadAndResizeIcon(string fileName)
//        {
//            string path = Path.Combine(iconFolderPath, fileName);
//            Bitmap bmp = new Bitmap(ICON_SIZE, ICON_SIZE);

//            using (Graphics g = Graphics.FromImage(bmp))
//            {
//                g.Clear(Color.Transparent);
//                if (File.Exists(path))
//                {
//                    using (Image img = Image.FromFile(path))
//                        g.DrawImage(img, 0, 0, ICON_SIZE, ICON_SIZE);
//                }
//            }
//            return bmp;
//        }

//        // ===================== DELETE =====================
//        private void DeleteAttendanceRecord(int empId, DateTime date)
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                using (SqlCommand cmd =
//                    new SqlCommand("DELETE FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date", conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);
//                    cmd.ExecuteNonQuery();
//                }
//            }
//        }

//        // ===================== INFO (WITH CHECKBOXES) =====================
//        private void HandleInfoAttendance(DataGridViewRow row, int empId, DateTime date)
//        {
//            SwapIcon(row, "InfoCol", "infosecond.png", "infostatic.png");

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();

//                string sql = @"
//SELECT EditReason, LastModifiedAt, IsManuallyEdited, 
//       IsLate, IsUndertime, MissingTimeLogs
//FROM Attendance
//WHERE EmployeeID=@id AND AttendanceDate=@date";

//                using (SqlCommand cmd = new SqlCommand(sql, conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", empId);
//                    cmd.Parameters.AddWithValue("@date", date.Date);

//                    using (SqlDataReader r = cmd.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            bool isLate = r["IsLate"] != DBNull.Value && (bool)r["IsLate"];
//                            bool isUndertime = r["IsUndertime"] != DBNull.Value && (bool)r["IsUndertime"];
//                            int missingLogs = r["MissingTimeLogs"] != DBNull.Value ? (int)r["MissingTimeLogs"] : 0;

//                            string flags = "";
//                            if (isLate) flags += "Late, ";
//                            if (isUndertime) flags += "Undertime, ";
//                            if (missingLogs > 0) flags += $"Missing Time Logs: {missingLogs}, ";

//                            if (string.IsNullOrEmpty(flags))
//                                flags = "None";
//                            else
//                                flags = flags.TrimEnd(',', ' ');

//                            MessageBox.Show(
//                                $"Manually Edited: {(bool)r["IsManuallyEdited"]}\n" +
//                                $"Last Modified: {r["LastModifiedAt"]}\n" +
//                                $"Edit Reason: {r["EditReason"]}\n" +
//                                $"Flags: {flags}",
//                                "Attendance Info",
//                                MessageBoxButtons.OK,
//                                MessageBoxIcon.Information);
//                        }
//                        else
//                        {
//                            MessageBox.Show(
//                                "No attendance record found for this date.",
//                                "Attendance Info",
//                                MessageBoxButtons.OK,
//                                MessageBoxIcon.Information);
//                        }
//                    }
//                }
//            }
//        }

//        private void HandleDeleteAttendance(DataGridViewRow row, int empId, DateTime date)
//        {
//            SwapIcon(row, "DeleteCol", "delsecond.png", "delfirst.png");

//            if (MessageBox.Show(
//                "Delete this attendance record?",
//                "Confirm Delete",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning) != DialogResult.Yes)
//                return;

//            DeleteAttendanceRecord(empId, date);
//            LoadAttendanceDataFromDb(date);
//        }

//        // ===================== UPDATE (WITH CHECKBOXES) =====================
//        private void HandleUpdateAttendance(DataGridViewRow row, int empId, string empName, DateTime date)
//        {
//            SwapIcon(row, "UpdateCol", "updsecond.png", "updfirst.png");

//            using (var frm = new AttendanceEditForm(
//                empId,
//                empName,
//                date,
//                row.Cells["Status"].Value?.ToString() ?? "Absent",
//                row.Cells["Remarks"].Value?.ToString() ?? "",
//                ParseTime(row.Cells["TimeIn"].Value),
//                ParseTime(row.Cells["TimeOut"].Value)))
//            {
//                if (frm.ShowDialog() == DialogResult.OK)
//                {
//                    UpdateAttendanceRecord(
//                        empId,
//                        date,
//                        frm.NewTimeIn,
//                        frm.NewTimeOut,
//                        (decimal)frm.TotalHoursWorked,
//                        frm.IsManuallyEdited,
//                        frm.NewStatus,
//                        frm.NewRemarks,
//                        frm.EditReason,
//                        frm.IsLate,
//                        frm.IsUndertime,
//                        frm.MissingTimeLogs
//                    );

//                    LoadAttendanceDataFromDb(date);
//                }
//            }
//        }

//        private DateTime? ParseTime(object cellValue)
//        {
//            if (cellValue == null) return null;
//            if (DateTime.TryParse(cellValue.ToString(), out DateTime dt))
//                return dt;
//            return null;
//        }

//        private void datePicker_ValueChanged(object sender, EventArgs e) => LoadAttendanceDataFromDb(datePicker.Value);
//        private void btnRefresh_Click(object sender, EventArgs e) => LoadAttendanceDataFromDb(datePicker.Value);
//        private void btnExport_Click(object sender, EventArgs e)
//        {
//            if (dgvAttendance.Rows.Count == 0)
//            {
//                MessageBox.Show("No attendance data to export.");
//                return;
//            }

//            if (MessageBox.Show(
//                "Export attendance data to Excel?",
//                "Export",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question) != DialogResult.Yes)
//                return;

//            ExportAttendanceToExcel();
//        }
//        private void ExportAttendanceToExcel()
//        {
//            using (SaveFileDialog sfd = new SaveFileDialog())
//            {
//                sfd.Filter = "CSV File (*.csv)|*.csv";
//                sfd.FileName = $"Attendance_{datePicker.Value:yyyyMMdd}.csv";

//                if (sfd.ShowDialog() != DialogResult.OK)
//                    return;

//                using (var writer = new StreamWriter(sfd.FileName))
//                {
//                    // === HEADER ===
//                    for (int c = 0; c < dgvAttendance.Columns.Count; c++)
//                    {
//                        if (dgvAttendance.Columns[c] is DataGridViewImageColumn)
//                            continue;

//                        writer.Write(dgvAttendance.Columns[c].HeaderText);

//                        if (c < dgvAttendance.Columns.Count - 1)
//                            writer.Write(",");
//                    }
//                    writer.WriteLine();

//                    // === ROWS ===
//                    foreach (DataGridViewRow row in dgvAttendance.Rows)
//                    {
//                        if (row.IsNewRow) continue;

//                        for (int c = 0; c < row.Cells.Count; c++)
//                        {
//                            if (row.Cells[c].OwningColumn is DataGridViewImageColumn)
//                                continue;

//                            string value = row.Cells[c].Value?.ToString() ?? "";
//                            value = value.Replace("\"", "\"\""); // escape quotes

//                            writer.Write($"\"{value}\"");

//                            if (c < row.Cells.Count - 1)
//                                writer.Write(",");
//                        }
//                        writer.WriteLine();
//                    }
//                }

//                MessageBox.Show(
//                    "Attendance exported successfully.\n\n(Open with Excel)",
//                    "Export Complete",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);
//            }
//        }

//        private void datePicker_ValueChanged_1(object sender, EventArgs e)
//        {

//        }

//        private void btnRefresh_Click_1(object sender, EventArgs e)
//        {

//        }

//        private void btnExport_Click_1(object sender, EventArgs e)
//        {

//        }
//    }
//}


using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class AttendanceRecord : UserControl
    {
        private readonly string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
              Integrated Security=True;";

        private readonly string iconFolderPath =
            @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\Properties";

        private const int ICON_SIZE = 20;

        public AttendanceRecord()
        {
            InitializeComponent();

            Load += AttendanceRecord_Load;
            datePicker.ValueChanged += datePicker_ValueChanged;
            btnRefresh.Click += btnRefresh_Click;
            btnExport.Click += btnExport_Click;

            dgvAttendance.CellMouseClick += dgvAttendance_CellMouseClick;
            dgvAttendance.DataError += (s, e) => e.ThrowException = false;
        }

        // ===================== LOAD =====================
        private void AttendanceRecord_Load(object sender, EventArgs e)
        {
            InitializeAttendanceGrid();

            datePicker.ValueChanged -= datePicker_ValueChanged;
            datePicker.Value = DateTime.Today;
            datePicker.ValueChanged += datePicker_ValueChanged;

            LoadAttendanceDataFromDb(datePicker.Value);
        }

        // ===================== GRID INIT =====================
        private void InitializeAttendanceGrid()
        {
            dgvAttendance.Columns.Clear();
            dgvAttendance.AutoGenerateColumns = false;
            dgvAttendance.AllowUserToAddRows = false;
            dgvAttendance.RowTemplate.Height = 45;
            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvAttendance.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvAttendance.Columns.Add(CreateTextColumn("EmployeeID", "ID", 60));
            dgvAttendance.Columns.Add(CreateTextColumn("EmployeeName", "Name", 180));
            dgvAttendance.Columns.Add(CreateTextColumn("TimeIn", "Time In", 70));
            dgvAttendance.Columns.Add(CreateTextColumn("TimeOut", "Time Out", 70));
            dgvAttendance.Columns.Add(CreateTextColumn("TotalHoursWorked", "Total Hours", 100));
            dgvAttendance.Columns.Add(CreateTextColumn("Status", "Status", 100));
            dgvAttendance.Columns.Add(CreateTextColumn("Remarks", "Remarks", 260));

            dgvAttendance.Columns.Add(CreateIconColumn("UpdateCol", "updfirst.png"));
            dgvAttendance.Columns.Add(CreateIconColumn("DeleteCol", "delfirst.png"));
            dgvAttendance.Columns.Add(CreateIconColumn("InfoCol", "infostatic.png"));
        }

        private DataGridViewTextBoxColumn CreateTextColumn(string name, string header, int width)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                Width = width,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
        }

        private DataGridViewImageColumn CreateIconColumn(string name, string iconFile)
        {
            var col = new DataGridViewImageColumn
            {
                Name = name,
                HeaderText = "",
                Width = ICON_SIZE,
                MinimumWidth = ICON_SIZE,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Image = LoadAndResizeIcon(iconFile),
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Resizable = DataGridViewTriState.False
            };
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.HeaderCell.Style.Padding = new Padding(0);
            return col;
        }

        // ===================== DATA LOAD =====================
        private void LoadAttendanceDataFromDb(DateTime date)
        {
            dgvAttendance.Rows.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
SELECT e.EmployeeID, e.FullName,
       a.TimeIn, a.TimeOut,
       a.TotalHoursWorked, a.Status, a.Remarks
FROM Employees e
LEFT JOIN Attendance a
    ON e.EmployeeID = a.EmployeeID
   AND a.AttendanceDate = @date
WHERE e.EmploymentStatus NOT IN ('Terminated', 'Resigned', 'Deceased')
ORDER BY e.EmployeeID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@date", date.Date);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            dgvAttendance.Rows.Add(
                                r["EmployeeID"],
                                r["FullName"],
                                r["TimeIn"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeIn"]).ToString("hh:mm tt"),
                                r["TimeOut"] == DBNull.Value ? "" : Convert.ToDateTime(r["TimeOut"]).ToString("hh:mm tt"),
                                r["TotalHoursWorked"] == DBNull.Value ? "0" : r["TotalHoursWorked"].ToString(),
                                r["Status"] == DBNull.Value ? "Absent" : r["Status"].ToString(),
                                r["Remarks"] == DBNull.Value ? "" : r["Remarks"].ToString(),
                                LoadAndResizeIcon("updfirst.png"),
                                LoadAndResizeIcon("delfirst.png"),
                                LoadAndResizeIcon("infostatic.png")
                            );
                        }
                    }
                }
            }
        }

        // ===================== ICON CLICK DISPATCH =====================
        private void dgvAttendance_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var row = dgvAttendance.Rows[e.RowIndex];
            string colName = dgvAttendance.Columns[e.ColumnIndex].Name;

            int empId = Convert.ToInt32(row.Cells["EmployeeID"].Value);
            string empName = row.Cells["EmployeeName"].Value.ToString();
            DateTime date = datePicker.Value;

            if (colName == "UpdateCol") HandleUpdateAttendance(row, empId, empName, date);
            else if (colName == "DeleteCol") HandleDeleteAttendance(row, empId, date);
            else if (colName == "InfoCol") HandleInfoAttendance(row, empId, date);
        }

        // ===================== UPDATE =====================
        private void HandleUpdateAttendance(DataGridViewRow row, int empId, string empName, DateTime date)
        {
            SwapIcon(row, "UpdateCol", "updsecond.png", "updfirst.png");

            using (var frm = new AttendanceEditForm(
                empId, empName, date,
                row.Cells["Status"].Value?.ToString() ?? "Absent",
                row.Cells["Remarks"].Value?.ToString() ?? "",
                ParseTime(row.Cells["TimeIn"].Value),
                ParseTime(row.Cells["TimeOut"].Value)))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    UpdateAttendanceRecord(
                        empId, date,
                        frm.NewTimeIn, frm.NewTimeOut,
                        (decimal)frm.TotalHoursWorked,
                        frm.IsManuallyEdited,
                        frm.NewStatus, frm.NewRemarks,
                        frm.EditReason, frm.IsLate,
                        frm.IsUndertime, frm.MissingTimeLogs);

                    LoadAttendanceDataFromDb(date);
                }
            }
        }

        private void UpdateAttendanceRecord(
            int empId, DateTime date,
            DateTime? timeIn, DateTime? timeOut,
            decimal totalHoursWorked, bool isManuallyEdited,
            string status, string remarks, string editReason,
            bool isLate, bool isUndertime, int missingTimeLogs)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
IF EXISTS (SELECT 1 FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date)
BEGIN
    UPDATE Attendance SET
        TimeIn=@timeIn, TimeOut=@timeOut, TotalHoursWorked=@totalHoursWorked,
        Status=@status, Remarks=@remarks, EditReason=@editReason,
        IsManuallyEdited=@isManuallyEdited, IsLate=@isLate, IsUndertime=@isUndertime,
        MissingTimeLogs=@missingTimeLogs, LastModifiedAt=GETDATE()
    WHERE EmployeeID=@id AND AttendanceDate=@date
END
ELSE
BEGIN
    INSERT INTO Attendance
    (EmployeeID, AttendanceDate, TimeIn, TimeOut, TotalHoursWorked, Status, Remarks,
     IsManuallyEdited, IsLate, IsUndertime, MissingTimeLogs)
    VALUES
    (@id, @date, @timeIn, @timeOut, @totalHoursWorked, @status, @remarks,
     @isManuallyEdited, @isLate, @isUndertime, @missingTimeLogs)
END";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", empId);
                    cmd.Parameters.AddWithValue("@date", date.Date);
                    cmd.Parameters.AddWithValue("@timeIn", (object)timeIn ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@timeOut", (object)timeOut ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@remarks", remarks);
                    cmd.Parameters.AddWithValue("@editReason", editReason ?? "");
                    cmd.Parameters.AddWithValue("@totalHoursWorked", totalHoursWorked);
                    cmd.Parameters.AddWithValue("@isManuallyEdited", isManuallyEdited);
                    cmd.Parameters.AddWithValue("@isLate", isLate);
                    cmd.Parameters.AddWithValue("@isUndertime", isUndertime);
                    cmd.Parameters.AddWithValue("@missingTimeLogs", missingTimeLogs);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ===================== DELETE =====================
        private void HandleDeleteAttendance(DataGridViewRow row, int empId, DateTime date)
        {
            SwapIcon(row, "DeleteCol", "delsecond.png", "delfirst.png");

            if (MessageBox.Show("Delete this attendance record?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date", conn))
                {
                    cmd.Parameters.AddWithValue("@id", empId);
                    cmd.Parameters.AddWithValue("@date", date.Date);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadAttendanceDataFromDb(date);
        }

        // ===================== INFO =====================
        private void HandleInfoAttendance(DataGridViewRow row, int empId, DateTime date)
        {
            SwapIcon(row, "InfoCol", "infosecond.png", "infostatic.png");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
SELECT EditReason, LastModifiedAt, IsManuallyEdited,
       IsLate, IsUndertime, MissingTimeLogs
FROM Attendance
WHERE EmployeeID=@id AND AttendanceDate=@date";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", empId);
                    cmd.Parameters.AddWithValue("@date", date.Date);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            bool isLate = r["IsLate"] != DBNull.Value && (bool)r["IsLate"];
                            bool isUndertime = r["IsUndertime"] != DBNull.Value && (bool)r["IsUndertime"];
                            int missingLogs = r["MissingTimeLogs"] != DBNull.Value ? (int)r["MissingTimeLogs"] : 0;

                            string flags = "";
                            if (isLate) flags += "Late, ";
                            if (isUndertime) flags += "Undertime, ";
                            if (missingLogs > 0) flags += $"Missing Time Logs: {missingLogs}, ";
                            if (string.IsNullOrEmpty(flags)) flags = "None";
                            else flags = flags.TrimEnd(',', ' ');

                            MessageBox.Show(
                                $"Manually Edited: {(bool)r["IsManuallyEdited"]}\n" +
                                $"Last Modified: {r["LastModifiedAt"]}\n" +
                                $"Edit Reason: {r["EditReason"]}\n" +
                                $"Flags: {flags}",
                                "Attendance Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No attendance record found for this date.",
                                "Attendance Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
        }

        // ===================== EXPORT =====================
        /// <summary>
        /// Opens the format picker dialog with a clean DataTable built from the current grid rows.
        /// </summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvAttendance.Rows.Count == 0)
            {
                MessageBox.Show("No attendance data to export.", "Nothing to Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Build a DataTable from the visible text columns (skip image columns)
            DataTable dt = BuildExportDataTable();

            using (var dlg = new AttendanceExportDialog(dt, datePicker.Value))
                dlg.ShowDialog();
        }

        /// <summary>
        /// Converts the text portion of the dgvAttendance rows into a DataTable
        /// that AttendanceExportDialog can consume.
        /// </summary>
        private DataTable BuildExportDataTable()
        {
            var dt = new DataTable();

            // Text column names in display order
            var textCols = new[]
            {
                "EmployeeID", "EmployeeName", "TimeIn", "TimeOut",
                "TotalHoursWorked", "Status", "Remarks"
            };

            foreach (string col in textCols)
                dt.Columns.Add(col, typeof(string));

            foreach (DataGridViewRow row in dgvAttendance.Rows)
            {
                if (row.IsNewRow) continue;

                var dr = dt.NewRow();
                foreach (string col in textCols)
                {
                    if (dgvAttendance.Columns.Contains(col))
                        dr[col] = row.Cells[col].Value?.ToString() ?? "";
                }
                dt.Rows.Add(dr);
            }

            return dt;
        }

        // ===================== REFRESH =====================
        private void btnRefresh_Click(object sender, EventArgs e) =>
            LoadAttendanceDataFromDb(datePicker.Value);

        private void datePicker_ValueChanged(object sender, EventArgs e) =>
            LoadAttendanceDataFromDb(datePicker.Value);

        // ===================== HELPERS =====================
        private void SwapIcon(DataGridViewRow row, string col, string active, string normal)
        {
            row.Cells[col].Value = LoadAndResizeIcon(active);
            Application.DoEvents();
            row.Cells[col].Value = LoadAndResizeIcon(normal);
        }

        private Image LoadAndResizeIcon(string fileName)
        {
            string path = Path.Combine(iconFolderPath, fileName);
            Bitmap bmp = new Bitmap(ICON_SIZE, ICON_SIZE);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                if (File.Exists(path))
                    using (Image img = Image.FromFile(path))
                        g.DrawImage(img, 0, 0, ICON_SIZE, ICON_SIZE);
            }
            return bmp;
        }

        private DateTime? ParseTime(object cellValue)
        {
            if (cellValue == null) return null;
            return DateTime.TryParse(cellValue.ToString(), out DateTime dt) ? dt : (DateTime?)null;
        }

        // ── dead event stubs left by designer (keep to avoid compile errors) ──
        private void datePicker_ValueChanged_1(object sender, EventArgs e) { }
        private void btnRefresh_Click_1(object sender, EventArgs e) { }
        private void btnExport_Click_1(object sender, EventArgs e) { }
    }
}