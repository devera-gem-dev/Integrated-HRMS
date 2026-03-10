using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms.Forms.Legal
{
    public partial class AddEditConsentForm : Form
    {
        private bool isEditMode;
        private int? currentConsentFormID;

        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
      Integrated Security=True;MultipleActiveResultSets=True;";

        public AddEditConsentForm(bool isEdit = false, int? consentFormID = null)
        {
            isEditMode = isEdit;
            currentConsentFormID = consentFormID;
            InitializeComponent();
            InitializeFormMode();
            LoadEmployees();
            LoadFormTypes();
            LoadStatusOptions();

            if (isEditMode && currentConsentFormID.HasValue)
            {
                LoadConsentFormData(currentConsentFormID.Value);
            }

            AttachEventHandlers();
        }

        private void InitializeFormMode()
        {
            lblTitle.Text = isEditMode ? "<b>Edit Consent Form</b>" : "<b>Add Consent Form</b>";
            btnSave.Text = isEditMode ? "Update" : "Save";
        }

        private void LoadEmployees()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT EmployeeID, FullName 
                        FROM Employees 
                        WHERE EmploymentStatus = 'Active'
                        ORDER BY FullName ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        cboEmployee.DisplayMember = "FullName";
                        cboEmployee.ValueMember = "EmployeeID";
                        cboEmployee.DataSource = dt;
                        cboEmployee.SelectedIndex = -1; // Clear selection
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadStatusOptions()
        {
            // Add status options
            cboStatus.Items.Clear();
            cboStatus.Items.Add("Active");
            cboStatus.Items.Add("Pending");
            cboStatus.Items.Add("Expired");
            cboStatus.Items.Add("Terminated");

            // Default to "Active" for new forms
            if (!isEditMode)
            {
                cboStatus.SelectedItem = "Active";
            }
        }

        private void LoadFormTypes()
        {
            cboFormType.Items.Clear();
            cboFormType.Items.Add("Data Collection");
            cboFormType.Items.Add("Biometric");
            cboFormType.Items.Add("Both");
            cboFormType.SelectedIndex = -1;
        }

        private void LoadConsentFormData(int consentFormID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    EmployeeID,
                    FormType,
                    DateSigned,
                    Status,
                    Notes
                FROM ConsentForms
                WHERE ConsentFormID = @ConsentFormID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConsentFormID", consentFormID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cboEmployee.SelectedValue = reader["EmployeeID"];
                                cboFormType.SelectedItem = reader["FormType"].ToString();
                                dtpSignDate.Value = Convert.ToDateTime(reader["DateSigned"]);
                                cboStatus.SelectedItem = reader["Status"].ToString(); // Add this line

                                if (reader["Notes"] != DBNull.Value)
                                {
                                    txtNotes.Text = reader["Notes"].ToString();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading consent form data: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AttachEventHandlers()
        {
            btnClose.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnCloseBottom.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (cboEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an employee.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboEmployee.Focus();
                return;
            }

            if (cboFormType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a consent form type.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboFormType.Focus();
                return;
            }

            if (cboStatus.SelectedIndex == -1) // Add validation for Status
            {
                MessageBox.Show("Please select a status.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboStatus.Focus();
                return;
            }

            // Save to database
            try
            {
                if (isEditMode && currentConsentFormID.HasValue)
                {
                    UpdateConsentForm();
                }
                else
                {
                    InsertConsentForm();
                }

                string message = isEditMode
                    ? "Consent form updated successfully!"
                    : "Consent form added successfully!";

                MessageBox.Show(message, "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving consent form: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InsertConsentForm()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            INSERT INTO ConsentForms 
            (EmployeeID, FormType, ConsentGiven, DateSigned, Status, Notes, CreatedAt)
            VALUES 
            (@EmployeeID, @FormType, @ConsentGiven, @DateSigned, @Status, @Notes, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeID", cboEmployee.SelectedValue);
                    cmd.Parameters.AddWithValue("@FormType", cboFormType.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@ConsentGiven",
                        cboStatus.SelectedItem.ToString() == "Active" ? 1 : 0);
                    cmd.Parameters.AddWithValue("@DateSigned", dtpSignDate.Value.Date);
                    cmd.Parameters.AddWithValue("@Status", cboStatus.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Notes",
                        string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void UpdateConsentForm()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            UPDATE ConsentForms 
            SET 
                EmployeeID = @EmployeeID,
                FormType = @FormType,
                DateSigned = @DateSigned,
                Status = @Status,
                Notes = @Notes,
                UpdatedAt = GETDATE()
            WHERE ConsentFormID = @ConsentFormID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ConsentFormID", currentConsentFormID.Value);
                    cmd.Parameters.AddWithValue("@EmployeeID", cboEmployee.SelectedValue);
                    cmd.Parameters.AddWithValue("@FormType", cboFormType.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@DateSigned", dtpSignDate.Value.Date);
                    cmd.Parameters.AddWithValue("@Status", cboStatus.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Notes",
                        string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void SetConsentData(string employeeName, string formType, DateTime signDate, string status, string notes)
        {
            cboEmployee.Text = employeeName;
            cboFormType.Text = formType;
            dtpSignDate.Value = signDate;
            cboStatus.Text = status;
            txtNotes.Text = notes;
        }
    }
}