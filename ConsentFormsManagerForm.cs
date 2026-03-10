using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms.Forms.Legal
{
    public partial class ConsentFormsManagerForm : Form
    {
        private Guna2Panel pnlHeader;
        private Guna2HtmlLabel lblTitle;
        private Guna2ControlBox btnClose;
        private Guna2DataGridView dgvConsentForms;
        private Guna2Panel pnlActions;
        private Guna2Button btnAdd;
        private Guna2Button btnEdit;
        private Guna2Button btnDelete;
        private Guna2Button btnViewTemplate;
        private Guna2Button btnPrint;
        private Guna2Button btnCloseBottom;
        private Guna2Panel pnlBorder;

        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
      Initial Catalog=C:\USERS\ADMINPC\ONEDRIVE\DOCUMENTS\DB-HRMS.MDF;
      Integrated Security=True;MultipleActiveResultSets=True;";
        public ConsentFormsManagerForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadConsentForms();
        }
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1000, 650);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(60, 60, 60);
            this.Padding = new Padding(2);
            this.ShowInTaskbar = false;
            this.Name = "ConsentFormsManagerForm";
            this.Text = "Consent Forms Manager";
            this.ResumeLayout(false);
        }
        private void InitializeCustomComponents()
        {
            // Border panel
            pnlBorder = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                BorderRadius = 0,
                Name = "pnlBorder"
            };

            // Header
            pnlHeader = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                FillColor = Color.FromArgb(126, 87, 194)
            };

            lblTitle = new Guna2HtmlLabel
            {
                Text = "<b>Employee Consent Forms Manager</b>",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(30, 20),
                AutoSize = true
            };

            btnClose = new Guna2ControlBox
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(948, 15),
                Size = new Size(45, 45),
                FillColor = Color.Transparent,
                IconColor = Color.White,
                HoverState = { FillColor = Color.FromArgb(232, 65, 24) }
            };
            btnClose.Click += (s, e) => this.Close();

            // Action Panel
            pnlActions = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                FillColor = Color.FromArgb(250, 250, 250)
            };

            btnAdd = CreateActionButton("Add Consent", 30, Color.FromArgb(46, 213, 115));
            btnAdd.Click += BtnAdd_Click;

            btnEdit = CreateActionButton("Edit", 180, Color.FromArgb(52, 152, 219));
            btnEdit.Click += BtnEdit_Click;

            btnDelete = CreateActionButton("Delete", 330, Color.FromArgb(231, 76, 60));
            btnDelete.Click += BtnDelete_Click;

            btnViewTemplate = CreateActionButton("View Template", 480, Color.FromArgb(155, 89, 182));
            btnViewTemplate.Click += BtnViewTemplate_Click;

            btnPrint = CreateActionButton("Print Selected", 650, Color.FromArgb(52, 73, 94));
            btnPrint.Click += BtnPrint_Click;

            pnlActions.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnViewTemplate, btnPrint });

            // DataGridView
            dgvConsentForms = new Guna2DataGridView
            {
                Location = new Point(30, 170),
                Size = new Size(940, 390),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 35 }
            };

            dgvConsentForms.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(126, 87, 194);
            dgvConsentForms.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvConsentForms.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Bottom Close Button
            btnCloseBottom = new Guna2Button
            {
                Text = "Close",
                Size = new Size(140, 45),
                Location = new Point(830, 580),
                BorderRadius = 8,
                FillColor = Color.FromArgb(231, 76, 60),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCloseBottom.Click += (s, e) => this.Close();

            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Controls.Add(lblTitle);

            pnlBorder.Controls.Add(btnCloseBottom);
            pnlBorder.Controls.Add(dgvConsentForms);
            pnlBorder.Controls.Add(pnlActions);
            pnlBorder.Controls.Add(pnlHeader);

            this.Controls.Add(pnlBorder);
        }
        private Guna2Button CreateActionButton(string text, int x, Color fillColor)
        {
            return new Guna2Button
            {
                Text = text,
                Size = new Size(140, 40),
                Location = new Point(x, 20),
                BorderRadius = 6,
                FillColor = fillColor,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }
        private void LoadConsentForms()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            cf.ConsentFormID,
                            e.FullName AS [Employee Name],
                            cf.FormType AS [Form Type],
                            FORMAT(cf.DateSigned, 'MM/dd/yyyy') AS [Date Signed],
                            cf.Status,
                            CASE 
                                WHEN cf.DateExpiry IS NOT NULL AND cf.DateExpiry < GETDATE() 
                                    THEN 'Expired'
                                ELSE cf.Status
                            END AS [Current Status]
                        FROM ConsentForms cf
                        INNER JOIN Employees e ON cf.EmployeeID = e.EmployeeID
                        ORDER BY cf.DateSigned DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvConsentForms.DataSource = dt;

                        // Hide the ID column but keep it for reference
                        if (dgvConsentForms.Columns["ConsentFormID"] != null)
                        {
                            dgvConsentForms.Columns["ConsentFormID"].Visible = false;
                        }

                        // Set column widths
                        if (dgvConsentForms.Columns["Employee Name"] != null)
                            dgvConsentForms.Columns["Employee Name"].Width = 200;

                        if (dgvConsentForms.Columns["Form Type"] != null)
                            dgvConsentForms.Columns["Form Type"].Width = 180;

                        if (dgvConsentForms.Columns["Date Signed"] != null)
                            dgvConsentForms.Columns["Date Signed"].Width = 120;

                        if (dgvConsentForms.Columns["Current Status"] != null)
                            dgvConsentForms.Columns["Current Status"].Width = 120;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading consent forms: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new AddEditConsentForm(isEdit: false))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadConsentForms();
                }
            }
        }
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvConsentForms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a consent form to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get the ConsentFormID from the hidden column
            int consentFormID = Convert.ToInt32(dgvConsentForms.SelectedRows[0].Cells["ConsentFormID"].Value);

            using (var form = new AddEditConsentForm(isEdit: true, consentFormID: consentFormID))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadConsentForms();
                }
            }
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvConsentForms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a consent form to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string employeeName = dgvConsentForms.SelectedRows[0].Cells["Employee Name"].Value.ToString();
            string formType = dgvConsentForms.SelectedRows[0].Cells["Form Type"].Value.ToString();

            var result = MessageBox.Show(
                $"Are you sure you want to delete the {formType} consent form for {employeeName}?\n\n" +
                "This action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int consentFormID = Convert.ToInt32(dgvConsentForms.SelectedRows[0].Cells["ConsentFormID"].Value);

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM ConsentForms WHERE ConsentFormID = @ConsentFormID";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ConsentFormID", consentFormID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    LoadConsentForms();
                    MessageBox.Show("Consent form deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting consent form: {ex.Message}", "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void BtnViewTemplate_Click(object sender, EventArgs e)
        {
            using (var form = new ConsentFormTemplateForm())
            {
                form.ShowDialog();
            }
        }
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (dgvConsentForms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a consent form to print.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string employeeName = dgvConsentForms.SelectedRows[0].Cells["Employee Name"].Value.ToString();
            string formType = dgvConsentForms.SelectedRows[0].Cells["Form Type"].Value.ToString();

            MessageBox.Show($"Printing {formType} consent form for {employeeName}...", "Print",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // TODO: Implement actual printing logic
        }
    }
}