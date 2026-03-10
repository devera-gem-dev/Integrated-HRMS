//original design

//namespace Siticone_hrms
//{
//    partial class OTPVerificationForm
//    {
//        private System.ComponentModel.IContainer components = null;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//                components.Dispose();
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        private void InitializeComponent()
//        {
//            this.pnlBackground = new Guna.UI2.WinForms.Guna2GradientPanel();
//            this.pnlCard = new Guna.UI2.WinForms.Guna2Panel();
//            this.btnSkip = new Guna.UI2.WinForms.Guna2Button();
//            this.btnReset = new Guna.UI2.WinForms.Guna2Button();
//            this.btnSetup = new Guna.UI2.WinForms.Guna2Button();
//            this.btnSubmit = new Guna.UI2.WinForms.Guna2GradientButton();
//            this.txtOTP = new Guna.UI2.WinForms.Guna2TextBox();
//            this.lblSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.pnlBackground.SuspendLayout();
//            this.pnlCard.SuspendLayout();
//            this.SuspendLayout();
//            // 
//            // pnlBackground
//            // 
//            this.pnlBackground.Controls.Add(this.pnlCard);
//            this.pnlBackground.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.pnlBackground.FillColor = System.Drawing.Color.MidnightBlue;
//            this.pnlBackground.FillColor2 = System.Drawing.Color.Black;
//            this.pnlBackground.Location = new System.Drawing.Point(0, 0);
//            this.pnlBackground.Name = "pnlBackground";
//            this.pnlBackground.Size = new System.Drawing.Size(600, 500);
//            this.pnlBackground.TabIndex = 0;
//            // 
//            // pnlCard
//            // 
//            this.pnlCard.BackColor = System.Drawing.Color.Transparent;
//            this.pnlCard.BorderRadius = 15;
//            this.pnlCard.Controls.Add(this.btnSkip);
//            this.pnlCard.Controls.Add(this.btnReset);
//            this.pnlCard.Controls.Add(this.btnSetup);
//            this.pnlCard.Controls.Add(this.btnSubmit);
//            this.pnlCard.Controls.Add(this.txtOTP);
//            this.pnlCard.Controls.Add(this.lblSubtitle);
//            this.pnlCard.Controls.Add(this.lblTitle);
//            this.pnlCard.FillColor = System.Drawing.Color.Transparent;
//            this.pnlCard.Location = new System.Drawing.Point(72, 52);
//            this.pnlCard.Name = "pnlCard";
//            this.pnlCard.ShadowDecoration.BorderRadius = 15;
//            this.pnlCard.ShadowDecoration.Depth = 20;
//            this.pnlCard.ShadowDecoration.Enabled = true;
//            this.pnlCard.Size = new System.Drawing.Size(450, 399);
//            this.pnlCard.TabIndex = 0;
//            // 
//            // btnSkip
//            // 
//            this.btnSkip.BackColor = System.Drawing.Color.Gray;
//            this.btnSkip.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
//            this.btnSkip.BorderRadius = 8;
//            this.btnSkip.BorderThickness = 1;
//            this.btnSkip.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnSkip.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnSkip.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnSkip.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnSkip.FillColor = System.Drawing.Color.Transparent;
//            this.btnSkip.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.btnSkip.ForeColor = System.Drawing.Color.WhiteSmoke;
//            this.btnSkip.Location = new System.Drawing.Point(156, 350);
//            this.btnSkip.Name = "btnSkip";
//            this.btnSkip.Size = new System.Drawing.Size(133, 23);
//            this.btnSkip.TabIndex = 6;
//            this.btnSkip.Text = "Skip for Now";
//            this.btnSkip.Visible = false;
//            // 
//            // btnReset
//            // 
//            this.btnReset.AutoRoundedCorners = true;
//            this.btnReset.BorderRadius = 16;
//            this.btnReset.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnReset.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnReset.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnReset.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnReset.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
//            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.btnReset.ForeColor = System.Drawing.Color.White;
//            this.btnReset.Location = new System.Drawing.Point(86, 289);
//            this.btnReset.Name = "btnReset";
//            this.btnReset.Size = new System.Drawing.Size(281, 34);
//            this.btnReset.TabIndex = 5;
//            this.btnReset.Text = "Reset Authentication";
//            this.btnReset.Visible = false;
//            // 
//            // btnSetup
//            // 
//            this.btnSetup.AutoRoundedCorners = true;
//            this.btnSetup.BorderRadius = 16;
//            this.btnSetup.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnSetup.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnSetup.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnSetup.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnSetup.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
//            this.btnSetup.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
//            this.btnSetup.ForeColor = System.Drawing.Color.White;
//            this.btnSetup.Location = new System.Drawing.Point(86, 241);
//            this.btnSetup.Name = "btnSetup";
//            this.btnSetup.Size = new System.Drawing.Size(281, 34);
//            this.btnSetup.TabIndex = 4;
//            this.btnSetup.Text = "🔐 Setup Authenticator";
//            this.btnSetup.Visible = false;
//            // 
//            // btnSubmit
//            // 
//            this.btnSubmit.AutoRoundedCorners = true;
//            this.btnSubmit.BorderRadius = 16;
//            this.btnSubmit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
//            this.btnSubmit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
//            this.btnSubmit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnSubmit.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
//            this.btnSubmit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
//            this.btnSubmit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
//            this.btnSubmit.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
//            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
//            this.btnSubmit.ForeColor = System.Drawing.Color.White;
//            this.btnSubmit.Location = new System.Drawing.Point(86, 194);
//            this.btnSubmit.Name = "btnSubmit";
//            this.btnSubmit.Size = new System.Drawing.Size(281, 34);
//            this.btnSubmit.TabIndex = 3;
//            this.btnSubmit.Text = "Verify Code";
//            // 
//            // txtOTP
//            // 
//            this.txtOTP.BorderRadius = 8;
//            this.txtOTP.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtOTP.DefaultText = "";
//            this.txtOTP.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
//            this.txtOTP.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
//            this.txtOTP.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
//            this.txtOTP.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
//            this.txtOTP.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
//            this.txtOTP.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
//            this.txtOTP.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
//            this.txtOTP.Location = new System.Drawing.Point(55, 120);
//            this.txtOTP.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
//            this.txtOTP.MaxLength = 6;
//            this.txtOTP.Name = "txtOTP";
//            this.txtOTP.PlaceholderText = "000000";
//            this.txtOTP.SelectedText = "";
//            this.txtOTP.Size = new System.Drawing.Size(340, 50);
//            this.txtOTP.TabIndex = 2;
//            this.txtOTP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
//            // 
//            // lblSubtitle
//            // 
//            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
//            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
//            this.lblSubtitle.Location = new System.Drawing.Point(77, 85);
//            this.lblSubtitle.Name = "lblSubtitle";
//            this.lblSubtitle.Size = new System.Drawing.Size(299, 19);
//            this.lblSubtitle.TabIndex = 1;
//            this.lblSubtitle.Text = "Enter the 6-digit code from your authenticator app";
//            // 
//            // lblTitle
//            // 
//            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
//            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblTitle.ForeColor = System.Drawing.Color.Silver;
//            this.lblTitle.Location = new System.Drawing.Point(28, 30);
//            this.lblTitle.Name = "lblTitle";
//            this.lblTitle.Size = new System.Drawing.Size(392, 32);
//            this.lblTitle.TabIndex = 0;
//            this.lblTitle.Text = "TOTP (Time-Based One-Time Password)";
//            // 
//            // OTPVerificationForm
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(600, 500);
//            this.Controls.Add(this.pnlBackground);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
//            this.Name = "OTPVerificationForm";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
//            this.Text = "OTP Verification";
//            this.pnlBackground.ResumeLayout(false);
//            this.pnlCard.ResumeLayout(false);
//            this.pnlCard.PerformLayout();
//            this.ResumeLayout(false);

//        }

//        #endregion

//        private Guna.UI2.WinForms.Guna2GradientPanel pnlBackground;
//        private Guna.UI2.WinForms.Guna2Panel pnlCard;
//        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
//        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubtitle;
//        private Guna.UI2.WinForms.Guna2TextBox txtOTP;
//        private Guna.UI2.WinForms.Guna2GradientButton btnSubmit;
//        private Guna.UI2.WinForms.Guna2Button btnSetup;
//        private Guna.UI2.WinForms.Guna2Button btnReset;
//        private Guna.UI2.WinForms.Guna2Button btnSkip;
//    }
//}



// OTPVerificationForm.Designer.cs  —  Enterprise Theme  (Login-Matched v2)
// ─────────────────────────────────────────────────────────────────────────────
//
//  Form: 600 × 500  FormBorderStyle=None
//  BackColor: #040610  (EXACT same as AdminLoginForm pnlLeft)
//
//  pnlBackground  (Dock=Fill)
//    FillColor  : FromArgb(4,6,16)   → FillColor2: FromArgb(8,18,44)
//    GradientMode: ForwardDiagonal
//    Paint handler draws:
//      • radial glow top-left    rgba(24,116,204,0.22)
//      • grid lines 32px         rgba(85,174,250,0.035)
//      • corner blush bottom-right rgba(24,116,204,0.11)
//      • version badge bottom-right Consolas 7.5pt rgba(255,255,255,0.15)
//
//  pnlCard  (440 × 390, centred at runtime)
//    Transparent fill — Paint handler draws:
//      • glass card fill         rgba(255,255,255,0.035)
//      • card border             rgba(85,174,250,0.13)
//      • top accent stripe 3px   gradient blue
//      • shield icon circle      double ring + glow (mirrors logo-ring)
//      • hairline divider        rgba(85,174,250,0.25) centred gradient
//
//  Card content (all coords relative to pnlCard):
//    lblShieldIcon   (197,16)  46×46   emoji on transparent
//    lblEyebrow      (20,76)   400×16  "2FA SECURITY"  8pt bold  #1874cc
//    lblTitle        (20,94)   400×32  "Two-Factor Authentication"  18pt bold white
//    lblTotpBadge    (20,130)  80×22   "TOTP"  pill  blue
//    lblSubtitle     (20,160)  400×18  subtitle  dim
//    lblInputLabel   (20,192)  400×14  "VERIFICATION CODE"  7.5pt dim caps
//    txtOTP          (20,208)  400×56  Consolas 22pt bold white  dark fill
//    lblHint         (20,270)  400×14  hint  very dim  Space Mono
//    btnSubmit       (20,292)  400×46  "VERIFY & SIGN IN"  EXACT login gradient
//    btnSetup        (20,348)  194×36  "Setup Authenticator"  ghost blue
//    btnReset        (226,348) 194×36  "Reset 2FA"  ghost red
//    btnSkip         (120,348) 160×36  "Skip for Now"  ghost grey
//
//  All original control NAMES + EVENT hooks preserved.
// ─────────────────────────────────────────────────────────────────────────────

// OTPVerificationForm.Designer.cs  —  Enterprise Theme  (Login-Matched v2)
// ─────────────────────────────────────────────────────────────────────────────
//
//  Form: 600 × 500  FormBorderStyle=None
//  BackColor: #040610  (EXACT same as AdminLoginForm pnlLeft)
//
//  pnlBackground  (Dock=Fill)
//    FillColor  : FromArgb(4,6,16)   → FillColor2: FromArgb(8,18,44)
//    GradientMode: ForwardDiagonal
//    Paint handler draws:
//      • radial glow top-left    rgba(24,116,204,0.22)
//      • grid lines 32px         rgba(85,174,250,0.035)
//      • corner blush bottom-right rgba(24,116,204,0.11)
//      • version badge bottom-right Consolas 7.5pt rgba(255,255,255,0.15)
//
//  pnlCard  (440 × 390, centred at runtime)
//    Transparent fill — Paint handler draws:
//      • glass card fill         rgba(255,255,255,0.035)
//      • card border             rgba(85,174,250,0.13)
//      • top accent stripe 3px   gradient blue
//      • shield icon circle      double ring + glow (mirrors logo-ring)
//      • hairline divider        rgba(85,174,250,0.25) centred gradient
//
//  Card content (all coords relative to pnlCard):
//    lblShieldIcon   (197,16)  46×46   emoji on transparent
//    lblEyebrow      (20,76)   400×16  "2FA SECURITY"  8pt bold  #1874cc
//    lblTitle        (20,94)   400×32  "Two-Factor Authentication"  18pt bold white
//    lblTotpBadge    (20,130)  80×22   "TOTP"  pill  blue
//    lblSubtitle     (20,160)  400×18  subtitle  dim
//    lblInputLabel   (20,192)  400×14  "VERIFICATION CODE"  7.5pt dim caps
//    txtOTP          (20,208)  400×56  Consolas 22pt bold white  dark fill
//    lblHint         (20,270)  400×14  hint  very dim  Space Mono
//    btnSubmit       (20,292)  400×46  "VERIFY & SIGN IN"  EXACT login gradient
//    btnSetup        (20,348)  194×36  "Setup Authenticator"  ghost blue
//    btnReset        (226,348) 194×36  "Reset 2FA"  ghost red
//    btnSkip         (120,348) 160×36  "Skip for Now"  ghost grey
//
//  All original control NAMES + EVENT hooks preserved.
// ─────────────────────────────────────────────────────────────────────────────

// OTPVerificationForm.Designer.cs  —  Enterprise Theme  (Login-Matched v2)
// ─────────────────────────────────────────────────────────────────────────────
//
//  Form: 600 × 500  FormBorderStyle=None
//  BackColor: #040610  (EXACT same as AdminLoginForm pnlLeft)
//
//  pnlBackground  (Dock=Fill)
//    FillColor  : FromArgb(4,6,16)   → FillColor2: FromArgb(8,18,44)
//    GradientMode: ForwardDiagonal
//    Paint handler draws:
//      • radial glow top-left    rgba(24,116,204,0.22)
//      • grid lines 32px         rgba(85,174,250,0.035)
//      • corner blush bottom-right rgba(24,116,204,0.11)
//      • version badge bottom-right Consolas 7.5pt rgba(255,255,255,0.15)
//
//  pnlCard  (440 × 390, centred at runtime)
//    Transparent fill — Paint handler draws:
//      • glass card fill         rgba(255,255,255,0.035)
//      • card border             rgba(85,174,250,0.13)
//      • top accent stripe 3px   gradient blue
//      • shield icon circle      double ring + glow (mirrors logo-ring)
//      • hairline divider        rgba(85,174,250,0.25) centred gradient
//
//  Card content (all coords relative to pnlCard):
//    lblShieldIcon   (197,16)  46×46   emoji on transparent
//    lblEyebrow      (20,76)   400×16  "2FA SECURITY"  8pt bold  #1874cc
//    lblTitle        (20,94)   400×32  "Two-Factor Authentication"  18pt bold white
//    lblTotpBadge    (20,130)  80×22   "TOTP"  pill  blue
//    lblSubtitle     (20,160)  400×18  subtitle  dim
//    lblInputLabel   (20,192)  400×14  "VERIFICATION CODE"  7.5pt dim caps
//    txtOTP          (20,208)  400×56  Consolas 22pt bold white  dark fill
//    lblHint         (20,270)  400×14  hint  very dim  Space Mono
//    btnSubmit       (20,292)  400×46  "VERIFY & SIGN IN"  EXACT login gradient
//    btnSetup        (20,348)  194×36  "Setup Authenticator"  ghost blue
//    btnReset        (226,348) 194×36  "Reset 2FA"  ghost red
//    btnSkip         (120,348) 160×36  "Skip for Now"  ghost grey
//
//  All original control NAMES + EVENT hooks preserved.
// ─────────────────────────────────────────────────────────────────────────────

using System.Drawing;
using System.Windows.Forms;

namespace Siticone_hrms
{
    partial class OTPVerificationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlBackground = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.pnlCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblShieldIcon = new System.Windows.Forms.Label();
            this.lblEyebrow = new System.Windows.Forms.Label();
            this.lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTotpBadge = new System.Windows.Forms.Label();
            this.lblSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblInputLabel = new System.Windows.Forms.Label();
            this.txtOTP = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnSubmit = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnSetup = new Guna.UI2.WinForms.Guna2Button();
            this.btnReset = new Guna.UI2.WinForms.Guna2Button();
            this.btnSkip = new Guna.UI2.WinForms.Guna2Button();
            this.pnlBackground.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBackground
            // 
            this.pnlBackground.Controls.Add(this.pnlCard);
            this.pnlBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBackground.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(6)))), ((int)(((byte)(16)))));
            this.pnlBackground.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(44)))));
            this.pnlBackground.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.pnlBackground.Location = new System.Drawing.Point(0, 0);
            this.pnlBackground.Name = "pnlBackground";
            this.pnlBackground.Size = new System.Drawing.Size(600, 500);
            this.pnlBackground.TabIndex = 0;
            this.pnlBackground.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlBackground_Paint);
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlCard.BorderRadius = 16;
            this.pnlCard.Controls.Add(this.lblShieldIcon);
            this.pnlCard.Controls.Add(this.lblEyebrow);
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblTotpBadge);
            this.pnlCard.Controls.Add(this.lblSubtitle);
            this.pnlCard.Controls.Add(this.lblInputLabel);
            this.pnlCard.Controls.Add(this.txtOTP);
            this.pnlCard.Controls.Add(this.lblHint);
            this.pnlCard.Controls.Add(this.btnSubmit);
            this.pnlCard.Controls.Add(this.btnSetup);
            this.pnlCard.Controls.Add(this.btnReset);
            this.pnlCard.Controls.Add(this.btnSkip);
            this.pnlCard.FillColor = System.Drawing.Color.Transparent;
            this.pnlCard.Location = new System.Drawing.Point(80, 55);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.ShadowDecoration.BorderRadius = 16;
            this.pnlCard.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlCard.ShadowDecoration.Depth = 28;
            this.pnlCard.ShadowDecoration.Enabled = true;
            this.pnlCard.Size = new System.Drawing.Size(440, 390);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlCard_Paint);
            // 
            // lblShieldIcon
            // 
            this.lblShieldIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblShieldIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShieldIcon.ForeColor = System.Drawing.Color.White;
            this.lblShieldIcon.Location = new System.Drawing.Point(197, 16);
            this.lblShieldIcon.Name = "lblShieldIcon";
            this.lblShieldIcon.Size = new System.Drawing.Size(46, 46);
            this.lblShieldIcon.TabIndex = 0;
            this.lblShieldIcon.Text = "🔐";
            this.lblShieldIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEyebrow
            // 
            this.lblEyebrow.BackColor = System.Drawing.Color.Transparent;
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.lblEyebrow.Location = new System.Drawing.Point(20, 76);
            this.lblEyebrow.Name = "lblEyebrow";
            this.lblEyebrow.Size = new System.Drawing.Size(400, 16);
            this.lblEyebrow.TabIndex = 1;
            this.lblEyebrow.Text = "2FA SECURITY";
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 94);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(309, 34);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Two-Factor Authentication";
            // 
            // lblTotpBadge
            // 
            this.lblTotpBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(32)))), ((int)(((byte)(58)))));
            this.lblTotpBadge.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotpBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250)))));
            this.lblTotpBadge.Location = new System.Drawing.Point(348, 102);
            this.lblTotpBadge.Name = "lblTotpBadge";
            this.lblTotpBadge.Size = new System.Drawing.Size(56, 20);
            this.lblTotpBadge.TabIndex = 3;
            this.lblTotpBadge.Text = "TOTP";
            this.lblTotpBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(148)))), ((int)(((byte)(168)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 132);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(299, 19);
            this.lblSubtitle.TabIndex = 4;
            this.lblSubtitle.Text = "Enter the 6-digit code from your authenticator app";
            // 
            // lblInputLabel
            // 
            this.lblInputLabel.BackColor = System.Drawing.Color.Transparent;
            this.lblInputLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInputLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(100)))), ((int)(((byte)(120)))));
            this.lblInputLabel.Location = new System.Drawing.Point(20, 172);
            this.lblInputLabel.Name = "lblInputLabel";
            this.lblInputLabel.Size = new System.Drawing.Size(400, 14);
            this.lblInputLabel.TabIndex = 5;
            this.lblInputLabel.Text = "VERIFICATION CODE";
            // 
            // txtOTP
            // 
            this.txtOTP.BorderRadius = 10;
            this.txtOTP.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtOTP.DefaultText = "";
            this.txtOTP.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(18)))), ((int)(((byte)(38)))));
            this.txtOTP.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.txtOTP.Font = new System.Drawing.Font("Consolas", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOTP.ForeColor = System.Drawing.Color.White;
            this.txtOTP.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(140)))), ((int)(((byte)(210)))));
            this.txtOTP.Location = new System.Drawing.Point(20, 188);
            this.txtOTP.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtOTP.MaxLength = 6;
            this.txtOTP.Name = "txtOTP";
            this.txtOTP.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(100)))), ((int)(((byte)(130)))));
            this.txtOTP.PlaceholderText = "• • • • • •";
            this.txtOTP.SelectedText = "";
            this.txtOTP.Size = new System.Drawing.Size(400, 56);
            this.txtOTP.TabIndex = 0;
            this.txtOTP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblHint
            // 
            this.lblHint.BackColor = System.Drawing.Color.Transparent;
            this.lblHint.Font = new System.Drawing.Font("Consolas", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.lblHint.Location = new System.Drawing.Point(20, 250);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(400, 14);
            this.lblHint.TabIndex = 6;
            this.lblHint.Text = "CODE REFRESHES EVERY 30 SECONDS  ·  RFC 6238";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSubmit
            // 
            this.btnSubmit.BorderRadius = 10;
            this.btnSubmit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(50)))), ((int)(((byte)(90)))));
            this.btnSubmit.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(50)))), ((int)(((byte)(90)))));
            this.btnSubmit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(120)))), ((int)(((byte)(150)))));
            this.btnSubmit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(79)))), ((int)(((byte)(168)))));
            this.btnSubmit.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(143)))), ((int)(((byte)(224)))));
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.btnSubmit.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(60)))), ((int)(((byte)(140)))));
            this.btnSubmit.HoverState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.btnSubmit.Location = new System.Drawing.Point(20, 272);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(45)))), ((int)(((byte)(110)))));
            this.btnSubmit.Size = new System.Drawing.Size(400, 46);
            this.btnSubmit.TabIndex = 1;
            this.btnSubmit.Text = "Verify & Sign In";
            // 
            // btnSetup
            // 
            this.btnSetup.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250)))));
            this.btnSetup.BorderRadius = 8;
            this.btnSetup.BorderThickness = 1;
            this.btnSetup.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(28)))), ((int)(((byte)(48)))));
            this.btnSetup.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(100)))), ((int)(((byte)(130)))));
            this.btnSetup.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250)))));
            this.btnSetup.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250)))));
            this.btnSetup.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250)))));
            this.btnSetup.Location = new System.Drawing.Point(20, 328);
            this.btnSetup.Name = "btnSetup";
            this.btnSetup.Size = new System.Drawing.Size(194, 36);
            this.btnSetup.TabIndex = 2;
            this.btnSetup.Text = "Setup Authenticator";
            this.btnSetup.Visible = false;
            // 
            // btnReset
            // 
            this.btnReset.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnReset.BorderRadius = 8;
            this.btnReset.BorderThickness = 1;
            this.btnReset.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnReset.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnReset.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnReset.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnReset.Location = new System.Drawing.Point(226, 328);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(194, 36);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Reset 2FA";
            this.btnReset.Visible = false;
            // 
            // btnSkip
            // 
            this.btnSkip.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSkip.BorderRadius = 8;
            this.btnSkip.BorderThickness = 1;
            this.btnSkip.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(22)))), ((int)(((byte)(32)))));
            this.btnSkip.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.btnSkip.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSkip.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSkip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.btnSkip.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSkip.Location = new System.Drawing.Point(227, 328);
            this.btnSkip.Name = "btnSkip";
            this.btnSkip.Size = new System.Drawing.Size(160, 36);
            this.btnSkip.TabIndex = 4;
            this.btnSkip.Text = "Skip for Now";
            this.btnSkip.Visible = false;
            // 
            // OTPVerificationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(6)))), ((int)(((byte)(16)))));
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Controls.Add(this.pnlBackground);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "OTPVerificationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OTP Verification";
            this.pnlBackground.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel pnlBackground;
        private Guna.UI2.WinForms.Guna2Panel pnlCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubtitle;
        private Guna.UI2.WinForms.Guna2TextBox txtOTP;
        private Guna.UI2.WinForms.Guna2GradientButton btnSubmit;
        private Guna.UI2.WinForms.Guna2Button btnSetup;
        private Guna.UI2.WinForms.Guna2Button btnReset;
        private Guna.UI2.WinForms.Guna2Button btnSkip;
        private System.Windows.Forms.Label lblShieldIcon;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTotpBadge;
        private System.Windows.Forms.Label lblInputLabel;
        private System.Windows.Forms.Label lblHint;
    }
}

