//namespace Siticone_hrms
//{
//    partial class Facerecognitionkioskmode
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

//        #region Windows Form Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            this.components = new System.ComponentModel.Container();
//            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Facerecognitionkioskmode));
//            this.siticoneShimmerLabel1 = new SiticoneNetFrameworkUI.SiticoneShimmerLabel();
//            this.Campanel = new SiticoneNetFrameworkUI.SiticonePanel();
//            this.EmployeeName = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.EmpIdLbl = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.CapturefaceBtn = new SiticoneNetFrameworkUI.SiticoneGradientButton();
//            this.AttendanceStatusLbl = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.Timer123 = new System.Windows.Forms.Timer(this.components);
//            this.AdminAccess = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
//            this.Currenttime = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.SuspendLayout();
//            // 
//            // siticoneShimmerLabel1
//            // 
//            this.siticoneShimmerLabel1.AutoReverse = false;
//            this.siticoneShimmerLabel1.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
//            this.siticoneShimmerLabel1.Direction = SiticoneNetFrameworkUI.ShimmerDirection.LeftToRight;
//            this.siticoneShimmerLabel1.Font = new System.Drawing.Font("Goudy Stout", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.siticoneShimmerLabel1.IsAnimating = true;
//            this.siticoneShimmerLabel1.IsPaused = false;
//            this.siticoneShimmerLabel1.Location = new System.Drawing.Point(341, 13);
//            this.siticoneShimmerLabel1.Name = "siticoneShimmerLabel1";
//            this.siticoneShimmerLabel1.PauseDuration = 50;
//            this.siticoneShimmerLabel1.ShimmerColor = System.Drawing.Color.Gold;
//            this.siticoneShimmerLabel1.ShimmerOpacity = 0.9F;
//            this.siticoneShimmerLabel1.ShimmerSpeed = 60;
//            this.siticoneShimmerLabel1.ShimmerWidth = 0.25F;
//            this.siticoneShimmerLabel1.Size = new System.Drawing.Size(723, 56);
//            this.siticoneShimmerLabel1.TabIndex = 0;
//            this.siticoneShimmerLabel1.Text = "Face Recognition Kiosk";
//            this.siticoneShimmerLabel1.ToolTipText = "";
//            // 
//            // Campanel
//            // 
//            this.Campanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
//            this.Campanel.BackColor = System.Drawing.Color.Transparent;
//            this.Campanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
//            this.Campanel.BorderDashPattern = null;
//            this.Campanel.BorderGradientEndColor = System.Drawing.Color.Purple;
//            this.Campanel.BorderGradientStartColor = System.Drawing.Color.Blue;
//            this.Campanel.BorderThickness = 2F;
//            this.Campanel.CornerRadiusBottomLeft = 0F;
//            this.Campanel.CornerRadiusBottomRight = 0F;
//            this.Campanel.CornerRadiusTopLeft = 0F;
//            this.Campanel.CornerRadiusTopRight = 0F;
//            this.Campanel.EnableAcrylicEffect = false;
//            this.Campanel.EnableMicaEffect = false;
//            this.Campanel.EnableRippleEffect = false;
//            this.Campanel.FillColor = System.Drawing.Color.White;
//            this.Campanel.GradientColors = new System.Drawing.Color[] {
//        System.Drawing.Color.White,
//        System.Drawing.Color.LightGray,
//        System.Drawing.Color.Gray};
//            this.Campanel.GradientPositions = new float[] {
//        0F,
//        0.5F,
//        1F};
//            this.Campanel.Location = new System.Drawing.Point(400, 98);
//            this.Campanel.Name = "Campanel";
//            this.Campanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
//            this.Campanel.RippleAlpha = 50;
//            this.Campanel.RippleAlphaDecrement = 3;
//            this.Campanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
//            this.Campanel.RippleMaxSize = 600F;
//            this.Campanel.RippleSpeed = 15F;
//            this.Campanel.ShowBorder = true;
//            this.Campanel.Size = new System.Drawing.Size(585, 362);
//            this.Campanel.TabIndex = 1;
//            this.Campanel.TabStop = true;
//            this.Campanel.TrackSystemTheme = false;
//            this.Campanel.UseBorderGradient = false;
//            this.Campanel.UseMultiGradient = false;
//            this.Campanel.UsePatternTexture = false;
//            this.Campanel.UseRadialGradient = false;
//            this.Campanel.Paint += new System.Windows.Forms.PaintEventHandler(this.Campanel_Paint);
//            // 
//            // EmployeeName
//            // 
//            this.EmployeeName.BackColor = System.Drawing.Color.Transparent;
//            this.EmployeeName.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.EmployeeName.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
//            this.EmployeeName.Location = new System.Drawing.Point(199, 571);
//            this.EmployeeName.Name = "EmployeeName";
//            this.EmployeeName.Size = new System.Drawing.Size(1033, 35);
//            this.EmployeeName.TabIndex = 2;
//            this.EmployeeName.Text = "-- -- --";
//            this.EmployeeName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
//            // 
//            // EmpIdLbl
//            // 
//            this.EmpIdLbl.BackColor = System.Drawing.Color.Transparent;
//            this.EmpIdLbl.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.EmpIdLbl.Location = new System.Drawing.Point(474, 613);
//            this.EmpIdLbl.Name = "EmpIdLbl";
//            this.EmpIdLbl.Size = new System.Drawing.Size(481, 28);
//            this.EmpIdLbl.TabIndex = 3;
//            this.EmpIdLbl.Text = "EMPLOYEE ID:";
//            this.EmpIdLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // CapturefaceBtn
//            // 
//            this.CapturefaceBtn.BackColor = System.Drawing.Color.Transparent;
//            this.CapturefaceBtn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(226)))), ((int)(((byte)(230)))));
//            this.CapturefaceBtn.BorderGradientColors = new System.Drawing.Color[] {
//        System.Drawing.Color.White,
//        System.Drawing.Color.White};
//            this.CapturefaceBtn.DisabledGradientColors = new System.Drawing.Color[] {
//        System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220))))),
//        System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(205)))), ((int)(((byte)(205)))))};
//            this.CapturefaceBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
//            this.CapturefaceBtn.ForeColor = System.Drawing.Color.White;
//            this.CapturefaceBtn.GradientColors = new System.Drawing.Color[] {
//        System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(190)))), ((int)(((byte)(100))))),
//        System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(160)))), ((int)(((byte)(70)))))};
//            this.CapturefaceBtn.Image = ((System.Drawing.Image)(resources.GetObject("CapturefaceBtn.Image")));
//            this.CapturefaceBtn.ImageOffset = new System.Drawing.Point(60, 0);
//            this.CapturefaceBtn.Location = new System.Drawing.Point(602, 463);
//            this.CapturefaceBtn.Name = "CapturefaceBtn";
//            this.CapturefaceBtn.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(25)))), ((int)(((byte)(190)))), ((int)(((byte)(100)))));
//            this.CapturefaceBtn.Size = new System.Drawing.Size(200, 49);
//            this.CapturefaceBtn.SpringBounceAmount = 1.01F;
//            this.CapturefaceBtn.SpringBounceEffect = true;
//            this.CapturefaceBtn.SpringEffectSpeed = 8;
//            this.CapturefaceBtn.TabIndex = 5;
//            this.CapturefaceBtn.Text = "SCAN";
//            this.CapturefaceBtn.Click += new System.EventHandler(this.CapturefaceBtn_Click);
//            // 
//            // AttendanceStatusLbl
//            // 
//            this.AttendanceStatusLbl.BackColor = System.Drawing.Color.Transparent;
//            this.AttendanceStatusLbl.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.AttendanceStatusLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
//            this.AttendanceStatusLbl.Location = new System.Drawing.Point(233, 515);
//            this.AttendanceStatusLbl.Name = "AttendanceStatusLbl";
//            this.AttendanceStatusLbl.Size = new System.Drawing.Size(959, 63);
//            this.AttendanceStatusLbl.TabIndex = 6;
//            this.AttendanceStatusLbl.Text = "...";
//            this.AttendanceStatusLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
//            // 
//            // AdminAccess
//            // 
//            this.AdminAccess.ActiveLinkColor = System.Drawing.Color.Blue;
//            this.AdminAccess.BackColor = System.Drawing.Color.Transparent;
//            this.AdminAccess.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.AdminAccess.Image = ((System.Drawing.Image)(resources.GetObject("AdminAccess.Image")));
//            this.AdminAccess.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
//            this.AdminAccess.LinkColor = System.Drawing.Color.Red;
//            this.AdminAccess.Location = new System.Drawing.Point(3, 651);
//            this.AdminAccess.Name = "AdminAccess";
//            this.AdminAccess.Size = new System.Drawing.Size(81, 39);
//            this.AdminAccess.TabIndex = 8;
//            this.AdminAccess.TabStop = true;
//            this.AdminAccess.Text = "Admin\r\nAccess";
//            this.AdminAccess.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
//            this.AdminAccess.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.AdminAccess_LinkClicked);
//            // 
//            // Currenttime
//            // 
//            this.Currenttime.BackColor = System.Drawing.Color.Transparent;
//            this.Currenttime.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.Currenttime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
//            this.Currenttime.Location = new System.Drawing.Point(400, 72);
//            this.Currenttime.Name = "Currenttime";
//            this.Currenttime.Size = new System.Drawing.Size(585, 23);
//            this.Currenttime.TabIndex = 9;
//            this.Currenttime.Text = "-- -- --";
//            this.Currenttime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // Facerecognitionkioskmode
//            // 
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
//            this.ClientSize = new System.Drawing.Size(1035, 690);
//            this.Controls.Add(this.Currenttime);
//            this.Controls.Add(this.AdminAccess);
//            this.Controls.Add(this.AttendanceStatusLbl);
//            this.Controls.Add(this.CapturefaceBtn);
//            this.Controls.Add(this.EmpIdLbl);
//            this.Controls.Add(this.EmployeeName);
//            this.Controls.Add(this.Campanel);
//            this.Controls.Add(this.siticoneShimmerLabel1);
//            this.Name = "Facerecognitionkioskmode";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
//            this.Text = "Facerecognitionkioskmode";
//            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
//            this.Load += new System.EventHandler(this.Facerecognitionkioskmode_Load);
//            this.ResumeLayout(false);

//        }

//        #endregion

//        private SiticoneNetFrameworkUI.SiticoneShimmerLabel siticoneShimmerLabel1;
//        private SiticoneNetFrameworkUI.SiticonePanel Campanel;
//        private SiticoneNetFrameworkUI.SiticoneLabel EmployeeName;
//        private SiticoneNetFrameworkUI.SiticoneLabel EmpIdLbl;
//        private SiticoneNetFrameworkUI.SiticoneGradientButton CapturefaceBtn;
//        private SiticoneNetFrameworkUI.SiticoneLabel AttendanceStatusLbl;
//        //private SiticoneNetFrameworkUI.SiticoneLabel Currenttimelabel;
//        private System.Windows.Forms.Timer Timer123;
//        private SiticoneNetFrameworkUI.SiticoneLinkedLabel AdminAccess;
//        private SiticoneNetFrameworkUI.SiticoneLabel Currenttime;
//    }
//}

//original bago baguhin ang kulay

//namespace Siticone_hrms
//{
//    partial class Facerecognitionkioskmode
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

//        #region Windows Form Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            this.components = new System.ComponentModel.Container();
//            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Facerecognitionkioskmode));
//            this.siticoneShimmerLabel1 = new SiticoneNetFrameworkUI.SiticoneShimmerLabel();
//            this.Campanel = new SiticoneNetFrameworkUI.SiticonePanel();
//            this.Timer123 = new System.Windows.Forms.Timer(this.components);
//            this.AdminAccess = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
//            this.Currenttime = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.BackgroundPanel = new SiticoneNetFrameworkUI.SiticonePanel();
//            this.HeaderPanel = new SiticoneNetFrameworkUI.SiticonePanel();
//            this.InfoPanel = new SiticoneNetFrameworkUI.SiticonePanel();
//            this.CapturefaceBtn = new SiticoneNetFrameworkUI.SiticoneGradientButton();
//            this.EmployeeName = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.EmpIdLbl = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.AttendanceStatusLbl = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.BackgroundPanel.SuspendLayout();
//            this.HeaderPanel.SuspendLayout();
//            this.InfoPanel.SuspendLayout();
//            this.SuspendLayout();
//            // 
//            // siticoneShimmerLabel1
//            // 
//            this.siticoneShimmerLabel1.AutoReverse = false;
//            this.siticoneShimmerLabel1.BackColor = System.Drawing.Color.Blue;
//            this.siticoneShimmerLabel1.BaseColor = System.Drawing.Color.DeepSkyBlue;
//            this.siticoneShimmerLabel1.Direction = SiticoneNetFrameworkUI.ShimmerDirection.LeftToRight;
//            this.siticoneShimmerLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.siticoneShimmerLabel1.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.siticoneShimmerLabel1.IsAnimating = true;
//            this.siticoneShimmerLabel1.IsPaused = true;
//            this.siticoneShimmerLabel1.Location = new System.Drawing.Point(0, 0);
//            this.siticoneShimmerLabel1.Name = "siticoneShimmerLabel1";
//            this.siticoneShimmerLabel1.PauseDuration = 500;
//            this.siticoneShimmerLabel1.ShimmerColor = System.Drawing.Color.Yellow;
//            this.siticoneShimmerLabel1.ShimmerOpacity = 0.9F;
//            this.siticoneShimmerLabel1.ShimmerSpeed = 50;
//            this.siticoneShimmerLabel1.ShimmerWidth = 0.25F;
//            this.siticoneShimmerLabel1.Size = new System.Drawing.Size(1200, 45);
//            this.siticoneShimmerLabel1.TabIndex = 0;
//            this.siticoneShimmerLabel1.Text = "Face Recognition Kiosk";
//            this.siticoneShimmerLabel1.ToolTipText = "";
//            // 
//            // Campanel
//            // 
//            this.Campanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
//            this.Campanel.Anchor = System.Windows.Forms.AnchorStyles.None;
//            this.Campanel.BackColor = System.Drawing.Color.Transparent;
//            this.Campanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
//            this.Campanel.BorderDashPattern = null;
//            this.Campanel.BorderGradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
//            this.Campanel.BorderGradientStartColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(206)))), ((int)(((byte)(250)))));
//            this.Campanel.BorderThickness = 2F;
//            this.Campanel.CornerRadiusBottomLeft = 20F;
//            this.Campanel.CornerRadiusBottomRight = 20F;
//            this.Campanel.CornerRadiusTopLeft = 20F;
//            this.Campanel.CornerRadiusTopRight = 20F;
//            this.Campanel.EnableAcrylicEffect = true;
//            this.Campanel.EnableMicaEffect = false;
//            this.Campanel.EnableRippleEffect = false;
//            this.Campanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(35)))));
//            this.Campanel.GradientColors = new System.Drawing.Color[] {
//        System.Drawing.Color.White,
//        System.Drawing.Color.LightGray,
//        System.Drawing.Color.Gray};
//            this.Campanel.GradientPositions = new float[] {
//        0F,
//        0.5F,
//        1F};
//            this.Campanel.Location = new System.Drawing.Point(246, 112);
//            this.Campanel.Name = "Campanel";
//            this.Campanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
//            this.Campanel.RippleAlpha = 50;
//            this.Campanel.RippleAlphaDecrement = 3;
//            this.Campanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
//            this.Campanel.RippleMaxSize = 600F;
//            this.Campanel.RippleSpeed = 15F;
//            this.Campanel.ShowBorder = true;
//            this.Campanel.Size = new System.Drawing.Size(680, 389);
//            this.Campanel.TabIndex = 1;
//            this.Campanel.TabStop = true;
//            this.Campanel.TrackSystemTheme = false;
//            this.Campanel.UseBorderGradient = true;
//            this.Campanel.UseMultiGradient = false;
//            this.Campanel.UsePatternTexture = false;
//            this.Campanel.UseRadialGradient = false;
//            this.Campanel.Paint += new System.Windows.Forms.PaintEventHandler(this.Campanel_Paint);
//            // 
//            // AdminAccess
//            // 
//            this.AdminAccess.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
//            this.AdminAccess.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
//            this.AdminAccess.BackColor = System.Drawing.Color.Transparent;
//            this.AdminAccess.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.AdminAccess.Image = ((System.Drawing.Image)(resources.GetObject("AdminAccess.Image")));
//            this.AdminAccess.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
//            this.AdminAccess.LinkArea = new System.Windows.Forms.LinkArea(0, 55);
//            this.AdminAccess.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
//            this.AdminAccess.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
//            this.AdminAccess.Location = new System.Drawing.Point(20, 689);
//            this.AdminAccess.Name = "AdminAccess";
//            this.AdminAccess.Size = new System.Drawing.Size(120, 40);
//            this.AdminAccess.TabIndex = 8;
//            this.AdminAccess.TabStop = true;
//            this.AdminAccess.Text = "     Admin\r\n     Access";
//            this.AdminAccess.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            this.AdminAccess.UseCompatibleTextRendering = true;
//            this.AdminAccess.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.AdminAccess_LinkClicked);
//            // 
//            // Currenttime
//            // 
//            this.Currenttime.BackColor = System.Drawing.Color.Transparent;
//            this.Currenttime.Dock = System.Windows.Forms.DockStyle.Bottom;
//            this.Currenttime.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.Currenttime.ForeColor = System.Drawing.Color.White;
//            this.Currenttime.Location = new System.Drawing.Point(0, 45);
//            this.Currenttime.Name = "Currenttime";
//            this.Currenttime.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
//            this.Currenttime.Size = new System.Drawing.Size(1200, 35);
//            this.Currenttime.TabIndex = 9;
//            this.Currenttime.Text = "Monday, January 05, 2026 | 10:30:45 AM";
//            this.Currenttime.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
//            // 
//            // BackgroundPanel
//            // 
//            this.BackgroundPanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
//            this.BackgroundPanel.BackColor = System.Drawing.Color.Transparent;
//            this.BackgroundPanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
//            this.BackgroundPanel.BorderDashPattern = null;
//            this.BackgroundPanel.BorderGradientEndColor = System.Drawing.Color.Black;
//            this.BackgroundPanel.BorderGradientStartColor = System.Drawing.Color.Black;
//            this.BackgroundPanel.BorderThickness = 2F;
//            this.BackgroundPanel.Controls.Add(this.Campanel);
//            this.BackgroundPanel.Controls.Add(this.AdminAccess);
//            this.BackgroundPanel.Controls.Add(this.HeaderPanel);
//            this.BackgroundPanel.Controls.Add(this.InfoPanel);
//            this.BackgroundPanel.CornerRadiusBottomLeft = 0F;
//            this.BackgroundPanel.CornerRadiusBottomRight = 0F;
//            this.BackgroundPanel.CornerRadiusTopLeft = 0F;
//            this.BackgroundPanel.CornerRadiusTopRight = 0F;
//            this.BackgroundPanel.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.BackgroundPanel.EnableAcrylicEffect = false;
//            this.BackgroundPanel.EnableMicaEffect = false;
//            this.BackgroundPanel.EnableRippleEffect = false;
//            this.BackgroundPanel.FillColor = System.Drawing.Color.Black;
//            this.BackgroundPanel.GradientColors = new System.Drawing.Color[] {
//        System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(35))))),
//        System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(40))))),
//        System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(35)))))};
//            this.BackgroundPanel.GradientPositions = new float[] {
//        0F,
//        0.5F,
//        1F};
//            this.BackgroundPanel.Location = new System.Drawing.Point(0, 0);
//            this.BackgroundPanel.Name = "BackgroundPanel";
//            this.BackgroundPanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
//            this.BackgroundPanel.RippleAlpha = 50;
//            this.BackgroundPanel.RippleAlphaDecrement = 3;
//            this.BackgroundPanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
//            this.BackgroundPanel.RippleMaxSize = 600F;
//            this.BackgroundPanel.RippleSpeed = 15F;
//            this.BackgroundPanel.ShowBorder = false;
//            this.BackgroundPanel.Size = new System.Drawing.Size(1200, 749);
//            this.BackgroundPanel.TabIndex = 10;
//            this.BackgroundPanel.TabStop = true;
//            this.BackgroundPanel.TrackSystemTheme = false;
//            this.BackgroundPanel.UseBorderGradient = false;
//            this.BackgroundPanel.UseMultiGradient = true;
//            this.BackgroundPanel.UsePatternTexture = false;
//            this.BackgroundPanel.UseRadialGradient = false;
//            // 
//            // HeaderPanel
//            // 
//            this.HeaderPanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
//            this.HeaderPanel.BackColor = System.Drawing.Color.Transparent;
//            this.HeaderPanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
//            this.HeaderPanel.BorderDashPattern = null;
//            this.HeaderPanel.BorderGradientEndColor = System.Drawing.Color.Purple;
//            this.HeaderPanel.BorderGradientStartColor = System.Drawing.Color.Blue;
//            this.HeaderPanel.BorderThickness = 2F;
//            this.HeaderPanel.Controls.Add(this.siticoneShimmerLabel1);
//            this.HeaderPanel.Controls.Add(this.Currenttime);
//            this.HeaderPanel.CornerRadiusBottomLeft = 0F;
//            this.HeaderPanel.CornerRadiusBottomRight = 0F;
//            this.HeaderPanel.CornerRadiusTopLeft = 0F;
//            this.HeaderPanel.CornerRadiusTopRight = 0F;
//            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
//            this.HeaderPanel.EnableAcrylicEffect = false;
//            this.HeaderPanel.EnableMicaEffect = false;
//            this.HeaderPanel.EnableRippleEffect = false;
//            this.HeaderPanel.FillColor = System.Drawing.Color.Transparent;
//            this.HeaderPanel.GradientColors = new System.Drawing.Color[] {
//        System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(135)))), ((int)(((byte)(206)))), ((int)(((byte)(250))))),
//        System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))))};
//            this.HeaderPanel.GradientPositions = new float[] {
//        0F,
//        1F};
//            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
//            this.HeaderPanel.Name = "HeaderPanel";
//            this.HeaderPanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
//            this.HeaderPanel.RippleAlpha = 50;
//            this.HeaderPanel.RippleAlphaDecrement = 3;
//            this.HeaderPanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
//            this.HeaderPanel.RippleMaxSize = 600F;
//            this.HeaderPanel.RippleSpeed = 15F;
//            this.HeaderPanel.ShowBorder = false;
//            this.HeaderPanel.Size = new System.Drawing.Size(1200, 80);
//            this.HeaderPanel.TabIndex = 11;
//            this.HeaderPanel.TabStop = true;
//            this.HeaderPanel.TrackSystemTheme = false;
//            this.HeaderPanel.UseBorderGradient = false;
//            this.HeaderPanel.UseMultiGradient = true;
//            this.HeaderPanel.UsePatternTexture = false;
//            this.HeaderPanel.UseRadialGradient = false;
//            // 
//            // InfoPanel
//            // 
//            this.InfoPanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
//            this.InfoPanel.Anchor = System.Windows.Forms.AnchorStyles.None;
//            this.InfoPanel.BackColor = System.Drawing.Color.Transparent;
//            this.InfoPanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
//            this.InfoPanel.BorderDashPattern = null;
//            this.InfoPanel.BorderGradientEndColor = System.Drawing.Color.Purple;
//            this.InfoPanel.BorderGradientStartColor = System.Drawing.Color.Blue;
//            this.InfoPanel.BorderThickness = 2F;
//            this.InfoPanel.Controls.Add(this.CapturefaceBtn);
//            this.InfoPanel.Controls.Add(this.EmployeeName);
//            this.InfoPanel.Controls.Add(this.EmpIdLbl);
//            this.InfoPanel.Controls.Add(this.AttendanceStatusLbl);
//            this.InfoPanel.CornerRadiusBottomLeft = 20F;
//            this.InfoPanel.CornerRadiusBottomRight = 20F;
//            this.InfoPanel.CornerRadiusTopLeft = 20F;
//            this.InfoPanel.CornerRadiusTopRight = 20F;
//            this.InfoPanel.EnableAcrylicEffect = false;
//            this.InfoPanel.EnableMicaEffect = false;
//            this.InfoPanel.EnableRippleEffect = false;
//            this.InfoPanel.FillColor = System.Drawing.Color.Transparent;
//            this.InfoPanel.GradientColors = new System.Drawing.Color[] {
//        System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(50))))),
//        System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(30)))), ((int)(((byte)(50)))))};
//            this.InfoPanel.GradientPositions = new float[] {
//        0F,
//        1F};
//            this.InfoPanel.Location = new System.Drawing.Point(223, 498);
//            this.InfoPanel.Name = "InfoPanel";
//            this.InfoPanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
//            this.InfoPanel.RippleAlpha = 50;
//            this.InfoPanel.RippleAlphaDecrement = 3;
//            this.InfoPanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
//            this.InfoPanel.RippleMaxSize = 600F;
//            this.InfoPanel.RippleSpeed = 15F;
//            this.InfoPanel.ShowBorder = false;
//            this.InfoPanel.Size = new System.Drawing.Size(724, 280);
//            this.InfoPanel.TabIndex = 13;
//            this.InfoPanel.TabStop = true;
//            this.InfoPanel.TrackSystemTheme = false;
//            this.InfoPanel.UseBorderGradient = false;
//            this.InfoPanel.UseMultiGradient = true;
//            this.InfoPanel.UsePatternTexture = false;
//            this.InfoPanel.UseRadialGradient = false;
//            // 
//            // CapturefaceBtn
//            // 
//            this.CapturefaceBtn.Anchor = System.Windows.Forms.AnchorStyles.Top;
//            this.CapturefaceBtn.BackColor = System.Drawing.Color.Transparent;
//            this.CapturefaceBtn.BorderColor = System.Drawing.Color.Transparent;
//            this.CapturefaceBtn.BorderGradientColors = new System.Drawing.Color[0];
//            this.CapturefaceBtn.DisabledGradientColors = new System.Drawing.Color[] {
//        System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180))))),
//        System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))))};
//            this.CapturefaceBtn.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.CapturefaceBtn.ForeColor = System.Drawing.Color.White;
//            this.CapturefaceBtn.GradientColors = new System.Drawing.Color[] {
//        System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(206)))), ((int)(((byte)(250))))),
//        System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))))};
//            this.CapturefaceBtn.Image = ((System.Drawing.Image)(resources.GetObject("CapturefaceBtn.Image")));
//            this.CapturefaceBtn.ImageOffset = new System.Drawing.Point(35, 0);
//            this.CapturefaceBtn.ImageSize = new System.Drawing.Size(32, 32);
//            this.CapturefaceBtn.Location = new System.Drawing.Point(236, 136);
//            this.CapturefaceBtn.Name = "CapturefaceBtn";
//            this.CapturefaceBtn.ShadowColor = System.Drawing.Color.Transparent;
//            this.CapturefaceBtn.Size = new System.Drawing.Size(235, 52);
//            this.CapturefaceBtn.SpringBounceAmount = 1.01F;
//            this.CapturefaceBtn.SpringBounceEffect = true;
//            this.CapturefaceBtn.SpringEffectSpeed = 8;
//            this.CapturefaceBtn.TabIndex = 5;
//            this.CapturefaceBtn.Text = "   SCAN FACE";
//            this.CapturefaceBtn.Click += new System.EventHandler(this.CapturefaceBtn_Click);
//            // 
//            // EmployeeName
//            // 
//            this.EmployeeName.BackColor = System.Drawing.Color.Transparent;
//            this.EmployeeName.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.EmployeeName.ForeColor = System.Drawing.Color.White;
//            this.EmployeeName.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
//            this.EmployeeName.Location = new System.Drawing.Point(0, 66);
//            this.EmployeeName.Name = "EmployeeName";
//            this.EmployeeName.Padding = new System.Windows.Forms.Padding(0, 20, 0, 10);
//            this.EmployeeName.Size = new System.Drawing.Size(700, 72);
//            this.EmployeeName.TabIndex = 2;
//            this.EmployeeName.Text = "Ready to Scan";
//            this.EmployeeName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
//            // 
//            // EmpIdLbl
//            // 
//            this.EmpIdLbl.BackColor = System.Drawing.Color.Transparent;
//            this.EmpIdLbl.Dock = System.Windows.Forms.DockStyle.Top;
//            this.EmpIdLbl.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.EmpIdLbl.ForeColor = System.Drawing.Color.Green;
//            this.EmpIdLbl.Location = new System.Drawing.Point(0, 36);
//            this.EmpIdLbl.Name = "EmpIdLbl";
//            this.EmpIdLbl.Padding = new System.Windows.Forms.Padding(0, 5, 0, 15);
//            this.EmpIdLbl.Size = new System.Drawing.Size(724, 50);
//            this.EmpIdLbl.TabIndex = 3;
//            this.EmpIdLbl.Text = "EMPLOYEE ID: ---";
//            this.EmpIdLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
//            // 
//            // AttendanceStatusLbl
//            // 
//            this.AttendanceStatusLbl.BackColor = System.Drawing.Color.Transparent;
//            this.AttendanceStatusLbl.Dock = System.Windows.Forms.DockStyle.Top;
//            this.AttendanceStatusLbl.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.AttendanceStatusLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(206)))), ((int)(((byte)(250)))));
//            this.AttendanceStatusLbl.Location = new System.Drawing.Point(0, 0);
//            this.AttendanceStatusLbl.Name = "AttendanceStatusLbl";
//            this.AttendanceStatusLbl.Padding = new System.Windows.Forms.Padding(40, 5, 40, 10);
//            this.AttendanceStatusLbl.Size = new System.Drawing.Size(724, 36);
//            this.AttendanceStatusLbl.TabIndex = 6;
//            this.AttendanceStatusLbl.Text = "Position your face in the camera frame";
//            this.AttendanceStatusLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
//            // 
//            // Facerecognitionkioskmode
//            // 
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
//            this.ClientSize = new System.Drawing.Size(1200, 749);
//            this.Controls.Add(this.BackgroundPanel);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
//            this.MinimumSize = new System.Drawing.Size(1200, 718);
//            this.Name = "Facerecognitionkioskmode";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
//            this.Text = "Face Recognition Kiosk";
//            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
//            this.Load += new System.EventHandler(this.Facerecognitionkioskmode_Load);
//            this.BackgroundPanel.ResumeLayout(false);
//            this.HeaderPanel.ResumeLayout(false);
//            this.InfoPanel.ResumeLayout(false);
//            this.ResumeLayout(false);

//        }

//        #endregion

//        private SiticoneNetFrameworkUI.SiticoneShimmerLabel siticoneShimmerLabel1;
//        private SiticoneNetFrameworkUI.SiticonePanel Campanel;
//        private System.Windows.Forms.Timer Timer123;
//        private SiticoneNetFrameworkUI.SiticoneLinkedLabel AdminAccess;
//        private SiticoneNetFrameworkUI.SiticoneLabel Currenttime;
//        private SiticoneNetFrameworkUI.SiticonePanel BackgroundPanel;
//        private SiticoneNetFrameworkUI.SiticonePanel HeaderPanel;
//        private SiticoneNetFrameworkUI.SiticonePanel InfoPanel;
//        private SiticoneNetFrameworkUI.SiticoneGradientButton CapturefaceBtn;
//        private SiticoneNetFrameworkUI.SiticoneLabel EmployeeName;
//        private SiticoneNetFrameworkUI.SiticoneLabel EmpIdLbl;
//        private SiticoneNetFrameworkUI.SiticoneLabel AttendanceStatusLbl;
//    }
//}


// Facerecognitionkioskmode.Designer.cs
// ── Enterprise Redesign ──────────────────────────────────────────────────────
// RULES APPLIED:
//   • Every control NAME, SIZE, LOCATION and EVENT is identical to the original.
//   • Campanel is exactly (246,112) / (680×389) — unchanged.
//   • Only BackColor / ForeColor / GradientColors / Font are updated to the
//     navy-blue enterprise palette.  No attendance logic is touched.
// ─────────────────────────────────────────────────────────────────────────────

// Facerecognitionkioskmode.Designer.cs
// ── Enterprise Redesign ──────────────────────────────────────────────────────
// RULES APPLIED:
//   • Every control NAME, SIZE, LOCATION and EVENT is identical to the original.
//   • Campanel is exactly (246,112) / (680×389) — unchanged.
//   • Only BackColor / ForeColor / GradientColors / Font are updated to the
//     navy-blue enterprise palette.  No attendance logic is touched.
//   • All BackColor=Transparent replaced with parent fill colors to prevent
//     "Control does not support transparent background colors" runtime error.
// ─────────────────────────────────────────────────────────────────────────────

// Facerecognitionkioskmode.Designer.cs
// ── v3 Mockup Integration ────────────────────────────────────────────────────
// Layout change: Campanel (LEFT) + InfoPanel (RIGHT) — side-by-side
// InfoPanel redesign:
//   • IpStripePanel    : blue→white→blue gradient top stripe (4px)
//   • AttendanceStatusLbl : frosted pill "● AWAITING SCAN"
//   • EmployeeName     : large glowing white bold text
//   • EmpIdLbl         : monospace dim employee ID
//   • IpRulePanel      : white hairline divider
//   • CapturefaceBtn   : PURE WHITE gradient, dark navy text
//   • IpFooterPanel    : dark footer bar "SYSTEM READY · FACE KIOSK v2"
//   • IpFooterLabel    : footer text label
// All original control NAMES and EVENTS are preserved.
// No attendance logic is touched.
// ─────────────────────────────────────────────────────────────────────────────

// Facerecognitionkioskmode.Designer.cs
// ── v3 Pixel-Perfect ─────────────────────────────────────────────────────────
// Form: 1200 × 749
// Header: Dock=Top H=80
// Body Y starts at 80, body height = 669
// Campanel:  X=60,  Y=220, W=680, H=389
// InfoPanel: X=760, Y=220, W=360, H=389
// Vertical center: 80 + (669/2) - (389/2) = 220
//
// InfoPanel internal (H=389):
//   IpStripePanel  Dock=Top  H=4
//   AttendanceLbl  Y=16  H=32
//   EmployeeName   Y=58  H=60
//   EmpIdLbl       Y=124 H=44
//   IpRulePanel    Y=174 H=1
//   CapturefaceBtn Y=192 H=52  X=36 W=288
//   IpFooterPanel  Dock=Bottom H=44
//
// Title shimmer: BaseColor=White, ShimmerColor=Blue (white text, blue sweep)
// ─────────────────────────────────────────────────────────────────────────────

namespace Siticone_hrms
{
    partial class Facerecognitionkioskmode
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Facerecognitionkioskmode));
            this.siticoneShimmerLabel1 = new SiticoneNetFrameworkUI.SiticoneShimmerLabel();
            this.Campanel = new SiticoneNetFrameworkUI.SiticonePanel();
            this.Timer123 = new System.Windows.Forms.Timer(this.components);
            this.AdminAccess = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
            this.Currenttime = new SiticoneNetFrameworkUI.SiticoneLabel();
            this.BackgroundPanel = new SiticoneNetFrameworkUI.SiticonePanel();
            this.HeaderPanel = new SiticoneNetFrameworkUI.SiticonePanel();
            this.InfoPanel = new SiticoneNetFrameworkUI.SiticonePanel();
            this.IpStripePanel = new SiticoneNetFrameworkUI.SiticonePanel();
            this.AttendanceStatusLbl = new SiticoneNetFrameworkUI.SiticoneLabel();
            this.EmployeeName = new SiticoneNetFrameworkUI.SiticoneLabel();
            this.EmpIdLbl = new SiticoneNetFrameworkUI.SiticoneLabel();
            this.IpRulePanel = new SiticoneNetFrameworkUI.SiticonePanel();
            this.CapturefaceBtn = new SiticoneNetFrameworkUI.SiticoneGradientButton();
            this.IpFooterPanel = new SiticoneNetFrameworkUI.SiticonePanel();
            this.IpFooterLabel = new SiticoneNetFrameworkUI.SiticoneLabel();
            this.BackgroundPanel.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            this.InfoPanel.SuspendLayout();
            this.IpFooterPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // siticoneShimmerLabel1
            // 
            this.siticoneShimmerLabel1.AutoReverse = false;
            this.siticoneShimmerLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(24)))), ((int)(((byte)(60)))));
            this.siticoneShimmerLabel1.BaseColor = System.Drawing.Color.White;
            this.siticoneShimmerLabel1.Direction = SiticoneNetFrameworkUI.ShimmerDirection.LeftToRight;
            this.siticoneShimmerLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.siticoneShimmerLabel1.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siticoneShimmerLabel1.IsAnimating = true;
            this.siticoneShimmerLabel1.IsPaused = false;
            this.siticoneShimmerLabel1.Location = new System.Drawing.Point(0, 0);
            this.siticoneShimmerLabel1.Name = "siticoneShimmerLabel1";
            this.siticoneShimmerLabel1.PauseDuration = 600;
            this.siticoneShimmerLabel1.ShimmerColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250)))));
            this.siticoneShimmerLabel1.ShimmerOpacity = 0.9F;
            this.siticoneShimmerLabel1.ShimmerSpeed = 55;
            this.siticoneShimmerLabel1.ShimmerWidth = 0.28F;
            this.siticoneShimmerLabel1.Size = new System.Drawing.Size(1200, 45);
            this.siticoneShimmerLabel1.TabIndex = 0;
            this.siticoneShimmerLabel1.Text = "Face Recognition Kiosk";
            this.siticoneShimmerLabel1.ToolTipText = "";
            // 
            // Campanel
            // 
            this.Campanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Campanel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Campanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(16)))), ((int)(((byte)(36)))));
            this.Campanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            this.Campanel.BorderDashPattern = null;
            this.Campanel.BorderGradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250)))));
            this.Campanel.BorderGradientStartColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.Campanel.BorderThickness = 2F;
            this.Campanel.CornerRadiusBottomLeft = 14F;
            this.Campanel.CornerRadiusBottomRight = 14F;
            this.Campanel.CornerRadiusTopLeft = 14F;
            this.Campanel.CornerRadiusTopRight = 14F;
            this.Campanel.EnableAcrylicEffect = false;
            this.Campanel.EnableMicaEffect = false;
            this.Campanel.EnableRippleEffect = false;
            this.Campanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(14)))), ((int)(((byte)(34)))));
            this.Campanel.GradientColors = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(14)))), ((int)(((byte)(34))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(22)))), ((int)(((byte)(50)))))};
            this.Campanel.GradientPositions = new float[] {
        0F,
        1F};
            this.Campanel.Location = new System.Drawing.Point(60, 190);
            this.Campanel.Name = "Campanel";
            this.Campanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
            this.Campanel.RippleAlpha = 50;
            this.Campanel.RippleAlphaDecrement = 3;
            this.Campanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Campanel.RippleMaxSize = 600F;
            this.Campanel.RippleSpeed = 15F;
            this.Campanel.ShowBorder = true;
            this.Campanel.Size = new System.Drawing.Size(680, 389);
            this.Campanel.TabIndex = 1;
            this.Campanel.TabStop = true;
            this.Campanel.TrackSystemTheme = false;
            this.Campanel.UseBorderGradient = true;
            this.Campanel.UseMultiGradient = false;
            this.Campanel.UsePatternTexture = false;
            this.Campanel.UseRadialGradient = false;
            this.Campanel.Paint += new System.Windows.Forms.PaintEventHandler(this.Campanel_Paint);
            // 
            // AdminAccess
            // 
            this.AdminAccess.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250)))));
            this.AdminAccess.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.AdminAccess.BackColor = System.Drawing.Color.Transparent;
            this.AdminAccess.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAccess.Image = ((System.Drawing.Image)(resources.GetObject("AdminAccess.Image")));
            this.AdminAccess.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.AdminAccess.LinkArea = new System.Windows.Forms.LinkArea(0, 55);
            this.AdminAccess.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.AdminAccess.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(80)))), ((int)(((byte)(112)))));
            this.AdminAccess.Location = new System.Drawing.Point(20, 689);
            this.AdminAccess.Name = "AdminAccess";
            this.AdminAccess.Size = new System.Drawing.Size(120, 40);
            this.AdminAccess.TabIndex = 8;
            this.AdminAccess.TabStop = true;
            this.AdminAccess.Text = "     Admin\r\n     Access";
            this.AdminAccess.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.AdminAccess.UseCompatibleTextRendering = true;
            this.AdminAccess.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.AdminAccess_LinkClicked);
            // 
            // Currenttime
            // 
            this.Currenttime.BackColor = System.Drawing.Color.Transparent;
            this.Currenttime.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Currenttime.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Currenttime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(165)))), ((int)(((byte)(215)))));
            this.Currenttime.Location = new System.Drawing.Point(0, 45);
            this.Currenttime.Name = "Currenttime";
            this.Currenttime.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.Currenttime.Size = new System.Drawing.Size(1200, 35);
            this.Currenttime.TabIndex = 9;
            this.Currenttime.Text = "Monday, January 05, 2026 | 10:30:45 AM";
            this.Currenttime.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // BackgroundPanel
            // 
            this.BackgroundPanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BackgroundPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(16)))), ((int)(((byte)(36)))));
            this.BackgroundPanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            this.BackgroundPanel.BorderDashPattern = null;
            this.BackgroundPanel.BorderGradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(16)))), ((int)(((byte)(36)))));
            this.BackgroundPanel.BorderGradientStartColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(16)))), ((int)(((byte)(36)))));
            this.BackgroundPanel.BorderThickness = 2F;
            this.BackgroundPanel.Controls.Add(this.Campanel);
            this.BackgroundPanel.Controls.Add(this.AdminAccess);
            this.BackgroundPanel.Controls.Add(this.HeaderPanel);
            this.BackgroundPanel.Controls.Add(this.InfoPanel);
            this.BackgroundPanel.CornerRadiusBottomLeft = 0F;
            this.BackgroundPanel.CornerRadiusBottomRight = 0F;
            this.BackgroundPanel.CornerRadiusTopLeft = 0F;
            this.BackgroundPanel.CornerRadiusTopRight = 0F;
            this.BackgroundPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BackgroundPanel.EnableAcrylicEffect = false;
            this.BackgroundPanel.EnableMicaEffect = false;
            this.BackgroundPanel.EnableRippleEffect = false;
            this.BackgroundPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(16)))), ((int)(((byte)(36)))));
            this.BackgroundPanel.GradientColors = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(14)))), ((int)(((byte)(32))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(22)))), ((int)(((byte)(48))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(14)))), ((int)(((byte)(32)))))};
            this.BackgroundPanel.GradientPositions = new float[] {
        0F,
        0.5F,
        1F};
            this.BackgroundPanel.Location = new System.Drawing.Point(0, 0);
            this.BackgroundPanel.Name = "BackgroundPanel";
            this.BackgroundPanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
            this.BackgroundPanel.RippleAlpha = 50;
            this.BackgroundPanel.RippleAlphaDecrement = 3;
            this.BackgroundPanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BackgroundPanel.RippleMaxSize = 600F;
            this.BackgroundPanel.RippleSpeed = 15F;
            this.BackgroundPanel.ShowBorder = false;
            this.BackgroundPanel.Size = new System.Drawing.Size(1200, 749);
            this.BackgroundPanel.TabIndex = 10;
            this.BackgroundPanel.TabStop = true;
            this.BackgroundPanel.TrackSystemTheme = false;
            this.BackgroundPanel.UseBorderGradient = false;
            this.BackgroundPanel.UseMultiGradient = true;
            this.BackgroundPanel.UsePatternTexture = false;
            this.BackgroundPanel.UseRadialGradient = false;
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(16)))), ((int)(((byte)(36)))));
            this.HeaderPanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            this.HeaderPanel.BorderDashPattern = null;
            this.HeaderPanel.BorderGradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250)))));
            this.HeaderPanel.BorderGradientStartColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.HeaderPanel.BorderThickness = 2F;
            this.HeaderPanel.Controls.Add(this.siticoneShimmerLabel1);
            this.HeaderPanel.Controls.Add(this.Currenttime);
            this.HeaderPanel.CornerRadiusBottomLeft = 0F;
            this.HeaderPanel.CornerRadiusBottomRight = 0F;
            this.HeaderPanel.CornerRadiusTopLeft = 0F;
            this.HeaderPanel.CornerRadiusTopRight = 0F;
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.EnableAcrylicEffect = false;
            this.HeaderPanel.EnableMicaEffect = false;
            this.HeaderPanel.EnableRippleEffect = false;
            this.HeaderPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(24)))), ((int)(((byte)(60)))));
            this.HeaderPanel.GradientColors = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(24)))), ((int)(((byte)(60))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(30)))), ((int)(((byte)(72)))))};
            this.HeaderPanel.GradientPositions = new float[] {
        0F,
        1F};
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
            this.HeaderPanel.RippleAlpha = 50;
            this.HeaderPanel.RippleAlphaDecrement = 3;
            this.HeaderPanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.HeaderPanel.RippleMaxSize = 600F;
            this.HeaderPanel.RippleSpeed = 15F;
            this.HeaderPanel.ShowBorder = false;
            this.HeaderPanel.Size = new System.Drawing.Size(1200, 80);
            this.HeaderPanel.TabIndex = 11;
            this.HeaderPanel.TabStop = true;
            this.HeaderPanel.TrackSystemTheme = false;
            this.HeaderPanel.UseBorderGradient = false;
            this.HeaderPanel.UseMultiGradient = true;
            this.HeaderPanel.UsePatternTexture = false;
            this.HeaderPanel.UseRadialGradient = false;
            this.HeaderPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.HeaderPanel_Paint);
            // 
            // InfoPanel
            // 
            this.InfoPanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.InfoPanel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.InfoPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(16)))), ((int)(((byte)(36)))));
            this.InfoPanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            this.InfoPanel.BorderDashPattern = null;
            this.InfoPanel.BorderGradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.InfoPanel.BorderGradientStartColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.InfoPanel.BorderThickness = 2F;
            this.InfoPanel.Controls.Add(this.IpStripePanel);
            this.InfoPanel.Controls.Add(this.AttendanceStatusLbl);
            this.InfoPanel.Controls.Add(this.EmployeeName);
            this.InfoPanel.Controls.Add(this.EmpIdLbl);
            this.InfoPanel.Controls.Add(this.IpRulePanel);
            this.InfoPanel.Controls.Add(this.CapturefaceBtn);
            this.InfoPanel.Controls.Add(this.IpFooterPanel);
            this.InfoPanel.CornerRadiusBottomLeft = 14F;
            this.InfoPanel.CornerRadiusBottomRight = 14F;
            this.InfoPanel.CornerRadiusTopLeft = 14F;
            this.InfoPanel.CornerRadiusTopRight = 14F;
            this.InfoPanel.EnableAcrylicEffect = false;
            this.InfoPanel.EnableMicaEffect = false;
            this.InfoPanel.EnableRippleEffect = false;
            this.InfoPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(26)))));
            this.InfoPanel.GradientColors = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(26))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(18)))), ((int)(((byte)(34)))))};
            this.InfoPanel.GradientPositions = new float[] {
        0F,
        1F};
            this.InfoPanel.Location = new System.Drawing.Point(760, 190);
            this.InfoPanel.Name = "InfoPanel";
            this.InfoPanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
            this.InfoPanel.RippleAlpha = 50;
            this.InfoPanel.RippleAlphaDecrement = 3;
            this.InfoPanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.InfoPanel.RippleMaxSize = 600F;
            this.InfoPanel.RippleSpeed = 15F;
            this.InfoPanel.ShowBorder = true;
            this.InfoPanel.Size = new System.Drawing.Size(360, 389);
            this.InfoPanel.TabIndex = 13;
            this.InfoPanel.TabStop = true;
            this.InfoPanel.TrackSystemTheme = false;
            this.InfoPanel.UseBorderGradient = true;
            this.InfoPanel.UseMultiGradient = true;
            this.InfoPanel.UsePatternTexture = false;
            this.InfoPanel.UseRadialGradient = false;
            // 
            // IpStripePanel
            // 
            this.IpStripePanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.IpStripePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(26)))));
            this.IpStripePanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            this.IpStripePanel.BorderDashPattern = null;
            this.IpStripePanel.BorderGradientEndColor = System.Drawing.Color.Purple;
            this.IpStripePanel.BorderGradientStartColor = System.Drawing.Color.Blue;
            this.IpStripePanel.BorderThickness = 2F;
            this.IpStripePanel.CornerRadiusBottomLeft = 0F;
            this.IpStripePanel.CornerRadiusBottomRight = 0F;
            this.IpStripePanel.CornerRadiusTopLeft = 14F;
            this.IpStripePanel.CornerRadiusTopRight = 14F;
            this.IpStripePanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.IpStripePanel.EnableAcrylicEffect = false;
            this.IpStripePanel.EnableMicaEffect = false;
            this.IpStripePanel.EnableRippleEffect = false;
            this.IpStripePanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(79)))), ((int)(((byte)(168)))));
            this.IpStripePanel.GradientColors = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(79)))), ((int)(((byte)(168))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250))))),
        System.Drawing.Color.White,
        System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(174)))), ((int)(((byte)(250))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(79)))), ((int)(((byte)(168)))))};
            this.IpStripePanel.GradientPositions = new float[] {
        0F,
        0.25F,
        0.5F,
        0.75F,
        1F};
            this.IpStripePanel.Location = new System.Drawing.Point(2, 2);
            this.IpStripePanel.Name = "IpStripePanel";
            this.IpStripePanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
            this.IpStripePanel.RippleAlpha = 50;
            this.IpStripePanel.RippleAlphaDecrement = 3;
            this.IpStripePanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.IpStripePanel.RippleMaxSize = 600F;
            this.IpStripePanel.RippleSpeed = 15F;
            this.IpStripePanel.ShowBorder = false;
            this.IpStripePanel.Size = new System.Drawing.Size(355, 4);
            this.IpStripePanel.TabIndex = 20;
            this.IpStripePanel.TabStop = true;
            this.IpStripePanel.TrackSystemTheme = false;
            this.IpStripePanel.UseBorderGradient = false;
            this.IpStripePanel.UseMultiGradient = true;
            this.IpStripePanel.UsePatternTexture = false;
            this.IpStripePanel.UseRadialGradient = false;
            // 
            // AttendanceStatusLbl
            // 
            this.AttendanceStatusLbl.BackColor = System.Drawing.Color.Transparent;
            this.AttendanceStatusLbl.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AttendanceStatusLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.AttendanceStatusLbl.Location = new System.Drawing.Point(0, 42);
            this.AttendanceStatusLbl.Name = "AttendanceStatusLbl";
            this.AttendanceStatusLbl.Size = new System.Drawing.Size(360, 32);
            this.AttendanceStatusLbl.TabIndex = 6;
            this.AttendanceStatusLbl.Text = "●   AWAITING SCAN";
            this.AttendanceStatusLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // EmployeeName
            // 
            this.EmployeeName.BackColor = System.Drawing.Color.Transparent;
            this.EmployeeName.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmployeeName.ForeColor = System.Drawing.Color.White;
            this.EmployeeName.Location = new System.Drawing.Point(0, 84);
            this.EmployeeName.Name = "EmployeeName";
            this.EmployeeName.Size = new System.Drawing.Size(360, 60);
            this.EmployeeName.TabIndex = 2;
            this.EmployeeName.Text = "Ready to Scan";
            this.EmployeeName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // EmpIdLbl
            // 
            this.EmpIdLbl.BackColor = System.Drawing.Color.Transparent;
            this.EmpIdLbl.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmpIdLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.EmpIdLbl.Location = new System.Drawing.Point(0, 150);
            this.EmpIdLbl.Name = "EmpIdLbl";
            this.EmpIdLbl.Size = new System.Drawing.Size(360, 44);
            this.EmpIdLbl.TabIndex = 3;
            this.EmpIdLbl.Text = "EMPLOYEE ID   ─ ─ ─";
            this.EmpIdLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IpRulePanel
            // 
            this.IpRulePanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.IpRulePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(26)))));
            this.IpRulePanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            this.IpRulePanel.BorderDashPattern = null;
            this.IpRulePanel.BorderGradientEndColor = System.Drawing.Color.Purple;
            this.IpRulePanel.BorderGradientStartColor = System.Drawing.Color.Blue;
            this.IpRulePanel.BorderThickness = 2F;
            this.IpRulePanel.CornerRadiusBottomLeft = 0F;
            this.IpRulePanel.CornerRadiusBottomRight = 0F;
            this.IpRulePanel.CornerRadiusTopLeft = 0F;
            this.IpRulePanel.CornerRadiusTopRight = 0F;
            this.IpRulePanel.EnableAcrylicEffect = false;
            this.IpRulePanel.EnableMicaEffect = false;
            this.IpRulePanel.EnableRippleEffect = false;
            this.IpRulePanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.IpRulePanel.GradientColors = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))))};
            this.IpRulePanel.GradientPositions = new float[] {
        0F,
        0.25F,
        0.5F,
        0.75F,
        1F};
            this.IpRulePanel.Location = new System.Drawing.Point(20, 233);
            this.IpRulePanel.Name = "IpRulePanel";
            this.IpRulePanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
            this.IpRulePanel.RippleAlpha = 50;
            this.IpRulePanel.RippleAlphaDecrement = 3;
            this.IpRulePanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.IpRulePanel.RippleMaxSize = 600F;
            this.IpRulePanel.RippleSpeed = 15F;
            this.IpRulePanel.ShowBorder = false;
            this.IpRulePanel.Size = new System.Drawing.Size(320, 1);
            this.IpRulePanel.TabIndex = 21;
            this.IpRulePanel.TabStop = true;
            this.IpRulePanel.TrackSystemTheme = false;
            this.IpRulePanel.UseBorderGradient = false;
            this.IpRulePanel.UseMultiGradient = true;
            this.IpRulePanel.UsePatternTexture = false;
            this.IpRulePanel.UseRadialGradient = false;
            // 
            // CapturefaceBtn
            // 
            this.CapturefaceBtn.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.CapturefaceBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(13)))), ((int)(((byte)(26)))));
            this.CapturefaceBtn.BorderGradientColors = new System.Drawing.Color[0];
            this.CapturefaceBtn.DisabledGradientColors = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))))};
            this.CapturefaceBtn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CapturefaceBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(13)))), ((int)(((byte)(28)))));
            this.CapturefaceBtn.GradientColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(244)))), ((int)(((byte)(255)))))};
            this.CapturefaceBtn.Image = ((System.Drawing.Image)(resources.GetObject("CapturefaceBtn.Image")));
            this.CapturefaceBtn.ImageOffset = new System.Drawing.Point(28, 0);
            this.CapturefaceBtn.ImageSize = new System.Drawing.Size(24, 24);
            this.CapturefaceBtn.Location = new System.Drawing.Point(36, 251);
            this.CapturefaceBtn.Name = "CapturefaceBtn";
            this.CapturefaceBtn.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.CapturefaceBtn.Size = new System.Drawing.Size(288, 52);
            this.CapturefaceBtn.SpringBounceAmount = 1.01F;
            this.CapturefaceBtn.SpringBounceEffect = true;
            this.CapturefaceBtn.SpringEffectSpeed = 8;
            this.CapturefaceBtn.TabIndex = 5;
            this.CapturefaceBtn.Text = "   SCAN FACE";
            this.CapturefaceBtn.Click += new System.EventHandler(this.CapturefaceBtn_Click);
            // 
            // IpFooterPanel
            // 
            this.IpFooterPanel.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.IpFooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(10)))), ((int)(((byte)(20)))));
            this.IpFooterPanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            this.IpFooterPanel.BorderDashPattern = null;
            this.IpFooterPanel.BorderGradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.IpFooterPanel.BorderGradientStartColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.IpFooterPanel.BorderThickness = 2F;
            this.IpFooterPanel.Controls.Add(this.IpFooterLabel);
            this.IpFooterPanel.CornerRadiusBottomLeft = 14F;
            this.IpFooterPanel.CornerRadiusBottomRight = 14F;
            this.IpFooterPanel.CornerRadiusTopLeft = 0F;
            this.IpFooterPanel.CornerRadiusTopRight = 0F;
            this.IpFooterPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.IpFooterPanel.EnableAcrylicEffect = false;
            this.IpFooterPanel.EnableMicaEffect = false;
            this.IpFooterPanel.EnableRippleEffect = false;
            this.IpFooterPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(10)))), ((int)(((byte)(20)))));
            this.IpFooterPanel.GradientColors = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(10)))), ((int)(((byte)(20))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))))};
            this.IpFooterPanel.GradientPositions = new float[] {
        0F,
        1F};
            this.IpFooterPanel.Location = new System.Drawing.Point(2, 343);
            this.IpFooterPanel.Name = "IpFooterPanel";
            this.IpFooterPanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
            this.IpFooterPanel.RippleAlpha = 50;
            this.IpFooterPanel.RippleAlphaDecrement = 3;
            this.IpFooterPanel.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.IpFooterPanel.RippleMaxSize = 600F;
            this.IpFooterPanel.RippleSpeed = 15F;
            this.IpFooterPanel.ShowBorder = true;
            this.IpFooterPanel.Size = new System.Drawing.Size(355, 44);
            this.IpFooterPanel.TabIndex = 22;
            this.IpFooterPanel.TabStop = true;
            this.IpFooterPanel.TrackSystemTheme = false;
            this.IpFooterPanel.UseBorderGradient = false;
            this.IpFooterPanel.UseMultiGradient = true;
            this.IpFooterPanel.UsePatternTexture = false;
            this.IpFooterPanel.UseRadialGradient = false;
            this.IpFooterPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.IpFooterPanel_Paint);
            // 
            // IpFooterLabel
            // 
            this.IpFooterLabel.BackColor = System.Drawing.Color.Transparent;
            this.IpFooterLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.IpFooterLabel.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IpFooterLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.IpFooterLabel.Location = new System.Drawing.Point(2, 2);
            this.IpFooterLabel.Name = "IpFooterLabel";
            this.IpFooterLabel.Size = new System.Drawing.Size(350, 40);
            this.IpFooterLabel.TabIndex = 0;
            this.IpFooterLabel.Text = "SYSTEM READY   ·   FACE KIOSK ";
            this.IpFooterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Facerecognitionkioskmode
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(16)))), ((int)(((byte)(36)))));
            this.ClientSize = new System.Drawing.Size(1200, 749);
            this.Controls.Add(this.BackgroundPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimumSize = new System.Drawing.Size(1200, 718);
            this.Name = "Facerecognitionkioskmode";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Face Recognition Kiosk";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Facerecognitionkioskmode_Load);
            this.BackgroundPanel.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            this.InfoPanel.ResumeLayout(false);
            this.IpFooterPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // ── Original fields ────────────────────────────────────────────────
        private SiticoneNetFrameworkUI.SiticoneShimmerLabel siticoneShimmerLabel1;
        private SiticoneNetFrameworkUI.SiticonePanel Campanel;
        private System.Windows.Forms.Timer Timer123;
        private SiticoneNetFrameworkUI.SiticoneLinkedLabel AdminAccess;
        private SiticoneNetFrameworkUI.SiticoneLabel Currenttime;
        private SiticoneNetFrameworkUI.SiticonePanel BackgroundPanel;
        private SiticoneNetFrameworkUI.SiticonePanel HeaderPanel;
        private SiticoneNetFrameworkUI.SiticonePanel InfoPanel;
        private SiticoneNetFrameworkUI.SiticoneGradientButton CapturefaceBtn;
        private SiticoneNetFrameworkUI.SiticoneLabel EmployeeName;
        private SiticoneNetFrameworkUI.SiticoneLabel EmpIdLbl;
        private SiticoneNetFrameworkUI.SiticoneLabel AttendanceStatusLbl;

        // ── New v3 fields ──────────────────────────────────────────────────
        private SiticoneNetFrameworkUI.SiticonePanel IpStripePanel;
        private SiticoneNetFrameworkUI.SiticonePanel IpRulePanel;
        private SiticoneNetFrameworkUI.SiticonePanel IpFooterPanel;
        private SiticoneNetFrameworkUI.SiticoneLabel IpFooterLabel;
    }
}