using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class JobRolesForm : Form
    {
        private string connectionString;
        private DataGridView dgvJobRoles;
        private Button btnAdd, btnEdit, btnDelete, btnClose;
        private Panel headerPanel, buttonPanel;
        

        public JobRolesForm(string connString)
        {
            connectionString = connString;
            InitializeComponent();
            SetupCustomControls();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 550);
            this.Name = "JobRolesForm";
            this.Text = "Job Roles & Daily Rates";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.ResumeLayout(false);
        }

        private void SetupCustomControls()
        {
            // Button Panel
            buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(236, 240, 241)
            };
            this.Controls.Add(buttonPanel);

            btnAdd = CreateButton("Add New", new Point(20, 17), Color.FromArgb(39, 174, 96));
            btnEdit = CreateButton("Edit", new Point(140, 17), Color.FromArgb(52, 152, 219));
            btnDelete = CreateButton("Delete", new Point(240, 17), Color.FromArgb(231, 76, 60));
            btnClose = CreateButton("Close", new Point(650, 17), Color.FromArgb(149, 165, 166));

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click += (s, e) => this.Close();

            buttonPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnClose });

            // Header Panel
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(52, 152, 219)
            };
            this.Controls.Add(headerPanel);

            Label titleLabel = new Label
            {
                Text = "Job Roles & Daily Rates Configuration",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 25),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(titleLabel);


            // DataGridView
            //dgvJobRoles = new DataGridView
            //{
            //    Dock = DockStyle.Fill,
            //    AllowUserToAddRows = false,
            //    AllowUserToDeleteRows = false,
            //    ReadOnly = true,
            //    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            //    MultiSelect = false,
            //    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            //    BackgroundColor = Color.White,
            //    BorderStyle = BorderStyle.None,
            //    RowHeadersVisible = false,
            //    ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            //    ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            //    {
            //        BackColor = Color.FromArgb(52, 152, 219),
            //        ForeColor = Color.White,
            //        Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            //        Padding = new Padding(5)
            //    }
            //};
            //this.Controls.Add(dgvJobRoles);
            dgvJobRoles = new DataGridView
            {
                Top = headerPanel.Bottom + 10,
                Left = 0,
                Width = this.ClientSize.Width,
                Height = this.ClientSize.Height - headerPanel.Height - buttonPanel.Height - 10,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,

                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(52, 152, 219),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                    Padding = new Padding(5)
                }
            };
            this.Controls.Add(dgvJobRoles);



        }


        private Button CreateButton(string text, Point location, Color backColor)
        {
            return new Button
            {
                Text = text,
                Size = new Size(100, 36),
                Location = location,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT JobRoleID, JobTitle, DailyRate, Description, IsActive,
                                    (SELECT COUNT(*) FROM Employees WHERE JobRoleID = JobRoles.JobRoleID) as EmployeeCount
                                    FROM JobRoles ORDER BY JobTitle";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvJobRoles.DataSource = dt;

                    dgvJobRoles.Columns["JobRoleID"].Visible = false;
                    dgvJobRoles.Columns["JobTitle"].HeaderText = "Job Title";
                    dgvJobRoles.Columns["DailyRate"].HeaderText = "Daily Rate";
                    dgvJobRoles.Columns["DailyRate"].DefaultCellStyle.Format = "₱#,##0.00";
                    dgvJobRoles.Columns["Description"].HeaderText = "Description";
                    dgvJobRoles.Columns["IsActive"].HeaderText = "Active";
                    dgvJobRoles.Columns["EmployeeCount"].HeaderText = "Employees";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            JobRoleDialog dialog = new JobRoleDialog(connectionString);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvJobRoles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a job role to edit.", "Info",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int jobRoleId = Convert.ToInt32(dgvJobRoles.SelectedRows[0].Cells["JobRoleID"].Value);
            JobRoleDialog dialog = new JobRoleDialog(connectionString, jobRoleId);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvJobRoles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a job role to delete.", "Info",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int employeeCount = Convert.ToInt32(dgvJobRoles.SelectedRows[0].Cells["EmployeeCount"].Value);
            if (employeeCount > 0)
            {
                MessageBox.Show($"Cannot delete this job role. It is currently assigned to {employeeCount} employee(s).",
                              "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this job role?", "Confirm",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int jobRoleId = Convert.ToInt32(dgvJobRoles.SelectedRows[0].Cells["JobRoleID"].Value);
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM JobRoles WHERE JobRoleID = @JobRoleID", conn);
                        cmd.Parameters.AddWithValue("@JobRoleID", jobRoleId);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Job role deleted successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting job role: " + ex.Message, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}