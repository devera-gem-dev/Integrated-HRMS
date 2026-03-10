using System;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class DateEndPromptForm : Form
    {
        private DateTimePicker dtpEndDate;
        private Button btnOK;
        private Button btnCancel;

        public DateTime SelectedEndDate { get; private set; }

        public DateEndPromptForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeComponent()
        {
            this.Text = "Select End Date";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void InitializeCustomComponents()
        {
            // Label
            Label lblPrompt = new Label
            {
                Text = "Please select the employee's end date:",
                Location = new Point(30, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F)
            };
            this.Controls.Add(lblPrompt);

            // DateTimePicker
            dtpEndDate = new DateTimePicker
            {
                Location = new Point(30, 70),
                Width = 320,
                Format = DateTimePickerFormat.Long,
                Value = DateTime.Today
            };
            this.Controls.Add(dtpEndDate);

            // OK Button
            btnOK = new Button
            {
                Text = "OK",
                Location = new Point(170, 120),
                Size = new Size(90, 35),
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += BtnOK_Click;
            this.Controls.Add(btnOK);

            // Cancel Button
            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(270, 120),
                Size = new Size(90, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            SelectedEndDate = dtpEndDate.Value;
        }
    }
}