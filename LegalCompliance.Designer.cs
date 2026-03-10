//using Guna.UI2.WinForms;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms.AppUserControl
//{
//    partial class Settings
//    {
//        /// <summary> 
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary> 
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Component Designer generated code

//        /// <summary> 
//        /// Required method for Designer support - do not modify 
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            this.pnlLegalPrivacy = new Guna.UI2.WinForms.Guna2Panel();
//            this.lblSectionTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.pnlPrivacyCard = new Guna.UI2.WinForms.Guna2Panel();
//            this.btnViewPrivacy = new Guna.UI2.WinForms.Guna2Button();
//            this.btnPrintPrivacy = new Guna.UI2.WinForms.Guna2Button();
//            this.pnlTermsCard = new Guna.UI2.WinForms.Guna2Panel();
//            this.btnViewTerms = new Guna.UI2.WinForms.Guna2Button();
//            this.btnPrintTerms = new Guna.UI2.WinForms.Guna2Button();
//            this.pnlEmployeeNoticeCard = new Guna.UI2.WinForms.Guna2Panel();
//            this.btnViewEmployeeNotice = new Guna.UI2.WinForms.Guna2Button();
//            this.btnPrintEmployeeNotice = new Guna.UI2.WinForms.Guna2Button();
//            this.pnlConsentFormCard = new Guna.UI2.WinForms.Guna2Panel();
//            this.btnManageConsentForms = new Guna.UI2.WinForms.Guna2Button();
//            this.btnPrintConsentForm = new Guna.UI2.WinForms.Guna2Button();
//            this.pnlComplianceCard = new Guna.UI2.WinForms.Guna2Panel();
//            this.btnViewCompliance = new Guna.UI2.WinForms.Guna2Button();
//            this.SuspendLayout();
//            // 
//            // pnlLegalPrivacy
//            // 
//            this.pnlLegalPrivacy.BackColor = System.Drawing.Color.Transparent;
//            this.pnlLegalPrivacy.BorderRadius = 10;
//            this.pnlLegalPrivacy.FillColor = System.Drawing.Color.White;
//            this.pnlLegalPrivacy.Location = new System.Drawing.Point(20, 20);
//            this.pnlLegalPrivacy.Name = "pnlLegalPrivacy";
//            this.pnlLegalPrivacy.ShadowDecoration.Depth = 10;
//            this.pnlLegalPrivacy.ShadowDecoration.Enabled = true;
//            this.pnlLegalPrivacy.Size = new System.Drawing.Size(1160, 650);
//            this.pnlLegalPrivacy.TabIndex = 0;
//            // 
//            // lblSectionTitle
//            // 
//            this.lblSectionTitle.AutoSize = false;
//            this.lblSectionTitle.BackColor = System.Drawing.Color.Transparent;
//            this.lblSectionTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
//            this.lblSectionTitle.Location = new System.Drawing.Point(50, 45);
//            this.lblSectionTitle.Name = "lblSectionTitle";
//            this.lblSectionTitle.Size = new System.Drawing.Size(400, 32);
//            this.lblSectionTitle.TabIndex = 0;
//            this.lblSectionTitle.Text = "<b>Legal &amp; Privacy Documents</b>";
//            // 
//            // pnlPrivacyCard
//            // 
//            this.pnlPrivacyCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
//            this.pnlPrivacyCard.BorderRadius = 8;
//            this.pnlPrivacyCard.BorderThickness = 1;
//            this.pnlPrivacyCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
//            this.pnlPrivacyCard.Location = new System.Drawing.Point(50, 90);
//            this.pnlPrivacyCard.Name = "pnlPrivacyCard";
//            this.pnlPrivacyCard.Size = new System.Drawing.Size(880, 110);
//            this.pnlPrivacyCard.TabIndex = 1;
//            // 
//            // btnViewPrivacy
//            // 
//            this.btnViewPrivacy.BorderRadius = 6;
//            this.btnViewPrivacy.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnViewPrivacy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewPrivacy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewPrivacy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnViewPrivacy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnViewPrivacy.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.btnViewPrivacy.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
//            this.btnViewPrivacy.ForeColor = System.Drawing.Color.White;
//            this.btnViewPrivacy.Location = new System.Drawing.Point(700, 35);
//            this.btnViewPrivacy.Name = "btnViewPrivacy";
//            this.btnViewPrivacy.Size = new System.Drawing.Size(130, 40);
//            this.btnViewPrivacy.TabIndex = 0;
//            this.btnViewPrivacy.Text = "View Policy";
//            // 
//            // btnPrintPrivacy
//            // 
//            this.btnPrintPrivacy.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.btnPrintPrivacy.BorderRadius = 6;
//            this.btnPrintPrivacy.BorderThickness = 2;
//            this.btnPrintPrivacy.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnPrintPrivacy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrintPrivacy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrintPrivacy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnPrintPrivacy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnPrintPrivacy.FillColor = System.Drawing.Color.White;
//            this.btnPrintPrivacy.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
//            this.btnPrintPrivacy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.btnPrintPrivacy.Location = new System.Drawing.Point(840, 35);
//            this.btnPrintPrivacy.Name = "btnPrintPrivacy";
//            this.btnPrintPrivacy.Size = new System.Drawing.Size(130, 40);
//            this.btnPrintPrivacy.TabIndex = 1;
//            this.btnPrintPrivacy.Text = "Print";
//            // 
//            // pnlTermsCard
//            // 
//            this.pnlTermsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
//            this.pnlTermsCard.BorderRadius = 8;
//            this.pnlTermsCard.BorderThickness = 1;
//            this.pnlTermsCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
//            this.pnlTermsCard.Location = new System.Drawing.Point(50, 215);
//            this.pnlTermsCard.Name = "pnlTermsCard";
//            this.pnlTermsCard.Size = new System.Drawing.Size(880, 110);
//            this.pnlTermsCard.TabIndex = 2;
//            // 
//            // btnViewTerms
//            // 
//            this.btnViewTerms.BorderRadius = 6;
//            this.btnViewTerms.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnViewTerms.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewTerms.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewTerms.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnViewTerms.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnViewTerms.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(213)))), ((int)(((byte)(115)))));
//            this.btnViewTerms.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
//            this.btnViewTerms.ForeColor = System.Drawing.Color.White;
//            this.btnViewTerms.Location = new System.Drawing.Point(700, 35);
//            this.btnViewTerms.Name = "btnViewTerms";
//            this.btnViewTerms.Size = new System.Drawing.Size(130, 40);
//            this.btnViewTerms.TabIndex = 2;
//            this.btnViewTerms.Text = "View Terms";
//            // 
//            // btnPrintTerms
//            // 
//            this.btnPrintTerms.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(213)))), ((int)(((byte)(115)))));
//            this.btnPrintTerms.BorderRadius = 6;
//            this.btnPrintTerms.BorderThickness = 2;
//            this.btnPrintTerms.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnPrintTerms.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrintTerms.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrintTerms.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnPrintTerms.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnPrintTerms.FillColor = System.Drawing.Color.White;
//            this.btnPrintTerms.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
//            this.btnPrintTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(213)))), ((int)(((byte)(115)))));
//            this.btnPrintTerms.Location = new System.Drawing.Point(840, 35);
//            this.btnPrintTerms.Name = "btnPrintTerms";
//            this.btnPrintTerms.Size = new System.Drawing.Size(130, 40);
//            this.btnPrintTerms.TabIndex = 3;
//            this.btnPrintTerms.Text = "Print";
//            // 
//            // pnlEmployeeNoticeCard
//            // 
//            this.pnlEmployeeNoticeCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
//            this.pnlEmployeeNoticeCard.BorderRadius = 8;
//            this.pnlEmployeeNoticeCard.BorderThickness = 1;
//            this.pnlEmployeeNoticeCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
//            this.pnlEmployeeNoticeCard.Location = new System.Drawing.Point(50, 340);
//            this.pnlEmployeeNoticeCard.Name = "pnlEmployeeNoticeCard";
//            this.pnlEmployeeNoticeCard.Size = new System.Drawing.Size(880, 110);
//            this.pnlEmployeeNoticeCard.TabIndex = 3;
//            // 
//            // btnViewEmployeeNotice
//            // 
//            this.btnViewEmployeeNotice.BorderRadius = 6;
//            this.btnViewEmployeeNotice.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnViewEmployeeNotice.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewEmployeeNotice.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewEmployeeNotice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnViewEmployeeNotice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnViewEmployeeNotice.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(159)))), ((int)(((byte)(67)))));
//            this.btnViewEmployeeNotice.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
//            this.btnViewEmployeeNotice.ForeColor = System.Drawing.Color.White;
//            this.btnViewEmployeeNotice.Location = new System.Drawing.Point(700, 35);
//            this.btnViewEmployeeNotice.Name = "btnViewEmployeeNotice";
//            this.btnViewEmployeeNotice.Size = new System.Drawing.Size(130, 40);
//            this.btnViewEmployeeNotice.TabIndex = 4;
//            this.btnViewEmployeeNotice.Text = "View Notice";
//            // 
//            // btnPrintEmployeeNotice
//            // 
//            this.btnPrintEmployeeNotice.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(159)))), ((int)(((byte)(67)))));
//            this.btnPrintEmployeeNotice.BorderRadius = 6;
//            this.btnPrintEmployeeNotice.BorderThickness = 2;
//            this.btnPrintEmployeeNotice.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnPrintEmployeeNotice.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrintEmployeeNotice.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrintEmployeeNotice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnPrintEmployeeNotice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnPrintEmployeeNotice.FillColor = System.Drawing.Color.White;
//            this.btnPrintEmployeeNotice.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
//            this.btnPrintEmployeeNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(159)))), ((int)(((byte)(67)))));
//            this.btnPrintEmployeeNotice.Location = new System.Drawing.Point(840, 35);
//            this.btnPrintEmployeeNotice.Name = "btnPrintEmployeeNotice";
//            this.btnPrintEmployeeNotice.Size = new System.Drawing.Size(130, 40);
//            this.btnPrintEmployeeNotice.TabIndex = 5;
//            this.btnPrintEmployeeNotice.Text = "Print for Posting";
//            // 
//            // pnlConsentFormCard
//            // 
//            this.pnlConsentFormCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
//            this.pnlConsentFormCard.BorderRadius = 8;
//            this.pnlConsentFormCard.BorderThickness = 1;
//            this.pnlConsentFormCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
//            this.pnlConsentFormCard.Location = new System.Drawing.Point(50, 465);
//            this.pnlConsentFormCard.Name = "pnlConsentFormCard";
//            this.pnlConsentFormCard.Size = new System.Drawing.Size(880, 110);
//            this.pnlConsentFormCard.TabIndex = 4;
//            // 
//            // btnManageConsentForms
//            // 
//            this.btnManageConsentForms.BorderRadius = 6;
//            this.btnManageConsentForms.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnManageConsentForms.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnManageConsentForms.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnManageConsentForms.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnManageConsentForms.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnManageConsentForms.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(126)))), ((int)(((byte)(87)))), ((int)(((byte)(194)))));
//            this.btnManageConsentForms.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
//            this.btnManageConsentForms.ForeColor = System.Drawing.Color.White;
//            this.btnManageConsentForms.Location = new System.Drawing.Point(700, 35);
//            this.btnManageConsentForms.Name = "btnManageConsentForms";
//            this.btnManageConsentForms.Size = new System.Drawing.Size(130, 40);
//            this.btnManageConsentForms.TabIndex = 6;
//            this.btnManageConsentForms.Text = "Manage Forms";
//            // 
//            // btnPrintConsentForm
//            // 
//            this.btnPrintConsentForm.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(126)))), ((int)(((byte)(87)))), ((int)(((byte)(194)))));
//            this.btnPrintConsentForm.BorderRadius = 6;
//            this.btnPrintConsentForm.BorderThickness = 2;
//            this.btnPrintConsentForm.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnPrintConsentForm.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrintConsentForm.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnPrintConsentForm.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnPrintConsentForm.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnPrintConsentForm.FillColor = System.Drawing.Color.White;
//            this.btnPrintConsentForm.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
//            this.btnPrintConsentForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(126)))), ((int)(((byte)(87)))), ((int)(((byte)(194)))));
//            this.btnPrintConsentForm.Location = new System.Drawing.Point(840, 35);
//            this.btnPrintConsentForm.Name = "btnPrintConsentForm";
//            this.btnPrintConsentForm.Size = new System.Drawing.Size(130, 40);
//            this.btnPrintConsentForm.TabIndex = 7;
//            this.btnPrintConsentForm.Text = "Print Template";
//            // 
//            // pnlComplianceCard
//            // 
//            this.pnlComplianceCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
//            this.pnlComplianceCard.BorderRadius = 8;
//            this.pnlComplianceCard.BorderThickness = 1;
//            this.pnlComplianceCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
//            this.pnlComplianceCard.Location = new System.Drawing.Point(50, 590);
//            this.pnlComplianceCard.Name = "pnlComplianceCard";
//            this.pnlComplianceCard.Size = new System.Drawing.Size(880, 110);
//            this.pnlComplianceCard.TabIndex = 5;
//            // 
//            // btnViewCompliance
//            // 
//            this.btnViewCompliance.BorderRadius = 6;
//            this.btnViewCompliance.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnViewCompliance.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewCompliance.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnViewCompliance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnViewCompliance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnViewCompliance.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(65)))), ((int)(((byte)(24)))));
//            this.btnViewCompliance.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
//            this.btnViewCompliance.ForeColor = System.Drawing.Color.White;
//            this.btnViewCompliance.Location = new System.Drawing.Point(700, 35);
//            this.btnViewCompliance.Name = "btnViewCompliance";
//            this.btnViewCompliance.Size = new System.Drawing.Size(130, 40);
//            this.btnViewCompliance.TabIndex = 8;
//            this.btnViewCompliance.Text = "View Checklist";
//            // 
//            // Settings
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.AutoScroll = true;
//            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
//            this.Controls.Add(this.lblSectionTitle);
//            this.Controls.Add(this.pnlLegalPrivacy);
//            this.Name = "Settings";
//            this.Size = new System.Drawing.Size(1200, 700);
//            this.ResumeLayout(false);

//        }

//        #endregion

//        private Guna2Panel pnlLegalPrivacy;
//        private Guna2HtmlLabel lblSectionTitle;

//        // Privacy Policy Card
//        private Guna2Panel pnlPrivacyCard;
//        private Guna2Button btnViewPrivacy;
//        private Guna2Button btnPrintPrivacy;

//        // Terms of Service Card
//        private Guna2Panel pnlTermsCard;
//        private Guna2Button btnViewTerms;
//        private Guna2Button btnPrintTerms;

//        // Employee Privacy Notice Card
//        private Guna2Panel pnlEmployeeNoticeCard;
//        private Guna2Button btnViewEmployeeNotice;
//        private Guna2Button btnPrintEmployeeNotice;

//        // Employee Consent Form Card
//        private Guna2Panel pnlConsentFormCard;
//        private Guna2Button btnManageConsentForms;
//        private Guna2Button btnPrintConsentForm;

//        // Compliance Checklist Card
//        private Guna2Panel pnlComplianceCard;
//        private Guna2Button btnViewCompliance;
//    }
//}






using Guna.UI2.WinForms;
using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms.AppUserControl
{
    partial class LegalCompliance
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlLegalPrivacy = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSectionTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlPrivacyCard = new Guna.UI2.WinForms.Guna2Panel();
            this.accentPrivacy = new Guna.UI2.WinForms.Guna2Panel();
            this.lblPrivacyTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblPrivacyDesc = new System.Windows.Forms.Label();
            this.btnViewPrivacy = new Guna.UI2.WinForms.Guna2Button();
            this.btnPrintPrivacy = new Guna.UI2.WinForms.Guna2Button();
            this.pnlTermsCard = new Guna.UI2.WinForms.Guna2Panel();
            this.accentTerms = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTermsTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTermsDesc = new System.Windows.Forms.Label();
            this.btnViewTerms = new Guna.UI2.WinForms.Guna2Button();
            this.btnPrintTerms = new Guna.UI2.WinForms.Guna2Button();
            this.pnlEmployeeNoticeCard = new Guna.UI2.WinForms.Guna2Panel();
            this.accentEmployee = new Guna.UI2.WinForms.Guna2Panel();
            this.lblEmployeeTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblEmployeeDesc = new System.Windows.Forms.Label();
            this.btnViewEmployeeNotice = new Guna.UI2.WinForms.Guna2Button();
            this.btnPrintEmployeeNotice = new Guna.UI2.WinForms.Guna2Button();
            this.pnlConsentFormCard = new Guna.UI2.WinForms.Guna2Panel();
            this.accentConsent = new Guna.UI2.WinForms.Guna2Panel();
            this.lblConsentTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblConsentDesc = new System.Windows.Forms.Label();
            this.btnManageConsentForms = new Guna.UI2.WinForms.Guna2Button();
            this.btnPrintConsentForm = new Guna.UI2.WinForms.Guna2Button();
            this.pnlLegalPrivacy.SuspendLayout();
            this.pnlPrivacyCard.SuspendLayout();
            this.pnlTermsCard.SuspendLayout();
            this.pnlEmployeeNoticeCard.SuspendLayout();
            this.pnlConsentFormCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLegalPrivacy
            // 
            this.pnlLegalPrivacy.BackColor = System.Drawing.Color.Transparent;
            this.pnlLegalPrivacy.BorderRadius = 10;
            this.pnlLegalPrivacy.Controls.Add(this.lblSectionTitle);
            this.pnlLegalPrivacy.Controls.Add(this.pnlPrivacyCard);
            this.pnlLegalPrivacy.Controls.Add(this.pnlTermsCard);
            this.pnlLegalPrivacy.Controls.Add(this.pnlEmployeeNoticeCard);
            this.pnlLegalPrivacy.Controls.Add(this.pnlConsentFormCard);
            this.pnlLegalPrivacy.FillColor = System.Drawing.Color.White;
            this.pnlLegalPrivacy.Location = new System.Drawing.Point(20, 20);
            this.pnlLegalPrivacy.Name = "pnlLegalPrivacy";
            this.pnlLegalPrivacy.ShadowDecoration.Depth = 10;
            this.pnlLegalPrivacy.ShadowDecoration.Enabled = true;
            this.pnlLegalPrivacy.Size = new System.Drawing.Size(1160, 750);
            this.pnlLegalPrivacy.TabIndex = 0;
            // 
            // lblSectionTitle
            // 
            this.lblSectionTitle.AutoSize = false;
            this.lblSectionTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSectionTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSectionTitle.Location = new System.Drawing.Point(50, 45);
            this.lblSectionTitle.Name = "lblSectionTitle";
            this.lblSectionTitle.Size = new System.Drawing.Size(400, 32);
            this.lblSectionTitle.TabIndex = 0;
            this.lblSectionTitle.Text = "<b>Legal &amp; Privacy Documents</b>";
            // 
            // pnlPrivacyCard
            // 
            this.pnlPrivacyCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlPrivacyCard.BorderRadius = 8;
            this.pnlPrivacyCard.BorderThickness = 1;
            this.pnlPrivacyCard.Controls.Add(this.accentPrivacy);
            this.pnlPrivacyCard.Controls.Add(this.lblPrivacyTitle);
            this.pnlPrivacyCard.Controls.Add(this.lblPrivacyDesc);
            this.pnlPrivacyCard.Controls.Add(this.btnViewPrivacy);
            this.pnlPrivacyCard.Controls.Add(this.btnPrintPrivacy);
            this.pnlPrivacyCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.pnlPrivacyCard.Location = new System.Drawing.Point(50, 90);
            this.pnlPrivacyCard.Name = "pnlPrivacyCard";
            this.pnlPrivacyCard.Size = new System.Drawing.Size(1060, 110);
            this.pnlPrivacyCard.TabIndex = 1;
            // 
            // accentPrivacy
            // 
            this.accentPrivacy.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.accentPrivacy.Location = new System.Drawing.Point(0, 0);
            this.accentPrivacy.Name = "accentPrivacy";
            this.accentPrivacy.Size = new System.Drawing.Size(5, 110);
            this.accentPrivacy.TabIndex = 0;
            // 
            // lblPrivacyTitle
            // 
            this.lblPrivacyTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPrivacyTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPrivacyTitle.Location = new System.Drawing.Point(80, 25);
            this.lblPrivacyTitle.Name = "lblPrivacyTitle";
            this.lblPrivacyTitle.Size = new System.Drawing.Size(184, 22);
            this.lblPrivacyTitle.TabIndex = 1;
            this.lblPrivacyTitle.Text = "<b>Privacy Policy (RA 10173)</b>";
            // 
            // lblPrivacyDesc
            // 
            this.lblPrivacyDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblPrivacyDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrivacyDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblPrivacyDesc.Location = new System.Drawing.Point(80, 50);
            this.lblPrivacyDesc.Name = "lblPrivacyDesc";
            this.lblPrivacyDesc.Size = new System.Drawing.Size(650, 40);
            this.lblPrivacyDesc.TabIndex = 2;
            this.lblPrivacyDesc.Text = "View and print your system\'s privacy policy for Data Privacy Act compliance";
            // 
            // btnViewPrivacy
            // 
            this.btnViewPrivacy.BorderRadius = 6;
            this.btnViewPrivacy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewPrivacy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnViewPrivacy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnViewPrivacy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnViewPrivacy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnViewPrivacy.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewPrivacy.ForeColor = System.Drawing.Color.White;
            this.btnViewPrivacy.Location = new System.Drawing.Point(770, 35);
            this.btnViewPrivacy.Name = "btnViewPrivacy";
            this.btnViewPrivacy.Size = new System.Drawing.Size(130, 40);
            this.btnViewPrivacy.TabIndex = 0;
            this.btnViewPrivacy.Text = "View Policy";
            // 
            // btnPrintPrivacy
            // 
            this.btnPrintPrivacy.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.btnPrintPrivacy.BorderRadius = 6;
            this.btnPrintPrivacy.BorderThickness = 2;
            this.btnPrintPrivacy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintPrivacy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPrintPrivacy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPrintPrivacy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPrintPrivacy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPrintPrivacy.FillColor = System.Drawing.Color.White;
            this.btnPrintPrivacy.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrintPrivacy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.btnPrintPrivacy.Location = new System.Drawing.Point(915, 35);
            this.btnPrintPrivacy.Name = "btnPrintPrivacy";
            this.btnPrintPrivacy.Size = new System.Drawing.Size(130, 40);
            this.btnPrintPrivacy.TabIndex = 1;
            this.btnPrintPrivacy.Text = "Print";
            // 
            // pnlTermsCard
            // 
            this.pnlTermsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlTermsCard.BorderRadius = 8;
            this.pnlTermsCard.BorderThickness = 1;
            this.pnlTermsCard.Controls.Add(this.accentTerms);
            this.pnlTermsCard.Controls.Add(this.lblTermsTitle);
            this.pnlTermsCard.Controls.Add(this.lblTermsDesc);
            this.pnlTermsCard.Controls.Add(this.btnViewTerms);
            this.pnlTermsCard.Controls.Add(this.btnPrintTerms);
            this.pnlTermsCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.pnlTermsCard.Location = new System.Drawing.Point(50, 215);
            this.pnlTermsCard.Name = "pnlTermsCard";
            this.pnlTermsCard.Size = new System.Drawing.Size(1060, 110);
            this.pnlTermsCard.TabIndex = 2;
            // 
            // accentTerms
            // 
            this.accentTerms.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(213)))), ((int)(((byte)(115)))));
            this.accentTerms.Location = new System.Drawing.Point(0, 0);
            this.accentTerms.Name = "accentTerms";
            this.accentTerms.Size = new System.Drawing.Size(5, 110);
            this.accentTerms.TabIndex = 0;
            // 
            // lblTermsTitle
            // 
            this.lblTermsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTermsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTermsTitle.Location = new System.Drawing.Point(80, 25);
            this.lblTermsTitle.Name = "lblTermsTitle";
            this.lblTermsTitle.Size = new System.Drawing.Size(119, 22);
            this.lblTermsTitle.TabIndex = 1;
            this.lblTermsTitle.Text = "<b>Terms of Service</b>";
            // 
            // lblTermsDesc
            // 
            this.lblTermsDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblTermsDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTermsDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblTermsDesc.Location = new System.Drawing.Point(80, 50);
            this.lblTermsDesc.Name = "lblTermsDesc";
            this.lblTermsDesc.Size = new System.Drawing.Size(650, 40);
            this.lblTermsDesc.TabIndex = 2;
            this.lblTermsDesc.Text = "View and print system terms of service and usage agreement";
            // 
            // btnViewTerms
            // 
            this.btnViewTerms.BorderRadius = 6;
            this.btnViewTerms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewTerms.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnViewTerms.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnViewTerms.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnViewTerms.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnViewTerms.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(213)))), ((int)(((byte)(115)))));
            this.btnViewTerms.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewTerms.ForeColor = System.Drawing.Color.White;
            this.btnViewTerms.Location = new System.Drawing.Point(770, 35);
            this.btnViewTerms.Name = "btnViewTerms";
            this.btnViewTerms.Size = new System.Drawing.Size(130, 40);
            this.btnViewTerms.TabIndex = 2;
            this.btnViewTerms.Text = "View Terms";
            // 
            // btnPrintTerms
            // 
            this.btnPrintTerms.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(213)))), ((int)(((byte)(115)))));
            this.btnPrintTerms.BorderRadius = 6;
            this.btnPrintTerms.BorderThickness = 2;
            this.btnPrintTerms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintTerms.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPrintTerms.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPrintTerms.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPrintTerms.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPrintTerms.FillColor = System.Drawing.Color.White;
            this.btnPrintTerms.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrintTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(213)))), ((int)(((byte)(115)))));
            this.btnPrintTerms.Location = new System.Drawing.Point(915, 35);
            this.btnPrintTerms.Name = "btnPrintTerms";
            this.btnPrintTerms.Size = new System.Drawing.Size(130, 40);
            this.btnPrintTerms.TabIndex = 3;
            this.btnPrintTerms.Text = "Print";
            // 
            // pnlEmployeeNoticeCard
            // 
            this.pnlEmployeeNoticeCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlEmployeeNoticeCard.BorderRadius = 8;
            this.pnlEmployeeNoticeCard.BorderThickness = 1;
            this.pnlEmployeeNoticeCard.Controls.Add(this.accentEmployee);
            this.pnlEmployeeNoticeCard.Controls.Add(this.lblEmployeeTitle);
            this.pnlEmployeeNoticeCard.Controls.Add(this.lblEmployeeDesc);
            this.pnlEmployeeNoticeCard.Controls.Add(this.btnViewEmployeeNotice);
            this.pnlEmployeeNoticeCard.Controls.Add(this.btnPrintEmployeeNotice);
            this.pnlEmployeeNoticeCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.pnlEmployeeNoticeCard.Location = new System.Drawing.Point(50, 340);
            this.pnlEmployeeNoticeCard.Name = "pnlEmployeeNoticeCard";
            this.pnlEmployeeNoticeCard.Size = new System.Drawing.Size(1060, 110);
            this.pnlEmployeeNoticeCard.TabIndex = 3;
            // 
            // accentEmployee
            // 
            this.accentEmployee.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(159)))), ((int)(((byte)(67)))));
            this.accentEmployee.Location = new System.Drawing.Point(0, 0);
            this.accentEmployee.Name = "accentEmployee";
            this.accentEmployee.Size = new System.Drawing.Size(5, 110);
            this.accentEmployee.TabIndex = 0;
            // 
            // lblEmployeeTitle
            // 
            this.lblEmployeeTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblEmployeeTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEmployeeTitle.Location = new System.Drawing.Point(80, 25);
            this.lblEmployeeTitle.Name = "lblEmployeeTitle";
            this.lblEmployeeTitle.Size = new System.Drawing.Size(175, 22);
            this.lblEmployeeTitle.TabIndex = 1;
            this.lblEmployeeTitle.Text = "<b>Employee Privacy Notice</b>";
            // 
            // lblEmployeeDesc
            // 
            this.lblEmployeeDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblEmployeeDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmployeeDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblEmployeeDesc.Location = new System.Drawing.Point(80, 50);
            this.lblEmployeeDesc.Name = "lblEmployeeDesc";
            this.lblEmployeeDesc.Size = new System.Drawing.Size(650, 40);
            this.lblEmployeeDesc.TabIndex = 2;
            this.lblEmployeeDesc.Text = "Printable notice for posting in your workplace (Data Privacy Act requirement)";
            // 
            // btnViewEmployeeNotice
            // 
            this.btnViewEmployeeNotice.BorderRadius = 6;
            this.btnViewEmployeeNotice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewEmployeeNotice.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnViewEmployeeNotice.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnViewEmployeeNotice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnViewEmployeeNotice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnViewEmployeeNotice.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(159)))), ((int)(((byte)(67)))));
            this.btnViewEmployeeNotice.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewEmployeeNotice.ForeColor = System.Drawing.Color.White;
            this.btnViewEmployeeNotice.Location = new System.Drawing.Point(770, 35);
            this.btnViewEmployeeNotice.Name = "btnViewEmployeeNotice";
            this.btnViewEmployeeNotice.Size = new System.Drawing.Size(130, 40);
            this.btnViewEmployeeNotice.TabIndex = 4;
            this.btnViewEmployeeNotice.Text = "View Notice";
            // 
            // btnPrintEmployeeNotice
            // 
            this.btnPrintEmployeeNotice.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(159)))), ((int)(((byte)(67)))));
            this.btnPrintEmployeeNotice.BorderRadius = 6;
            this.btnPrintEmployeeNotice.BorderThickness = 2;
            this.btnPrintEmployeeNotice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintEmployeeNotice.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPrintEmployeeNotice.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPrintEmployeeNotice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPrintEmployeeNotice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPrintEmployeeNotice.FillColor = System.Drawing.Color.White;
            this.btnPrintEmployeeNotice.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.btnPrintEmployeeNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(159)))), ((int)(((byte)(67)))));
            this.btnPrintEmployeeNotice.Location = new System.Drawing.Point(915, 35);
            this.btnPrintEmployeeNotice.Name = "btnPrintEmployeeNotice";
            this.btnPrintEmployeeNotice.Size = new System.Drawing.Size(130, 40);
            this.btnPrintEmployeeNotice.TabIndex = 5;
            this.btnPrintEmployeeNotice.Text = "Print for Posting";
            // 
            // pnlConsentFormCard
            // 
            this.pnlConsentFormCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlConsentFormCard.BorderRadius = 8;
            this.pnlConsentFormCard.BorderThickness = 1;
            this.pnlConsentFormCard.Controls.Add(this.accentConsent);
            this.pnlConsentFormCard.Controls.Add(this.lblConsentTitle);
            this.pnlConsentFormCard.Controls.Add(this.lblConsentDesc);
            this.pnlConsentFormCard.Controls.Add(this.btnManageConsentForms);
            this.pnlConsentFormCard.Controls.Add(this.btnPrintConsentForm);
            this.pnlConsentFormCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.pnlConsentFormCard.Location = new System.Drawing.Point(50, 465);
            this.pnlConsentFormCard.Name = "pnlConsentFormCard";
            this.pnlConsentFormCard.Size = new System.Drawing.Size(1060, 110);
            this.pnlConsentFormCard.TabIndex = 4;
            // 
            // accentConsent
            // 
            this.accentConsent.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(126)))), ((int)(((byte)(87)))), ((int)(((byte)(194)))));
            this.accentConsent.Location = new System.Drawing.Point(0, 0);
            this.accentConsent.Name = "accentConsent";
            this.accentConsent.Size = new System.Drawing.Size(5, 110);
            this.accentConsent.TabIndex = 0;
            // 
            // lblConsentTitle
            // 
            this.lblConsentTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblConsentTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblConsentTitle.Location = new System.Drawing.Point(80, 25);
            this.lblConsentTitle.Name = "lblConsentTitle";
            this.lblConsentTitle.Size = new System.Drawing.Size(180, 22);
            this.lblConsentTitle.TabIndex = 1;
            this.lblConsentTitle.Text = "<b>Employee Consent Forms</b>";
            // 
            // lblConsentDesc
            // 
            this.lblConsentDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblConsentDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblConsentDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblConsentDesc.Location = new System.Drawing.Point(80, 50);
            this.lblConsentDesc.Name = "lblConsentDesc";
            this.lblConsentDesc.Size = new System.Drawing.Size(650, 40);
            this.lblConsentDesc.TabIndex = 2;
            this.lblConsentDesc.Text = "Manage consent forms for employee data collection and biometric usage";
            // 
            // btnManageConsentForms
            // 
            this.btnManageConsentForms.BorderRadius = 6;
            this.btnManageConsentForms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageConsentForms.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnManageConsentForms.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnManageConsentForms.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnManageConsentForms.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnManageConsentForms.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(126)))), ((int)(((byte)(87)))), ((int)(((byte)(194)))));
            this.btnManageConsentForms.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnManageConsentForms.ForeColor = System.Drawing.Color.White;
            this.btnManageConsentForms.Location = new System.Drawing.Point(770, 35);
            this.btnManageConsentForms.Name = "btnManageConsentForms";
            this.btnManageConsentForms.Size = new System.Drawing.Size(130, 40);
            this.btnManageConsentForms.TabIndex = 6;
            this.btnManageConsentForms.Text = "Manage Forms";
            // 
            // btnPrintConsentForm
            // 
            this.btnPrintConsentForm.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(126)))), ((int)(((byte)(87)))), ((int)(((byte)(194)))));
            this.btnPrintConsentForm.BorderRadius = 6;
            this.btnPrintConsentForm.BorderThickness = 2;
            this.btnPrintConsentForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintConsentForm.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPrintConsentForm.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPrintConsentForm.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPrintConsentForm.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPrintConsentForm.FillColor = System.Drawing.Color.White;
            this.btnPrintConsentForm.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrintConsentForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(126)))), ((int)(((byte)(87)))), ((int)(((byte)(194)))));
            this.btnPrintConsentForm.Location = new System.Drawing.Point(915, 35);
            this.btnPrintConsentForm.Name = "btnPrintConsentForm";
            this.btnPrintConsentForm.Size = new System.Drawing.Size(130, 40);
            this.btnPrintConsentForm.TabIndex = 7;
            this.btnPrintConsentForm.Text = "Print Template";
            // 
            // LegalCompliance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(0, 800);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.pnlLegalPrivacy);
            this.Name = "LegalCompliance";
            this.Size = new System.Drawing.Size(1183, 700);
            this.pnlLegalPrivacy.ResumeLayout(false);
            this.pnlPrivacyCard.ResumeLayout(false);
            this.pnlPrivacyCard.PerformLayout();
            this.pnlTermsCard.ResumeLayout(false);
            this.pnlTermsCard.PerformLayout();
            this.pnlEmployeeNoticeCard.ResumeLayout(false);
            this.pnlEmployeeNoticeCard.PerformLayout();
            this.pnlConsentFormCard.ResumeLayout(false);
            this.pnlConsentFormCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna2Panel pnlLegalPrivacy;
        private Guna2HtmlLabel lblSectionTitle;

        // Privacy Policy Card
        private Guna2Panel pnlPrivacyCard;
        private Guna2Button btnViewPrivacy;
        private Guna2Button btnPrintPrivacy;

        // Terms of Service Card
        private Guna2Panel pnlTermsCard;
        private Guna2Button btnViewTerms;
        private Guna2Button btnPrintTerms;

        // Employee Privacy Notice Card
        private Guna2Panel pnlEmployeeNoticeCard;
        private Guna2Button btnViewEmployeeNotice;
        private Guna2Button btnPrintEmployeeNotice;

        // Employee Consent Form Card
        private Guna2Panel pnlConsentFormCard;
        private Guna2Button btnManageConsentForms;
        private Guna2Button btnPrintConsentForm;
        private Guna2Panel accentPrivacy;
        private Guna2HtmlLabel lblPrivacyTitle;
        private Label lblPrivacyDesc;
        private Guna2Panel accentTerms;
        private Guna2HtmlLabel lblTermsTitle;
        private Label lblTermsDesc;
        private Guna2Panel accentEmployee;
        private Guna2HtmlLabel lblEmployeeTitle;
        private Label lblEmployeeDesc;
        private Guna2Panel accentConsent;
        private Guna2HtmlLabel lblConsentTitle;
        private Label lblConsentDesc;
    }
}