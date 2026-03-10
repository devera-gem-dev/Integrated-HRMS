using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class ViolationPenaltyDialog : Form
    {
        private string connectionString;
        private int? penaltyId = null;
        private ComboBox cboViolationType;
        private TextBox txtPenaltyAmount;
        private CheckBox chkActive;
        private Button btnSave, btnCancel;

        public ViolationPenaltyDialog(string connString, int? editPenaltyId = null)
        {
            connectionString = connString;
            penaltyId = editPenaltyId;
            InitializeComponent();
            SetupControls();
            if (penaltyId.HasValue) LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(450, 300);
            this.Text = penaltyId.HasValue ? "Edit Violation Penalty" : "Add Violation Penalty";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.ResumeLayout(false);
        }

        private void SetupControls()
        {
            AddLabel("Violation Type:", 20, 30);
            cboViolationType = new ComboBox
            {
                Location = new Point(160, 30),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10F)
            };
            cboViolationType.Items.AddRange(new object[] { "MissingTimeIn", "MissingTimeOut", "Absent" });
            cboViolationType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(cboViolationType);

            AddLabel("Penalty Amount:", 20, 80);
            txtPenaltyAmount = new TextBox
            {
                Location = new Point(160, 80),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10F)
            };
            this.Controls.Add(txtPenaltyAmount);

            chkActive = new CheckBox
            {
                Text = "Active",
                Location = new Point(160, 120),
                Checked = true,
                Font = new Font("Segoe UI", 10F)
            };
            this.Controls.Add(chkActive);

            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(200, 180),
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
                Location = new Point(310, 180),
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

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM ViolationPenalties WHERE PenaltyID = @PenaltyID", conn);
                    cmd.Parameters.AddWithValue("@PenaltyID", penaltyId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        cboViolationType.Text = reader["ViolationType"].ToString();
                        txtPenaltyAmount.Text = reader["PenaltyAmount"].ToString();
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
            if (string.IsNullOrWhiteSpace(cboViolationType.Text) ||
                string.IsNullOrWhiteSpace(txtPenaltyAmount.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd;

                    if (penaltyId.HasValue)
                    {
                        cmd = new SqlCommand(@"UPDATE ViolationPenalties SET 
                                             ViolationType = @Type, PenaltyAmount = @Amount, 
                                             IsActive = @Active WHERE PenaltyID = @PenaltyID", conn);
                        cmd.Parameters.AddWithValue("@PenaltyID", penaltyId);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"INSERT INTO ViolationPenalties 
                                             (ViolationType, PenaltyAmount, IsActive) 
                                             VALUES (@Type, @Amount, @Active)", conn);
                    }

                    cmd.Parameters.AddWithValue("@Type", cboViolationType.Text);
                    cmd.Parameters.AddWithValue("@Amount", decimal.Parse(txtPenaltyAmount.Text));
                    cmd.Parameters.AddWithValue("@Active", chkActive.Checked);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record saved successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}