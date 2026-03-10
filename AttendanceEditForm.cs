//using System;
//using System.Windows.Forms;

//namespace Siticone_hrms
//{
//    public partial class AttendanceEditForm : Form
//    {
//        // ===== OUTPUT VALUES =====
//        public string EditReason { get; private set; }
//        public DateTime? NewTimeIn { get; private set; }
//        public DateTime? NewTimeOut { get; private set; }
//        public double TotalHoursWorked { get; private set; }
//        public string NewStatus { get; private set; }
//        public string NewRemarks { get; private set; }

//        public AttendanceEditForm(
//            int empId,
//            string empName,
//            DateTime date,
//            string status,
//            string remarks,
//            DateTime? timeIn,
//            DateTime? timeOut)
//        {
//            InitializeComponent();

//            // ===== INITIAL DATA =====
//            txtEmployeeID.Text = empId.ToString();
//            txtEmployeeName.Text = empName;
//            txtDate.Text = date.ToShortDateString();

//            cmbStatus.SelectedItem = status;
//            txtRemarks.Text = remarks;

//            if (timeIn.HasValue)
//            {
//                dtTimeIn.Hour = timeIn.Value.Hour % 12 == 0 ? 12 : timeIn.Value.Hour % 12;
//                dtTimeIn.Minute = timeIn.Value.Minute;
//                dtTimeIn.Second = 0;
//                dtTimeIn.IsAM = timeIn.Value.Hour < 12;
//            }

//            if (timeOut.HasValue)
//            {
//                dtTimeOut.Hour = timeOut.Value.Hour % 12 == 0 ? 12 : timeOut.Value.Hour % 12;
//                dtTimeOut.Minute = timeOut.Value.Minute;
//                dtTimeOut.Second = 0;
//                dtTimeOut.IsAM = timeOut.Value.Hour < 12;
//            }

//        }

//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            // SiticoneTimePicker → build DateTime manually
//            NewTimeIn = new DateTime(
//                DateTime.Today.Year,
//                DateTime.Today.Month,
//                DateTime.Today.Day,
//                dtTimeIn.Hour,
//                dtTimeIn.Minute,
//                0);

//            NewTimeOut = new DateTime(
//                DateTime.Today.Year,
//                DateTime.Today.Month,
//                DateTime.Today.Day,
//                dtTimeOut.Hour,
//                dtTimeOut.Minute,
//                0);

//            if (NewTimeOut <= NewTimeIn)
//            {
//                MessageBox.Show("Time Out must be later than Time In.");
//                return;
//            }

//            TotalHoursWorked =
//                Math.Round((NewTimeOut.Value - NewTimeIn.Value).TotalHours, 2);

//            NewStatus = cmbStatus.SelectedItem?.ToString() ?? "Absent";
//            NewRemarks = txtRemarks.Text;
//            EditReason = txtEditReason.Text;

//            if (string.IsNullOrWhiteSpace(EditReason))
//            {
//                MessageBox.Show("Edit reason is required.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult = DialogResult.OK;
//            Close();
//        }



//        private void btnCancel_Click(object sender, EventArgs e)
//        {
//            DialogResult = DialogResult.Cancel;
//            Close();
//        }

//        private void AttendanceEditForm_Load(object sender, EventArgs e)
//        {

//        }
//    }
//}




//using System;
//using System.Windows.Forms;
//using SiticoneNetFrameworkUI; // Correct namespace for your Siticone version

//namespace Siticone_hrms
//{
//    public partial class AttendanceEditForm : Form
//    {
//        // ===== OUTPUT VALUES =====
//        public string EditReason { get; private set; }
//        public DateTime? NewTimeIn { get; private set; }
//        public DateTime? NewTimeOut { get; private set; }
//        public double TotalHoursWorked { get; private set; }
//        public string NewStatus { get; private set; }
//        public string NewRemarks { get; private set; }

//        private DateTime recordDate;

//        public AttendanceEditForm(
//            int empId,
//            string empName,
//            DateTime date,
//            string status,
//            string remarks,
//            DateTime? timeIn,
//            DateTime? timeOut)
//        {
//            InitializeComponent();

//            // ===== INITIAL DATA =====
//            txtEmployeeID.Text = empId.ToString();
//            txtEmployeeName.Text = empName;
//            txtDate.Text = date.ToShortDateString();
//            recordDate = date.Date;

//            cmbStatus.SelectedItem = status;
//            txtRemarks.Text = remarks;

//            if (timeIn.HasValue)
//                SetTimePicker(dtTimeIn, timeIn.Value);

//            if (timeOut.HasValue)
//                SetTimePicker(dtTimeOut, timeOut.Value);
//        }

//        // ===== Helper: Set SiticoneTimePicker values correctly =====
//        private void SetTimePicker(SiticoneTimePicker picker, DateTime time)
//        {
//            int hour12 = time.Hour % 12;
//            picker.Hour = hour12 == 0 ? 12 : hour12;
//            picker.Minute = time.Minute;
//            picker.Second = time.Second;
//            picker.IsAM = time.Hour < 12;
//        }

//        // ===== Build DateTime from SiticoneTimePicker and record date =====
//        private DateTime? BuildDateTimeFromPicker(SiticoneTimePicker picker, DateTime baseDate)
//        {
//            try
//            {
//                int hour = picker.Hour % 12;
//                if (!picker.IsAM) hour += 12;
//                if (hour == 24) hour = 12; // handle 12AM correctly

//                return new DateTime(
//                    baseDate.Year,
//                    baseDate.Month,
//                    baseDate.Day,
//                    hour,
//                    picker.Minute,
//                    picker.Second);
//            }
//            catch
//            {
//                return null;
//            }
//        }

//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            // ===== Build NewTimeIn / NewTimeOut =====
//            NewTimeIn = BuildDateTimeFromPicker(dtTimeIn, recordDate);
//            NewTimeOut = BuildDateTimeFromPicker(dtTimeOut, recordDate);

//            if (!NewTimeIn.HasValue || !NewTimeOut.HasValue)
//            {
//                MessageBox.Show("Invalid Time In or Time Out.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            // ===== Validate Time Out > Time In =====
//            if (NewTimeOut <= NewTimeIn)
//            {
//                MessageBox.Show("Time Out must be later than Time In.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            // ===== Calculate total hours =====
//            TotalHoursWorked = Math.Round((NewTimeOut.Value - NewTimeIn.Value).TotalHours, 2);

//            // ===== Preserve other fields =====
//            NewStatus = cmbStatus.SelectedItem?.ToString() ?? "Absent";
//            NewRemarks = txtRemarks.Text;
//            EditReason = txtEditReason.Text;

//            if (string.IsNullOrWhiteSpace(EditReason))
//            {
//                MessageBox.Show("Edit reason is required.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult = DialogResult.OK;
//            Close();
//        }

//        private void btnCancel_Click(object sender, EventArgs e)
//        {
//            DialogResult = DialogResult.Cancel;
//            Close();
//        }

//        private void AttendanceEditForm_Load(object sender, EventArgs e)
//        {
//            // Optional: Initialize dynamic controls if needed
//        }
//    }
//}

//using System;
//using System.Drawing;
//using System.Windows.Forms;
//using SiticoneNetFrameworkUI;

//namespace Siticone_hrms
//{
//    public partial class AttendanceEditForm : Form
//    {

//        public string EditReason { get; private set; }
//        public DateTime? NewTimeIn { get; private set; }
//        public DateTime? NewTimeOut { get; private set; }
//        public double TotalHoursWorked { get; private set; }
//        public string NewStatus { get; private set; }
//        public string NewRemarks { get; private set; }
//        public bool IsManuallyEdited { get; private set; }

//        private readonly DateTime recordDate;
//        private bool isManualHoursEdit;
//        private Timer timeWatcher;


//        public AttendanceEditForm(
//            int empId,
//            string empName,
//            DateTime date,
//            string status,
//            string remarks,
//            DateTime? timeIn,
//            DateTime? timeOut)
//        {
//            InitializeComponent();

//            // IMPORTANT: disable autoscale (Debug bug trigger)
//            AutoScaleMode = AutoScaleMode.None;

//            recordDate = date.Date;

//            txtEmployeeID.Text = empId.ToString();
//            txtEmployeeName.Text = empName;
//            txtDate.Text = date.ToShortDateString();
//            txtRemarks.Text = remarks;
//            cmbStatus.SelectedItem = status;

//            SetTimePicker(dtTimeIn, timeIn ?? DateTime.Now);
//            SetTimePicker(dtTimeOut, timeOut ?? DateTime.Now);

//            CreateHoursWorkedTextbox();   // 🔥 FIX
//            HookButtons();                // 🔥 RESTORED

//            timeWatcher = new Timer { Interval = 500 };
//            timeWatcher.Tick += (s, e) => RecalculateTotalHours();
//            timeWatcher.Start();

//            RecalculateTotalHours();
//        }
//        private void TxtHoursWorked_Enter(object sender, EventArgs e)
//        {
//            timeWatcher?.Stop();
//        }

//        private void TxtHoursWorked_Leave(object sender, EventArgs e)
//        {
//            // If user cleared manually → resume auto calculation
//            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
//            {
//                isManualHoursEdit = false;
//                txtHoursWorked.BackColor = Color.White;
//                RecalculateTotalHours();
//                timeWatcher?.Start();
//            }
//        }

//        // ---------- FIXED HOURS WORKED ----------


//        private void CreateHoursWorkedTextbox()
//        {
//            txtHoursWorked = new TextBox
//            {
//                Name = "txtHoursWorked",
//                Location = new Point(81, 298),
//                Size = new Size(227, 30),
//                Font = new Font("Segoe UI", 9.5F),
//                Visible = true,
//                ReadOnly = false,
//                BackColor = Color.White,
//                ForeColor = Color.Black,
//                TabIndex = 16
//            };

//            txtHoursWorked.Enter += TxtHoursWorked_Enter;
//            txtHoursWorked.Leave += TxtHoursWorked_Leave;
//            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;

//            Controls.Add(txtHoursWorked);
//            txtHoursWorked.BringToFront();
//        }

//        private void TxtHoursWorked_TextChanged(object sender, EventArgs e)
//        {
//            if (!txtHoursWorked.Focused) return; // ignore programmatic updates

//            if (double.TryParse(txtHoursWorked.Text, out _))
//            {
//                isManualHoursEdit = true;
//                txtHoursWorked.BackColor = Color.LightYellow;
//            }
//            else if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
//            {
//                // User deleted everything → revert
//                isManualHoursEdit = false;
//                txtHoursWorked.BackColor = Color.White;
//                RecalculateTotalHours();
//            }
//        }

//        private void RecalculateTotalHours()
//        {
//            if (isManualHoursEdit || txtHoursWorked == null)
//                return;

//            DateTime actualIn = BuildDateTime(dtTimeIn);
//            DateTime actualOut = BuildDateTime(dtTimeOut);

//            DateTime officeIn = recordDate.AddHours(8);
//            DateTime officeOut = recordDate.AddHours(17);

//            DateTime effectiveIn = actualIn < officeIn ? officeIn : actualIn;
//            DateTime effectiveOut = actualOut > officeOut ? officeOut : actualOut;

//            if (effectiveOut <= effectiveIn)
//            {
//                SetHoursText("0.00");
//                return;
//            }

//            double hours = (effectiveOut - effectiveIn).TotalHours;
//            hours = Math.Min(8.0, Math.Round(hours, 2));

//            SetHoursText(hours.ToString("0.00"));
//        }
//        private void SetHoursText(string value)
//        {
//            txtHoursWorked.TextChanged -= TxtHoursWorked_TextChanged;
//            txtHoursWorked.Text = value;
//            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;
//        }


//        private void SetTimePicker(SiticoneTimePicker picker, DateTime time)
//        {
//            int h = time.Hour % 12;
//            picker.Hour = h == 0 ? 12 : h;
//            picker.Minute = time.Minute;
//            picker.IsAM = time.Hour < 12;
//        }

//        private DateTime BuildDateTime(SiticoneTimePicker picker)
//        {
//            int hour = picker.Hour % 12;
//            if (!picker.IsAM) hour += 12;
//            return recordDate.AddHours(hour).AddMinutes(picker.Minute);
//        }

//        // ---------- 🔥 RESTORED BUTTON LOGIC ----------
//        private void HookButtons()
//        {
//            btnSave.Click += btnSave_Click;
//            btnCancel.Click += btnCancel_Click;
//        }

//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            if (!double.TryParse(txtHoursWorked.Text, out double hours) || hours < 0)
//            {
//                MessageBox.Show("Invalid total hours.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            if (isManualHoursEdit && string.IsNullOrWhiteSpace(txtEditReason.Text))
//            {
//                MessageBox.Show("Edit reason is required for manual changes.",
//                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }
//            TotalHoursWorked = Math.Round(hours, 2);
//            IsManuallyEdited = isManualHoursEdit;
//            NewTimeIn = BuildDateTime(dtTimeIn);
//            NewTimeOut = BuildDateTime(dtTimeOut);
//            TotalHoursWorked = Math.Round(hours, 2);
//            EditReason = txtEditReason.Text;
//            NewStatus = cmbStatus.SelectedItem?.ToString() ?? "Absent";
//            NewRemarks = txtRemarks.Text;

//            DialogResult = DialogResult.OK;
//            Close();
//        }

//        private void btnCancel_Click(object sender, EventArgs e)
//        {
//            DialogResult = DialogResult.Cancel;
//            Close();
//        }
//        private void AttendanceEditForm_Load(object sender, EventArgs e)
//        {
//            // Optional: Initialize dynamic controls if needed
//        }
//    }
//}




//using System;
//using System.Drawing;
//using System.Windows.Forms;
//using SiticoneNetFrameworkUI;

//namespace Siticone_hrms
//{
//    public partial class AttendanceEditForm : Form
//    {
//        public string EditReason { get; private set; }
//        public DateTime? NewTimeIn { get; private set; }
//        public DateTime? NewTimeOut { get; private set; }
//        public double TotalHoursWorked { get; private set; }
//        public string NewStatus { get; private set; }
//        public string NewRemarks { get; private set; }
//        public bool IsManuallyEdited { get; private set; }

//        private readonly DateTime recordDate;
//        private bool isManualHoursEdit = false;
//        private bool isUserTyping = false;
//        private Timer timeWatcher;

//        public AttendanceEditForm(
//            int empId,
//            string empName,
//            DateTime date,
//            string status,
//            string remarks,
//            DateTime? timeIn,
//            DateTime? timeOut)
//        {
//            InitializeComponent();

//            // Disable autoscale to prevent debug display issues
//            AutoScaleMode = AutoScaleMode.None;

//            recordDate = date.Date;

//            txtEmployeeID.Text = empId.ToString();
//            txtEmployeeName.Text = empName;
//            txtDate.Text = date.ToShortDateString();
//            txtRemarks.Text = remarks;
//            cmbStatus.SelectedItem = status;

//            SetTimePicker(dtTimeIn, timeIn ?? DateTime.Now);
//            SetTimePicker(dtTimeOut, timeOut ?? DateTime.Now);

//            CreateHoursWorkedTextbox();
//            HookButtons();

//            // Timer to update auto-calculation
//            timeWatcher = new Timer { Interval = 500 };
//            timeWatcher.Tick += (s, e) => RecalculateTotalHours();
//            timeWatcher.Start();

//            // Initial calculation
//            RecalculateTotalHours();
//        }

//        #region Hours Worked Logic

//        private void CreateHoursWorkedTextbox()
//        {
//            txtHoursWorked = new TextBox
//            {
//                Name = "txtHoursWorked",
//                Location = new Point(81, 298),
//                Size = new Size(227, 30),
//                Font = new Font("Segoe UI", 9.5F),
//                BackColor = Color.White,
//                ForeColor = Color.Black,
//                ReadOnly = false,
//                TabIndex = 16
//            };

//            txtHoursWorked.Enter += TxtHoursWorked_Enter;
//            txtHoursWorked.Leave += TxtHoursWorked_Leave;
//            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;

//            Controls.Add(txtHoursWorked);
//            txtHoursWorked.BringToFront();
//        }

//        private void TxtHoursWorked_Enter(object sender, EventArgs e)
//        {
//            // User intends to edit → freeze auto calculation
//            isUserTyping = true;
//            timeWatcher?.Stop();
//        }

//        private void TxtHoursWorked_Leave(object sender, EventArgs e)
//        {
//            isUserTyping = false;

//            // If textbox cleared → resume auto calculation
//            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
//            {
//                isManualHoursEdit = false;
//                txtHoursWorked.BackColor = Color.White;
//                RecalculateTotalHours();
//                timeWatcher?.Start();
//            }
//        }

//        private void TxtHoursWorked_TextChanged(object sender, EventArgs e)
//        {
//            if (!txtHoursWorked.Focused)
//                return; // ignore programmatic changes

//            if (double.TryParse(txtHoursWorked.Text, out _))
//            {
//                // User typed a number → manual override
//                isManualHoursEdit = true;
//                txtHoursWorked.BackColor = Color.LightYellow;
//            }
//            else if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
//            {
//                // User cleared → revert to auto calculation
//                isManualHoursEdit = false;
//                txtHoursWorked.BackColor = Color.White;
//                RecalculateTotalHours();
//            }
//        }

//        private void RecalculateTotalHours()
//        {
//            if (isManualHoursEdit || isUserTyping || txtHoursWorked == null)
//                return;

//            DateTime actualIn = BuildDateTime(dtTimeIn);
//            DateTime actualOut = BuildDateTime(dtTimeOut);

//            if (actualOut <= actualIn)
//            {
//                SetHoursText("0.00");
//                return;
//            }

//            double hours = (actualOut - actualIn).TotalHours;
//            SetHoursText(Math.Round(hours, 2).ToString("0.00"));
//        }

//        private void SetHoursText(string value)
//        {
//            txtHoursWorked.TextChanged -= TxtHoursWorked_TextChanged;
//            txtHoursWorked.Text = value;
//            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;
//        }

//        #endregion

//        #region TimePicker Helpers

//        private void SetTimePicker(SiticoneTimePicker picker, DateTime time)
//        {
//            int h = time.Hour % 12;
//            picker.Hour = h == 0 ? 12 : h;
//            picker.Minute = time.Minute;
//            picker.IsAM = time.Hour < 12;
//        }

//        private DateTime BuildDateTime(SiticoneTimePicker picker)
//        {
//            int hour = picker.Hour % 12;
//            if (!picker.IsAM) hour += 12;
//            return recordDate.AddHours(hour).AddMinutes(picker.Minute);
//        }

//        #endregion

//        #region Button Logic

//        private void HookButtons()
//        {
//            btnSave.Click += btnSave_Click;
//            btnCancel.Click += btnCancel_Click;
//        }

//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            if (!double.TryParse(txtHoursWorked.Text, out double hours) || hours < 0)
//            {
//                MessageBox.Show("Invalid total hours.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            if (isManualHoursEdit && string.IsNullOrWhiteSpace(txtEditReason.Text))
//            {
//                MessageBox.Show("Edit reason is required for manual changes.",
//                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            TotalHoursWorked = Math.Round(hours, 2);
//            IsManuallyEdited = isManualHoursEdit;
//            NewTimeIn = BuildDateTime(dtTimeIn);
//            NewTimeOut = BuildDateTime(dtTimeOut);
//            EditReason = txtEditReason.Text;
//            NewStatus = cmbStatus.SelectedItem?.ToString() ?? "Absent";
//            NewRemarks = txtRemarks.Text;

//            DialogResult = DialogResult.OK;
//            Close();
//        }

//        private void btnCancel_Click(object sender, EventArgs e)
//        {
//            DialogResult = DialogResult.Cancel;
//            Close();
//        }

//        #endregion

//        private void AttendanceEditForm_Load(object sender, EventArgs e)
//        {
//            // Optional: initialize dynamic controls if needed
//        }
//    }
//}


//Gumgana dahil sa claude wala lang 0:00 time
//using System;
//using System.Drawing;
//using System.Windows.Forms;
//using SiticoneNetFrameworkUI;

//namespace Siticone_hrms
//{
//    public partial class AttendanceEditForm : Form
//    {
//        public string EditReason { get; private set; }
//        public DateTime? NewTimeIn { get; private set; }
//        public DateTime? NewTimeOut { get; private set; }
//        public double TotalHoursWorked { get; private set; }
//        public string NewStatus { get; private set; }
//        public string NewRemarks { get; private set; }
//        public bool IsManuallyEdited { get; private set; }

//        private readonly DateTime recordDate;
//        private bool isManualHoursEdit = false;
//        private bool isUserTyping = false;
//        private Timer timeWatcher;

//        // Work schedule constants
//        private readonly TimeSpan WORK_START = new TimeSpan(8, 0, 0);    // 8:00 AM
//        private readonly TimeSpan WORK_END = new TimeSpan(17, 0, 0);     // 5:00 PM
//        private readonly TimeSpan LUNCH_DURATION = new TimeSpan(1, 0, 0); // 1 hour
//        private const double FULL_DAY_HOURS = 8.0;

//        public AttendanceEditForm(
//            int empId,
//            string empName,
//            DateTime date,
//            string status,
//            string remarks,
//            DateTime? timeIn,
//            DateTime? timeOut)
//        {
//            InitializeComponent();

//            // Disable autoscale to prevent debug display issues
//            AutoScaleMode = AutoScaleMode.None;

//            recordDate = date.Date;

//            txtEmployeeID.Text = empId.ToString();
//            txtEmployeeName.Text = empName;
//            txtDate.Text = date.ToShortDateString();
//            txtRemarks.Text = remarks;
//            cmbStatus.SelectedItem = status;

//            SetTimePicker(dtTimeIn, timeIn ?? DateTime.Now);
//            SetTimePicker(dtTimeOut, timeOut ?? DateTime.Now);

//            CreateHoursWorkedTextbox();
//            HookButtons();
//            HookTimePickerEvents();

//            // Timer to update auto-calculation
//            timeWatcher = new Timer { Interval = 500 };
//            timeWatcher.Tick += (s, e) => RecalculateTotalHours();
//            timeWatcher.Start();

//            // Initial calculation
//            RecalculateTotalHours();
//        }

//        #region Hours Worked Logic

//        private void CreateHoursWorkedTextbox()
//        {
//            txtHoursWorked = new TextBox
//            {
//                Name = "txtHoursWorked",
//                Location = new Point(81, 298),
//                Size = new Size(227, 30),
//                Font = new Font("Segoe UI", 9.5F),
//                BackColor = Color.White,
//                ForeColor = Color.Black,
//                ReadOnly = false,
//                TabIndex = 16
//            };

//            txtHoursWorked.Enter += TxtHoursWorked_Enter;
//            txtHoursWorked.Leave += TxtHoursWorked_Leave;
//            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;
//            txtHoursWorked.KeyPress += TxtHoursWorked_KeyPress;

//            Controls.Add(txtHoursWorked);
//            txtHoursWorked.BringToFront();
//        }

//        private void TxtHoursWorked_Enter(object sender, EventArgs e)
//        {
//            // User intends to edit → freeze auto calculation
//            isUserTyping = true;
//            timeWatcher?.Stop();
//        }

//        private void TxtHoursWorked_Leave(object sender, EventArgs e)
//        {
//            isUserTyping = false;

//            // If textbox cleared → resume auto calculation
//            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
//            {
//                isManualHoursEdit = false;
//                txtHoursWorked.BackColor = Color.White;
//                RecalculateTotalHours();
//                timeWatcher?.Start();
//            }
//            else
//            {
//                // Validate and format the manual input
//                if (double.TryParse(txtHoursWorked.Text, out double hours))
//                {
//                    SetHoursText(Math.Round(hours, 2).ToString("0.00"));
//                }
//            }
//        }

//        private void TxtHoursWorked_TextChanged(object sender, EventArgs e)
//        {
//            if (!txtHoursWorked.Focused)
//                return; // ignore programmatic changes

//            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
//            {
//                // User cleared → revert to auto calculation
//                isManualHoursEdit = false;
//                txtHoursWorked.BackColor = Color.White;
//                timeWatcher?.Start();
//                RecalculateTotalHours();
//            }
//            else
//            {
//                // User is typing → manual override
//                isManualHoursEdit = true;
//                txtHoursWorked.BackColor = Color.LightYellow;
//            }
//        }

//        private void TxtHoursWorked_KeyPress(object sender, KeyPressEventArgs e)
//        {
//            // Allow only numbers, decimal point, backspace, and delete
//            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
//            {
//                e.Handled = true;
//            }

//            // Allow only one decimal point
//            if (e.KeyChar == '.' && txtHoursWorked.Text.Contains("."))
//            {
//                e.Handled = true;
//            }
//        }

//        private void HookTimePickerEvents()
//        {
//            // Since SiticoneTimePicker doesn't have ValueChanged, we'll monitor in the timer
//            // The timer will detect changes automatically every 500ms
//            // Alternatively, if there are Click or other events, hook those instead
//        }

//        private void RecalculateTotalHours()
//        {
//            if (isManualHoursEdit || isUserTyping || txtHoursWorked == null)
//                return;

//            DateTime actualIn = BuildDateTime(dtTimeIn);
//            DateTime actualOut = BuildDateTime(dtTimeOut);

//            if (actualOut <= actualIn)
//            {
//                SetHoursText("0.00");
//                return;
//            }

//            double calculatedHours = CalculatePayableHours(actualIn, actualOut);
//            SetHoursText(calculatedHours.ToString("0.00"));
//        }

//        private double CalculatePayableHours(DateTime timeIn, DateTime timeOut)
//        {
//            // Extract time components
//            TimeSpan actualIn = timeIn.TimeOfDay;
//            TimeSpan actualOut = timeOut.TimeOfDay;

//            // Clamp to work schedule (8 AM - 5 PM)
//            TimeSpan effectiveIn = actualIn < WORK_START ? WORK_START : actualIn;
//            TimeSpan effectiveOut = actualOut > WORK_END ? WORK_END : actualOut;

//            // If employee clocked in after work ends or out before work starts
//            if (effectiveIn >= WORK_END || effectiveOut <= WORK_START)
//            {
//                return 0.0;
//            }

//            // If effective out is before or equal to effective in
//            if (effectiveOut <= effectiveIn)
//            {
//                return 0.0;
//            }

//            // Calculate total hours within work schedule
//            double totalHours = (effectiveOut - effectiveIn).TotalHours;

//            // Subtract lunch break (1 hour) if worked more than lunch duration
//            if (totalHours > LUNCH_DURATION.TotalHours)
//            {
//                totalHours -= LUNCH_DURATION.TotalHours;
//            }

//            // Cap at full day hours (8 hours)
//            if (totalHours > FULL_DAY_HOURS)
//            {
//                totalHours = FULL_DAY_HOURS;
//            }

//            return Math.Round(totalHours, 2);
//        }

//        private void SetHoursText(string value)
//        {
//            // Temporarily unhook event to prevent triggering TextChanged
//            txtHoursWorked.TextChanged -= TxtHoursWorked_TextChanged;
//            txtHoursWorked.Text = value;
//            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;
//        }

//        #endregion

//        #region TimePicker Helpers

//        private void SetTimePicker(SiticoneTimePicker picker, DateTime time)
//        {
//            int h = time.Hour % 12;
//            picker.Hour = h == 0 ? 12 : h;
//            picker.Minute = time.Minute;
//            picker.IsAM = time.Hour < 12;
//        }

//        private DateTime BuildDateTime(SiticoneTimePicker picker)
//        {
//            int hour = picker.Hour % 12;
//            if (!picker.IsAM) hour += 12;
//            return recordDate.AddHours(hour).AddMinutes(picker.Minute);
//        }

//        #endregion

//        #region Button Logic

//        private void HookButtons()
//        {
//            btnSave.Click += btnSave_Click;
//            btnCancel.Click += btnCancel_Click;
//        }

//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            if (!double.TryParse(txtHoursWorked.Text, out double hours) || hours < 0)
//            {
//                MessageBox.Show("Invalid total hours. Please enter a valid number.", "Validation",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            if (isManualHoursEdit && string.IsNullOrWhiteSpace(txtEditReason.Text))
//            {
//                MessageBox.Show("Edit reason is required for manual changes.",
//                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            // Stop the timer before saving
//            timeWatcher?.Stop();

//            TotalHoursWorked = Math.Round(hours, 2);
//            IsManuallyEdited = isManualHoursEdit;
//            NewTimeIn = BuildDateTime(dtTimeIn);
//            NewTimeOut = BuildDateTime(dtTimeOut);
//            EditReason = txtEditReason.Text;
//            NewStatus = cmbStatus.SelectedItem?.ToString() ?? "Absent";
//            NewRemarks = txtRemarks.Text;

//            DialogResult = DialogResult.OK;
//            Close();
//        }

//        private void btnCancel_Click(object sender, EventArgs e)
//        {
//            timeWatcher?.Stop();
//            DialogResult = DialogResult.Cancel;
//            Close();
//        }

//        #endregion

//        private void AttendanceEditForm_Load(object sender, EventArgs e)
//        {
//            // Optional: initialize dynamic controls if needed
//        }

//        // Remove the Dispose override since it's already in the Designer.cs file
//        // The Designer.cs already handles disposal properly
//    }
//}







//gumagana dahil sa claude pd missing time out/in ang galing mwehehehe

//using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms
//{
//    public partial class AttendanceEditForm : Form
//    {
//        public string EditReason { get; private set; }
//        public DateTime? NewTimeIn { get; private set; }
//        public DateTime? NewTimeOut { get; private set; }
//        public double TotalHoursWorked { get; private set; }
//        public string NewStatus { get; private set; }
//        public string NewRemarks { get; private set; }
//        public bool IsManuallyEdited { get; private set; }

//        private readonly DateTime recordDate;
//        private bool isManualHoursEdit = false;
//        private bool isUserTyping = false;
//        private Timer timeWatcher;

//        // Work schedule constants
//        private readonly TimeSpan WORK_START = new TimeSpan(8, 0, 0);    // 8:00 AM
//        private readonly TimeSpan WORK_END = new TimeSpan(17, 0, 0);     // 5:00 PM
//        private readonly TimeSpan LUNCH_DURATION = new TimeSpan(1, 0, 0); // 1 hour
//        private const double FULL_DAY_HOURS = 8.0;

//        public AttendanceEditForm(
//            int empId,
//            string empName,
//            DateTime date,
//            string status,
//            string remarks,
//            DateTime? timeIn,
//            DateTime? timeOut)
//        {
//            InitializeComponent();

//            AutoScaleMode = AutoScaleMode.None;
//            recordDate = date.Date;

//            txtEmployeeID.Text = empId.ToString();
//            txtEmployeeName.Text = empName;
//            txtDate.Text = date.ToShortDateString();
//            txtRemarks.Text = remarks;
//            cmbStatus.SelectedItem = status;

//            // Set time pickers and their checked states
//            if (timeIn.HasValue)
//            {
//                SetTimePicker(dtTimeIn, timeIn.Value);
//                dtTimeIn.Checked = true;
//            }
//            else
//            {
//                SetTimePicker(dtTimeIn, DateTime.Now);
//                dtTimeIn.Checked = false;
//            }

//            if (timeOut.HasValue)
//            {
//                SetTimePicker(dtTimeOut, timeOut.Value);
//                dtTimeOut.Checked = true;
//            }
//            else
//            {
//                SetTimePicker(dtTimeOut, DateTime.Now);
//                dtTimeOut.Checked = false;
//            }

//            CreateHoursWorkedTextbox();
//            HookButtons();
//            HookTimePickerEvents();

//            timeWatcher = new Timer { Interval = 500 };
//            timeWatcher.Tick += TimeWatcher_Tick;
//            timeWatcher.Start();

//            RecalculateTotalHours();
//        }

//        #region Hours Worked Logic

//        private void CreateHoursWorkedTextbox()
//        {
//            txtHoursWorked = new TextBox
//            {
//                Name = "txtHoursWorked",
//                Location = new Point(81, 298),
//                Size = new Size(227, 30),
//                Font = new Font("Segoe UI", 9.5F),
//                BackColor = Color.White,
//                ForeColor = Color.Black,
//                ReadOnly = false,
//                TabIndex = 16
//            };

//            txtHoursWorked.Enter += TxtHoursWorked_Enter;
//            txtHoursWorked.Leave += TxtHoursWorked_Leave;
//            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;
//            txtHoursWorked.KeyPress += TxtHoursWorked_KeyPress;

//            Controls.Add(txtHoursWorked);
//            txtHoursWorked.BringToFront();
//        }

//        private void TxtHoursWorked_Enter(object sender, EventArgs e)
//        {
//            isUserTyping = true;
//            timeWatcher?.Stop();
//        }

//        private void TxtHoursWorked_Leave(object sender, EventArgs e)
//        {
//            isUserTyping = false;

//            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
//            {
//                isManualHoursEdit = false;
//                txtHoursWorked.BackColor = Color.White;
//                RecalculateTotalHours();
//                timeWatcher?.Start();
//            }
//            else if (double.TryParse(txtHoursWorked.Text, out double hours))
//            {
//                SetHoursText(Math.Round(hours, 2).ToString("0.00"));
//            }
//        }

//        private void TxtHoursWorked_TextChanged(object sender, EventArgs e)
//        {
//            if (!txtHoursWorked.Focused)
//                return;

//            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
//            {
//                isManualHoursEdit = false;
//                txtHoursWorked.BackColor = Color.White;
//                timeWatcher?.Start();
//                RecalculateTotalHours();
//            }
//            else
//            {
//                isManualHoursEdit = true;
//                txtHoursWorked.BackColor = Color.LightYellow;
//            }
//        }

//        private void TxtHoursWorked_KeyPress(object sender, KeyPressEventArgs e)
//        {
//            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
//                e.Handled = true;

//            if (e.KeyChar == '.' && txtHoursWorked.Text.Contains("."))
//                e.Handled = true;
//        }

//        private void HookTimePickerEvents()
//        {
//            // Hook ValueChanged events to detect when time values change
//            dtTimeIn.ValueChanged += DtTimeIn_ValueChanged;
//            dtTimeOut.ValueChanged += DtTimeOut_ValueChanged;

//            // The CloseUp event fires when the dropdown closes (user finished selecting)
//            dtTimeIn.CloseUp += DtTimeIn_CloseUp;
//            dtTimeOut.CloseUp += DtTimeOut_CloseUp;
//        }

//        private void DtTimeIn_ValueChanged(object sender, EventArgs e)
//        {
//            if (!isManualHoursEdit && dtTimeIn.Checked)
//                RecalculateTotalHours();
//        }

//        private void DtTimeOut_ValueChanged(object sender, EventArgs e)
//        {
//            if (!isManualHoursEdit && dtTimeOut.Checked)
//                RecalculateTotalHours();
//        }

//        private void DtTimeIn_CloseUp(object sender, EventArgs e)
//        {
//            if (!isManualHoursEdit)
//                RecalculateTotalHours();
//        }

//        private void DtTimeOut_CloseUp(object sender, EventArgs e)
//        {
//            if (!isManualHoursEdit)
//                RecalculateTotalHours();
//        }

//        private void TimeWatcher_Tick(object sender, EventArgs e)
//        {
//            RecalculateTotalHours();
//        }

//        private void RecalculateTotalHours()
//        {
//            if (isManualHoursEdit || isUserTyping || txtHoursWorked == null)
//                return;

//            // Check if both time pickers are checked (meaning times are set)
//            if (!dtTimeIn.Checked || !dtTimeOut.Checked)
//            {
//                SetHoursText("0.00");
//                return;
//            }

//            DateTime actualIn = BuildDateTime(dtTimeIn);
//            DateTime actualOut = BuildDateTime(dtTimeOut);

//            if (actualOut <= actualIn)
//            {
//                SetHoursText("0.00");
//                return;
//            }

//            double calculatedHours = CalculatePayableHours(actualIn, actualOut);
//            SetHoursText(calculatedHours.ToString("0.00"));
//        }

//        private double CalculatePayableHours(DateTime timeIn, DateTime timeOut)
//        {
//            TimeSpan actualIn = timeIn.TimeOfDay;
//            TimeSpan actualOut = timeOut.TimeOfDay;

//            // Clamp to work schedule (8 AM - 5 PM)
//            TimeSpan effectiveIn = actualIn < WORK_START ? WORK_START : actualIn;
//            TimeSpan effectiveOut = actualOut > WORK_END ? WORK_END : actualOut;

//            // If employee clocked in after work ends or out before work starts
//            if (effectiveIn >= WORK_END || effectiveOut <= WORK_START)
//                return 0.0;

//            // If effective out is before or equal to effective in
//            if (effectiveOut <= effectiveIn)
//                return 0.0;

//            // Calculate total hours within work schedule
//            double totalHours = (effectiveOut - effectiveIn).TotalHours;

//            // Subtract lunch break (1 hour) if worked more than lunch duration
//            if (totalHours > LUNCH_DURATION.TotalHours)
//                totalHours -= LUNCH_DURATION.TotalHours;

//            // Cap at full day hours (8 hours)
//            if (totalHours > FULL_DAY_HOURS)
//                totalHours = FULL_DAY_HOURS;

//            return Math.Round(totalHours, 2);
//        }

//        private void SetHoursText(string value)
//        {
//            txtHoursWorked.TextChanged -= TxtHoursWorked_TextChanged;
//            txtHoursWorked.Text = value;
//            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;
//        }

//        #endregion

//        #region TimePicker Helpers

//        private void SetTimePicker(DateTimePicker picker, DateTime time)
//        {
//            picker.Format = DateTimePickerFormat.Time;
//            picker.ShowUpDown = true;
//            picker.ShowCheckBox = true; // Enable the checkbox
//            picker.Value = recordDate.Date + time.TimeOfDay;
//        }

//        private DateTime BuildDateTime(DateTimePicker picker)
//        {
//            return recordDate.Date + picker.Value.TimeOfDay;
//        }

//        #endregion

//        #region Button Logic

//        private void HookButtons()
//        {
//            btnSave.Click += btnSave_Click;
//            btnCancel.Click += btnCancel_Click;
//        }

//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            // Validate hours only if at least one time is set
//            if (dtTimeIn.Checked || dtTimeOut.Checked)
//            {
//                if (!double.TryParse(txtHoursWorked.Text, out double hours) || hours < 0)
//                {
//                    MessageBox.Show("Invalid total hours. Please enter a valid number.", "Validation",
//                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                    return;
//                }
//            }

//            // Require edit reason for manual changes
//            if (isManualHoursEdit && string.IsNullOrWhiteSpace(txtEditReason.Text))
//            {
//                MessageBox.Show("Edit reason is required for manual changes.",
//                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            timeWatcher?.Stop();

//            // Parse hours (will be 0 if textbox is empty or invalid)
//            double.TryParse(txtHoursWorked.Text, out double totalHours);
//            TotalHoursWorked = Math.Round(totalHours, 2);

//            IsManuallyEdited = isManualHoursEdit;

//            // Set time values based on checkbox states
//            NewTimeIn = dtTimeIn.Checked ? (DateTime?)BuildDateTime(dtTimeIn) : null;
//            NewTimeOut = dtTimeOut.Checked ? (DateTime?)BuildDateTime(dtTimeOut) : null;

//            EditReason = txtEditReason.Text;
//            NewStatus = cmbStatus.SelectedItem?.ToString() ?? "Absent";
//            NewRemarks = txtRemarks.Text;

//            DialogResult = DialogResult.OK;
//            Close();
//        }

//        private void btnCancel_Click(object sender, EventArgs e)
//        {
//            timeWatcher?.Stop();
//            DialogResult = DialogResult.Cancel;
//            Close();
//        }

//        #endregion

//        private void AttendanceEditForm_Load(object sender, EventArgs e)
//        {
//        }
//    }
//}


//WOrking bago ilagay ang checkbox

//using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms
//{
//    public partial class AttendanceEditForm : Form
//    {
//        public string EditReason { get; private set; }
//        public DateTime? NewTimeIn { get; private set; }
//        public DateTime? NewTimeOut { get; private set; }
//        public double TotalHoursWorked { get; private set; }
//        public string NewStatus { get; private set; }
//        public string NewRemarks { get; private set; }
//        public bool IsManuallyEdited { get; private set; }

//        private readonly DateTime recordDate;
//        private bool isManualHoursEdit = false;
//        private bool isUserTyping = false;
//        private Timer timeWatcher;

//        // Work schedule constants
//        private readonly TimeSpan WORK_START = new TimeSpan(8, 0, 0);    // 8:00 AM
//        private readonly TimeSpan WORK_END = new TimeSpan(17, 0, 0);     // 5:00 PM
//        private readonly TimeSpan LUNCH_DURATION = new TimeSpan(1, 0, 0); // 1 hour
//        private const double FULL_DAY_HOURS = 8.0;

//        public AttendanceEditForm(
//            int empId,
//            string empName,
//            DateTime date,
//            string status,
//            string remarks,
//            DateTime? timeIn,
//            DateTime? timeOut)
//        {
//            InitializeComponent();

//            AutoScaleMode = AutoScaleMode.None;
//            recordDate = date.Date;

//            txtEmployeeID.Text = empId.ToString();
//            txtEmployeeName.Text = empName;
//            txtDate.Text = date.ToShortDateString();
//            txtRemarks.Text = remarks;
//            cmbStatus.SelectedItem = status;

//            // Set time pickers and their checked states
//            if (timeIn.HasValue)
//            {
//                SetTimePicker(dtTimeIn, timeIn.Value);
//                dtTimeIn.Checked = true;
//            }
//            else
//            {
//                SetTimePicker(dtTimeIn, DateTime.Now);
//                dtTimeIn.Checked = false;
//            }

//            if (timeOut.HasValue)
//            {
//                SetTimePicker(dtTimeOut, timeOut.Value);
//                dtTimeOut.Checked = true;
//            }
//            else
//            {
//                SetTimePicker(dtTimeOut, DateTime.Now);
//                dtTimeOut.Checked = false;
//            }

//            CreateHoursWorkedTextbox();
//            HookButtons();
//            HookTimePickerEvents();

//            timeWatcher = new Timer { Interval = 500 };
//            timeWatcher.Tick += TimeWatcher_Tick;
//            timeWatcher.Start();

//            RecalculateTotalHours();
//        }

//        #region Hours Worked Logic

//        private void CreateHoursWorkedTextbox()
//        {
//            txtHoursWorked = new TextBox
//            {
//                Name = "txtHoursWorked",
//                Location = new Point(81, 298),
//                Size = new Size(227, 30),
//                Font = new Font("Segoe UI", 9.5F),
//                BackColor = Color.White,
//                ForeColor = Color.Black,
//                ReadOnly = false,
//                TabIndex = 16
//            };

//            txtHoursWorked.Enter += TxtHoursWorked_Enter;
//            txtHoursWorked.Leave += TxtHoursWorked_Leave;
//            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;
//            txtHoursWorked.KeyPress += TxtHoursWorked_KeyPress;

//            Controls.Add(txtHoursWorked);
//            txtHoursWorked.BringToFront();
//        }

//        private void TxtHoursWorked_Enter(object sender, EventArgs e)
//        {
//            isUserTyping = true;
//            timeWatcher?.Stop();
//        }

//        private void TxtHoursWorked_Leave(object sender, EventArgs e)
//        {
//            isUserTyping = false;

//            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
//            {
//                isManualHoursEdit = false;
//                txtHoursWorked.BackColor = Color.White;
//                RecalculateTotalHours();
//                timeWatcher?.Start();
//            }
//            else if (double.TryParse(txtHoursWorked.Text, out double hours))
//            {
//                SetHoursText(Math.Round(hours, 2).ToString("0.00"));
//            }
//        }

//        private void TxtHoursWorked_TextChanged(object sender, EventArgs e)
//        {
//            if (!txtHoursWorked.Focused)
//                return;

//            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
//            {
//                isManualHoursEdit = false;
//                txtHoursWorked.BackColor = Color.White;
//                timeWatcher?.Start();
//                RecalculateTotalHours();
//            }
//            else
//            {
//                isManualHoursEdit = true;
//                txtHoursWorked.BackColor = Color.LightYellow;
//            }
//        }

//        private void TxtHoursWorked_KeyPress(object sender, KeyPressEventArgs e)
//        {
//            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
//                e.Handled = true;

//            if (e.KeyChar == '.' && txtHoursWorked.Text.Contains("."))
//                e.Handled = true;
//        }

//        private void HookTimePickerEvents()
//        {
//            // Hook ValueChanged events to detect when time values change
//            dtTimeIn.ValueChanged += DtTimeIn_ValueChanged;
//            dtTimeOut.ValueChanged += DtTimeOut_ValueChanged;

//            // The CloseUp event fires when the dropdown closes (user finished selecting)
//            dtTimeIn.CloseUp += DtTimeIn_CloseUp;
//            dtTimeOut.CloseUp += DtTimeOut_CloseUp;
//        }

//        private void DtTimeIn_ValueChanged(object sender, EventArgs e)
//        {
//            if (!isManualHoursEdit && dtTimeIn.Checked)
//                RecalculateTotalHours();
//        }

//        private void DtTimeOut_ValueChanged(object sender, EventArgs e)
//        {
//            if (!isManualHoursEdit && dtTimeOut.Checked)
//                RecalculateTotalHours();
//        }

//        private void DtTimeIn_CloseUp(object sender, EventArgs e)
//        {
//            if (!isManualHoursEdit)
//                RecalculateTotalHours();
//        }

//        private void DtTimeOut_CloseUp(object sender, EventArgs e)
//        {
//            if (!isManualHoursEdit)
//                RecalculateTotalHours();
//        }

//        private void TimeWatcher_Tick(object sender, EventArgs e)
//        {
//            RecalculateTotalHours();
//        }

//        private void RecalculateTotalHours()
//        {
//            if (isManualHoursEdit || isUserTyping || txtHoursWorked == null)
//                return;

//            // Check if both time pickers are checked (meaning times are set)
//            if (!dtTimeIn.Checked || !dtTimeOut.Checked)
//            {
//                SetHoursText("0.00");
//                return;
//            }

//            DateTime actualIn = BuildDateTime(dtTimeIn);
//            DateTime actualOut = BuildDateTime(dtTimeOut);

//            if (actualOut <= actualIn)
//            {
//                SetHoursText("0.00");
//                return;
//            }

//            double calculatedHours = CalculatePayableHours(actualIn, actualOut);
//            SetHoursText(calculatedHours.ToString("0.00"));
//        }

//        private double CalculatePayableHours(DateTime timeIn, DateTime timeOut)
//        {
//            TimeSpan actualIn = timeIn.TimeOfDay;
//            TimeSpan actualOut = timeOut.TimeOfDay;

//            // Clamp to work schedule (8 AM - 5 PM)
//            TimeSpan effectiveIn = actualIn < WORK_START ? WORK_START : actualIn;
//            TimeSpan effectiveOut = actualOut > WORK_END ? WORK_END : actualOut;

//            // If employee clocked in after work ends or out before work starts
//            if (effectiveIn >= WORK_END || effectiveOut <= WORK_START)
//                return 0.0;

//            // If effective out is before or equal to effective in
//            if (effectiveOut <= effectiveIn)
//                return 0.0;

//            // Calculate total hours within work schedule
//            double totalHours = (effectiveOut - effectiveIn).TotalHours;

//            // Subtract lunch break (1 hour) if worked more than lunch duration
//            if (totalHours > LUNCH_DURATION.TotalHours)
//                totalHours -= LUNCH_DURATION.TotalHours;

//            // Cap at full day hours (8 hours)
//            if (totalHours > FULL_DAY_HOURS)
//                totalHours = FULL_DAY_HOURS;

//            return Math.Round(totalHours, 2);
//        }

//        private void SetHoursText(string value)
//        {
//            txtHoursWorked.TextChanged -= TxtHoursWorked_TextChanged;
//            txtHoursWorked.Text = value;
//            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;
//        }

//        #endregion

//        #region TimePicker Helpers

//        private void SetTimePicker(DateTimePicker picker, DateTime time)
//        {
//            picker.Format = DateTimePickerFormat.Time;
//            picker.ShowUpDown = true;
//            picker.ShowCheckBox = true; // Enable the checkbox
//            picker.Value = recordDate.Date + time.TimeOfDay;
//        }

//        private DateTime BuildDateTime(DateTimePicker picker)
//        {
//            return recordDate.Date + picker.Value.TimeOfDay;
//        }

//        #endregion

//        #region Button Logic

//        private void HookButtons()
//        {
//            btnSave.Click += btnSave_Click;
//            btnCancel.Click += btnCancel_Click;
//        }

//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            // Validate hours only if at least one time is set
//            if (dtTimeIn.Checked || dtTimeOut.Checked)
//            {
//                if (!double.TryParse(txtHoursWorked.Text, out double hours) || hours < 0)
//                {
//                    MessageBox.Show("Invalid total hours. Please enter a valid number.", "Validation",
//                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                    return;
//                }
//            }


//            if (isManualHoursEdit && string.IsNullOrWhiteSpace(txtEditReason.Text))
//            {
//                MessageBox.Show("Edit reason is required for manual changes.",
//                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            timeWatcher?.Stop();


//            double.TryParse(txtHoursWorked.Text, out double totalHours);
//            TotalHoursWorked = Math.Round(totalHours, 2);

//            IsManuallyEdited = isManualHoursEdit;


//            NewTimeIn = dtTimeIn.Checked ? (DateTime?)BuildDateTime(dtTimeIn) : null;
//            NewTimeOut = dtTimeOut.Checked ? (DateTime?)BuildDateTime(dtTimeOut) : null;

//            EditReason = txtEditReason.Text;
//            NewStatus = cmbStatus.SelectedItem?.ToString() ?? "Absent";
//            NewRemarks = txtRemarks.Text;

//            DialogResult = DialogResult.OK;
//            Close();
//        }

//        private void btnCancel_Click(object sender, EventArgs e)
//        {
//            timeWatcher?.Stop();
//            DialogResult = DialogResult.Cancel;
//            Close();
//        }

//        #endregion

//        private void AttendanceEditForm_Load(object sender, EventArgs e)
//        {
//        }
//    }
//}



using System;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms
{
    public partial class AttendanceEditForm : Form
    {
        public string EditReason { get; private set; }
        public DateTime? NewTimeIn { get; private set; }
        public DateTime? NewTimeOut { get; private set; }
        public double TotalHoursWorked { get; private set; }
        public string NewStatus { get; private set; }
        public string NewRemarks { get; private set; }
        public bool IsManuallyEdited { get; private set; }

        // New properties for checkboxes
        public bool IsLate { get; private set; }
        public bool IsUndertime { get; private set; }
        public int MissingTimeLogs { get; private set; }

        private readonly DateTime recordDate;
        private bool isManualHoursEdit = false;
        private bool isUserTyping = false;
        private bool isUpdatingCheckboxes = false;
        private bool lastTimeInChecked = false;
        private bool lastTimeOutChecked = false;
        private Timer timeWatcher;

        // Work schedule constants
        private readonly TimeSpan WORK_START = new TimeSpan(8, 0, 0);    // 8:00 AM
        private readonly TimeSpan WORK_END = new TimeSpan(17, 0, 0);     // 5:00 PM
        private readonly TimeSpan LUNCH_DURATION = new TimeSpan(1, 0, 0); // 1 hour
        private const double FULL_DAY_HOURS = 8.0;

        public AttendanceEditForm(
            int empId,
            string empName,
            DateTime date,
            string status,
            string remarks,
            DateTime? timeIn,
            DateTime? timeOut)
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.None;
            recordDate = date.Date;

            txtEmployeeID.Text = empId.ToString();
            txtEmployeeName.Text = empName;
            txtDate.Text = date.ToShortDateString();
            txtRemarks.Text = remarks;
            cmbStatus.SelectedItem = status;

            // Set time pickers and their checked states
            if (timeIn.HasValue)
            {
                SetTimePicker(dtTimeIn, timeIn.Value);
                dtTimeIn.Checked = true;
            }
            else
            {
                SetTimePicker(dtTimeIn, DateTime.Now);
                dtTimeIn.Checked = false;
            }

            if (timeOut.HasValue)
            {
                SetTimePicker(dtTimeOut, timeOut.Value);
                dtTimeOut.Checked = true;
            }
            else
            {
                SetTimePicker(dtTimeOut, DateTime.Now);
                dtTimeOut.Checked = false;
            }

            CreateHoursWorkedTextbox();
            HookCheckboxEvents();
            HookButtons();
            HookTimePickerEvents();

            timeWatcher = new Timer { Interval = 500 };
            timeWatcher.Tick += TimeWatcher_Tick;
            timeWatcher.Start();

            // Initialize checkbox state tracking
            lastTimeInChecked = dtTimeIn.Checked;
            lastTimeOutChecked = dtTimeOut.Checked;

            RecalculateTotalHours();
            UpdateAttendanceCheckboxes(); // Initial update
        }

        #region Attendance Checkboxes

        private void HookCheckboxEvents()
        {
            // Hook events for the checkboxes created in the designer
            LateCheckBox.CheckedChanged += ChkLate_CheckedChanged;
            UndertimeCheckBox.CheckedChanged += ChkUndertime_CheckedChanged;
            MTICheckBox.CheckedChanged += ChkMTI_CheckedChanged;
            MTOCheckBox.CheckedChanged += ChkMTO_CheckedChanged;
        }

        private void UpdateAttendanceCheckboxes()
        {
            if (isUpdatingCheckboxes) return;

            isUpdatingCheckboxes = true;

            try
            {
                bool hasTimeIn = dtTimeIn.Checked;
                bool hasTimeOut = dtTimeOut.Checked;

                // Check for Missing Time In
                if (!hasTimeIn)
                {
                    MTICheckBox.Checked = true;
                }
                else
                {
                    MTICheckBox.Checked = false;
                }

                // Check for Missing Time Out
                if (!hasTimeOut)
                {
                    MTOCheckBox.Checked = true;
                }
                else
                {
                    MTOCheckBox.Checked = false;
                }

                // Check for Late (only if time in exists)
                if (hasTimeIn)
                {
                    DateTime actualIn = BuildDateTime(dtTimeIn);
                    TimeSpan timeInSpan = actualIn.TimeOfDay;

                    // Late if clocked in AFTER 8:00 AM
                    // On time window: 7:00 AM - 8:00 AM
                    // Late: 8:01 AM onwards
                    if (timeInSpan > WORK_START)
                    {
                        LateCheckBox.Checked = true;
                    }
                    else
                    {
                        LateCheckBox.Checked = false;
                    }
                }
                else
                {
                    LateCheckBox.Checked = false;
                }

                // Check for Undertime (only if time out exists)
                if (hasTimeOut)
                {
                    DateTime actualOut = BuildDateTime(dtTimeOut);
                    TimeSpan timeOutSpan = actualOut.TimeOfDay;

                    // Undertime if clocked out before 5:00 PM
                    if (timeOutSpan < WORK_END)
                    {
                        UndertimeCheckBox.Checked = true;
                    }
                    else
                    {
                        UndertimeCheckBox.Checked = false;
                    }
                }
                else
                {
                    UndertimeCheckBox.Checked = false;
                }
            }
            finally
            {
                isUpdatingCheckboxes = false;
            }
        }

        // Event handlers to allow manual override
        private void ChkLate_CheckedChanged(object sender, EventArgs e)
        {
            // User can manually override
        }

        private void ChkUndertime_CheckedChanged(object sender, EventArgs e)
        {
            // User can manually override
        }

        private void ChkMTI_CheckedChanged(object sender, EventArgs e)
        {
            // User can manually override
        }

        private void ChkMTO_CheckedChanged(object sender, EventArgs e)
        {
            // User can manually override
        }

        #endregion

        #region Hours Worked Logic

        private void CreateHoursWorkedTextbox()
        {
            txtHoursWorked = new TextBox
            {
                Name = "txtHoursWorked",
                Location = new Point(81, 298),
                Size = new Size(227, 30),
                Font = new Font("Segoe UI", 9.5F),
                BackColor = Color.White,
                ForeColor = Color.Black,
                ReadOnly = false,
                TabIndex = 16
            };

            txtHoursWorked.Enter += TxtHoursWorked_Enter;
            txtHoursWorked.Leave += TxtHoursWorked_Leave;
            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;
            txtHoursWorked.KeyPress += TxtHoursWorked_KeyPress;

            Controls.Add(txtHoursWorked);
            txtHoursWorked.BringToFront();
        }

        private void TxtHoursWorked_Enter(object sender, EventArgs e)
        {
            isUserTyping = true;
            timeWatcher?.Stop();
        }

        private void TxtHoursWorked_Leave(object sender, EventArgs e)
        {
            isUserTyping = false;

            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
            {
                isManualHoursEdit = false;
                txtHoursWorked.BackColor = Color.White;
                RecalculateTotalHours();
                timeWatcher?.Start();
            }
            else if (double.TryParse(txtHoursWorked.Text, out double hours))
            {
                SetHoursText(Math.Round(hours, 2).ToString("0.00"));
            }
        }

        private void TxtHoursWorked_TextChanged(object sender, EventArgs e)
        {
            if (!txtHoursWorked.Focused)
                return;

            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
            {
                isManualHoursEdit = false;
                txtHoursWorked.BackColor = Color.White;
                timeWatcher?.Start();
                RecalculateTotalHours();
            }
            else
            {
                isManualHoursEdit = true;
                txtHoursWorked.BackColor = Color.LightYellow;
            }
        }

        private void TxtHoursWorked_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (e.KeyChar == '.' && txtHoursWorked.Text.Contains("."))
                e.Handled = true;
        }

        private void HookTimePickerEvents()
        {
            // Hook ValueChanged events to detect when time values change
            dtTimeIn.ValueChanged += DtTimeIn_ValueChanged;
            dtTimeOut.ValueChanged += DtTimeOut_ValueChanged;

            // The CloseUp event fires when the dropdown closes (user finished selecting)
            dtTimeIn.CloseUp += DtTimeIn_CloseUp;
            dtTimeOut.CloseUp += DtTimeOut_CloseUp;
        }

        private void DtTimeIn_ValueChanged(object sender, EventArgs e)
        {
            if (!isManualHoursEdit && dtTimeIn.Checked)
            {
                RecalculateTotalHours();
                UpdateAttendanceCheckboxes();
            }
        }

        private void DtTimeOut_ValueChanged(object sender, EventArgs e)
        {
            if (!isManualHoursEdit && dtTimeOut.Checked)
            {
                RecalculateTotalHours();
                UpdateAttendanceCheckboxes();
            }
        }

        private void DtTimeIn_CloseUp(object sender, EventArgs e)
        {
            if (!isManualHoursEdit)
            {
                RecalculateTotalHours();
                UpdateAttendanceCheckboxes();
            }
        }

        private void DtTimeOut_CloseUp(object sender, EventArgs e)
        {
            if (!isManualHoursEdit)
            {
                RecalculateTotalHours();
                UpdateAttendanceCheckboxes();
            }
        }

        private void TimeWatcher_Tick(object sender, EventArgs e)
        {
            // Check if checkbox states have changed
            bool timeInChecked = dtTimeIn.Checked;
            bool timeOutChecked = dtTimeOut.Checked;

            if (timeInChecked != lastTimeInChecked || timeOutChecked != lastTimeOutChecked)
            {
                lastTimeInChecked = timeInChecked;
                lastTimeOutChecked = timeOutChecked;

                UpdateAttendanceCheckboxes();

                if (!isManualHoursEdit)
                {
                    RecalculateTotalHours();
                }
            }
            else
            {
                RecalculateTotalHours();
            }
        }

        private void RecalculateTotalHours()
        {
            if (isManualHoursEdit || isUserTyping || txtHoursWorked == null)
                return;

            // Check if both time pickers are checked (meaning times are set)
            if (!dtTimeIn.Checked || !dtTimeOut.Checked)
            {
                SetHoursText("0.00");
                return;
            }

            DateTime actualIn = BuildDateTime(dtTimeIn);
            DateTime actualOut = BuildDateTime(dtTimeOut);

            if (actualOut <= actualIn)
            {
                SetHoursText("0.00");
                return;
            }

            double calculatedHours = CalculatePayableHours(actualIn, actualOut);
            SetHoursText(calculatedHours.ToString("0.00"));
        }

        private double CalculatePayableHours(DateTime timeIn, DateTime timeOut)
        {
            TimeSpan actualIn = timeIn.TimeOfDay;
            TimeSpan actualOut = timeOut.TimeOfDay;

            // Clamp to work schedule (8 AM - 5 PM)
            TimeSpan effectiveIn = actualIn < WORK_START ? WORK_START : actualIn;
            TimeSpan effectiveOut = actualOut > WORK_END ? WORK_END : actualOut;

            // If employee clocked in after work ends or out before work starts
            if (effectiveIn >= WORK_END || effectiveOut <= WORK_START)
                return 0.0;

            // If effective out is before or equal to effective in
            if (effectiveOut <= effectiveIn)
                return 0.0;

            // Calculate total hours within work schedule
            double totalHours = (effectiveOut - effectiveIn).TotalHours;

            // Subtract lunch break (1 hour) if worked more than lunch duration
            if (totalHours > LUNCH_DURATION.TotalHours)
                totalHours -= LUNCH_DURATION.TotalHours;

            // Cap at full day hours (8 hours)
            if (totalHours > FULL_DAY_HOURS)
                totalHours = FULL_DAY_HOURS;

            return Math.Round(totalHours, 2);
        }

        private void SetHoursText(string value)
        {
            txtHoursWorked.TextChanged -= TxtHoursWorked_TextChanged;
            txtHoursWorked.Text = value;
            txtHoursWorked.TextChanged += TxtHoursWorked_TextChanged;
        }

        #endregion

        #region TimePicker Helpers

        private void SetTimePicker(DateTimePicker picker, DateTime time)
        {
            picker.Format = DateTimePickerFormat.Time;
            picker.ShowUpDown = true;
            picker.ShowCheckBox = true; // Enable the checkbox
            picker.Value = recordDate.Date + time.TimeOfDay;
        }

        private DateTime BuildDateTime(DateTimePicker picker)
        {
            return recordDate.Date + picker.Value.TimeOfDay;
        }

        #endregion

        #region Button Logic

        private void HookButtons()
        {
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate hours only if at least one time is set
            if (dtTimeIn.Checked || dtTimeOut.Checked)
            {
                if (!double.TryParse(txtHoursWorked.Text, out double hours) || hours < 0)
                {
                    MessageBox.Show("Invalid total hours. Please enter a valid number.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (isManualHoursEdit && string.IsNullOrWhiteSpace(txtEditReason.Text))
            {
                MessageBox.Show("Edit reason is required for manual changes.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            timeWatcher?.Stop();

            double.TryParse(txtHoursWorked.Text, out double totalHours);
            TotalHoursWorked = Math.Round(totalHours, 2);

            IsManuallyEdited = isManualHoursEdit;

            NewTimeIn = dtTimeIn.Checked ? (DateTime?)BuildDateTime(dtTimeIn) : null;
            NewTimeOut = dtTimeOut.Checked ? (DateTime?)BuildDateTime(dtTimeOut) : null;

            EditReason = txtEditReason.Text;
            NewStatus = cmbStatus.SelectedItem?.ToString() ?? "Absent";
            NewRemarks = txtRemarks.Text;

            // Set checkbox values
            IsLate = LateCheckBox.Checked;
            IsUndertime = UndertimeCheckBox.Checked;

            // Calculate MissingTimeLogs count
            int missingCount = 0;
            if (MTICheckBox.Checked) missingCount++;
            if (MTOCheckBox.Checked) missingCount++;
            MissingTimeLogs = missingCount;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            timeWatcher?.Stop();
            DialogResult = DialogResult.Cancel;
            Close();
        }

        #endregion

        private void AttendanceEditForm_Load(object sender, EventArgs e)
        {
        }
    }
}