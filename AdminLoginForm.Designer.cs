//original

//using System;
//using System.Drawing;
//using System.Windows.Forms;
//using Guna.UI2.WinForms;
//using Guna.UI2.WinForms.Enums;

//namespace Siticone_hrms
//{
//    partial class AdminLoginForm
//    {
//        private System.ComponentModel.IContainer components = null;

//        private Guna2GradientPanel pnlLeft;
//        private Guna2GradientPanel pnlRight;
//        private PictureBox picLogo;
//        private Label lblWelcome;
//        private Guna2TextBox txtUsername;
//        private Guna2TextBox txtPassword;
//        private Guna2GradientButton btnLogin;
//        private Label lblForgot;
//        private Guna2ShadowForm shadowForm;
//        private System.Windows.Forms.Button btnClose;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//                components.Dispose();
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        private void InitializeComponent()
//        {
//            this.components = new System.ComponentModel.Container();
//            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminLoginForm));
//            this.shadowForm = new Guna.UI2.WinForms.Guna2ShadowForm(this.components);
//            this.picLogo = new System.Windows.Forms.PictureBox();
//            this.lblWelcome = new System.Windows.Forms.Label();
//            this.pnlLeft = new Guna.UI2.WinForms.Guna2GradientPanel();
//            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
//            this.pnlRight = new Guna.UI2.WinForms.Guna2GradientPanel();
//            this.siticoneLabel2 = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.siticoneLabel1 = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.lblPrivacyPolicy = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
//            this.lblTermsofService = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
//            this.btnClose = new System.Windows.Forms.Button();
//            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
//            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
//            this.btnLogin = new Guna.UI2.WinForms.Guna2GradientButton();
//            this.lblForgot = new System.Windows.Forms.Label();
//            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
//            this.pnlLeft.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
//            this.pnlRight.SuspendLayout();
//            this.SuspendLayout();
//            // 
//            // shadowForm
//            // 
//            this.shadowForm.BorderRadius = 25;
//            this.shadowForm.ShadowColor = System.Drawing.Color.Gray;
//            this.shadowForm.TargetForm = this;
//            // 
//            // picLogo
//            // 
//            this.picLogo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picLogo.BackgroundImage")));
//            this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
//            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
//            this.picLogo.Location = new System.Drawing.Point(95, 60);
//            this.picLogo.Name = "picLogo";
//            this.picLogo.Size = new System.Drawing.Size(160, 160);
//            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
//            this.picLogo.TabIndex = 0;
//            this.picLogo.TabStop = false;
//            // 
//            // lblWelcome
//            // 
//            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
//            this.lblWelcome.ForeColor = System.Drawing.Color.White;
//            this.lblWelcome.Location = new System.Drawing.Point(0, 250);
//            this.lblWelcome.Name = "lblWelcome";
//            this.lblWelcome.Size = new System.Drawing.Size(350, 23);
//            this.lblWelcome.TabIndex = 0;
//            this.lblWelcome.Text = "Welcome Back!";
//            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // pnlLeft
//            // 
//            this.pnlLeft.BackColor = System.Drawing.Color.Transparent;
//            this.pnlLeft.BorderRadius = 15;
//            this.pnlLeft.Controls.Add(this.guna2HtmlLabel2);
//            this.pnlLeft.Controls.Add(this.guna2HtmlLabel1);
//            this.pnlLeft.Controls.Add(this.guna2PictureBox1);
//            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
//            this.pnlLeft.FillColor = System.Drawing.Color.Black;
//            this.pnlLeft.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(7)))), ((int)(((byte)(28)))));
//            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
//            this.pnlLeft.Name = "pnlLeft";
//            this.pnlLeft.Size = new System.Drawing.Size(350, 550);
//            this.pnlLeft.TabIndex = 1;
//            // 
//            // guna2HtmlLabel2
//            // 
//            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
//            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.guna2HtmlLabel2.ForeColor = System.Drawing.Color.White;
//            this.guna2HtmlLabel2.Location = new System.Drawing.Point(84, 247);
//            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
//            this.guna2HtmlLabel2.Size = new System.Drawing.Size(170, 15);
//            this.guna2HtmlLabel2.TabIndex = 2;
//            this.guna2HtmlLabel2.Text = "\"Building Your Dreams Into Reality\"";
//            // 
//            // guna2HtmlLabel1
//            // 
//            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
//            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.White;
//            this.guna2HtmlLabel1.Location = new System.Drawing.Point(24, 219);
//            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
//            this.guna2HtmlLabel1.Size = new System.Drawing.Size(303, 22);
//            this.guna2HtmlLabel1.TabIndex = 1;
//            this.guna2HtmlLabel1.Text = "Jeff And Jess\r\n\r\nHardware & Const. Supplies";
//            this.guna2HtmlLabel1.Click += new System.EventHandler(this.guna2HtmlLabel1_Click);
//            // 
//            // guna2PictureBox1
//            // 
//            this.guna2PictureBox1.Image = global::Siticone_hrms.Properties.Resources.LOGO__JNJ__;
//            this.guna2PictureBox1.ImageRotate = 0F;
//            this.guna2PictureBox1.Location = new System.Drawing.Point(58, 62);
//            this.guna2PictureBox1.Name = "guna2PictureBox1";
//            this.guna2PictureBox1.Size = new System.Drawing.Size(211, 143);
//            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
//            this.guna2PictureBox1.TabIndex = 0;
//            this.guna2PictureBox1.TabStop = false;
//            // 
//            // pnlRight
//            // 
//            this.pnlRight.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlRight.BackgroundImage")));
//            this.pnlRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
//            this.pnlRight.Controls.Add(this.siticoneLabel2);
//            this.pnlRight.Controls.Add(this.siticoneLabel1);
//            this.pnlRight.Controls.Add(this.lblPrivacyPolicy);
//            this.pnlRight.Controls.Add(this.lblTermsofService);
//            this.pnlRight.Controls.Add(this.btnClose);
//            this.pnlRight.Controls.Add(this.txtUsername);
//            this.pnlRight.Controls.Add(this.txtPassword);
//            this.pnlRight.Controls.Add(this.btnLogin);
//            this.pnlRight.Controls.Add(this.lblForgot);
//            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.pnlRight.FillColor = System.Drawing.Color.DarkGray;
//            this.pnlRight.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
//            this.pnlRight.Location = new System.Drawing.Point(350, 0);
//            this.pnlRight.Name = "pnlRight";
//            this.pnlRight.Padding = new System.Windows.Forms.Padding(40);
//            this.pnlRight.Size = new System.Drawing.Size(600, 550);
//            this.pnlRight.TabIndex = 0;
//            // 
//            // siticoneLabel2
//            // 
//            this.siticoneLabel2.BackColor = System.Drawing.Color.Transparent;
//            this.siticoneLabel2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.siticoneLabel2.ForeColor = System.Drawing.Color.Navy;
//            this.siticoneLabel2.Location = new System.Drawing.Point(117, 511);
//            this.siticoneLabel2.Name = "siticoneLabel2";
//            this.siticoneLabel2.Size = new System.Drawing.Size(371, 23);
//            this.siticoneLabel2.TabIndex = 104;
//            this.siticoneLabel2.Text = "© 2026 Jeff And Jess Hardware And Construction Supplies";
//            // 
//            // siticoneLabel1
//            // 
//            this.siticoneLabel1.BackColor = System.Drawing.Color.Transparent;
//            this.siticoneLabel1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.siticoneLabel1.ForeColor = System.Drawing.Color.Navy;
//            this.siticoneLabel1.Location = new System.Drawing.Point(284, 487);
//            this.siticoneLabel1.Name = "siticoneLabel1";
//            this.siticoneLabel1.Size = new System.Drawing.Size(10, 23);
//            this.siticoneLabel1.TabIndex = 102;
//            this.siticoneLabel1.Text = "|";
//            // 
//            // lblPrivacyPolicy
//            // 
//            this.lblPrivacyPolicy.BackColor = System.Drawing.Color.Transparent;
//            this.lblPrivacyPolicy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblPrivacyPolicy.ForeColor = System.Drawing.Color.Blue;
//            this.lblPrivacyPolicy.Location = new System.Drawing.Point(197, 487);
//            this.lblPrivacyPolicy.Name = "lblPrivacyPolicy";
//            this.lblPrivacyPolicy.Size = new System.Drawing.Size(90, 23);
//            this.lblPrivacyPolicy.TabIndex = 101;
//            this.lblPrivacyPolicy.TabStop = true;
//            this.lblPrivacyPolicy.Text = "Privacy Policy";
//            this.lblPrivacyPolicy.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblPrivacyPolicy_LinkClicked);
//            // 
//            // lblTermsofService
//            // 
//            this.lblTermsofService.BackColor = System.Drawing.Color.Transparent;
//            this.lblTermsofService.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblTermsofService.LinkColor = System.Drawing.Color.Navy;
//            this.lblTermsofService.Location = new System.Drawing.Point(293, 487);
//            this.lblTermsofService.Name = "lblTermsofService";
//            this.lblTermsofService.Size = new System.Drawing.Size(110, 23);
//            this.lblTermsofService.TabIndex = 100;
//            this.lblTermsofService.TabStop = true;
//            this.lblTermsofService.Text = "Terms Of Service";
//            this.lblTermsofService.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblTermsofService_LinkClicked);
//            // 
//            // btnClose
//            // 
//            this.btnClose.BackColor = System.Drawing.Color.Transparent;
//            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnClose.FlatAppearance.BorderSize = 0;
//            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
//            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
//            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
//            this.btnClose.ForeColor = System.Drawing.Color.Red;
//            this.btnClose.Location = new System.Drawing.Point(571, 3);
//            this.btnClose.Name = "btnClose";
//            this.btnClose.Size = new System.Drawing.Size(25, 28);
//            this.btnClose.TabIndex = 99;
//            this.btnClose.Text = "✕";
//            this.btnClose.UseVisualStyleBackColor = false;
//            // 
//            // txtUsername
//            // 
//            this.txtUsername.Animated = true;
//            this.txtUsername.BackColor = System.Drawing.Color.Transparent;
//            this.txtUsername.BorderRadius = 12;
//            this.txtUsername.BorderThickness = 0;
//            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtUsername.DefaultText = "";
//            this.txtUsername.FillColor = System.Drawing.Color.DimGray;
//            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.Crimson;
//            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.txtUsername.ForeColor = System.Drawing.Color.Black;
//            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(20)))), ((int)(((byte)(60)))));
//            this.txtUsername.Location = new System.Drawing.Point(117, 232);
//            this.txtUsername.Name = "txtUsername";
//            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.Black;
//            this.txtUsername.PlaceholderText = "Username";
//            this.txtUsername.SelectedText = "";
//            this.txtUsername.Size = new System.Drawing.Size(376, 42);
//            this.txtUsername.TabIndex = 0;
//            // 
//            // txtPassword
//            // 
//            this.txtPassword.Animated = true;
//            this.txtPassword.BackColor = System.Drawing.Color.Transparent;
//            this.txtPassword.BorderRadius = 12;
//            this.txtPassword.BorderThickness = 0;
//            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtPassword.DefaultText = "";
//            this.txtPassword.FillColor = System.Drawing.Color.DimGray;
//            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.Crimson;
//            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.txtPassword.ForeColor = System.Drawing.Color.Black;
//            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(20)))), ((int)(((byte)(60)))));
//            this.txtPassword.Location = new System.Drawing.Point(117, 285);
//            this.txtPassword.Name = "txtPassword";
//            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.Black;
//            this.txtPassword.PlaceholderText = "Password";
//            this.txtPassword.SelectedText = "";
//            this.txtPassword.Size = new System.Drawing.Size(376, 42);
//            this.txtPassword.TabIndex = 1;
//            this.txtPassword.UseSystemPasswordChar = true;
//            // 
//            // btnLogin
//            // 
//            this.btnLogin.Animated = true;
//            this.btnLogin.BackColor = System.Drawing.Color.Transparent;
//            this.btnLogin.BorderRadius = 15;
//            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
//            this.btnLogin.ForeColor = System.Drawing.Color.MidnightBlue;
//            this.btnLogin.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
//            this.btnLogin.Location = new System.Drawing.Point(135, 347);
//            this.btnLogin.Name = "btnLogin";
//            this.btnLogin.PressedColor = System.Drawing.Color.Purple;
//            this.btnLogin.Size = new System.Drawing.Size(328, 39);
//            this.btnLogin.TabIndex = 2;
//            this.btnLogin.Text = "Login";
//            this.btnLogin.UseWaitCursor = true;
//            // 
//            // lblForgot
//            // 
//            this.lblForgot.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lblForgot.ForeColor = System.Drawing.Color.Black;
//            this.lblForgot.Location = new System.Drawing.Point(235, 438);
//            this.lblForgot.Name = "lblForgot";
//            this.lblForgot.Size = new System.Drawing.Size(130, 24);
//            this.lblForgot.TabIndex = 3;
//            this.lblForgot.Text = "Forgot Password?";
//            this.lblForgot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // AdminLoginForm
//            // 
//            this.BackColor = System.Drawing.Color.White;
//            this.ClientSize = new System.Drawing.Size(950, 550);
//            this.Controls.Add(this.pnlRight);
//            this.Controls.Add(this.pnlLeft);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
//            this.Name = "AdminLoginForm";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
//            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
//            this.pnlLeft.ResumeLayout(false);
//            this.pnlLeft.PerformLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
//            this.pnlRight.ResumeLayout(false);
//            this.ResumeLayout(false);

//        }

//        #endregion

//        private Guna2PictureBox guna2PictureBox1;
//        private Guna2HtmlLabel guna2HtmlLabel1;
//        private Guna2HtmlLabel guna2HtmlLabel2;
//        private SiticoneNetFrameworkUI.SiticoneLabel siticoneLabel1;
//        private SiticoneNetFrameworkUI.SiticoneLinkedLabel lblPrivacyPolicy;
//        private SiticoneNetFrameworkUI.SiticoneLinkedLabel lblTermsofService;
//        private SiticoneNetFrameworkUI.SiticoneLabel siticoneLabel2;
//    }
//}


// AdminLoginForm.Designer.cs
// ── Enterprise Integration — Pixel-Perfect ───────────────────────────────────
//
// Form:  950 × 550   FormBorderStyle=None
//
// pnlLeft  (350×550, Dock=Left)
//   Deep black → navy gradient  (#040610 → #08122C)
//   Blue radial glow + grid drawn in PnlLeft_Paint
//   guna2PictureBox1  — ORIGINAL company logo  (160×120, centred, Y=68)
//   guna2HtmlLabel1   — brand name              Y=200
//   guna2HtmlLabel2   — tagline italic           Y=260
//   (version badge drawn in paint handler)
//
// pnlRight (600×550, Dock=Fill)
//   Light #F7F8FC → #F2F4FA
//   btnClose          top-right   (563,12)  28×28
//   lblAdminPortal    "ADMIN PORTAL"          (52,44)  →  blue small caps
//   lblWelcomeTitle   "Welcome Back"          (52,64)  →  dark 28pt bold
//   lblSubtitle       "Sign in to access…"    (52,106) →  grey 13pt
//   lblSecureChip     "● SECURE LOGIN"        (52,140) →  blue pill
//   lbl2FAChip        "2FA ENABLED"           (172,140)→  grey pill
//   lblEmailCap       "EMAIL ADDRESS"         (52,178) →  caption
//   txtUsername                               (52,198) →  H=46
//   lblPasswordCap    "PASSWORD"              (52,256) →  caption
//   txtPassword                               (52,276) →  H=46
//   btnLogin          "Sign In to System"     (52,338) →  H=48 blue gradient
//   lblForgot         "Forgot Password?"      (52,398) →  blue link
//   siticoneLabel2    copyright               (52,514)
//   siticoneLabel1    "|" separator           (280,492)
//   lblPrivacyPolicy                          (176,492)
//   lblTermsofService                         (295,492)
//
// All original control NAMES and EVENT hooks preserved.
// No logic in AdminLoginForm.cs touched.
// BackColor=Transparent removed from all Siticone controls.
// ─────────────────────────────────────────────────────────────────────────────

// AdminLoginForm.Designer.cs  — Enterprise v4  (Wireframe-Accurate Fix)
// ─────────────────────────────────────────────────────────────────────────────
//
//  Form: 950 × 550  FormBorderStyle=None
//
//  LEFT PANEL — 350×550
//    guna2PictureBox1  logo    Y=148  160×150  centred X=95
//    lblBrandName      "Jeff & Jess"              Y=318  bold 13pt white
//    lblBrandSub       "HARDWARE & CONST. SUPPLIES" Y=348  8pt 30% white
//    guna2HtmlLabel2   tagline italic             Y=392  8.5pt 20% white
//    (glow, grid, outer ring, hairline divider, version badge → PnlLeft_Paint)
//
//  RIGHT PANEL — 600×550   padding X=52  contentW=496
//    btnClose        (563,15)  28×28
//    lblAdminPortal  (52, 52)  "ADMIN PORTAL"          8pt bold blue
//    lblWelcomeTitle (50, 72)  "Welcome Back"          22pt 800 dark
//    lblSubtitle     (52,116)  subtitle                9.5pt grey
//    lblSecureChip   (52,148)  "● SECURE LOGIN"        blue pill H=26
//    lbl2FAChip      (170,148) "2FA ENABLED"           grey pill H=26
//    lblEmailCap     (52,184)  "EMAIL ADDRESS"         7.5pt bold grey
//    txtUsername     (52,202)  H=46  white fill  blue focus
//    lblPasswordCap  (52,260)  "PASSWORD"              7.5pt bold grey
//    txtPassword     (52,278)  H=46  white fill  blue focus
//    btnLogin        (52,338)  "Sign In to System"  H=48  blue gradient
//    lblForgot       (52,398)  "Forgot Password?"   H=28  blue centred
//    lblPrivacyPolicy (173,492) lbl blue link
//    siticoneLabel1   (275,492) "|"
//    lblTermsofService(290,492) blue link
//    siticoneLabel2   (52,514)  copyright centred
//
//  All original control NAMES + EVENT hooks preserved.
//  No BackColor=Transparent on Siticone controls.
// ─────────────────────────────────────────────────────────────────────────────

// AdminLoginForm.Designer.cs  — Enterprise v5  (Circle-Clipped Logo Fix)
// ─────────────────────────────────────────────────────────────────────────────
//
//  KEY CHANGES from v4:
//    • guna2PictureBox1 is now Visible=false — the logo image is drawn
//      circle-clipped directly in PnlLeft_Paint via Graphics.DrawImage
//    • lblBrandName, lblBrandSub, guna2HtmlLabel2 removed from pnlLeft.Controls
//      and also drawn in PnlLeft_Paint so they are perfectly centred under the ring
//    • All right-panel controls unchanged
//
//  Left panel content drawn in PnlLeft_Paint (AdminLoginForm.cs):
//    Y=100  outer glow ring  Ø180  cx=175
//    Y=100  logo image clipped to Ø160 circle inside ring
//    Y=290  "Jeff & Jess"          bold white 13pt
//    Y=316  "HARDWARE & CONST. SUPPLIES"  dim caps 7.5pt
//    Y=346  hairline gradient divider
//    Y=358  tagline italic 8.5pt 20% white
//    Y=524  version badge
//
// ─────────────────────────────────────────────────────────────────────────────

//using System;
//using System.Drawing;
//using System.Windows.Forms;
//using Guna.UI2.WinForms;

//namespace Siticone_hrms
//{
//    partial class AdminLoginForm
//    {
//        private System.ComponentModel.IContainer components = null;

//        private Guna2GradientPanel pnlLeft;
//        private Guna2GradientPanel pnlRight;
//        private PictureBox picLogo;
//        private Label lblWelcome;
//        private Guna2TextBox txtUsername;
//        private Guna2TextBox txtPassword;
//        private Guna2GradientButton btnLogin;
//        private Label lblForgot;
//        private Guna2ShadowForm shadowForm;
//        private System.Windows.Forms.Button btnClose;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//                components.Dispose();
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        private void InitializeComponent()
//        {
//            this.components = new System.ComponentModel.Container();
//            System.ComponentModel.ComponentResourceManager resources =
//                new System.ComponentModel.ComponentResourceManager(typeof(AdminLoginForm));

//            this.shadowForm = new Guna.UI2.WinForms.Guna2ShadowForm(this.components);
//            this.picLogo = new System.Windows.Forms.PictureBox();
//            this.lblWelcome = new System.Windows.Forms.Label();
//            this.pnlLeft = new Guna.UI2.WinForms.Guna2GradientPanel();
//            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
//            this.pnlRight = new Guna.UI2.WinForms.Guna2GradientPanel();
//            this.siticoneLabel2 = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.siticoneLabel1 = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.lblPrivacyPolicy = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
//            this.lblTermsofService = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
//            this.btnClose = new System.Windows.Forms.Button();
//            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
//            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
//            this.btnLogin = new Guna.UI2.WinForms.Guna2GradientButton();
//            this.lblForgot = new System.Windows.Forms.Label();

//            // right-panel new labels
//            this.lblAdminPortal = new System.Windows.Forms.Label();
//            this.lblWelcomeTitle = new System.Windows.Forms.Label();
//            this.lblSubtitle = new System.Windows.Forms.Label();
//            this.lblSecureChip = new System.Windows.Forms.Label();
//            this.lbl2FAChip = new System.Windows.Forms.Label();
//            this.lblEmailCap = new System.Windows.Forms.Label();
//            this.lblPasswordCap = new System.Windows.Forms.Label();

//            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
//            this.pnlLeft.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
//            this.pnlRight.SuspendLayout();
//            this.SuspendLayout();

//            // ── shadowForm ────────────────────────────────────────────────────
//            this.shadowForm.BorderRadius = 20;
//            this.shadowForm.ShadowColor = System.Drawing.Color.FromArgb(80, 0, 0, 0);
//            this.shadowForm.TargetForm = this;

//            // ── picLogo — hidden, resource-manager compat ────────────────────
//            this.picLogo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picLogo.BackgroundImage")));
//            this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
//            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
//            this.picLogo.Location = new System.Drawing.Point(0, 0);
//            this.picLogo.Name = "picLogo";
//            this.picLogo.Size = new System.Drawing.Size(1, 1);
//            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
//            this.picLogo.TabIndex = 0;
//            this.picLogo.TabStop = false;
//            this.picLogo.Visible = false;

//            // ── lblWelcome — hidden legacy ────────────────────────────────────
//            this.lblWelcome.Name = "lblWelcome";
//            this.lblWelcome.Text = "Welcome Back!";
//            this.lblWelcome.Visible = false;
//            this.lblWelcome.Size = new System.Drawing.Size(1, 1);
//            this.lblWelcome.Location = new System.Drawing.Point(0, 0);

//            // ── pnlLeft — all visual content drawn in PnlLeft_Paint ──────────
//            //    NO child controls except hidden legacy ones
//            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(4, 6, 16);
//            this.pnlLeft.BorderRadius = 0;
//            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
//            this.pnlLeft.FillColor = System.Drawing.Color.FromArgb(4, 6, 16);
//            this.pnlLeft.FillColor2 = System.Drawing.Color.FromArgb(8, 18, 44);
//            this.pnlLeft.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
//            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
//            this.pnlLeft.Name = "pnlLeft";
//            this.pnlLeft.Size = new System.Drawing.Size(350, 550);
//            this.pnlLeft.TabIndex = 1;
//            this.pnlLeft.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlLeft_Paint);

//            // ── guna2PictureBox1 — hidden; image accessed via .Image in Paint ─
//            this.guna2PictureBox1.Image = global::Siticone_hrms.Properties.Resources.LOGO__JNJ__;
//            this.guna2PictureBox1.ImageRotate = 0F;
//            this.guna2PictureBox1.Location = new System.Drawing.Point(0, 0);
//            this.guna2PictureBox1.Name = "guna2PictureBox1";
//            this.guna2PictureBox1.Size = new System.Drawing.Size(1, 1);
//            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
//            this.guna2PictureBox1.TabIndex = 0;
//            this.guna2PictureBox1.TabStop = false;
//            this.guna2PictureBox1.Visible = false;

//            // ── guna2HtmlLabel1 — hidden legacy, event stub wired ────────────
//            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.FromArgb(4, 6, 16);
//            this.guna2HtmlLabel1.Location = new System.Drawing.Point(0, 0);
//            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
//            this.guna2HtmlLabel1.Size = new System.Drawing.Size(1, 1);
//            this.guna2HtmlLabel1.Visible = false;
//            this.guna2HtmlLabel1.Click += new System.EventHandler(this.guna2HtmlLabel1_Click);

//            // ── guna2HtmlLabel2 — hidden legacy ──────────────────────────────
//            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.FromArgb(4, 6, 16);
//            this.guna2HtmlLabel2.Location = new System.Drawing.Point(0, 0);
//            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
//            this.guna2HtmlLabel2.Size = new System.Drawing.Size(1, 1);
//            this.guna2HtmlLabel2.Visible = false;

//            // ════════════════════════════════════════════════════════════════
//            //  pnlRight  —  #F7F8FC  Dock=Fill  600×550
//            // ════════════════════════════════════════════════════════════════
//            this.pnlRight.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlRight.BackgroundImage")));
//            this.pnlRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
//            this.pnlRight.Controls.Add(this.btnClose);
//            this.pnlRight.Controls.Add(this.lblAdminPortal);
//            this.pnlRight.Controls.Add(this.lblWelcomeTitle);
//            this.pnlRight.Controls.Add(this.lblSubtitle);
//            this.pnlRight.Controls.Add(this.lblSecureChip);
//            this.pnlRight.Controls.Add(this.lbl2FAChip);
//            this.pnlRight.Controls.Add(this.lblEmailCap);
//            this.pnlRight.Controls.Add(this.txtUsername);
//            this.pnlRight.Controls.Add(this.lblPasswordCap);
//            this.pnlRight.Controls.Add(this.txtPassword);
//            this.pnlRight.Controls.Add(this.btnLogin);
//            this.pnlRight.Controls.Add(this.lblForgot);
//            this.pnlRight.Controls.Add(this.siticoneLabel2);
//            this.pnlRight.Controls.Add(this.siticoneLabel1);
//            this.pnlRight.Controls.Add(this.lblPrivacyPolicy);
//            this.pnlRight.Controls.Add(this.lblTermsofService);
//            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.pnlRight.FillColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.pnlRight.FillColor2 = System.Drawing.Color.FromArgb(242, 244, 250);
//            this.pnlRight.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
//            this.pnlRight.Location = new System.Drawing.Point(350, 0);
//            this.pnlRight.Name = "pnlRight";
//            this.pnlRight.Padding = new System.Windows.Forms.Padding(0);
//            this.pnlRight.Size = new System.Drawing.Size(600, 550);
//            this.pnlRight.TabIndex = 0;

//            // btnClose  (563,15)
//            this.btnClose.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnClose.FlatAppearance.BorderSize = 0;
//            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 230, 230);
//            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F,
//                                                                 System.Drawing.FontStyle.Bold);
//            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(200, 45, 45);
//            this.btnClose.Location = new System.Drawing.Point(563, 15);
//            this.btnClose.Name = "btnClose";
//            this.btnClose.Size = new System.Drawing.Size(28, 28);
//            this.btnClose.TabIndex = 99;
//            this.btnClose.Text = "✕";
//            this.btnClose.UseVisualStyleBackColor = false;

//            // lblAdminPortal  (52,52)  blue small-caps
//            this.lblAdminPortal.AutoSize = false;
//            this.lblAdminPortal.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.lblAdminPortal.Font = new System.Drawing.Font("Segoe UI", 8F,
//                                               System.Drawing.FontStyle.Bold,
//                                               System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblAdminPortal.ForeColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.lblAdminPortal.Location = new System.Drawing.Point(52, 52);
//            this.lblAdminPortal.Name = "lblAdminPortal";
//            this.lblAdminPortal.Size = new System.Drawing.Size(496, 18);
//            this.lblAdminPortal.TabIndex = 300;
//            this.lblAdminPortal.Text = "ADMIN PORTAL";

//            // lblWelcomeTitle  (50,72)  22pt bold dark
//            this.lblWelcomeTitle.AutoSize = false;
//            this.lblWelcomeTitle.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.lblWelcomeTitle.Font = new System.Drawing.Font("Segoe UI", 22F,
//                                                System.Drawing.FontStyle.Bold,
//                                                System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblWelcomeTitle.ForeColor = System.Drawing.Color.FromArgb(10, 10, 20);
//            this.lblWelcomeTitle.Location = new System.Drawing.Point(50, 72);
//            this.lblWelcomeTitle.Name = "lblWelcomeTitle";
//            this.lblWelcomeTitle.Size = new System.Drawing.Size(496, 42);
//            this.lblWelcomeTitle.TabIndex = 301;
//            this.lblWelcomeTitle.Text = "Welcome Back";

//            // lblSubtitle  (52,116)
//            this.lblSubtitle.AutoSize = false;
//            this.lblSubtitle.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F,
//                                             System.Drawing.FontStyle.Regular,
//                                             System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(145, 145, 160);
//            this.lblSubtitle.Location = new System.Drawing.Point(52, 116);
//            this.lblSubtitle.Name = "lblSubtitle";
//            this.lblSubtitle.Size = new System.Drawing.Size(496, 22);
//            this.lblSubtitle.TabIndex = 302;
//            this.lblSubtitle.Text = "Sign in to access the HR Management System";

//            // lblSecureChip  (52,148)  blue pill
//            this.lblSecureChip.AutoSize = false;
//            this.lblSecureChip.BackColor = System.Drawing.Color.FromArgb(16, 24, 116, 204);
//            this.lblSecureChip.Font = new System.Drawing.Font("Segoe UI", 7.5F,
//                                               System.Drawing.FontStyle.Bold,
//                                               System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblSecureChip.ForeColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.lblSecureChip.Location = new System.Drawing.Point(52, 148);
//            this.lblSecureChip.Name = "lblSecureChip";
//            this.lblSecureChip.Size = new System.Drawing.Size(108, 26);
//            this.lblSecureChip.TabIndex = 303;
//            this.lblSecureChip.Text = "●  SECURE LOGIN";
//            this.lblSecureChip.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

//            // lbl2FAChip  (170,148)  grey pill
//            this.lbl2FAChip.AutoSize = false;
//            this.lbl2FAChip.BackColor = System.Drawing.Color.FromArgb(10, 0, 0, 0);
//            this.lbl2FAChip.Font = new System.Drawing.Font("Segoe UI", 7.5F,
//                                             System.Drawing.FontStyle.Bold,
//                                             System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lbl2FAChip.ForeColor = System.Drawing.Color.FromArgb(105, 105, 125);
//            this.lbl2FAChip.Location = new System.Drawing.Point(170, 148);
//            this.lbl2FAChip.Name = "lbl2FAChip";
//            this.lbl2FAChip.Size = new System.Drawing.Size(90, 26);
//            this.lbl2FAChip.TabIndex = 304;
//            this.lbl2FAChip.Text = "2FA ENABLED";
//            this.lbl2FAChip.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

//            // lblEmailCap  (52,184)
//            this.lblEmailCap.AutoSize = false;
//            this.lblEmailCap.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.lblEmailCap.Font = new System.Drawing.Font("Segoe UI", 7.5F,
//                                             System.Drawing.FontStyle.Bold,
//                                             System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblEmailCap.ForeColor = System.Drawing.Color.FromArgb(85, 85, 105);
//            this.lblEmailCap.Location = new System.Drawing.Point(52, 184);
//            this.lblEmailCap.Name = "lblEmailCap";
//            this.lblEmailCap.Size = new System.Drawing.Size(200, 16);
//            this.lblEmailCap.TabIndex = 305;
//            this.lblEmailCap.Text = "EMAIL ADDRESS";

//            // txtUsername  (52,202)  H=46
//            this.txtUsername.Animated = true;
//            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.txtUsername.BorderRadius = 10;
//            this.txtUsername.BorderThickness = 1;
//            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtUsername.DefaultText = "";
//            this.txtUsername.FillColor = System.Drawing.Color.White;
//            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(20, 20, 40);
//            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(190, 210, 235);
//            this.txtUsername.Location = new System.Drawing.Point(52, 202);
//            this.txtUsername.Name = "txtUsername";
//            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(185, 185, 200);
//            this.txtUsername.PlaceholderText = "owner@jeffnjess.com";
//            this.txtUsername.SelectedText = "";
//            this.txtUsername.Size = new System.Drawing.Size(496, 46);
//            this.txtUsername.TabIndex = 0;

//            // lblPasswordCap  (52,260)
//            this.lblPasswordCap.AutoSize = false;
//            this.lblPasswordCap.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.lblPasswordCap.Font = new System.Drawing.Font("Segoe UI", 7.5F,
//                                               System.Drawing.FontStyle.Bold,
//                                               System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblPasswordCap.ForeColor = System.Drawing.Color.FromArgb(85, 85, 105);
//            this.lblPasswordCap.Location = new System.Drawing.Point(52, 260);
//            this.lblPasswordCap.Name = "lblPasswordCap";
//            this.lblPasswordCap.Size = new System.Drawing.Size(200, 16);
//            this.lblPasswordCap.TabIndex = 306;
//            this.lblPasswordCap.Text = "PASSWORD";

//            // txtPassword  (52,278)  H=46
//            this.txtPassword.Animated = true;
//            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.txtPassword.BorderRadius = 10;
//            this.txtPassword.BorderThickness = 1;
//            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtPassword.DefaultText = "";
//            this.txtPassword.FillColor = System.Drawing.Color.White;
//            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(20, 20, 40);
//            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(190, 210, 235);
//            this.txtPassword.Location = new System.Drawing.Point(52, 278);
//            this.txtPassword.Name = "txtPassword";
//            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(185, 185, 200);
//            this.txtPassword.PlaceholderText = "Enter your password";
//            this.txtPassword.SelectedText = "";
//            this.txtPassword.Size = new System.Drawing.Size(496, 46);
//            this.txtPassword.TabIndex = 1;
//            this.txtPassword.UseSystemPasswordChar = true;

//            // btnLogin  (52,338)  H=48  blue gradient
//            this.btnLogin.Animated = true;
//            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.btnLogin.BorderRadius = 10;
//            this.btnLogin.FillColor = System.Drawing.Color.FromArgb(15, 79, 168);
//            this.btnLogin.FillColor2 = System.Drawing.Color.FromArgb(42, 143, 224);
//            this.btnLogin.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
//            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F,
//                                                     System.Drawing.FontStyle.Bold,
//                                                     System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.btnLogin.ForeColor = System.Drawing.Color.White;
//            this.btnLogin.HoverState.FillColor = System.Drawing.Color.FromArgb(10, 60, 140);
//            this.btnLogin.HoverState.FillColor2 = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.btnLogin.Location = new System.Drawing.Point(52, 338);
//            this.btnLogin.Name = "btnLogin";
//            this.btnLogin.PressedColor = System.Drawing.Color.FromArgb(8, 45, 110);
//            this.btnLogin.Size = new System.Drawing.Size(496, 48);
//            this.btnLogin.TabIndex = 2;
//            this.btnLogin.Text = "Sign In to System";
//            this.btnLogin.UseWaitCursor = false;

//            // lblForgot  (52,398)
//            this.lblForgot.AutoSize = false;
//            this.lblForgot.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.lblForgot.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lblForgot.Font = new System.Drawing.Font("Segoe UI", 9.5F,
//                                           System.Drawing.FontStyle.Regular,
//                                           System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblForgot.ForeColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.lblForgot.Location = new System.Drawing.Point(52, 398);
//            this.lblForgot.Name = "lblForgot";
//            this.lblForgot.Size = new System.Drawing.Size(496, 28);
//            this.lblForgot.TabIndex = 3;
//            this.lblForgot.Text = "Forgot Password?";
//            this.lblForgot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

//            // siticoneLabel2  (52,514)  copyright
//            this.siticoneLabel2.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.siticoneLabel2.Font = new System.Drawing.Font("Segoe UI", 7.5F,
//                                               System.Drawing.FontStyle.Regular,
//                                               System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.siticoneLabel2.ForeColor = System.Drawing.Color.FromArgb(170, 170, 185);
//            this.siticoneLabel2.Location = new System.Drawing.Point(52, 514);
//            this.siticoneLabel2.Name = "siticoneLabel2";
//            this.siticoneLabel2.Size = new System.Drawing.Size(496, 20);
//            this.siticoneLabel2.TabIndex = 104;
//            this.siticoneLabel2.Text = "© 2026 Jeff And Jess Hardware And Construction Supplies";
//            this.siticoneLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

//            // siticoneLabel1  "|"  (275,492)
//            this.siticoneLabel1.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.siticoneLabel1.Font = new System.Drawing.Font("Segoe UI", 8.5F,
//                                               System.Drawing.FontStyle.Regular,
//                                               System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.siticoneLabel1.ForeColor = System.Drawing.Color.FromArgb(200, 200, 215);
//            this.siticoneLabel1.Location = new System.Drawing.Point(275, 492);
//            this.siticoneLabel1.Name = "siticoneLabel1";
//            this.siticoneLabel1.Size = new System.Drawing.Size(10, 20);
//            this.siticoneLabel1.TabIndex = 102;
//            this.siticoneLabel1.Text = "|";
//            this.siticoneLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

//            // lblPrivacyPolicy  (173,492)
//            this.lblPrivacyPolicy.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.lblPrivacyPolicy.Font = new System.Drawing.Font("Segoe UI", 8.5F,
//                                                       System.Drawing.FontStyle.Regular,
//                                                       System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblPrivacyPolicy.ForeColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.lblPrivacyPolicy.LinkColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.lblPrivacyPolicy.ActiveLinkColor = System.Drawing.Color.FromArgb(10, 60, 140);
//            this.lblPrivacyPolicy.VisitedLinkColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.lblPrivacyPolicy.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
//            this.lblPrivacyPolicy.Location = new System.Drawing.Point(173, 492);
//            this.lblPrivacyPolicy.Name = "lblPrivacyPolicy";
//            this.lblPrivacyPolicy.Size = new System.Drawing.Size(96, 20);
//            this.lblPrivacyPolicy.TabIndex = 101;
//            this.lblPrivacyPolicy.TabStop = true;
//            this.lblPrivacyPolicy.Text = "Privacy Policy";
//            this.lblPrivacyPolicy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            this.lblPrivacyPolicy.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(
//                this.lblPrivacyPolicy_LinkClicked);

//            // lblTermsofService  (290,492)
//            this.lblTermsofService.BackColor = System.Drawing.Color.FromArgb(247, 248, 252);
//            this.lblTermsofService.Font = new System.Drawing.Font("Segoe UI", 8.5F,
//                                                        System.Drawing.FontStyle.Regular,
//                                                        System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblTermsofService.ForeColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.lblTermsofService.LinkColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.lblTermsofService.ActiveLinkColor = System.Drawing.Color.FromArgb(10, 60, 140);
//            this.lblTermsofService.VisitedLinkColor = System.Drawing.Color.FromArgb(24, 116, 204);
//            this.lblTermsofService.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
//            this.lblTermsofService.Location = new System.Drawing.Point(290, 492);
//            this.lblTermsofService.Name = "lblTermsofService";
//            this.lblTermsofService.Size = new System.Drawing.Size(112, 20);
//            this.lblTermsofService.TabIndex = 100;
//            this.lblTermsofService.TabStop = true;
//            this.lblTermsofService.Text = "Terms Of Service";
//            this.lblTermsofService.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            this.lblTermsofService.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(
//                this.lblTermsofService_LinkClicked);

//            // ── FORM ──────────────────────────────────────────────────────────
//            this.BackColor = System.Drawing.Color.FromArgb(4, 6, 16);
//            this.ClientSize = new System.Drawing.Size(950, 550);
//            this.Controls.Add(this.pnlRight);
//            this.Controls.Add(this.pnlLeft);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
//            this.Name = "AdminLoginForm";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

//            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
//            this.pnlLeft.ResumeLayout(false);
//            this.pnlLeft.PerformLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
//            this.pnlRight.ResumeLayout(false);
//            this.ResumeLayout(false);
//        }

//        #endregion

//        // ── field declarations ─────────────────────────────────────────────
//        private Guna2PictureBox guna2PictureBox1;
//        private Guna2HtmlLabel guna2HtmlLabel1;
//        private Guna2HtmlLabel guna2HtmlLabel2;
//        private SiticoneNetFrameworkUI.SiticoneLabel siticoneLabel1;
//        private SiticoneNetFrameworkUI.SiticoneLinkedLabel lblPrivacyPolicy;
//        private SiticoneNetFrameworkUI.SiticoneLinkedLabel lblTermsofService;
//        private SiticoneNetFrameworkUI.SiticoneLabel siticoneLabel2;
//        // right-panel new controls
//        private System.Windows.Forms.Label lblAdminPortal;
//        private System.Windows.Forms.Label lblWelcomeTitle;
//        private System.Windows.Forms.Label lblSubtitle;
//        private System.Windows.Forms.Label lblSecureChip;
//        private System.Windows.Forms.Label lbl2FAChip;
//        private System.Windows.Forms.Label lblEmailCap;
//        private System.Windows.Forms.Label lblPasswordCap;
//    }
//}


// AdminLoginForm.Designer.cs  — Enterprise v5  (Circle-Clipped Logo Fix)
// ─────────────────────────────────────────────────────────────────────────────
//
//  KEY CHANGES from v4:
//    • guna2PictureBox1 is now Visible=false — the logo image is drawn
//      circle-clipped directly in PnlLeft_Paint via Graphics.DrawImage
//    • lblBrandName, lblBrandSub, guna2HtmlLabel2 removed from pnlLeft.Controls
//      and also drawn in PnlLeft_Paint so they are perfectly centred under the ring
//    • All right-panel controls unchanged
//
//  Left panel content drawn in PnlLeft_Paint (AdminLoginForm.cs):
//    Y=100  outer glow ring  Ø180  cx=175
//    Y=100  logo image clipped to Ø160 circle inside ring
//    Y=290  "Jeff & Jess"          bold white 13pt
//    Y=316  "HARDWARE & CONST. SUPPLIES"  dim caps 7.5pt
//    Y=346  hairline gradient divider
//    Y=358  tagline italic 8.5pt 20% white
//    Y=524  version badge
//
// ─────────────────────────────────────────────────────────────────────────────

// AdminLoginForm.Designer.cs  — Enterprise v5  (Circle-Clipped Logo Fix)
// ─────────────────────────────────────────────────────────────────────────────
//
//  KEY CHANGES from v4:
//    • guna2PictureBox1 is now Visible=false — the logo image is drawn
//      circle-clipped directly in PnlLeft_Paint via Graphics.DrawImage
//    • lblBrandName, lblBrandSub, guna2HtmlLabel2 removed from pnlLeft.Controls
//      and also drawn in PnlLeft_Paint so they are perfectly centred under the ring
//    • All right-panel controls unchanged
//
//  Left panel content drawn in PnlLeft_Paint (AdminLoginForm.cs):
//    Y=100  outer glow ring  Ø180  cx=175
//    Y=100  logo image clipped to Ø160 circle inside ring
//    Y=290  "Jeff & Jess"          bold white 13pt
//    Y=316  "HARDWARE & CONST. SUPPLIES"  dim caps 7.5pt
//    Y=346  hairline gradient divider
//    Y=358  tagline italic 8.5pt 20% white
//    Y=524  version badge
//
// ─────────────────────────────────────────────────────────────────────────────

using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms
{
    partial class AdminLoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private Guna2GradientPanel pnlLeft;
        private Guna2GradientPanel pnlRight;
        private PictureBox picLogo;
        private Label lblWelcome;
        private Guna2TextBox txtUsername;
        private Guna2TextBox txtPassword;
        private Guna2GradientButton btnLogin;
        private Label lblForgot;
        private Guna2ShadowForm shadowForm;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminLoginForm));
            this.shadowForm = new Guna.UI2.WinForms.Guna2ShadowForm(this.components);
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlLeft = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.pnlRight = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblAdminPortal = new System.Windows.Forms.Label();
            this.lblWelcomeTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblSecureChip = new System.Windows.Forms.Label();
            this.lbl2FAChip = new System.Windows.Forms.Label();
            this.lblEmailCap = new System.Windows.Forms.Label();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPasswordCap = new System.Windows.Forms.Label();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnLogin = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lblForgot = new System.Windows.Forms.Label();
            this.siticoneLabel2 = new SiticoneNetFrameworkUI.SiticoneLabel();
            this.siticoneLabel1 = new SiticoneNetFrameworkUI.SiticoneLabel();
            this.lblPrivacyPolicy = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
            this.lblTermsofService = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.pnlRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // shadowForm
            // 
            this.shadowForm.BorderRadius = 20;
            this.shadowForm.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.shadowForm.TargetForm = this;
            // 
            // picLogo
            // 
            this.picLogo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picLogo.BackgroundImage")));
            this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.Location = new System.Drawing.Point(0, 0);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(1, 1);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            this.picLogo.Visible = false;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Location = new System.Drawing.Point(0, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(1, 1);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome Back!";
            this.lblWelcome.Visible = false;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(6)))), ((int)(((byte)(16)))));
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(6)))), ((int)(((byte)(16)))));
            this.pnlLeft.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(44)))));
            this.pnlLeft.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(350, 550);
            this.pnlLeft.TabIndex = 1;
            this.pnlLeft.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlLeft_Paint);
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(6)))), ((int)(((byte)(16)))));
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(0, 0);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(0, 0);
            this.guna2HtmlLabel1.TabIndex = 0;
            this.guna2HtmlLabel1.Text = null;
            this.guna2HtmlLabel1.Visible = false;
            this.guna2HtmlLabel1.Click += new System.EventHandler(this.guna2HtmlLabel1_Click);
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(6)))), ((int)(((byte)(16)))));
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(0, 0);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(0, 0);
            this.guna2HtmlLabel2.TabIndex = 0;
            this.guna2HtmlLabel2.Text = null;
            this.guna2HtmlLabel2.Visible = false;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::Siticone_hrms.Properties.Resources.LOGO__JNJ__;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(1, 1);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 0;
            this.guna2PictureBox1.TabStop = false;
            this.guna2PictureBox1.Visible = false;
            // 
            // pnlRight
            // 
            this.pnlRight.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlRight.BackgroundImage")));
            this.pnlRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlRight.Controls.Add(this.btnClose);
            this.pnlRight.Controls.Add(this.lblAdminPortal);
            this.pnlRight.Controls.Add(this.lblWelcomeTitle);
            this.pnlRight.Controls.Add(this.lblSubtitle);
            this.pnlRight.Controls.Add(this.lblSecureChip);
            this.pnlRight.Controls.Add(this.lbl2FAChip);
            this.pnlRight.Controls.Add(this.lblEmailCap);
            this.pnlRight.Controls.Add(this.txtUsername);
            this.pnlRight.Controls.Add(this.lblPasswordCap);
            this.pnlRight.Controls.Add(this.txtPassword);
            this.pnlRight.Controls.Add(this.btnLogin);
            this.pnlRight.Controls.Add(this.lblForgot);
            this.pnlRight.Controls.Add(this.siticoneLabel2);
            this.pnlRight.Controls.Add(this.siticoneLabel1);
            this.pnlRight.Controls.Add(this.lblPrivacyPolicy);
            this.pnlRight.Controls.Add(this.lblTermsofService);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.pnlRight.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.pnlRight.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.pnlRight.Location = new System.Drawing.Point(350, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(600, 550);
            this.pnlRight.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.btnClose.Location = new System.Drawing.Point(563, 15);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 28);
            this.btnClose.TabIndex = 99;
            this.btnClose.Text = "✕";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // lblAdminPortal
            // 
            this.lblAdminPortal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.lblAdminPortal.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminPortal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.lblAdminPortal.Location = new System.Drawing.Point(52, 52);
            this.lblAdminPortal.Name = "lblAdminPortal";
            this.lblAdminPortal.Size = new System.Drawing.Size(496, 18);
            this.lblAdminPortal.TabIndex = 300;
            this.lblAdminPortal.Text = "ADMIN PORTAL";
            // 
            // lblWelcomeTitle
            // 
            this.lblWelcomeTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.lblWelcomeTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcomeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(20)))));
            this.lblWelcomeTitle.Location = new System.Drawing.Point(50, 72);
            this.lblWelcomeTitle.Name = "lblWelcomeTitle";
            this.lblWelcomeTitle.Size = new System.Drawing.Size(496, 42);
            this.lblWelcomeTitle.TabIndex = 301;
            this.lblWelcomeTitle.Text = "Welcome Back";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(145)))), ((int)(((byte)(145)))), ((int)(((byte)(160)))));
            this.lblSubtitle.Location = new System.Drawing.Point(52, 116);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(496, 22);
            this.lblSubtitle.TabIndex = 302;
            this.lblSubtitle.Text = "Sign in to access the HR Management System";
            // 
            // lblSecureChip
            // 
            this.lblSecureChip.BackColor = System.Drawing.Color.White;
            this.lblSecureChip.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSecureChip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.lblSecureChip.Location = new System.Drawing.Point(52, 148);
            this.lblSecureChip.Name = "lblSecureChip";
            this.lblSecureChip.Size = new System.Drawing.Size(108, 26);
            this.lblSecureChip.TabIndex = 303;
            this.lblSecureChip.Text = "●  SECURE LOGIN";
            this.lblSecureChip.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl2FAChip
            // 
            this.lbl2FAChip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.lbl2FAChip.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2FAChip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(125)))));
            this.lbl2FAChip.Location = new System.Drawing.Point(170, 148);
            this.lbl2FAChip.Name = "lbl2FAChip";
            this.lbl2FAChip.Size = new System.Drawing.Size(90, 26);
            this.lbl2FAChip.TabIndex = 304;
            this.lbl2FAChip.Text = "2FA ENABLED";
            this.lbl2FAChip.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEmailCap
            // 
            this.lblEmailCap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.lblEmailCap.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblEmailCap.Location = new System.Drawing.Point(52, 184);
            this.lblEmailCap.Name = "lblEmailCap";
            this.lblEmailCap.Size = new System.Drawing.Size(200, 16);
            this.lblEmailCap.TabIndex = 305;
            this.lblEmailCap.Text = "EMAIL ADDRESS";
            // 
            // txtUsername
            // 
            this.txtUsername.Animated = true;
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.txtUsername.BorderRadius = 10;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(40)))));
            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(210)))), ((int)(((byte)(235)))));
            this.txtUsername.Location = new System.Drawing.Point(52, 202);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.txtUsername.PlaceholderText = "Enter your email address";
            this.txtUsername.SelectedText = "";
            this.txtUsername.Size = new System.Drawing.Size(496, 46);
            this.txtUsername.TabIndex = 0;
            // 
            // lblPasswordCap
            // 
            this.lblPasswordCap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.lblPasswordCap.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasswordCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPasswordCap.Location = new System.Drawing.Point(52, 260);
            this.lblPasswordCap.Name = "lblPasswordCap";
            this.lblPasswordCap.Size = new System.Drawing.Size(200, 16);
            this.lblPasswordCap.TabIndex = 306;
            this.lblPasswordCap.Text = "PASSWORD";
            // 
            // txtPassword
            // 
            this.txtPassword.Animated = true;
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.txtPassword.BorderRadius = 10;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(40)))));
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(210)))), ((int)(((byte)(235)))));
            this.txtPassword.Location = new System.Drawing.Point(52, 278);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.txtPassword.PlaceholderText = "Enter your password";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(496, 46);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            this.btnLogin.Animated = true;
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.btnLogin.BorderRadius = 10;
            this.btnLogin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(79)))), ((int)(((byte)(168)))));
            this.btnLogin.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(143)))), ((int)(((byte)(224)))));
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.btnLogin.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(60)))), ((int)(((byte)(140)))));
            this.btnLogin.HoverState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.btnLogin.Location = new System.Drawing.Point(52, 338);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(45)))), ((int)(((byte)(110)))));
            this.btnLogin.Size = new System.Drawing.Size(496, 48);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Sign In to System";
            // 
            // lblForgot
            // 
            this.lblForgot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.lblForgot.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblForgot.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblForgot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.lblForgot.Location = new System.Drawing.Point(52, 398);
            this.lblForgot.Name = "lblForgot";
            this.lblForgot.Size = new System.Drawing.Size(496, 28);
            this.lblForgot.TabIndex = 3;
            this.lblForgot.Text = "Forgot Password?";
            this.lblForgot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // siticoneLabel2
            // 
            this.siticoneLabel2.BackColor = System.Drawing.Color.Transparent;
            this.siticoneLabel2.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siticoneLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(185)))));
            this.siticoneLabel2.Location = new System.Drawing.Point(52, 514);
            this.siticoneLabel2.Name = "siticoneLabel2";
            this.siticoneLabel2.Size = new System.Drawing.Size(496, 20);
            this.siticoneLabel2.TabIndex = 104;
            this.siticoneLabel2.Text = "© 2026 Jeff And Jess Hardware And Construction Supplies";
            this.siticoneLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // siticoneLabel1
            // 
            this.siticoneLabel1.BackColor = System.Drawing.Color.Transparent;
            this.siticoneLabel1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siticoneLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(215)))));
            this.siticoneLabel1.Location = new System.Drawing.Point(275, 492);
            this.siticoneLabel1.Name = "siticoneLabel1";
            this.siticoneLabel1.Size = new System.Drawing.Size(10, 20);
            this.siticoneLabel1.TabIndex = 102;
            this.siticoneLabel1.Text = "|";
            this.siticoneLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPrivacyPolicy
            // 
            this.lblPrivacyPolicy.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(60)))), ((int)(((byte)(140)))));
            this.lblPrivacyPolicy.BackColor = System.Drawing.Color.Transparent;
            this.lblPrivacyPolicy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrivacyPolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.lblPrivacyPolicy.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.lblPrivacyPolicy.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.lblPrivacyPolicy.Location = new System.Drawing.Point(173, 492);
            this.lblPrivacyPolicy.Name = "lblPrivacyPolicy";
            this.lblPrivacyPolicy.Size = new System.Drawing.Size(96, 20);
            this.lblPrivacyPolicy.TabIndex = 101;
            this.lblPrivacyPolicy.TabStop = true;
            this.lblPrivacyPolicy.Text = "Privacy Policy";
            this.lblPrivacyPolicy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPrivacyPolicy.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.lblPrivacyPolicy.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblPrivacyPolicy_LinkClicked);
            // 
            // lblTermsofService
            // 
            this.lblTermsofService.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(60)))), ((int)(((byte)(140)))));
            this.lblTermsofService.BackColor = System.Drawing.Color.Transparent;
            this.lblTermsofService.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTermsofService.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.lblTermsofService.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.lblTermsofService.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.lblTermsofService.Location = new System.Drawing.Point(290, 492);
            this.lblTermsofService.Name = "lblTermsofService";
            this.lblTermsofService.Size = new System.Drawing.Size(112, 20);
            this.lblTermsofService.TabIndex = 100;
            this.lblTermsofService.TabStop = true;
            this.lblTermsofService.Text = "Terms Of Service";
            this.lblTermsofService.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTermsofService.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.lblTermsofService.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblTermsofService_LinkClicked);
            // 
            // AdminLoginForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(6)))), ((int)(((byte)(16)))));
            this.ClientSize = new System.Drawing.Size(950, 550);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdminLoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.pnlRight.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // ── field declarations ─────────────────────────────────────────────
        private Guna2PictureBox guna2PictureBox1;
        private Guna2HtmlLabel guna2HtmlLabel1;
        private Guna2HtmlLabel guna2HtmlLabel2;
        private SiticoneNetFrameworkUI.SiticoneLabel siticoneLabel1;
        private SiticoneNetFrameworkUI.SiticoneLinkedLabel lblPrivacyPolicy;
        private SiticoneNetFrameworkUI.SiticoneLinkedLabel lblTermsofService;
        private SiticoneNetFrameworkUI.SiticoneLabel siticoneLabel2;
        // right-panel new controls
        private System.Windows.Forms.Label lblAdminPortal;
        private System.Windows.Forms.Label lblWelcomeTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblSecureChip;
        private System.Windows.Forms.Label lbl2FAChip;
        private System.Windows.Forms.Label lblEmailCap;
        private System.Windows.Forms.Label lblPasswordCap;
    }
}