using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class ViolationPenaltiesForm : Form
    {
        private string connectionString;
        private DataGridView dgvPenalties;
        private Button btnAdd, btnEdit, btnDelete, btnClose;
        private Panel headerPanel, buttonPanel;

        public ViolationPenaltiesForm(string connString)
        {
            connectionString = connString;
            InitializeComponent();
            SetupCustomControls();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(700, 500);
            this.Name = "Missing Time Log Penalties Form";
            this.Text = "Deduction Penalties";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.ResumeLayout(false);
        }
        private void SetupCustomControls()
        {
            buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(236, 240, 241)
            };
            this.Controls.Add(buttonPanel);

            // Buttons
            btnAdd = CreateButton("Add New", new Point(20, 17), Color.FromArgb(39, 174, 96));
            btnEdit = CreateButton("Edit", new Point(140, 17), Color.FromArgb(52, 152, 219));
            btnDelete = CreateButton("Delete", new Point(240, 17), Color.FromArgb(231, 76, 60));
            btnClose = CreateButton("Close", new Point(550, 17), Color.FromArgb(149, 165, 166));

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
                BackColor = Color.FromArgb(155, 89, 182)
            };
            this.Controls.Add(headerPanel);

            Label titleLabel = new Label
            {
                Text = "Attendance Violation Penalties",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 25),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(titleLabel);
            dgvPenalties = new DataGridView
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
                    BackColor = Color.FromArgb(155, 89, 182),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Padding = new Padding(5)
                }
            };
            this.Controls.Add(dgvPenalties);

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
                    string query = "SELECT * FROM ViolationPenalties ORDER BY ViolationType";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPenalties.DataSource = dt;

                    dgvPenalties.Columns["PenaltyID"].Visible = false;
                    dgvPenalties.Columns["ViolationType"].HeaderText = "Violation Type";
                    dgvPenalties.Columns["PenaltyAmount"].HeaderText = "Penalty Amount";
                    dgvPenalties.Columns["IsActive"].HeaderText = "Active";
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
            ViolationPenaltyDialog dialog = new ViolationPenaltyDialog(connectionString);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPenalties.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to edit.", "Info",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int penaltyId = Convert.ToInt32(dgvPenalties.SelectedRows[0].Cells["PenaltyID"].Value);
            ViolationPenaltyDialog dialog = new ViolationPenaltyDialog(connectionString, penaltyId);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPenalties.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.", "Info",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this penalty?", "Confirm",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int penaltyId = Convert.ToInt32(dgvPenalties.SelectedRows[0].Cells["PenaltyID"].Value);
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM ViolationPenalties WHERE PenaltyID = @PenaltyID", conn);
                        cmd.Parameters.AddWithValue("@PenaltyID", penaltyId);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Record deleted successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting record: " + ex.Message, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}