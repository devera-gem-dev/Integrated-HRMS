using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms.Forms.Legal
{
    public partial class EmployeePrivacyNoticeForm : Form
    {
        private Guna2Panel pnlHeader;
        private Guna2HtmlLabel lblTitle;
        private Guna2ControlBox btnClose;
        private RichTextBox rtbContent;
        private Guna2Panel pnlFooter;
        private Guna2Button btnPrint;
        private Guna2Button btnClose2;
        private Guna2Panel pnlBorder;

        public EmployeePrivacyNoticeForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadNoticeContent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(850, 700);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(60, 60, 60);
            this.Padding = new Padding(2);
            this.ShowInTaskbar = false;
            this.Name = "EmployeePrivacyNoticeForm";
            this.Text = "Employee Privacy Notice";
            this.ResumeLayout(false);
        }

        private void InitializeCustomComponents()
        {
            // Border panel - wraps all content
            pnlBorder = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                BorderRadius = 0,
                Name = "pnlBorder"
            };

            pnlHeader = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                FillColor = Color.FromArgb(255, 159, 67),
                Name = "pnlHeader"
            };

            lblTitle = new Guna2HtmlLabel
            {
                Text = "<b>Employee Privacy Notice</b>",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(30, 20),
                AutoSize = true
            };

            btnClose = new Guna2ControlBox
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(798, 15),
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
                Padding = new Padding(50, 20, 30, 20)
            };

            pnlFooter = new Guna2Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                FillColor = Color.FromArgb(250, 250, 250)
            };

            btnPrint = new Guna2Button
            {
                Text = "Print for Posting",
                Size = new Size(160, 45),
                Location = new Point(668, 17),
                BorderRadius = 8,
                FillColor = Color.FromArgb(255, 159, 67),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPrint.Click += BtnPrint_Click;

            btnClose2 = new Guna2Button
            {
                Text = "Close",
                Size = new Size(120, 45),
                Location = new Point(528, 17),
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

            pnlBorder.Controls.Add(rtbContent);
            pnlBorder.Controls.Add(pnlFooter);
            pnlBorder.Controls.Add(pnlHeader);

            this.Controls.Add(pnlBorder);
        }

        private void LoadNoticeContent()
        {
            rtbContent.Clear();

            // Title
            rtbContent.SelectionFont = new Font("Segoe UI", 14F, FontStyle.Bold);
            rtbContent.SelectionAlignment = HorizontalAlignment.Center;
            rtbContent.AppendText("EMPLOYEE PRIVACY NOTICE\n");
            rtbContent.AppendText("(Data Privacy Act of 2012 - RA 10173)\n\n\n");

            rtbContent.SelectionAlignment = HorizontalAlignment.Left;
            rtbContent.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            rtbContent.AppendText("TO ALL EMPLOYEES:\n\n");

            rtbContent.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtbContent.AppendText("This notice informs you about how [COMPANY NAME] collects, uses, and protects your personal information in compliance with Republic Act No. 10173 (Data Privacy Act of 2012).\n\n");

            AddSection("WHAT PERSONAL INFORMATION WE COLLECT",
                "We collect and process the following information:\n\n" +
                "• Personal Details: Full name, address, contact number, email, birth date\n" +
                "• Government IDs: SSS, PhilHealth, Pag-IBIG, TIN numbers\n" +
                "• Biometric Data: Facial recognition for attendance tracking\n" +
                "• Employment Information: Job position, salary, employment dates\n" +
                "• Attendance Records: Time in/out, tardiness, absences, overtime\n" +
                "• Payroll Data: Wages, deductions, benefits, contributions\n\n");

            AddSection("WHY WE COLLECT YOUR INFORMATION",
                "We collect your personal information for:\n\n" +
                "• Employment management and HR administration\n" +
                "• Payroll processing and salary computation\n" +
                "• Government contributions (SSS, PhilHealth, Pag-IBIG)\n" +
                "• Tax compliance and BIR requirements\n" +
                "• Attendance tracking and time-keeping\n" +
                "• Compliance with Labor Code and DOLE regulations\n\n");

            AddSection("HOW WE PROTECT YOUR INFORMATION",
                "Your personal information is protected through:\n\n" +
                "• Secure password-protected database system\n" +
                "• Encrypted storage of sensitive data\n" +
                "• Limited access to authorized personnel only\n" +
                "• Regular security audits and updates\n" +
                "• Physical security of computer systems\n\n");

            AddSection("YOUR RIGHTS UNDER THE DATA PRIVACY ACT",
                "You have the right to:\n\n" +
                "• Be informed about your data collection and use\n" +
                "• Access your personal information\n" +
                "• Correct inaccurate or outdated information\n" +
                "• Object to processing (subject to legal requirements)\n" +
                "• Request data portability\n" +
                "• File complaints with the National Privacy Commission\n\n");

            AddSection("DATA RETENTION",
                "We will keep your records for:\n\n" +
                "• Minimum 3 years after employment ends (Labor Code requirement)\n" +
                "• As required by BIR, SSS, PhilHealth, Pag-IBIG regulations\n" +
                "• Records are securely disposed after retention period\n\n");

            AddSection("DATA SHARING",
                "Your information may be shared with:\n\n" +
                "• Government agencies: SSS, PhilHealth, Pag-IBIG, BIR, DOLE\n" +
                "• Only when required by law or for legitimate purposes\n" +
                "• We do NOT sell or rent your personal information\n\n");

            AddSection("CONSENT FOR BIOMETRIC DATA",
                "Facial recognition attendance tracking requires your consent:\n\n" +
                "• Biometric data is considered sensitive personal information\n" +
                "• Used solely for attendance verification\n" +
                "• Stored securely and encrypted\n" +
                "• You will be asked to sign a separate consent form\n\n");

            AddSection("QUESTIONS OR CONCERNS?",
                "Contact our Data Protection Officer:\n\n" +
                "[Company Name]\n" +
                "[Address]\n" +
                "Email: [Email]\n" +
                "Phone: [Phone]\n\n" +
                "For complaints: National Privacy Commission\n" +
                "Website: www.privacy.gov.ph | Hotline: (02) 8234-2228\n\n");

            rtbContent.SelectionFont = new Font("Segoe UI", 9F, FontStyle.Italic);
            rtbContent.SelectionColor = Color.FromArgb(100, 100, 100);
            rtbContent.AppendText("\n\nEffective Date: " + DateTime.Now.ToString("MMMM dd, yyyy") + "\n");
            rtbContent.AppendText("This notice must be posted in a visible location in the workplace.");

            rtbContent.Select(0, 0);
            rtbContent.ScrollToCaret();
        }

        private void AddSection(string title, string content)
        {
            rtbContent.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            rtbContent.SelectionColor = Color.FromArgb(255, 159, 67);
            rtbContent.AppendText(title + "\n");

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
                    MessageBox.Show("Employee Privacy Notice sent to printer.\n\nPlease post this notice in a visible location in your workplace.",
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