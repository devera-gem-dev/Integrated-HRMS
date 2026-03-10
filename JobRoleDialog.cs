using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class JobRoleDialog : Form
    {
        private string connectionString;
        private int? jobRoleId = null;
        private TextBox txtJobTitle, txtDailyRate, txtDescription;
        private CheckBox chkActive;
        private Button btnSave, btnCancel;

        public JobRoleDialog(string connString, int? editJobRoleId = null)
        {
            connectionString = connString;
            jobRoleId = editJobRoleId;
            InitializeComponent();
            SetupControls();
            if (jobRoleId.HasValue) LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(500, 380);
            this.Text = jobRoleId.HasValue ? "Edit Job Role" : "Add Job Role";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.ResumeLayout(false);
        }

        private void SetupControls()
        {
            int yPos = 20;

            AddLabel("Job Title:", 20, yPos);
            txtJobTitle = AddTextBox(160, yPos);

            yPos += 40;
            AddLabel("Daily Rate (₱):", 20, yPos);
            txtDailyRate = AddTextBox(160, yPos);

            yPos += 40;
            AddLabel("Description:", 20, yPos);
            txtDescription = new TextBox
            {
                Location = new Point(160, yPos),
                Size = new Size(300, 80),
                Font = new Font("Segoe UI", 10F),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            this.Controls.Add(txtDescription);

            yPos += 90;
            chkActive = new CheckBox
            {
                Text = "Active",
                Location = new Point(160, yPos),
                Checked = true,
                Font = new Font("Segoe UI", 10F)
            };
            this.Controls.Add(chkActive);

            yPos += 40;
            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(250, yPos),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(360, yPos),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y + 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            this.Controls.Add(label);
        }

        private TextBox AddTextBox(int x, int y)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10F)
            };
            this.Controls.Add(txt);
            return txt;
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM JobRoles WHERE JobRoleID = @JobRoleID", conn);
                    cmd.Parameters.AddWithValue("@JobRoleID", jobRoleId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtJobTitle.Text = reader["JobTitle"].ToString();
                        txtDailyRate.Text = reader["DailyRate"].ToString();
                        txtDescription.Text = reader["Description"] == DBNull.Value ? "" : reader["Description"].ToString();
                        chkActive.Checked = Convert.ToBoolean(reader["IsActive"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtJobTitle.Text) ||
                string.IsNullOrWhiteSpace(txtDailyRate.Text))
            {
                MessageBox.Show("Please fill in Job Title and Daily Rate.", "Validation",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd;

                    if (jobRoleId.HasValue)
                    {
                        cmd = new SqlCommand(@"UPDATE JobRoles SET 
                                             JobTitle = @Title, DailyRate = @Rate, 
                                             Description = @Desc, IsActive = @Active 
                                             WHERE JobRoleID = @JobRoleID", conn);
                        cmd.Parameters.AddWithValue("@JobRoleID", jobRoleId);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"INSERT INTO JobRoles 
                                             (JobTitle, DailyRate, Description, IsActive) 
                                             VALUES (@Title, @Rate, @Desc, @Active)", conn);
                    }

                    cmd.Parameters.AddWithValue("@Title", txtJobTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Rate", decimal.Parse(txtDailyRate.Text));
                    cmd.Parameters.AddWithValue("@Desc", string.IsNullOrWhiteSpace(txtDescription.Text) ?
                                               (object)DBNull.Value : txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@Active", chkActive.Checked);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Job role saved successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627) // Unique constraint violation
            {
                MessageBox.Show("This job title already exists. Please use a different title.", "Duplicate Entry",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}