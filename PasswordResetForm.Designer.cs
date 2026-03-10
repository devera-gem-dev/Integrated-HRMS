//namespace Siticone_hrms
//{
//    partial class PasswordResetForm
//    {
//        private System.ComponentModel.IContainer components = null;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        private void InitializeComponent()
//        {
//            this.pnlMain = new System.Windows.Forms.Panel();
//            this.lblTitle = new System.Windows.Forms.Label();
//            this.lblEmailDisplay = new System.Windows.Forms.Label();
//            this.lblInstruction = new System.Windows.Forms.Label();
//            this.pnlOTPVerification = new System.Windows.Forms.Panel();
//            this.lblOTPInstruction = new System.Windows.Forms.Label();
//            this.txtOTP = new System.Windows.Forms.TextBox();
//            this.btnVerifyOTP = new System.Windows.Forms.Button();
//            this.pnlPasswordReset = new System.Windows.Forms.Panel();
//            this.lblNewPassword = new System.Windows.Forms.Label();
//            this.txtNewPassword = new System.Windows.Forms.TextBox();
//            this.lblConfirmPassword = new System.Windows.Forms.Label();
//            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
//            this.lblPasswordRequirements = new System.Windows.Forms.Label();
//            this.btnResetPassword = new System.Windows.Forms.Button();
//            this.btnCancel = new System.Windows.Forms.Button();
//            this.pnlMain.SuspendLayout();
//            this.pnlOTPVerification.SuspendLayout();
//            this.pnlPasswordReset.SuspendLayout();
//            this.SuspendLayout();
//            // 
//            // pnlMain
//            // 
//            this.pnlMain.BackColor = System.Drawing.Color.White;
//            this.pnlMain.Controls.Add(this.lblTitle);
//            this.pnlMain.Controls.Add(this.lblEmailDisplay);
//            this.pnlMain.Controls.Add(this.lblInstruction);
//            this.pnlMain.Controls.Add(this.pnlOTPVerification);
//            this.pnlMain.Controls.Add(this.pnlPasswordReset);
//            this.pnlMain.Controls.Add(this.btnCancel);
//            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.pnlMain.Location = new System.Drawing.Point(0, 0);
//            this.pnlMain.Name = "pnlMain";
//            this.pnlMain.Padding = new System.Windows.Forms.Padding(30);
//            this.pnlMain.Size = new System.Drawing.Size(500, 550);
//            this.pnlMain.TabIndex = 0;
//            // 
//            // lblTitle
//            // 
//            this.lblTitle.AutoSize = true;
//            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
//            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
//            this.lblTitle.Location = new System.Drawing.Point(30, 30);
//            this.lblTitle.Name = "lblTitle";
//            this.lblTitle.Size = new System.Drawing.Size(197, 32);
//            this.lblTitle.TabIndex = 0;
//            this.lblTitle.Text = "Reset Password";
//            // 
//            // lblEmailDisplay
//            // 
//            this.lblEmailDisplay.AutoSize = true;
//            this.lblEmailDisplay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
//            this.lblEmailDisplay.ForeColor = System.Drawing.Color.Gray;
//            this.lblEmailDisplay.Location = new System.Drawing.Point(30, 70);
//            this.lblEmailDisplay.Name = "lblEmailDisplay";
//            this.lblEmailDisplay.Size = new System.Drawing.Size(120, 17);
//            this.lblEmailDisplay.TabIndex = 1;
//            this.lblEmailDisplay.Text = "Account: owner@...";
//            // 
//            // lblInstruction
//            // 
//            this.lblInstruction.AutoSize = true;
//            this.lblInstruction.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
//            this.lblInstruction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
//            this.lblInstruction.Location = new System.Drawing.Point(30, 100);
//            this.lblInstruction.Name = "lblInstruction";
//            this.lblInstruction.Size = new System.Drawing.Size(260, 20);
//            this.lblInstruction.TabIndex = 2;
//            this.lblInstruction.Text = "Step 1: Verify your identity with 2FA";
//            // 
//            // pnlOTPVerification
//            // 
//            this.pnlOTPVerification.Controls.Add(this.lblOTPInstruction);
//            this.pnlOTPVerification.Controls.Add(this.txtOTP);
//            this.pnlOTPVerification.Controls.Add(this.btnVerifyOTP);
//            this.pnlOTPVerification.Location = new System.Drawing.Point(30, 140);
//            this.pnlOTPVerification.Name = "pnlOTPVerification";
//            this.pnlOTPVerification.Size = new System.Drawing.Size(440, 180);
//            this.pnlOTPVerification.TabIndex = 3;
//            // 
//            // lblOTPInstruction
//            // 
//            this.lblOTPInstruction.AutoSize = true;
//            this.lblOTPInstruction.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
//            this.lblOTPInstruction.ForeColor = System.Drawing.Color.Gray;
//            this.lblOTPInstruction.Location = new System.Drawing.Point(0, 10);
//            this.lblOTPInstruction.Name = "lblOTPInstruction";
//            this.lblOTPInstruction.Size = new System.Drawing.Size(312, 17);
//            this.lblOTPInstruction.TabIndex = 0;
//            this.lblOTPInstruction.Text = "Enter the 6-digit code from your authenticator app";
//            // 
//            // txtOTP
//            // 
//            this.txtOTP.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
//            this.txtOTP.Location = new System.Drawing.Point(0, 45);
//            this.txtOTP.MaxLength = 6;
//            this.txtOTP.Name = "txtOTP";
//            this.txtOTP.Size = new System.Drawing.Size(200, 33);
//            this.txtOTP.TabIndex = 1;
//            this.txtOTP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
//            // 
//            // btnVerifyOTP
//            // 
//            this.btnVerifyOTP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
//            this.btnVerifyOTP.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnVerifyOTP.FlatAppearance.BorderSize = 0;
//            this.btnVerifyOTP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnVerifyOTP.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
//            this.btnVerifyOTP.ForeColor = System.Drawing.Color.White;
//            this.btnVerifyOTP.Location = new System.Drawing.Point(0, 100);
//            this.btnVerifyOTP.Name = "btnVerifyOTP";
//            this.btnVerifyOTP.Size = new System.Drawing.Size(200, 45);
//            this.btnVerifyOTP.TabIndex = 2;
//            this.btnVerifyOTP.Text = "Verify Code";
//            this.btnVerifyOTP.UseVisualStyleBackColor = false;
//            // 
//            // pnlPasswordReset
//            // 
//            this.pnlPasswordReset.Controls.Add(this.lblNewPassword);
//            this.pnlPasswordReset.Controls.Add(this.txtNewPassword);
//            this.pnlPasswordReset.Controls.Add(this.lblConfirmPassword);
//            this.pnlPasswordReset.Controls.Add(this.txtConfirmPassword);
//            this.pnlPasswordReset.Controls.Add(this.lblPasswordRequirements);
//            this.pnlPasswordReset.Controls.Add(this.btnResetPassword);
//            this.pnlPasswordReset.Location = new System.Drawing.Point(30, 140);
//            this.pnlPasswordReset.Name = "pnlPasswordReset";
//            this.pnlPasswordReset.Size = new System.Drawing.Size(440, 300);
//            this.pnlPasswordReset.TabIndex = 4;
//            this.pnlPasswordReset.Visible = false;
//            // 
//            // lblNewPassword
//            // 
//            this.lblNewPassword.AutoSize = true;
//            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
//            this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
//            this.lblNewPassword.Location = new System.Drawing.Point(0, 10);
//            this.lblNewPassword.Name = "lblNewPassword";
//            this.lblNewPassword.Size = new System.Drawing.Size(96, 17);
//            this.lblNewPassword.TabIndex = 0;
//            this.lblNewPassword.Text = "New Password:";
//            // 
//            // txtNewPassword
//            // 
//            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
//            this.txtNewPassword.Location = new System.Drawing.Point(0, 35);
//            this.txtNewPassword.Name = "txtNewPassword";
//            this.txtNewPassword.Size = new System.Drawing.Size(350, 27);
//            this.txtNewPassword.TabIndex = 1;
//            this.txtNewPassword.UseSystemPasswordChar = true;
//            // 
//            // lblConfirmPassword
//            // 
//            this.lblConfirmPassword.AutoSize = true;
//            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
//            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
//            this.lblConfirmPassword.Location = new System.Drawing.Point(0, 80);
//            this.lblConfirmPassword.Name = "lblConfirmPassword";
//            this.lblConfirmPassword.Size = new System.Drawing.Size(120, 17);
//            this.lblConfirmPassword.TabIndex = 2;
//            this.lblConfirmPassword.Text = "Confirm Password:";
//            // 
//            // txtConfirmPassword
//            // 
//            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
//            this.txtConfirmPassword.Location = new System.Drawing.Point(0, 105);
//            this.txtConfirmPassword.Name = "txtConfirmPassword";
//            this.txtConfirmPassword.Size = new System.Drawing.Size(350, 27);
//            this.txtConfirmPassword.TabIndex = 3;
//            this.txtConfirmPassword.UseSystemPasswordChar = true;
//            // 
//            // lblPasswordRequirements
//            // 
//            this.lblPasswordRequirements.AutoSize = true;
//            this.lblPasswordRequirements.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
//            this.lblPasswordRequirements.ForeColor = System.Drawing.Color.Gray;
//            this.lblPasswordRequirements.Location = new System.Drawing.Point(0, 145);
//            this.lblPasswordRequirements.Name = "lblPasswordRequirements";
//            this.lblPasswordRequirements.Size = new System.Drawing.Size(340, 52);
//            this.lblPasswordRequirements.TabIndex = 4;
//            this.lblPasswordRequirements.Text = "Password requirements:\r\n• At least 8 characters long\r\n• Contains uppercase and lowercase letters\r\n• Contains at least one number";
//            // 
//            // btnResetPassword
//            // 
//            this.btnResetPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
//            this.btnResetPassword.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnResetPassword.FlatAppearance.BorderSize = 0;
//            this.btnResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnResetPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
//            this.btnResetPassword.ForeColor = System.Drawing.Color.White;
//            this.btnResetPassword.Location = new System.Drawing.Point(0, 220);
//            this.btnResetPassword.Name = "btnResetPassword";
//            this.btnResetPassword.Size = new System.Drawing.Size(200, 45);
//            this.btnResetPassword.TabIndex = 5;
//            this.btnResetPassword.Text = "Reset Password";
//            this.btnResetPassword.UseVisualStyleBackColor = false;
//            // 
//            // btnCancel
//            // 
//            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
//            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnCancel.FlatAppearance.BorderSize = 0;
//            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
//            this.btnCancel.ForeColor = System.Drawing.Color.White;
//            this.btnCancel.Location = new System.Drawing.Point(30, 470);
//            this.btnCancel.Name = "btnCancel";
//            this.btnCancel.Size = new System.Drawing.Size(150, 45);
//            this.btnCancel.TabIndex = 5;
//            this.btnCancel.Text = "Cancel";
//            this.btnCancel.UseVisualStyleBackColor = false;
//            // 
//            // PasswordResetForm
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(500, 550);
//            this.Controls.Add(this.pnlMain);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.MinimizeBox = false;
//            this.Name = "PasswordResetForm";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
//            this.Text = "Reset Password - Siticone HRMS";
//            this.pnlMain.ResumeLayout(false);
//            this.pnlMain.PerformLayout();
//            this.pnlOTPVerification.ResumeLayout(false);
//            this.pnlOTPVerification.PerformLayout();
//            this.pnlPasswordReset.ResumeLayout(false);
//            this.pnlPasswordReset.PerformLayout();
//            this.ResumeLayout(false);
//        }

//        #endregion

//        private System.Windows.Forms.Panel pnlMain;
//        private System.Windows.Forms.Label lblTitle;
//        private System.Windows.Forms.Label lblEmailDisplay;
//        private System.Windows.Forms.Label lblInstruction;
//        private System.Windows.Forms.Panel pnlOTPVerification;
//        private System.Windows.Forms.Label lblOTPInstruction;
//        private System.Windows.Forms.TextBox txtOTP;
//        private System.Windows.Forms.Button btnVerifyOTP;
//        private System.Windows.Forms.Panel pnlPasswordReset;
//        private System.Windows.Forms.Label lblNewPassword;
//        private System.Windows.Forms.TextBox txtNewPassword;
//        private System.Windows.Forms.Label lblConfirmPassword;
//        private System.Windows.Forms.TextBox txtConfirmPassword;
//        private System.Windows.Forms.Label lblPasswordRequirements;
//        private System.Windows.Forms.Button btnResetPassword;
//        private System.Windows.Forms.Button btnCancel;
//    }
//}


using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Siticone_hrms
{
    partial class PasswordResetForm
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

            // ── Panels ────────────────────────────────────────────────────────
            this.pnlLeft = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.pnlRight = new Guna.UI2.WinForms.Guna2GradientPanel();

            // ── Right-panel controls ──────────────────────────────────────────
            this.btnClose = new System.Windows.Forms.Button();
            this.lblStepBadge = new System.Windows.Forms.Label();
            this.lblMainHeading = new System.Windows.Forms.Label();
            this.lblSubHeading = new System.Windows.Forms.Label();
            this.lblEmailDisplay = new System.Windows.Forms.Label();

            // Verification panel
            this.pnlVerification = new System.Windows.Forms.Panel();
            this.lblOTPInstruction = new System.Windows.Forms.Label();
            this.txtOTP = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnVerifyOTP = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lblEmailCode = new System.Windows.Forms.Label();
            this.btnSendEmailCode = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lblEmailStatus = new System.Windows.Forms.Label();

            // Password reset panel
            this.pnlPasswordReset = new System.Windows.Forms.Panel();
            this.lblNewPasswordCap = new System.Windows.Forms.Label();
            this.txtNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblConfirmPasswordCap = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPasswordReqs = new System.Windows.Forms.Label();
            this.btnResetPassword = new Guna.UI2.WinForms.Guna2GradientButton();

            this.btnCancel = new Guna.UI2.WinForms.Guna2GradientButton();

            // Suspend
            this.pnlRight.SuspendLayout();
            this.pnlVerification.SuspendLayout();
            this.pnlPasswordReset.SuspendLayout();
            this.SuspendLayout();

            // ─────────────────────────────────────────────────────────────────
            //  pnlLeft  (dark blue, 280 × 560)
            // ─────────────────────────────────────────────────────────────────
            this.pnlLeft.BackColor = Color.FromArgb(4, 6, 16);
            this.pnlLeft.FillColor = Color.FromArgb(4, 6, 16);
            this.pnlLeft.FillColor2 = Color.FromArgb(8, 18, 44);
            this.pnlLeft.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.pnlLeft.Dock = DockStyle.Left;
            this.pnlLeft.Size = new Size(280, 560);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.TabIndex = 0;
            // Paint hooked in code-behind (PnlLeft_Paint)

            // ─────────────────────────────────────────────────────────────────
            //  pnlRight  (light grey, fills remainder)
            // ─────────────────────────────────────────────────────────────────
            this.pnlRight.FillColor = Color.FromArgb(247, 248, 252);
            this.pnlRight.FillColor2 = Color.FromArgb(242, 244, 250);
            this.pnlRight.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.pnlRight.Dock = DockStyle.Fill;
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.TabIndex = 1;
            this.pnlRight.Padding = new Padding(0, 3, 0, 0); // leaves room for accent stripe
            // Paint hooked in code-behind (PnlRight_Paint)

            // ─────────────────────────────────────────────────────────────────
            //  btnClose  (top-right ✕)
            // ─────────────────────────────────────────────────────────────────
            this.btnClose.BackColor = Color.FromArgb(247, 248, 252);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 230, 230);
            this.btnClose.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            this.btnClose.ForeColor = Color.FromArgb(200, 45, 45);
            this.btnClose.Cursor = Cursors.Hand;
            this.btnClose.Text = "✕";
            this.btnClose.Size = new Size(28, 28);
            this.btnClose.Location = new Point(512, 15);
            this.btnClose.Name = "btnClose";
            this.btnClose.TabIndex = 99;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += BtnCancel_Click;

            // ─────────────────────────────────────────────────────────────────
            //  Step badge  (e.g. "STEP 1 OF 2")
            // ─────────────────────────────────────────────────────────────────
            this.lblStepBadge.BackColor = Color.FromArgb(247, 248, 252);
            this.lblStepBadge.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            this.lblStepBadge.ForeColor = Color.FromArgb(24, 116, 204);
            this.lblStepBadge.Text = "STEP 1 OF 2";
            this.lblStepBadge.Location = new Point(48, 48);
            this.lblStepBadge.Size = new Size(450, 18);
            this.lblStepBadge.Name = "lblStepBadge";
            this.lblStepBadge.TabIndex = 10;

            // ─────────────────────────────────────────────────────────────────
            //  Main heading
            // ─────────────────────────────────────────────────────────────────
            this.lblMainHeading.BackColor = Color.FromArgb(247, 248, 252);
            this.lblMainHeading.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
            this.lblMainHeading.ForeColor = Color.FromArgb(10, 10, 20);
            this.lblMainHeading.Text = "Verify Your Identity";
            this.lblMainHeading.Location = new Point(46, 68);
            this.lblMainHeading.Size = new Size(450, 40);
            this.lblMainHeading.Name = "lblMainHeading";
            this.lblMainHeading.TabIndex = 11;

            // ─────────────────────────────────────────────────────────────────
            //  Sub heading
            // ─────────────────────────────────────────────────────────────────
            this.lblSubHeading.BackColor = Color.FromArgb(247, 248, 252);
            this.lblSubHeading.Font = new Font("Segoe UI", 9.5f);
            this.lblSubHeading.ForeColor = Color.FromArgb(145, 145, 160);
            this.lblSubHeading.Text = "Confirm it's you before resetting your password.";
            this.lblSubHeading.Location = new Point(48, 110);
            this.lblSubHeading.Size = new Size(450, 22);
            this.lblSubHeading.Name = "lblSubHeading";
            this.lblSubHeading.TabIndex = 12;

            // ─────────────────────────────────────────────────────────────────
            //  Email display (masked)
            // ─────────────────────────────────────────────────────────────────
            this.lblEmailDisplay.BackColor = Color.FromArgb(247, 248, 252);
            this.lblEmailDisplay.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            this.lblEmailDisplay.ForeColor = Color.FromArgb(85, 85, 105);
            this.lblEmailDisplay.Text = "o***@gmail.com";
            this.lblEmailDisplay.Location = new Point(48, 138);
            this.lblEmailDisplay.Size = new Size(450, 18);
            this.lblEmailDisplay.Name = "lblEmailDisplay";
            this.lblEmailDisplay.TabIndex = 13;

            // ─────────────────────────────────────────────────────────────────
            //  pnlVerification  (OTP entry)
            // ─────────────────────────────────────────────────────────────────
            this.pnlVerification.BackColor = Color.Transparent;
            this.pnlVerification.Location = new Point(48, 162);
            this.pnlVerification.Size = new Size(450, 270);
            this.pnlVerification.Name = "pnlVerification";
            this.pnlVerification.TabIndex = 20;

            //  lblOTPInstruction
            this.lblOTPInstruction.BackColor = Color.Transparent;
            this.lblOTPInstruction.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            this.lblOTPInstruction.ForeColor = Color.FromArgb(85, 85, 105);
            this.lblOTPInstruction.Text = "VERIFICATION CODE";
            this.lblOTPInstruction.Location = new Point(0, 0);
            this.lblOTPInstruction.Size = new Size(450, 16);
            this.lblOTPInstruction.Name = "lblOTPInstruction";
            this.lblOTPInstruction.TabIndex = 0;

            //  txtOTP
            this.txtOTP.Animated = true;
            this.txtOTP.BackColor = Color.FromArgb(247, 248, 252);
            this.txtOTP.BorderRadius = 10;
            this.txtOTP.Cursor = Cursors.IBeam;
            this.txtOTP.DefaultText = "";
            this.txtOTP.FocusedState.BorderColor = Color.FromArgb(24, 116, 204);
            this.txtOTP.HoverState.BorderColor = Color.FromArgb(190, 210, 235);
            this.txtOTP.Font = new Font("Consolas", 18f, FontStyle.Bold);
            this.txtOTP.ForeColor = Color.FromArgb(20, 20, 40);
            this.txtOTP.PlaceholderText = "• • • • • •";
            this.txtOTP.PlaceholderForeColor = Color.FromArgb(185, 185, 200);
            this.txtOTP.MaxLength = 6;
            this.txtOTP.TextAlign = HorizontalAlignment.Center;
            this.txtOTP.Location = new Point(0, 22);
            this.txtOTP.Size = new Size(220, 52);
            this.txtOTP.SelectedText = "";
            this.txtOTP.Name = "txtOTP";
            this.txtOTP.TabIndex = 1;

            //  btnVerifyOTP
            this.btnVerifyOTP.Animated = true;
            this.btnVerifyOTP.BorderRadius = 10;
            this.btnVerifyOTP.FillColor = Color.FromArgb(15, 79, 168);
            this.btnVerifyOTP.FillColor2 = Color.FromArgb(42, 143, 224);
            this.btnVerifyOTP.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.btnVerifyOTP.HoverState.FillColor = Color.FromArgb(10, 60, 140);
            this.btnVerifyOTP.HoverState.FillColor2 = Color.FromArgb(24, 116, 204);
            this.btnVerifyOTP.PressedColor = Color.FromArgb(8, 45, 110);
            this.btnVerifyOTP.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.btnVerifyOTP.ForeColor = Color.White;
            this.btnVerifyOTP.Text = "Verify Code →";
            this.btnVerifyOTP.Cursor = Cursors.Hand;
            this.btnVerifyOTP.Location = new Point(0, 88);
            this.btnVerifyOTP.Size = new Size(220, 44);
            this.btnVerifyOTP.Name = "btnVerifyOTP";
            this.btnVerifyOTP.TabIndex = 2;

            //  lblEmailCode  ("Email me the code instead")
            this.lblEmailCode.BackColor = Color.Transparent;
            this.lblEmailCode.Font = new Font("Segoe UI", 9f);
            this.lblEmailCode.ForeColor = Color.FromArgb(24, 116, 204);
            this.lblEmailCode.Text = "📧  Email me the code instead";
            this.lblEmailCode.Location = new Point(0, 146);
            this.lblEmailCode.Size = new Size(300, 22);
            this.lblEmailCode.Name = "lblEmailCode";
            this.lblEmailCode.TabIndex = 3;
            this.lblEmailCode.Cursor = Cursors.Hand;

            //  btnSendEmailCode  (small secondary button beside the link)
            this.btnSendEmailCode.BorderRadius = 8;
            this.btnSendEmailCode.FillColor = Color.FromArgb(232, 240, 255);
            this.btnSendEmailCode.FillColor2 = Color.FromArgb(220, 232, 255);
            this.btnSendEmailCode.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnSendEmailCode.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            this.btnSendEmailCode.ForeColor = Color.FromArgb(15, 79, 168);
            this.btnSendEmailCode.Text = "SEND";
            this.btnSendEmailCode.Cursor = Cursors.Hand;
            this.btnSendEmailCode.Location = new Point(308, 143);
            this.btnSendEmailCode.Size = new Size(60, 26);
            this.btnSendEmailCode.Name = "btnSendEmailCode";
            this.btnSendEmailCode.TabIndex = 4;

            //  lblEmailStatus  (success / error feedback)
            this.lblEmailStatus.BackColor = Color.Transparent;
            this.lblEmailStatus.Font = new Font("Segoe UI", 8f);
            this.lblEmailStatus.ForeColor = Color.FromArgb(34, 139, 34);
            this.lblEmailStatus.Text = "";
            this.lblEmailStatus.Location = new Point(0, 178);
            this.lblEmailStatus.Size = new Size(450, 36);
            this.lblEmailStatus.Name = "lblEmailStatus";
            this.lblEmailStatus.TabIndex = 5;
            this.lblEmailStatus.Visible = false;

            // Add controls to pnlVerification
            this.pnlVerification.Controls.AddRange(new Control[] {
                this.lblOTPInstruction,
                this.txtOTP,
                this.btnVerifyOTP,
                this.lblEmailCode,
                this.btnSendEmailCode,
                this.lblEmailStatus
            });

            // ─────────────────────────────────────────────────────────────────
            //  pnlPasswordReset
            // ─────────────────────────────────────────────────────────────────
            this.pnlPasswordReset.BackColor = Color.Transparent;
            this.pnlPasswordReset.Location = new Point(48, 162);
            this.pnlPasswordReset.Size = new Size(450, 300);
            this.pnlPasswordReset.Name = "pnlPasswordReset";
            this.pnlPasswordReset.TabIndex = 21;
            this.pnlPasswordReset.Visible = false;

            //  lblNewPasswordCap
            this.lblNewPasswordCap.BackColor = Color.Transparent;
            this.lblNewPasswordCap.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            this.lblNewPasswordCap.ForeColor = Color.FromArgb(85, 85, 105);
            this.lblNewPasswordCap.Text = "NEW PASSWORD";
            this.lblNewPasswordCap.Location = new Point(0, 0);
            this.lblNewPasswordCap.Size = new Size(200, 16);
            this.lblNewPasswordCap.Name = "lblNewPasswordCap";
            this.lblNewPasswordCap.TabIndex = 0;

            //  txtNewPassword
            this.txtNewPassword.Animated = true;
            this.txtNewPassword.BackColor = Color.FromArgb(247, 248, 252);
            this.txtNewPassword.BorderRadius = 10;
            this.txtNewPassword.Cursor = Cursors.IBeam;
            this.txtNewPassword.DefaultText = "";
            this.txtNewPassword.FocusedState.BorderColor = Color.FromArgb(24, 116, 204);
            this.txtNewPassword.HoverState.BorderColor = Color.FromArgb(190, 210, 235);
            this.txtNewPassword.Font = new Font("Segoe UI", 10f);
            this.txtNewPassword.ForeColor = Color.FromArgb(20, 20, 40);
            this.txtNewPassword.PlaceholderText = "Enter new password";
            this.txtNewPassword.PlaceholderForeColor = Color.FromArgb(185, 185, 200);
            this.txtNewPassword.UseSystemPasswordChar = true;
            this.txtNewPassword.Location = new Point(0, 18);
            this.txtNewPassword.Size = new Size(450, 46);
            this.txtNewPassword.SelectedText = "";
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.TabIndex = 1;

            //  lblConfirmPasswordCap
            this.lblConfirmPasswordCap.BackColor = Color.Transparent;
            this.lblConfirmPasswordCap.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            this.lblConfirmPasswordCap.ForeColor = Color.FromArgb(85, 85, 105);
            this.lblConfirmPasswordCap.Text = "CONFIRM PASSWORD";
            this.lblConfirmPasswordCap.Location = new Point(0, 74);
            this.lblConfirmPasswordCap.Size = new Size(200, 16);
            this.lblConfirmPasswordCap.Name = "lblConfirmPasswordCap";
            this.lblConfirmPasswordCap.TabIndex = 2;

            //  txtConfirmPassword
            this.txtConfirmPassword.Animated = true;
            this.txtConfirmPassword.BackColor = Color.FromArgb(247, 248, 252);
            this.txtConfirmPassword.BorderRadius = 10;
            this.txtConfirmPassword.Cursor = Cursors.IBeam;
            this.txtConfirmPassword.DefaultText = "";
            this.txtConfirmPassword.FocusedState.BorderColor = Color.FromArgb(24, 116, 204);
            this.txtConfirmPassword.HoverState.BorderColor = Color.FromArgb(190, 210, 235);
            this.txtConfirmPassword.Font = new Font("Segoe UI", 10f);
            this.txtConfirmPassword.ForeColor = Color.FromArgb(20, 20, 40);
            this.txtConfirmPassword.PlaceholderText = "Confirm new password";
            this.txtConfirmPassword.PlaceholderForeColor = Color.FromArgb(185, 185, 200);
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.Location = new Point(0, 92);
            this.txtConfirmPassword.Size = new Size(450, 46);
            this.txtConfirmPassword.SelectedText = "";
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.TabIndex = 3;

            //  lblPasswordReqs
            this.lblPasswordReqs.BackColor = Color.Transparent;
            this.lblPasswordReqs.Font = new Font("Segoe UI", 7.5f);
            this.lblPasswordReqs.ForeColor = Color.FromArgb(160, 160, 175);
            this.lblPasswordReqs.Text =
                "• At least 8 characters   • Uppercase & lowercase letters   • At least one number";
            this.lblPasswordReqs.Location = new Point(0, 148);
            this.lblPasswordReqs.Size = new Size(450, 18);
            this.lblPasswordReqs.Name = "lblPasswordReqs";
            this.lblPasswordReqs.TabIndex = 4;

            //  btnResetPassword
            this.btnResetPassword.Animated = true;
            this.btnResetPassword.BorderRadius = 10;
            this.btnResetPassword.FillColor = Color.FromArgb(15, 79, 168);
            this.btnResetPassword.FillColor2 = Color.FromArgb(42, 143, 224);
            this.btnResetPassword.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.btnResetPassword.HoverState.FillColor = Color.FromArgb(10, 60, 140);
            this.btnResetPassword.HoverState.FillColor2 = Color.FromArgb(24, 116, 204);
            this.btnResetPassword.PressedColor = Color.FromArgb(8, 45, 110);
            this.btnResetPassword.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            this.btnResetPassword.ForeColor = Color.White;
            this.btnResetPassword.Text = "Reset Password";
            this.btnResetPassword.Cursor = Cursors.Hand;
            this.btnResetPassword.Location = new Point(0, 178);
            this.btnResetPassword.Size = new Size(450, 48);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.TabIndex = 5;

            // Add controls to pnlPasswordReset
            this.pnlPasswordReset.Controls.AddRange(new Control[] {
                this.lblNewPasswordCap,
                this.txtNewPassword,
                this.lblConfirmPasswordCap,
                this.txtConfirmPassword,
                this.lblPasswordReqs,
                this.btnResetPassword
            });

            // ─────────────────────────────────────────────────────────────────
            //  btnCancel  (bottom-left)
            // ─────────────────────────────────────────────────────────────────
            this.btnCancel.BorderRadius = 10;
            this.btnCancel.FillColor = Color.FromArgb(240, 242, 248);
            this.btnCancel.FillColor2 = Color.FromArgb(232, 235, 245);
            this.btnCancel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnCancel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.FromArgb(120, 120, 140);
            this.btnCancel.Text = "← Cancel";
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.Location = new Point(48, 490);
            this.btnCancel.Size = new Size(130, 38);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 50;

            // ─────────────────────────────────────────────────────────────────
            //  Wire controls into pnlRight
            // ─────────────────────────────────────────────────────────────────
            this.pnlRight.Controls.AddRange(new Control[] {
                this.btnClose,
                this.lblStepBadge,
                this.lblMainHeading,
                this.lblSubHeading,
                this.lblEmailDisplay,
                this.pnlVerification,
                this.pnlPasswordReset,
                this.btnCancel
            });

            // ─────────────────────────────────────────────────────────────────
            //  Form
            // ─────────────────────────────────────────────────────────────────
            this.BackColor = Color.FromArgb(4, 6, 16);
            this.ClientSize = new Size(840, 560);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "PasswordResetForm";
            this.Text = "Reset Password — HRMS";

            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);

            // Resume
            this.pnlVerification.ResumeLayout(false);
            this.pnlPasswordReset.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        // ── Field declarations ────────────────────────────────────────────────
        private Guna2GradientPanel pnlLeft;
        private Guna2GradientPanel pnlRight;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblStepBadge;
        private System.Windows.Forms.Label lblMainHeading;
        private System.Windows.Forms.Label lblSubHeading;
        private System.Windows.Forms.Label lblEmailDisplay;

        // Verification panel
        private System.Windows.Forms.Panel pnlVerification;
        private System.Windows.Forms.Label lblOTPInstruction;
        private Guna2TextBox txtOTP;
        private Guna2GradientButton btnVerifyOTP;
        private System.Windows.Forms.Label lblEmailCode;
        private Guna2GradientButton btnSendEmailCode;
        private System.Windows.Forms.Label lblEmailStatus;

        // Password reset panel
        private System.Windows.Forms.Panel pnlPasswordReset;
        private System.Windows.Forms.Label lblNewPasswordCap;
        private Guna2TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirmPasswordCap;
        private Guna2TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblPasswordReqs;
        private Guna2GradientButton btnResetPassword;

        private Guna2GradientButton btnCancel;
    }
}