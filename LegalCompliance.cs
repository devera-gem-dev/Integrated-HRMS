//using Guna.UI2.WinForms;
//using Siticone_hrms.Forms;
//using Siticone_hrms.Forms.Legal;
//using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    public partial class Settings : UserControl
//    {
//        public Settings()
//        {
//            InitializeComponent();
//            InitializeLegalPrivacySection();
//        }

//        private void InitializeLegalPrivacySection()
//        {   
//            pnlLegalPrivacy.Controls.Add(lblSectionTitle);
//            CreatePrivacyPolicyCard();
//            CreateTermsOfServiceCard();
//            CreateEmployeeNoticeCard();
//            CreateConsentFormCard();
//            CreateComplianceChecklistCard();

//            // Add cards to main panel
//            pnlLegalPrivacy.Controls.Add(pnlPrivacyCard);
//            pnlLegalPrivacy.Controls.Add(pnlTermsCard);
//            pnlLegalPrivacy.Controls.Add(pnlEmployeeNoticeCard);
//            pnlLegalPrivacy.Controls.Add(pnlConsentFormCard);
//            pnlLegalPrivacy.Controls.Add(pnlComplianceCard);
//        }

//        private void CreatePrivacyPolicyCard()
//        {
//            AddCardContent(pnlPrivacyCard,
//                "Privacy Policy (RA 10173)",
//                "View and print your system's privacy policy for Data Privacy Act compliance",
//                Color.FromArgb(94, 148, 255));

//            pnlPrivacyCard.Controls.Add(btnViewPrivacy);
//            pnlPrivacyCard.Controls.Add(btnPrintPrivacy);

//            btnViewPrivacy.Click += BtnViewPrivacy_Click;
//            btnPrintPrivacy.Click += BtnPrintPrivacy_Click;
//        }

//        private void CreateTermsOfServiceCard()
//        {
//            AddCardContent(pnlTermsCard,
//                "Terms of Service",
//                "View and print system terms of service and usage agreement",
//                Color.FromArgb(46, 213, 115));

//            pnlTermsCard.Controls.Add(btnViewTerms);
//            pnlTermsCard.Controls.Add(btnPrintTerms);

//            btnViewTerms.Click += BtnViewTerms_Click;
//            btnPrintTerms.Click += BtnPrintTerms_Click;
//        }

//        private void CreateEmployeeNoticeCard()
//        {
//            AddCardContent(pnlEmployeeNoticeCard,
//                "Employee Privacy Notice",
//                "Printable notice for posting in your workplace (Data Privacy Act requirement)",
//                Color.FromArgb(255, 159, 67));

//            pnlEmployeeNoticeCard.Controls.Add(btnViewEmployeeNotice);
//            pnlEmployeeNoticeCard.Controls.Add(btnPrintEmployeeNotice);

//            btnViewEmployeeNotice.Click += BtnViewEmployeeNotice_Click;
//            btnPrintEmployeeNotice.Click += BtnPrintEmployeeNotice_Click;
//        }

//        private void CreateConsentFormCard()
//        {
//            AddCardContent(pnlConsentFormCard,
//                "Employee Consent Forms",
//                "Manage consent forms for employee data collection and biometric usage",
//                Color.FromArgb(126, 87, 194));

//            pnlConsentFormCard.Controls.Add(btnManageConsentForms);
//            pnlConsentFormCard.Controls.Add(btnPrintConsentForm);

//            btnManageConsentForms.Click += BtnManageConsentForms_Click;
//            btnPrintConsentForm.Click += BtnPrintConsentForm_Click;
//        }

//        private void CreateComplianceChecklistCard()
//        {
//            AddCardContent(pnlComplianceCard,
//                "Legal Compliance Checklist",
//                "Track your compliance with Philippine labor laws (SSS, PhilHealth, Pag-IBIG, DOLE)",
//                Color.FromArgb(232, 65, 24));

//            pnlComplianceCard.Controls.Add(btnViewCompliance);

//            btnViewCompliance.Click += BtnViewCompliance_Click;
//        }

//        private void AddCardContent(Guna2Panel panel, string title, string description, Color accentColor)
//        {
//            // Accent line
//            var accentLine = new Guna2Panel
//            {
//                Location = new Point(0, 0),
//                Size = new Size(5, 110),
//                FillColor = accentColor,
//                BorderRadius = 0
//            };

//            // Icon
//            var lblIcon = new Guna2HtmlLabel
//            {
//                Text = "📄",
//                Font = new Font("Segoe UI", 24F),
//                Location = new Point(25, 30),
//                AutoSize = true,
//                BackColor = Color.Transparent
//            };

//            // Title
//            var lblTitle = new Guna2HtmlLabel
//            {
//                Text = $"<b>{title}</b>",
//                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
//                Location = new Point(80, 25),
//                AutoSize = true,
//                BackColor = Color.Transparent
//            };

//            // Description
//            var lblDesc = new Label
//            {
//                Text = description,
//                Font = new Font("Segoe UI", 9F),
//                ForeColor = Color.FromArgb(100, 100, 100),
//                Location = new Point(80, 50),
//                Size = new Size(500, 40),
//                AutoSize = false,
//                BackColor = Color.Transparent
//            };

//            panel.Controls.Add(accentLine);
//            panel.Controls.Add(lblIcon);
//            panel.Controls.Add(lblTitle);
//            panel.Controls.Add(lblDesc);
//        }

//        #region Event Handlers
//        private void BtnViewPrivacy_Click(object sender, EventArgs e)
//        {
//            using (var form = new PrivacyPolicyForm())
//            {
//                form.ShowDialog();
//            }
//        }
//        private void BtnPrintPrivacy_Click(object sender, EventArgs e)
//        {
//            using (var form = new PrivacyPolicyForm())
//            {
//                form.ShowDialog();
//                // Print functionality is in the form itself
//            }
//        }
//        private void BtnViewTerms_Click(object sender, EventArgs e)
//        {
//            using (var form = new TermsOfServiceForm())
//            {
//                form.ShowDialog();
//            }
//        }
//        private void BtnPrintTerms_Click(object sender, EventArgs e)
//        {
//            using (var form = new TermsOfServiceForm())
//            {
//                form.ShowDialog();
//            }
//        }
//        private void BtnViewEmployeeNotice_Click(object sender, EventArgs e)
//        {
//            using (var form = new EmployeePrivacyNoticeForm())
//            {
//                form.ShowDialog();
//            }
//        }
//        private void BtnPrintEmployeeNotice_Click(object sender, EventArgs e)
//        {
//            using (var form = new EmployeePrivacyNoticeForm())
//            {
//                form.ShowDialog();
//            }
//        }
//        private void BtnManageConsentForms_Click(object sender, EventArgs e)
//        {
//            using (var form = new ConsentFormsManagerForm())
//            {
//                form.ShowDialog();
//            }
//        }
//        private void BtnPrintConsentForm_Click(object sender, EventArgs e)
//        {
//            using (var form = new ConsentFormTemplateForm())
//            {
//                form.ShowDialog();
//            }
//        }
//        private void BtnViewCompliance_Click(object sender, EventArgs e)
//        {
//            using (var form = new ComplianceChecklistForm())
//            {
//                form.ShowDialog();
//            }
//        }

//        #endregion
//    }
//}


using Guna.UI2.WinForms;
using Siticone_hrms.Forms;
using Siticone_hrms.Forms.Legal;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    public partial class LegalCompliance : UserControl
    {
        public LegalCompliance()
        {
            InitializeComponent();
            InitializeLegalPrivacySection();

            // Enable immediate scrolling without requiring click
            this.Load += Settings_Load;
            this.MouseEnter += Settings_MouseEnter;
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            // Set focus to enable scrolling immediately
            this.Focus();
        }

        private void Settings_MouseEnter(object sender, EventArgs e)
        {
            // Set focus when mouse enters the control
            this.Focus();
        }

        private void InitializeLegalPrivacySection()
        {
            // Wire up event handlers only - visual content is already in designer
            btnViewPrivacy.Click += BtnViewPrivacy_Click;
            btnPrintPrivacy.Click += BtnPrintPrivacy_Click;

            btnViewTerms.Click += BtnViewTerms_Click;
            btnPrintTerms.Click += BtnPrintTerms_Click;

            btnViewEmployeeNotice.Click += BtnViewEmployeeNotice_Click;
            btnPrintEmployeeNotice.Click += BtnPrintEmployeeNotice_Click;

            btnManageConsentForms.Click += BtnManageConsentForms_Click;
            btnPrintConsentForm.Click += BtnPrintConsentForm_Click;

           
        }

        private void CreatePrivacyPolicyCard()
        {
            AddCardContent(pnlPrivacyCard,
                "Privacy Policy (RA 10173)",
                "View and print your system's privacy policy for Data Privacy Act compliance",
                Color.FromArgb(94, 148, 255));

            btnViewPrivacy.Click += BtnViewPrivacy_Click;
            btnPrintPrivacy.Click += BtnPrintPrivacy_Click;
        }

        private void CreateTermsOfServiceCard()
        {
            AddCardContent(pnlTermsCard,
                "Terms of Service",
                "View and print system terms of service and usage agreement",
                Color.FromArgb(46, 213, 115));

            btnViewTerms.Click += BtnViewTerms_Click;
            btnPrintTerms.Click += BtnPrintTerms_Click;
        }

        private void CreateEmployeeNoticeCard()
        {
            AddCardContent(pnlEmployeeNoticeCard,
                "Employee Privacy Notice",
                "Printable notice for posting in your workplace (Data Privacy Act requirement)",
                Color.FromArgb(255, 159, 67));

            btnViewEmployeeNotice.Click += BtnViewEmployeeNotice_Click;
            btnPrintEmployeeNotice.Click += BtnPrintEmployeeNotice_Click;
        }

        private void CreateConsentFormCard()
        {
            AddCardContent(pnlConsentFormCard,
                "Employee Consent Forms",
                "Manage consent forms for employee data collection and biometric usage",
                Color.FromArgb(126, 87, 194));

            btnManageConsentForms.Click += BtnManageConsentForms_Click;
            btnPrintConsentForm.Click += BtnPrintConsentForm_Click;
        }

        

        private void AddCardContent(Guna2Panel panel, string title, string description, Color accentColor)
        {
            // Accent line
            var accentLine = new Guna2Panel
            {
                Location = new Point(0, 0),
                Size = new Size(5, 110),
                FillColor = accentColor,
                BorderRadius = 0
            };

            // Icon
            var lblIcon = new Guna2HtmlLabel
            {
                Text = "📄",
                Font = new Font("Segoe UI", 24F),
                Location = new Point(25, 30),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // Title
            var lblTitle = new Guna2HtmlLabel
            {
                Text = $"<b>{title}</b>",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(80, 25),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // Description
            var lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(80, 50),
                Size = new Size(500, 40),
                AutoSize = false,
                BackColor = Color.Transparent
            };

            panel.Controls.Add(accentLine);
            panel.Controls.Add(lblIcon);
            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblDesc);
        }

        #region Event Handlers

        private void BtnViewPrivacy_Click(object sender, EventArgs e)
        {
            using (var form = new PrivacyPolicyForm())
            {
                form.ShowDialog();
            }
        }

        private void BtnPrintPrivacy_Click(object sender, EventArgs e)
        {
            using (var form = new PrivacyPolicyForm())
            {
                form.ShowDialog();
                // Print functionality is in the form itself
            }
        }

        private void BtnViewTerms_Click(object sender, EventArgs e)
        {
            using (var form = new TermsOfServiceForm())
            {
                form.ShowDialog();
            }
        }

        private void BtnPrintTerms_Click(object sender, EventArgs e)
        {
            using (var form = new TermsOfServiceForm())
            {
                form.ShowDialog();
            }
        }

        private void BtnViewEmployeeNotice_Click(object sender, EventArgs e)
        {
            using (var form = new EmployeePrivacyNoticeForm())
            {
                form.ShowDialog();
            }
        }

        private void BtnPrintEmployeeNotice_Click(object sender, EventArgs e)
        {
            using (var form = new EmployeePrivacyNoticeForm())
            {
                form.ShowDialog();
            }
        }

        private void BtnManageConsentForms_Click(object sender, EventArgs e)
        {
            using (var form = new ConsentFormsManagerForm())
            {
                form.ShowDialog();
            }
        }

        private void BtnPrintConsentForm_Click(object sender, EventArgs e)
        {
            using (var form = new ConsentFormTemplateForm())
            {
                form.ShowDialog();
            }
        }

        

        #endregion
    }
}