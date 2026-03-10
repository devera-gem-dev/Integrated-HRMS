using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    /// <summary>
    /// A focused edit modal for former employees.
    /// Only allows changing: Employment Status, Date Hired, Date End, Contact Number.
    /// Personal information is displayed as read-only for context but cannot be edited.
    /// </summary>
    public class FormerEmployeeEditForm : Form
    {
        // ── editable controls ──────────────────────────────────────────
        private ComboBox cmbStatus;
        private DateTimePicker dpDateHired;
        private DateTimePicker dpDateEnd;
        private CheckBox chkClearDateEnd;
        private TextBox txtContact;

        // ── buttons ───────────────────────────────────────────────────
        private Button btnSave;
        private Button btnCancel;

        private readonly int _employeeID;
        private readonly string _connectionString;

        public FormerEmployeeEditForm(
            int employeeID,
            string fullName,
            string currentStatus,
            DateTime dateHired,
            DateTime? dateEnd,
            string contact,
            string connectionString)
        {
            _employeeID = employeeID;
            _connectionString = connectionString;

            BuildUI(fullName, currentStatus, dateHired, dateEnd, contact);
        }

        private void BuildUI(string fullName, string currentStatus,
                             DateTime dateHired, DateTime? dateEnd, string contact)
        {
            // ── Form properties ────────────────────────────────────────
            this.Text = "Edit Employment Info";
            this.Size = new Size(440, 390);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.Font = new Font("Segoe UI", 9.5f);

            int labelW = 130;
            int fieldW = 260;
            int leftX = 20;
            int fieldX = leftX + labelW + 8;
            int y = 16;
            int rowH = 38;

            // ── Header strip ──────────────────────────────────────────
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(99, 102, 241)
            };
            pnlHeader.Paint += (s, pe) =>
            {
                using (var br = new LinearGradientBrush(pnlHeader.ClientRectangle,
                    Color.FromArgb(99, 102, 241), Color.FromArgb(139, 92, 246),
                    LinearGradientMode.Horizontal))
                    pe.Graphics.FillRectangle(br, pnlHeader.ClientRectangle);
            };

            var lblHeaderTitle = new Label
            {
                Text = "Edit Employment Information",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(16, 10),
                Size = new Size(340, 22),
            };
            var lblHeaderSub = new Label
            {
                Text = $"Employee: {fullName}",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(220, 220, 255),
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(16, 34),
                Size = new Size(340, 16),
            };
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblHeaderSub);
            this.Controls.Add(pnlHeader);

            // ── Info notice ───────────────────────────────────────────
            var lblNotice = new Label
            {
                Text = "ℹ  Only employment details can be edited for former employees.",
                Font = new Font("Segoe UI", 8f, FontStyle.Italic),
                ForeColor = Color.FromArgb(99, 102, 241),
                BackColor = Color.FromArgb(238, 242, 255),
                Location = new Point(10, 66),
                Size = new Size(400, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 0, 0)
            };
            this.Controls.Add(lblNotice);

            y = 100;

            // ── Employment Status ──────────────────────────────────────
            AddLabel("Employment Status:", leftX, y, labelW);
            cmbStatus = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f),
                Location = new Point(fieldX, y - 2),
                Size = new Size(fieldW, 26),
                TabIndex = 0
            };
            cmbStatus.Items.AddRange(new object[] { "Resigned", "Terminated", "Deceased" });
            cmbStatus.SelectedItem = currentStatus;
            if (cmbStatus.SelectedIndex < 0) cmbStatus.SelectedIndex = 0;
            this.Controls.Add(cmbStatus);
            y += rowH;

            // ── Date Hired ────────────────────────────────────────────
            AddLabel("Date Hired:", leftX, y, labelW);
            dpDateHired = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10f),
                Location = new Point(fieldX, y - 2),
                Size = new Size(fieldW, 26),
                MinDate = new DateTime(2020, 6, 16),
                MaxDate = new DateTime(2026, 12, 31),
                Value = (dateHired >= new DateTime(2020, 6, 16) && dateHired <= new DateTime(2026, 12, 31))
                           ? dateHired : DateTime.Today,
                TabIndex = 1
            };
            this.Controls.Add(dpDateHired);
            y += rowH;

            // ── Date End ──────────────────────────────────────────────
            AddLabel("Date End:", leftX, y, labelW);
            dpDateEnd = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10f),
                Location = new Point(fieldX, y - 2),
                Size = new Size(fieldW - 90, 26),
                MinDate = new DateTime(2020, 1, 1),
                MaxDate = new DateTime(2030, 12, 31),
                Value = dateEnd.HasValue ? dateEnd.Value : DateTime.Today,
                Enabled = dateEnd.HasValue,
                TabIndex = 2
            };
            this.Controls.Add(dpDateEnd);

            chkClearDateEnd = new CheckBox
            {
                Text = "Clear",
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(fieldX + fieldW - 82, y),
                Size = new Size(70, 20),
                Checked = !dateEnd.HasValue,
                TabIndex = 3
            };
            chkClearDateEnd.CheckedChanged += (s, e) =>
            {
                dpDateEnd.Enabled = !chkClearDateEnd.Checked;
            };
            this.Controls.Add(chkClearDateEnd);
            y += rowH;

            // ── Contact Number ────────────────────────────────────────
            AddLabel("Contact Number:", leftX, y, labelW);
            txtContact = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f),
                Location = new Point(fieldX, y - 2),
                Size = new Size(fieldW, 26),
                Text = contact,
                MaxLength = 15,
                TabIndex = 4
            };
            txtContact.KeyPress += (s, ke) =>
            {
                if (!char.IsControl(ke.KeyChar) && !char.IsDigit(ke.KeyChar)) ke.Handled = true;
            };
            this.Controls.Add(txtContact);
            y += rowH + 10;

            // ── Divider ───────────────────────────────────────────────
            var divider = new Panel
            {
                BackColor = Color.FromArgb(226, 232, 240),
                Location = new Point(10, y),
                Size = new Size(400, 1)
            };
            this.Controls.Add(divider);
            y += 10;

            // ── Buttons ───────────────────────────────────────────────
            btnCancel = new Button
            {
                Text = "Cancel",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(220, y + 4),
                Size = new Size(90, 32),
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand,
                TabIndex = 5
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            this.Controls.Add(btnCancel);

            btnSave = new Button
            {
                Text = "Save Changes",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(318, y + 4),
                Size = new Size(106, 32),
                Cursor = Cursors.Hand,
                TabIndex = 6
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void AddLabel(string text, int x, int y, int w)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(x, y + 3),
                Size = new Size(w, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lbl);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Contact Number cannot be empty.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime? newDateEnd = chkClearDateEnd.Checked ? (DateTime?)null : dpDateEnd.Value;

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string sql = @"UPDATE Employees SET
                        EmploymentStatus    = @Status,
                        DateHired           = @DateHired,
                        DateEnd             = @DateEnd,
                        ReasonForLeaving    = @Reason,
                        ContactNumber       = @Contact
                        WHERE EmployeeID    = @ID";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "Resigned");
                    cmd.Parameters.AddWithValue("@DateHired", dpDateHired.Value);
                    cmd.Parameters.AddWithValue("@DateEnd", newDateEnd.HasValue ? (object)newDateEnd.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Reason", cmbStatus.SelectedItem?.ToString() ?? "Resigned");
                    cmd.Parameters.AddWithValue("@Contact", txtContact.Text.Trim());
                    cmd.Parameters.AddWithValue("@ID", _employeeID);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Employment information updated successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}