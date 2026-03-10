using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms.Forms
{
    public partial class PrivacyPolicyForm : Form
    {
        private Guna2Panel pnlHeader;
        private Guna2HtmlLabel lblTitle;
        private Guna2ControlBox btnClose;
        private RichTextBox rtbContent;
        private Guna2Panel pnlFooter;
        private Guna2Button btnAccept;
        private Guna2Button btnPrint;
        private Guna2VSeparator separator;
        private Guna2Panel pnlBorder;

        public PrivacyPolicyForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadPrivacyPolicyContent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.ClientSize = new Size(1050, 750);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(60, 60, 60);
            this.Padding = new Padding(2);
            this.ShowInTaskbar = false;
            this.Name = "PrivacyPolicyForm";
            this.Text = "Privacy Policy";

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

            // Header Panel
            pnlHeader = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                FillColor = Color.FromArgb(94, 148, 255),
                Location = new Point(0, 0),
                Name = "pnlHeader"
            };

            // Title Label
            lblTitle = new Guna2HtmlLabel
            {
                Text = "<b>Privacy Policy</b>",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(30, 20),
                AutoSize = true,
                Name = "lblTitle"
            };

            // Close Button
            btnClose = new Guna2ControlBox
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(998, 15),
                Size = new Size(45, 45),
                FillColor = Color.Transparent,
                IconColor = Color.White,
                HoverState = { FillColor = Color.FromArgb(232, 65, 24) },
                Name = "btnClose"
            };
            btnClose.Click += (s, e) => this.Close();

            // Content RichTextBox
            rtbContent = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 12F),
                ReadOnly = true,
                BackColor = Color.White,
                Padding = new Padding(50, 20, 30, 20),
                Name = "rtbContent"
            };

            // Separator
            separator = new Guna2VSeparator
            {
                Dock = DockStyle.Top,
                Height = 2,
                FillColor = Color.FromArgb(224, 224, 224),
                Name = "separator"
            };

            // Footer Panel
            pnlFooter = new Guna2Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                FillColor = Color.FromArgb(250, 250, 250),
                Location = new Point(0, 570),
                Name = "pnlFooter"
            };

            // Accept Button
            btnAccept = new Guna2Button
            {
                Text = "I Understand",
                Size = new Size(120, 30),
                Location = new Point(918, 25),
                BorderRadius = 8,
                FillColor = Color.FromArgb(94, 148, 255),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Name = "btnAccept"
            };
            btnAccept.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };

            // Add controls to panels
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Controls.Add(lblTitle);
            pnlFooter.Controls.Add(btnAccept);

            pnlBorder.Controls.Add(rtbContent);
            pnlBorder.Controls.Add(separator);
            pnlBorder.Controls.Add(pnlFooter);
            pnlBorder.Controls.Add(pnlHeader);

            // Add border panel to form
            this.Controls.Add(pnlBorder);
        }

        private void LoadPrivacyPolicyContent()
        {
            rtbContent.Clear();
            rtbContent.SelectionFont = new Font("Segoe UI", 12F, FontStyle.Bold);
            rtbContent.AppendText("Effective Date: " + DateTime.Now.ToString("MMMM dd, yyyy") + "\n\n");
            rtbContent.SelectionFont = new Font("Segoe UI", 12F, FontStyle.Regular);
            rtbContent.AppendText("This Privacy Policy explains how this Human Resource Management System collects, uses, and protects your personal information in compliance with the Data Privacy Act of 2012 (Republic Act No. 10173).\n\n");

            // Introduction
            AddSection("1. INFORMATION WE COLLECT",
                "When you use this system, we collect and process:\n\n" +
                "Owner Account Information:\n" +
                "• Email address (for login authentication)\n" +
                "• Password (encrypted and securely stored)\n" +
                "• Two-factor authentication codes\n" +
                "• Login activity and timestamps\n\n" +
                "Employee Information (managed by you):\n" +
                "• Personal details (names, addresses, contact information)\n" +
                "• Government IDs (SSS, PhilHealth, Pag-IBIG, TIN)\n" +
                "• Biometric data (facial recognition for attendance)\n" +
                "• Employment and payroll records\n" +
                "• Time and attendance logs\n\n");

            // Data Privacy Act Compliance
            AddSection("2. DATA PRIVACY ACT COMPLIANCE (RA 10173)",
                "Legal Basis for Processing:\n" +
                "We process personal information based on:\n" +
                "• Your consent as the system owner\n" +
                "• Legitimate business interests (HR management)\n" +
                "• Legal obligations (labor and tax compliance)\n\n" +
                "Sensitive Personal Information:\n" +
                "Biometric data (facial recognition) is considered sensitive personal information under the Data Privacy Act. This data is:\n" +
                "• Collected only for attendance verification\n" +
                "• Stored locally on your computer (not transmitted elsewhere)\n" +
                "• Encrypted and protected from unauthorized access\n" +
                "• Used solely for time-keeping purposes\n\n" +
                "Your Rights as Data Subject:\n" +
                "• Right to be informed about data collection\n" +
                "• Right to access your personal information\n" +
                "• Right to correct inaccurate data\n" +
                "• Right to data portability\n" +
                "• Right to file complaints with the National Privacy Commission\n\n");

            // How We Use Information
            AddSection("3. HOW WE USE YOUR INFORMATION",
                "Owner Account Data:\n" +
                "• System authentication and access control\n" +
                "• Security monitoring and audit logging\n" +
                "• Two-factor authentication verification\n\n" +
                "Employee Data (under your control):\n" +
                "• Human resource management\n" +
                "• Payroll processing and computation\n" +
                "• Attendance tracking and monitoring\n" +
                "• Compliance with labor laws and regulations\n" +
                "• Government contribution calculations\n\n");

            // Data Security
            AddSection("4. DATA SECURITY MEASURES",
                "We implement industry-standard security measures:\n\n" +
                "Technical Safeguards:\n" +
                "• Password encryption using BCrypt hashing\n" +
                "• Two-factor authentication (2FA) for owner login\n" +
                "• Encrypted database storage\n" +
                "• Secure biometric data encryption\n" +
                "• Access control and audit logging\n\n" +
                "Physical Security:\n" +
                "• All data stored locally on your computer only\n" +
                "• No cloud storage or external transmission\n" +
                "• You control physical access to the system\n\n" +
                "Your Security Responsibilities:\n" +
                "• Keep your password secure and confidential\n" +
                "• Never share your login credentials\n" +
                "• Enable and maintain 2FA authentication\n" +
                "• Secure the computer where the system is installed\n" +
                "• Perform regular database backups\n\n");

            // Data Storage and Retention
            AddSection("5. DATA STORAGE AND RETENTION",
                "Where Your Data is Stored:\n" +
                "• All data is stored locally in a SQLite database on your computer\n" +
                "• No data is transmitted to external servers or cloud services\n" +
                "• You have complete control over your data\n\n" +
                "Data Retention:\n" +
                "• Data is retained as long as you use the system\n" +
                "• You may export or delete data at any time\n" +
                "• Recommended: Keep records for at least 3 years (Labor Code requirement)\n\n");

            // Data Sharing
            AddSection("6. DATA SHARING AND DISCLOSURE",
                "We Do NOT:\n" +
                "• Share your data with third parties\n" +
                "• Sell or rent your information\n" +
                "• Transmit data over the internet\n" +
                "• Store data on external servers\n\n" +
                "You May Need to Share:\n" +
                "As a business owner, you may be required to share employee data with:\n" +
                "• Government agencies (SSS, PhilHealth, Pag-IBIG, BIR, DOLE)\n" +
                "• Auditors and legal compliance officers\n" +
                "This is your responsibility and subject to applicable laws.\n\n");

            // Owner Responsibilities
            AddSection("7. YOUR RESPONSIBILITIES AS DATA CONTROLLER",
                "Under the Data Privacy Act, you are the data controller for employee information. You must:\n\n" +
                "• Inform employees about data collection and use\n" +
                "• Obtain consent before collecting personal information\n" +
                "• Get separate consent for biometric data\n" +
                "• Implement appropriate security measures\n" +
                "• Allow employees to access their data\n" +
                "• Correct inaccurate information when requested\n" +
                "• Dispose of data securely after retention period\n" +
                "• Report data breaches to the National Privacy Commission (if required)\n\n");

            // Contact
            AddSection("8. CONTACT FOR PRIVACY CONCERNS",
                "For questions or concerns about this Privacy Policy:\n\n" +
                "System Owner (Data Controller): [Your Name/Company]\n" +
                "Contact: [Your Email/Phone]\n\n" +
                "For Data Privacy Complaints:\n" +
                "National Privacy Commission\n" +
                "Website: https://www.privacy.gov.ph\n" +
                "Email: info@privacy.gov.ph\n" +
                "Hotline: (02) 8234-2228\n\n");

            // Updates
            AddSection("9. CHANGES TO THIS POLICY",
                "We may update this Privacy Policy to reflect:\n" +
                "• Changes in data protection laws\n" +
                "• New system features or functionalities\n" +
                "• Improved security measures\n\n" +
                "Updates will be reflected with a new effective date at the top of this document.\n\n");

            rtbContent.SelectionFont = new Font("Segoe UI", 9F, FontStyle.Italic);
            rtbContent.SelectionColor = Color.FromArgb(100, 100, 100);
            rtbContent.AppendText("By using this system, you acknowledge that you have read and understood this Privacy Policy and agree to the collection, use, and processing of information as described herein, in compliance with the Data Privacy Act of 2012 (RA 10173).");

            rtbContent.Select(0, 0);
            rtbContent.ScrollToCaret();
        }

        private void AddSection(string title, string content)
        {
            rtbContent.SelectionFont = new Font("Segoe UI", 12F, FontStyle.Bold);
            rtbContent.SelectionColor = Color.FromArgb(94, 148, 255);
            rtbContent.AppendText(title + "\n");

            rtbContent.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Regular);
            rtbContent.SelectionColor = Color.Black;
            rtbContent.AppendText(content + "\n");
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
                    MessageBox.Show("Privacy Policy sent to printer.", "Print",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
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