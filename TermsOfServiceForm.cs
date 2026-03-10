//using System;
//using System.Drawing;
//using System.Windows.Forms;
//using Guna.UI2.WinForms;

//namespace Siticone_hrms.Forms
//{
//    public partial class TermsOfServiceForm : Form
//    {
//        private Guna2Panel pnlHeader;
//        private Guna2HtmlLabel lblTitle;
//        private Guna2ControlBox btnClose;
//        private RichTextBox rtbContent;
//        private Guna2Panel pnlFooter;
//        private Guna2Button btnAccept;
//        private Guna2Button btnPrint;
//        private Guna2VSeparator separator;
//        private Guna2Panel pnlBorder;

//        public TermsOfServiceForm()
//        {
//            InitializeComponent();
//            InitializeCustomComponents();
//            LoadTermsOfServiceContent();
//        }

//        private void InitializeComponent()
//        {
//            this.SuspendLayout();
//            this.ClientSize = new Size(1050, 750);
//            this.FormBorderStyle = FormBorderStyle.None;
//            this.StartPosition = FormStartPosition.CenterParent;
//            this.BackColor = Color.FromArgb(60, 60, 60);
//            this.Padding = new Padding(2);
//            this.ShowInTaskbar = false;
//            this.Name = "TermsOfServiceForm";
//            this.Text = "Terms of Service";
//            this.ResumeLayout(false);
//        }

//        private void InitializeCustomComponents()
//        {
//            // Border panel - wraps all content
//            pnlBorder = new Guna2Panel
//            {
//                Dock = DockStyle.Fill,
//                FillColor = Color.White,
//                BorderRadius = 0,
//                Name = "pnlBorder"
//            };

//            pnlHeader = new Guna2Panel
//            {
//                Dock = DockStyle.Top,
//                Height = 70,
//                FillColor = Color.FromArgb(46, 213, 115),
//                Location = new Point(0, 0),
//                Name = "pnlHeader"
//            };

//            lblTitle = new Guna2HtmlLabel
//            {
//                Text = "<b>Terms of Service</b>",
//                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
//                ForeColor = Color.White,
//                BackColor = Color.Transparent,
//                Location = new Point(30, 20),
//                AutoSize = true,
//                Name = "lblTitle"
//            };

//            btnClose = new Guna2ControlBox
//            {
//                Anchor = AnchorStyles.Top | AnchorStyles.Right,
//                Location = new Point(998, 15),
//                Size = new Size(45, 45),
//                FillColor = Color.Transparent,
//                IconColor = Color.White,
//                HoverState = { FillColor = Color.FromArgb(232, 65, 24) },
//                Name = "btnClose"
//            };
//            btnClose.Click += (s, e) => this.Close();

//            // Content RichTextBox
//            rtbContent = new RichTextBox
//            {
//                Dock = DockStyle.Fill,
//                BorderStyle = BorderStyle.None,
//                Font = new Font("Segoe UI", 14F),
//                ReadOnly = true,
//                BackColor = Color.White,
//                Padding = new Padding(50, 20, 30, 20),
//                Name = "rtbContent"
//            };

//            // Separator
//            separator = new Guna2VSeparator
//            {
//                Dock = DockStyle.Top,
//                Height = 2,
//                FillColor = Color.FromArgb(224, 224, 224),
//                Name = "separator"
//            };

//            // Footer Panel
//            pnlFooter = new Guna2Panel
//            {
//                Dock = DockStyle.Bottom,
//                Height = 80,
//                FillColor = Color.FromArgb(250, 250, 250),
//                Location = new Point(0, 570),
//                Name = "pnlFooter"
//            };

//            // Accept Button
//            btnAccept = new Guna2Button
//            {
//                Text = "I Agree",
//                Size = new Size(120, 30),
//                Location = new Point(918, 25),
//                BorderRadius = 8,
//                FillColor = Color.FromArgb(46, 213, 115),
//                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
//                Cursor = Cursors.Hand,
//                Name = "btnAccept"
//            };
//            btnAccept.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };

//            // Add controls to panels
//            pnlHeader.Controls.Add(btnClose);
//            pnlHeader.Controls.Add(lblTitle);
//            pnlFooter.Controls.Add(btnAccept);

//            pnlBorder.Controls.Add(rtbContent);
//            pnlBorder.Controls.Add(separator);
//            pnlBorder.Controls.Add(pnlFooter);
//            pnlBorder.Controls.Add(pnlHeader);

//            // Add border panel to form
//            this.Controls.Add(pnlBorder);
//        }

//        private void LoadTermsOfServiceContent()
//        {
//            rtbContent.Clear();
//            rtbContent.SelectionFont = new Font("Segoe UI", 14F, FontStyle.Bold);
//            rtbContent.AppendText("Effective Date: " + DateTime.Now.ToString("MMMM dd, yyyy") + "\n\n");

//            rtbContent.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
//            rtbContent.AppendText("These Terms of Service govern your use of this Human Resource Management System. By accessing or using this system, you agree to be bound by these terms.\n\n");

//            // Acceptance and License
//            AddSection("1. ACCEPTANCE OF TERMS",
//                "By logging into and using this system, you acknowledge and agree that:\n\n" +
//                "• You are the authorized business owner or legal representative\n" +
//                "• You have the legal authority to manage employee records\n" +
//                "• You will use the system in compliance with all applicable laws\n" +
//                "• You accept responsibility for all data and activities in the system\n" +
//                "• You have read and understood these Terms of Service\n\n" +
//                "System License:\n" +
//                "• This is a single-owner license (one authorized user only)\n" +
//                "• The system is for managing your business operations\n" +
//                "• You may not share, transfer, or sublicense the system\n" +
//                "• All data remains on your local computer\n\n");

//            // System Usage
//            AddSection("2. AUTHORIZED USE OF THE SYSTEM",
//                "You May Use This System To:\n" +
//                "• Manage employee personal and employment records\n" +
//                "• Track employee attendance using biometric verification\n" +
//                "• Process payroll and calculate wages\n" +
//                "• Generate reports for business and compliance purposes\n" +
//                "• Maintain records as required by Philippine laws\n\n" +
//                "You May NOT:\n" +
//                "• Share your login credentials with anyone\n" +
//                "• Allow unauthorized access to the system\n" +
//                "• Use the system for illegal purposes\n" +
//                "• Manipulate or falsify records\n" +
//                "• Bypass security measures or access restrictions\n" +
//                "• Use the system to violate employee privacy rights\n\n");

//            // Owner Responsibilities
//            AddSection("3. YOUR RESPONSIBILITIES AS SYSTEM OWNER",
//                "Account Security:\n" +
//                "• Maintain the confidentiality of your password\n" +
//                "• Enable and use two-factor authentication (2FA)\n" +
//                "• Immediately report any unauthorized access\n" +
//                "• Update your password regularly\n" +
//                "• Secure the computer where the system is installed\n\n" +
//                "Data Accuracy:\n" +
//                "• Ensure all entered information is accurate and current\n" +
//                "• Verify calculations before processing payroll\n" +
//                "• Review and validate system-generated reports\n" +
//                "• Update employee records promptly when changes occur\n\n" +
//                "Compliance:\n" +
//                "• You remain solely responsible for compliance with all laws\n" +
//                "• This system is a tool to assist you, not a legal advisor\n" +
//                "• Consult with professionals (lawyers, CPAs) as needed\n" +
//                "• Stay informed of changes to labor and tax regulations\n\n" +
//                "Backup and Recovery:\n" +
//                "• Perform regular database backups (recommended weekly)\n" +
//                "• Store backups in a secure, separate location\n" +
//                "• Test backup restoration periodically\n" +
//                "• Maintain backup copies for disaster recovery\n\n");

//            // Data Privacy Compliance
//            AddSection("4. DATA PRIVACY OBLIGATIONS (RA 10173)",
//                "As the system owner, you are the data controller under the Data Privacy Act. You must:\n\n" +
//                "Before Using the System:\n" +
//                "• Inform employees about data collection practices\n" +
//                "• Obtain written consent for processing personal data\n" +
//                "• Get separate consent for biometric data collection\n" +
//                "• Provide employees with a privacy notice\n\n" +
//                "While Using the System:\n" +
//                "• Implement appropriate security measures\n" +
//                "• Limit access to authorized personnel only (yourself)\n" +
//                "• Allow employees to view and correct their data\n" +
//                "• Process data only for legitimate business purposes\n\n" +
//                "Data Breach Response:\n" +
//                "• Report breaches to the National Privacy Commission if required\n" +
//                "• Notify affected employees promptly\n" +
//                "• Document the breach and your response\n\n");

//            // System Limitations
//            AddSection("5. SYSTEM LIMITATIONS AND DISCLAIMERS",
//                "What This System Provides:\n" +
//                "• Tools for HR and payroll management\n" +
//                "• Attendance tracking with biometric verification\n" +
//                "• Calculation assistance for wages and contributions\n" +
//                "• Secure local data storage\n" +
//                "• Report generation capabilities\n\n" +
//                "What This System Does NOT Provide:\n" +
//                "• Legal advice or legal compliance guarantees\n" +
//                "• Accounting or tax advisory services\n" +
//                "• Automatic government report filing\n" +
//                "• Cloud backup or external data storage\n" +
//                "• Guaranteed accuracy of all calculations\n\n" +
//                "Important Disclaimers:\n" +
//                "• The system is provided \"as is\" without warranties\n" +
//                "• You must verify all calculations and reports\n" +
//                "• System updates may change features or functionality\n" +
//                "• Technical support is limited to system functionality\n" +
//                "• We are not responsible for your legal compliance\n\n");

//            // Prohibited Activities
//            AddSection("6. PROHIBITED ACTIVITIES",
//                "Strictly Prohibited:\n" +
//                "• Falsifying employee records or attendance data\n" +
//                "• Using the system to evade tax obligations\n" +
//                "• Sharing login credentials with others\n" +
//                "• Attempting to hack or modify system security\n" +
//                "• Processing data of non-employees without consent\n" +
//                "• Using employee data for unauthorized purposes\n" +
//                "• Selling or sharing employee information\n\n" +
//                "Consequences of Violations:\n" +
//                "• Criminal liability under Philippine laws\n" +
//                "• Civil lawsuits from affected parties\n" +
//                "• Penalties from government agencies\n" +
//                "• Termination of system license\n\n");

//            // Intellectual Property
//            AddSection("7. INTELLECTUAL PROPERTY",
//                "System Ownership:\n" +
//                "• The system software and all related materials are protected by intellectual property laws\n" +
//                "• You receive a license to use the system, not ownership of it\n" +
//                "• You may not reverse engineer, copy, or distribute the system\n\n" +
//                "Your Data:\n" +
//                "• You retain ownership of all data you enter into the system\n" +
//                "• You can export your data at any time\n" +
//                "• We do not claim any rights to your business data\n\n");

//            // Limitation of Liability
//            AddSection("8. LIMITATION OF LIABILITY",
//                "To the Maximum Extent Permitted by Law:\n\n" +
//                "• The system is provided as a management tool only\n" +
//                "• We are not liable for business losses, data loss, or legal penalties\n" +
//                "• You assume all risks associated with system use\n" +
//                "• We are not responsible for errors in calculations or reports\n" +
//                "• You must verify all system outputs before relying on them\n\n" +
//                "Your Sole Responsibility:\n" +
//                "• Compliance with all Philippine labor, tax, and privacy laws\n" +
//                "• Accuracy of data entered into the system\n" +
//                "• Backup and security of your data\n" +
//                "• Proper use of the system\n\n");

//            // Termination
//            AddSection("9. TERMINATION",
//                "You May Stop Using the System:\n" +
//                "• At any time for any reason\n" +
//                "• You should export your data before termination\n" +
//                "• Uninstalling the system does not delete your local database\n\n" +
//                "We May Terminate or Suspend:\n" +
//                "• For violation of these Terms of Service\n" +
//                "• For illegal use of the system\n" +
//                "• Upon expiration of your license (if applicable)\n\n");

//            // Changes to Terms
//            AddSection("10. MODIFICATIONS TO TERMS",
//                "We reserve the right to modify these Terms of Service:\n\n" +
//                "• To reflect changes in the system or features\n" +
//                "• To comply with legal or regulatory requirements\n" +
//                "• To clarify existing terms or add new provisions\n\n" +
//                "You will be notified of significant changes, and continued use of the system constitutes acceptance of modified terms.\n\n");

//            // Governing Law
//            AddSection("11. GOVERNING LAW AND JURISDICTION",
//                "These Terms of Service are governed by:\n\n" +
//                "• The laws of the Republic of the Philippines\n" +
//                "• Disputes shall be resolved in Philippine courts\n" +
//                "• Applicable laws include but are not limited to:\n" +
//                "  - Data Privacy Act of 2012 (RA 10173)\n" +
//                "  - Labor Code of the Philippines\n" +
//                "  - Electronic Commerce Act (RA 8792)\n\n");

//            // Contact and Support
//            AddSection("12. CONTACT INFORMATION",
//                "For technical support or questions about these Terms:\n\n" +
//                "System Support: [Support Email/Contact]\n" +
//                "Business Hours: [Your Support Hours]\n\n" +
//                "For legal or compliance questions, consult with:\n" +
//                "• Your legal counsel\n" +
//                "• Certified Public Accountant (CPA)\n" +
//                "• HR compliance professionals\n\n");

//            // Final Agreement
//            AddSection("13. ENTIRE AGREEMENT",
//                "These Terms of Service, together with the Privacy Policy, constitute the entire agreement between you and the system provider regarding the use of this system.\n\n" +
//                "By clicking \"I Agree\" or by using this system, you confirm that:\n\n" +
//                "✓ You have read and understood these Terms of Service\n" +
//                "✓ You agree to comply with all terms and conditions\n" +
//                "✓ You accept full responsibility for your use of the system\n" +
//                "✓ You understand that this system is a tool, not a legal advisor\n" +
//                "✓ You will consult professionals for legal and tax compliance\n\n");

//            rtbContent.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Italic);
//            rtbContent.SelectionColor = Color.FromArgb(100, 100, 100);
//            rtbContent.AppendText("DISCLAIMER: This system assists with business management but does not provide legal, accounting, or tax advice. You remain solely responsible for compliance with all applicable Philippine laws and regulations. Always consult with qualified professionals for specific legal and regulatory guidance.");

//            rtbContent.Select(0, 0);
//            rtbContent.ScrollToCaret();
//        }

//        private void AddSection(string title, string content)
//        {
//            rtbContent.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
//            rtbContent.SelectionColor = Color.FromArgb(46, 213, 115);
//            rtbContent.AppendText(title + "\n");

//            rtbContent.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Regular);
//            rtbContent.SelectionColor = Color.Black;
//            rtbContent.AppendText(content + "\n");
//        }

//        private void BtnPrint_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                PrintDialog printDialog = new PrintDialog();
//                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();

//                printDialog.Document = printDocument;

//                if (printDialog.ShowDialog() == DialogResult.OK)
//                {
//                    printDocument.Print();
//                    MessageBox.Show("Terms of Service sent to printer.", "Print",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Print error: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }
//    }
//}


using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms.Forms
{
    public partial class TermsOfServiceForm : Form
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

        public TermsOfServiceForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadTermsOfServiceContent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1050, 750);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(60, 60, 60);
            this.Padding = new Padding(2);
            this.ShowInTaskbar = false;
            this.Name = "TermsOfServiceForm";
            this.Text = "Terms of Service";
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
                FillColor = Color.FromArgb(46, 213, 115),
                Location = new Point(0, 0),
                Name = "pnlHeader"
            };

            lblTitle = new Guna2HtmlLabel
            {
                Text = "<b>Terms of Service</b>",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(30, 20),
                AutoSize = true,
                Name = "lblTitle"
            };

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
                Font = new Font("Segoe UI", 14F),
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
                Text = "I Agree",
                Size = new Size(120, 30),
                Location = new Point(918, 25),
                BorderRadius = 8,
                FillColor = Color.FromArgb(46, 213, 115),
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

        private void LoadTermsOfServiceContent()
        {
            rtbContent.Clear();
            rtbContent.SelectionFont = new Font("Segoe UI", 14F, FontStyle.Bold);
            rtbContent.AppendText("Effective Date: " + DateTime.Now.ToString("MMMM dd, yyyy") + "\n\n");

            rtbContent.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtbContent.AppendText("These Terms of Service govern your use of this Human Resource Management System. By accessing or using this system, you agree to be bound by these terms.\n\n");

            // Acceptance and License
            AddSection("1. ACCEPTANCE OF TERMS",
                "By logging into and using this system, you acknowledge and agree that:\n\n" +
                "• You are the authorized business owner or legal representative\n" +
                "• You have the legal authority to manage employee records\n" +
                "• You will use the system in compliance with all applicable laws\n" +
                "• You accept responsibility for all data and activities in the system\n" +
                "• You have read and understood these Terms of Service\n\n" +
                "System License:\n" +
                "• This is a single-owner license (one authorized user only)\n" +
                "• The system is for managing your business operations\n" +
                "• You may not share, transfer, or sublicense the system\n" +
                "• All data remains on your local computer\n\n");

            // TRIAL PERIOD - NEW SECTION
            AddSection("2. TRIAL PERIOD TERMS",
                "This system is provided on a trial basis for evaluation purposes.\n\n" +
                "Trial Period Details:\n" +
                "• Duration: 60 days from installation date\n" +
                "• Purpose: Evaluate system functionality and suitability for your business\n" +
                "• Full access to all features during trial period\n" +
                "• Your data remains yours and is retained after trial ends\n" +
                "• No obligation to purchase after trial\n\n" +
                "Trial Limitations:\n" +
                "• For evaluation purposes only, not for full production use\n" +
                "• Developer may terminate trial access at any time\n" +
                "• No warranty or guarantee during trial period\n" +
                "• Limited technical support available during trial\n\n" +
                "After Trial Period:\n" +
                "• Purchase required for continued use\n" +
                "• System will prompt for license activation after trial expiration\n" +
                "• All entered data is preserved (you own your data)\n" +
                "• You may export your data before deciding on purchase\n\n");

            // LICENSE AND PURCHASE - NEW SECTION
            AddSection("3. LICENSE AND PURCHASE",
                "License Type:\n" +
                "• Perpetual, single-user license (lifetime use)\n" +
                "• One-time purchase fee - no subscription or recurring fees\n" +
                "• Single-owner, single-location use only\n" +
                "• Non-transferable and non-resellable\n\n" +
                "What's Included:\n" +
                "• Lifetime use of the purchased version\n" +
                "• 12 months of free technical support (email/chat)\n" +
                "• 12 months of free minor updates and bug fixes\n" +
                "• All core features and functionalities\n" +
                "• Local database on your computer\n\n" +
                "Technical Support (First 12 Months):\n" +
                "• Email/chat support during business hours\n" +
                "• Bug fixes and troubleshooting assistance\n" +
                "• System configuration help\n" +
                "• Response time: within 2-3 business days\n\n" +
                "After 12 Months:\n" +
                "• System continues to work (lifetime license)\n" +
                "• Extended support available at additional cost (optional)\n" +
                "• You may continue using without support (at your own risk)\n\n" +
                "Updates and Upgrades:\n" +
                "• Minor Updates (bug fixes, security patches):\n" +
                "  - FREE for the first 12 months\n" +
                "  - After 12 months: available with optional maintenance plan\n" +
                "• Major Upgrades (new features, major versions):\n" +
                "  - Discounted price for existing license holders (50% off regular price)\n" +
                "  - Optional - current version continues to work\n" +
                "  - Announced via email when available\n\n" +
                "Purchase Details:\n" +
                "• One-time payment as agreed\n" +
                "• Payment methods: Bank transfer, GCash, PayMaya\n" +
                "• License key sent within 24 hours after payment verification\n" +
                "• Official receipt and invoice provided\n" +
                "• Non-refundable after license activation\n\n");

            // System Usage
            AddSection("4. AUTHORIZED USE OF THE SYSTEM",
                "You May Use This System To:\n" +
                "• Manage employee personal and employment records\n" +
                "• Track employee attendance using biometric verification\n" +
                "• Process payroll and calculate wages\n" +
                "• Generate reports for business and compliance purposes\n" +
                "• Maintain records as required by Philippine laws\n\n" +
                "You May NOT:\n" +
                "• Share your login credentials with anyone\n" +
                "• Allow unauthorized access to the system\n" +
                "• Use the system for illegal purposes\n" +
                "• Manipulate or falsify records\n" +
                "• Bypass security measures or access restrictions\n" +
                "• Use the system to violate employee privacy rights\n\n");

            // Owner Responsibilities
            AddSection("5. YOUR RESPONSIBILITIES AS SYSTEM OWNER",
                "Account Security:\n" +
                "• Maintain the confidentiality of your password\n" +
                "• Enable and use two-factor authentication (2FA)\n" +
                "• Immediately report any unauthorized access\n" +
                "• Update your password regularly\n" +
                "• Secure the computer where the system is installed\n\n" +
                "Data Accuracy:\n" +
                "• Ensure all entered information is accurate and current\n" +
                "• Verify calculations before processing payroll\n" +
                "• Review and validate system-generated reports\n" +
                "• Update employee records promptly when changes occur\n\n" +
                "Compliance:\n" +
                "• You remain solely responsible for compliance with all laws\n" +
                "• This system is a tool to assist you, not a legal advisor\n" +
                "• Consult with professionals (lawyers, CPAs) as needed\n" +
                "• Stay informed of changes to labor and tax regulations\n\n" +
                "Backup and Recovery:\n" +
                "• Perform regular database backups (recommended weekly)\n" +
                "• Store backups in a secure, separate location\n" +
                "• Test backup restoration periodically\n" +
                "• Maintain backup copies for disaster recovery\n\n");

            // Data Privacy Compliance
            AddSection("6. DATA PRIVACY OBLIGATIONS (RA 10173)",
                "As the system owner, you are the data controller under the Data Privacy Act. You must:\n\n" +
                "Before Using the System:\n" +
                "• Inform employees about data collection practices\n" +
                "• Obtain written consent for processing personal data\n" +
                "• Get separate consent for biometric data collection\n" +
                "• Provide employees with a privacy notice\n\n" +
                "While Using the System:\n" +
                "• Implement appropriate security measures\n" +
                "• Limit access to authorized personnel only (yourself)\n" +
                "• Allow employees to view and correct their data\n" +
                "• Process data only for legitimate business purposes\n\n" +
                "Data Breach Response:\n" +
                "• Report breaches to the National Privacy Commission if required\n" +
                "• Notify affected employees promptly\n" +
                "• Document the breach and your response\n\n");

            // System Limitations
            AddSection("7. SYSTEM LIMITATIONS AND DISCLAIMERS",
                "What This System Provides:\n" +
                "• Tools for HR and payroll management\n" +
                "• Attendance tracking with biometric verification\n" +
                "• Calculation assistance for wages and contributions\n" +
                "• Secure local data storage\n" +
                "• Report generation capabilities\n\n" +
                "What This System Does NOT Provide:\n" +
                "• Legal advice or legal compliance guarantees\n" +
                "• Accounting or tax advisory services\n" +
                "• Automatic government report filing\n" +
                "• Cloud backup or external data storage\n" +
                "• Guaranteed accuracy of all calculations\n\n" +
                "Important Disclaimers:\n" +
                "• The system is provided \"as is\" without warranties\n" +
                "• You must verify all calculations and reports\n" +
                "• System updates may change features or functionality\n" +
                "• Technical support is limited to system functionality\n" +
                "• We are not responsible for your legal compliance\n\n");

            // Prohibited Activities
            AddSection("8. PROHIBITED ACTIVITIES",
                "Strictly Prohibited:\n" +
                "• Falsifying employee records or attendance data\n" +
                "• Using the system to evade tax obligations\n" +
                "• Sharing login credentials with others\n" +
                "• Attempting to hack or modify system security\n" +
                "• Processing data of non-employees without consent\n" +
                "• Using employee data for unauthorized purposes\n" +
                "• Selling or sharing employee information\n\n" +
                "Consequences of Violations:\n" +
                "• Criminal liability under Philippine laws\n" +
                "• Civil lawsuits from affected parties\n" +
                "• Penalties from government agencies\n" +
                "• Termination of system license\n\n");

            // Intellectual Property
            AddSection("9. INTELLECTUAL PROPERTY",
                "System Ownership:\n" +
                "• The system software and all related materials are protected by intellectual property laws\n" +
                "• You receive a license to use the system, not ownership of it\n" +
                "• You may not reverse engineer, copy, or distribute the system\n\n" +
                "Your Data:\n" +
                "• You retain ownership of all data you enter into the system\n" +
                "• You can export your data at any time\n" +
                "• We do not claim any rights to your business data\n\n");

            // Limitation of Liability
            AddSection("10. LIMITATION OF LIABILITY",
                "To the Maximum Extent Permitted by Law:\n\n" +
                "• The system is provided as a management tool only\n" +
                "• We are not liable for business losses, data loss, or legal penalties\n" +
                "• You assume all risks associated with system use\n" +
                "• We are not responsible for errors in calculations or reports\n" +
                "• You must verify all system outputs before relying on them\n\n" +
                "Your Sole Responsibility:\n" +
                "• Compliance with all Philippine labor, tax, and privacy laws\n" +
                "• Accuracy of data entered into the system\n" +
                "• Backup and security of your data\n" +
                "• Proper use of the system\n\n");

            // Termination
            AddSection("11. TERMINATION",
                "You May Stop Using the System:\n" +
                "• At any time for any reason\n" +
                "• You should export your data before termination\n" +
                "• Uninstalling the system does not delete your local database\n\n" +
                "We May Terminate or Suspend:\n" +
                "• For violation of these Terms of Service\n" +
                "• For illegal use of the system\n" +
                "• Upon expiration of your license (if applicable)\n\n");

            // Changes to Terms
            AddSection("12. MODIFICATIONS TO TERMS",
                "We reserve the right to modify these Terms of Service:\n\n" +
                "• To reflect changes in the system or features\n" +
                "• To comply with legal or regulatory requirements\n" +
                "• To clarify existing terms or add new provisions\n\n" +
                "You will be notified of significant changes, and continued use of the system constitutes acceptance of modified terms.\n\n");

            // Governing Law
            AddSection("13. GOVERNING LAW AND JURISDICTION",
                "These Terms of Service are governed by:\n\n" +
                "• The laws of the Republic of the Philippines\n" +
                "• Disputes shall be resolved in Philippine courts\n" +
                "• Applicable laws include but are not limited to:\n" +
                "  - Data Privacy Act of 2012 (RA 10173)\n" +
                "  - Labor Code of the Philippines\n" +
                "  - Electronic Commerce Act (RA 8792)\n\n");

            // Contact and Support
            AddSection("14. CONTACT INFORMATION",
                "For technical support or questions about these Terms:\n\n" +
                "System Developer: [Your Name/Company]\n" +
                "Email: [Your Email]\n" +
                "Phone: [Your Contact Number]\n" +
                "Support Hours: [Your Support Hours]\n\n" +
                "For legal or compliance questions, consult with:\n" +
                "• Your legal counsel\n" +
                "• Certified Public Accountant (CPA)\n" +
                "• HR compliance professionals\n\n");

            // Final Agreement
            AddSection("15. ENTIRE AGREEMENT",
                "These Terms of Service, together with the Privacy Policy, constitute the entire agreement between you and the system provider regarding the use of this system.\n\n" +
                "By clicking \"I Agree\" or by using this system, you confirm that:\n\n" +
                "✓ You have read and understood these Terms of Service\n" +
                "✓ You agree to comply with all terms and conditions\n" +
                "✓ You accept full responsibility for your use of the system\n" +
                "✓ You understand that this system is a tool, not a legal advisor\n" +
                "✓ You will consult professionals for legal and tax compliance\n" +
                "✓ You understand the trial period and purchase terms\n\n");

            rtbContent.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Italic);
            rtbContent.SelectionColor = Color.FromArgb(100, 100, 100);
            rtbContent.AppendText("DISCLAIMER: This system assists with business management but does not provide legal, accounting, or tax advice. You remain solely responsible for compliance with all applicable Philippine laws and regulations. Always consult with qualified professionals for specific legal and regulatory guidance.");

            rtbContent.Select(0, 0);
            rtbContent.ScrollToCaret();
        }

        private void AddSection(string title, string content)
        {
            rtbContent.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            rtbContent.SelectionColor = Color.FromArgb(46, 213, 115);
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
                    MessageBox.Show("Terms of Service sent to printer.", "Print",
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