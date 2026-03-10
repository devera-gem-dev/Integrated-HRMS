using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms.Forms.Legal
{
    public partial class ConsentFormTemplateForm : Form
    {
        private Guna2Panel pnlHeader;
        private Guna2HtmlLabel lblTitle;
        private Guna2ControlBox btnClose;
        private RichTextBox rtbContent;
        private Guna2Panel pnlFooter;
        private Guna2Button btnPrint;
        private Guna2Button btnClose2;

        public ConsentFormTemplateForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadTemplateContent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(850, 700);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.ShowInTaskbar = false;
            this.Name = "ConsentFormTemplateForm";
            this.Text = "Employee Consent Form Template";
            this.ResumeLayout(false);
        }

        private void InitializeCustomComponents()
        {
            pnlHeader = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                FillColor = Color.FromArgb(126, 87, 194)
            };

            lblTitle = new Guna2HtmlLabel
            {
                Text = "<b>Employee Consent Form Template</b>",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(30, 20),
                AutoSize = true
            };

            btnClose = new Guna2ControlBox
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(790, 15),
                Size = new Size(45, 45),
                FillColor = Color.Transparent,
                IconColor = Color.White,
                HoverState = { FillColor = Color.FromArgb(232, 65, 24) }
            };
            btnClose.Click += (s, e) => this.Close();

            rtbContent = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10F),
                ReadOnly = true,
                BackColor = Color.White,
                Padding = new Padding(30, 20, 30, 20)
            };

            pnlFooter = new Guna2Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                FillColor = Color.FromArgb(250, 250, 250)
            };

            btnPrint = new Guna2Button
            {
                Text = "Print Template",
                Size = new Size(160, 45),
                Location = new Point(660, 17),
                BorderRadius = 8,
                FillColor = Color.FromArgb(126, 87, 194),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPrint.Click += BtnPrint_Click;

            btnClose2 = new Guna2Button
            {
                Text = "Close",
                Size = new Size(120, 45),
                Location = new Point(520, 17),
                BorderRadius = 8,
                FillColor = Color.White,
                ForeColor = Color.FromArgb(100, 100, 100),
                BorderThickness = 2,
                BorderColor = Color.FromArgb(200, 200, 200),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose2.Click += (s, e) => this.Close();

            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Controls.Add(lblTitle);
            pnlFooter.Controls.Add(btnPrint);
            pnlFooter.Controls.Add(btnClose2);

            this.Controls.Add(rtbContent);
            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlHeader);
        }

        private void LoadTemplateContent()
        {
            rtbContent.Clear();

            rtbContent.SelectionFont = new Font("Segoe UI", 14F, FontStyle.Bold);
            rtbContent.SelectionAlignment = HorizontalAlignment.Center;
            rtbContent.AppendText("EMPLOYEE CONSENT FORM\n");
            rtbContent.AppendText("For Personal Data Collection and Processing\n\n\n");

            rtbContent.SelectionAlignment = HorizontalAlignment.Left;
            rtbContent.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtbContent.AppendText("Company Name: ___________________________________________\n\n");
            rtbContent.AppendText("This consent form is in compliance with the Data Privacy Act of 2012 (RA 10173).\n\n");

            AddSection("EMPLOYEE INFORMATION",
                "Full Name: ___________________________________________\n\n" +
                "Job Title: _____________________________________________\n\n" +
                "Date Hired: _________________________________________\n\n");

            AddSection("CONSENT FOR PERSONAL DATA COLLECTION",
                "I hereby give my consent to Jeff And Jess Hardware and Construction Supplies to collect, process, and store my personal information including:\n\n" +
                "☐ Personal details (name, address, contact information, birth date)\n" +
                "☐ Government-issued IDs (SSS, PhilHealth, Pag-IBIG)\n" +
                "☐ Employment information (Job Title, salary, employment dates)\n" +
                "☐ Attendance records (time in/out,tardiness,undertime, absences)\n" +
                "☐ Payroll data (wages, deductions, benefits)\n\n");

            AddSection("CONSENT FOR BIOMETRIC DATA",
                "I consent to the collection and use of my biometric data:\n\n" +
                "☐ Facial recognition for attendance tracking\n" +
                "☐ I understand this is sensitive personal information\n" +
                "☐ I understand this data will be used solely for attendance verification\n" +
                "☐ I understand this data will be stored securely and encrypted\n\n");

            AddSection("PURPOSE OF DATA COLLECTION",
                "I understand my personal information will be used for:\n\n" +
                "• Human resource management and administration\n" +
                "• Payroll processing and salary computation\n" +
                "• Government contributions (SSS, PhilHealth, Pag-IBIG)\n" +
                "• Attendance tracking and time-keeping\n" +
                "• Compliance with Philippine labor laws\n\n");

            AddSection("MY RIGHTS UNDER THE DATA PRIVACY ACT",
                "I understand that I have the right to:\n\n" +
                "• Be informed about my data collection and processing\n" +
                "• Access my personal information\n" +
                "• Correct inaccurate or outdated information\n" +
                "• Object to processing (subject to legal requirements)\n" +
                "• Request data portability\n" +
                "• File complaints with the National Privacy Commission\n\n");

            AddSection("DATA SECURITY AND RETENTION",
                "I understand that:\n\n" +
                "• My information will be protected with appropriate security measures\n" +
                "• Access is limited to authorized personnel only\n" +
                "• Records will be kept for at least 3 years (Labor Code requirement)\n" +
                "• Records will be securely disposed after the retention period\n\n");

            AddSection("ACKNOWLEDGMENT AND SIGNATURE",
                "I acknowledge that:\n\n" +
                "☐ I have read and understood this consent form\n" +
                "☐ I voluntarily give my consent\n" +
                "☐ I may withdraw consent (subject to legal requirements)\n" +
                "☐ I received a copy of the company's Privacy Policy\n\n\n" +
                "Employee Signature: _____________________________    Date: _______________\n\n\n" +
                "Printed Name: ___________________________________________\n\n\n");

            rtbContent.SelectionFont = new Font("Segoe UI", 9F, FontStyle.Italic);
            rtbContent.SelectionColor = Color.FromArgb(100, 100, 100);
            rtbContent.AppendText("FOR COMPANY USE ONLY:\n\n");
            rtbContent.AppendText("Received by: _________________________    Date: _______________\n\n");
            rtbContent.AppendText("Form Number: _________________________");

            rtbContent.Select(0, 0);
            rtbContent.ScrollToCaret();
        }

        private void AddSection(string title, string content)
        {
            rtbContent.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            rtbContent.SelectionColor = Color.FromArgb(126, 87, 194);
            rtbContent.AppendText(title + "\n\n");

            rtbContent.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtbContent.SelectionColor = Color.Black;
            rtbContent.AppendText(content);
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                printDialog.Document = printDocument;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                    MessageBox.Show("Consent form template sent to printer.\n\nHave employees fill out and sign this form.",
                        "Print Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Print error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}