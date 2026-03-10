//using OtpNet;
//using Siticone_hrms.Helpers;
//using Siticone_hrms.Security;
//using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Siticone_hrms
//{
//    public partial class PasswordResetForm : Form
//    {
//        private string ownerEmail;
//        private bool totpEnabled;
//        private bool isOTPVerified = false;

//        public PasswordResetForm()
//        {
//            InitializeComponent();
//            this.Load += PasswordResetForm_Load;
//            btnVerifyOTP.Click += BtnVerifyOTP_Click;
//            btnResetPassword.Click += BtnResetPassword_Click;
//            btnCancel.Click += BtnCancel_Click;
//        }

//        private void PasswordResetForm_Load(object sender, EventArgs e)
//        {
//            // Get owner credentials
//            ownerEmail = SystemSettingsHelper.GetOwnerEmail();
//            totpEnabled = SystemSettingsHelper.IsTOTPEnabled();

//            // Center the form
//            this.StartPosition = FormStartPosition.CenterScreen;

//            // Initialize UI state
//            ConfigureInitialState();
//        }

//        private void ConfigureInitialState()
//        {
//            if (string.IsNullOrEmpty(ownerEmail))
//            {
//                MessageBox.Show(
//                    "Owner account not configured.\n\n" +
//                    "Please run the initial setup first.",
//                    "Configuration Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//                this.Close();
//                return;
//            }

//            // Show email (for reference)
//            lblEmailDisplay.Text = $"Account: {ownerEmail}";

//            if (totpEnabled)
//            {
//                // TOTP is enabled - require verification first
//                lblInstruction.Text = "Step 1: Verify your identity with 2FA";
//                pnlOTPVerification.Visible = true;
//                pnlPasswordReset.Visible = false;
//                btnResetPassword.Enabled = false;
//                txtOTP.Focus();
//            }
//            else
//            {
//                // No TOTP - show warning and allow password reset
//                DialogResult result = MessageBox.Show(
//                    "WARNING: Two-factor authentication is not enabled!\n\n" +
//                    "Without 2FA, anyone with access to this system can reset the password.\n\n" +
//                    "Do you want to continue with password reset?\n\n" +
//                    "It is HIGHLY recommended to enable 2FA after resetting your password.",
//                    "Security Warning",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Warning);

//                if (result == DialogResult.Yes)
//                {
//                    // Log the security bypass
//                    AuditLogger.LogEvent("Password Reset Started",
//                        "Password reset initiated without 2FA verification",
//                        ownerEmail, true);

//                    isOTPVerified = true;
//                    ShowPasswordResetPanel();
//                }
//                else
//                {
//                    this.Close();
//                }
//            }
//        }

//        private void BtnVerifyOTP_Click(object sender, EventArgs e)
//        {
//            string code = txtOTP.Text.Trim();

//            if (string.IsNullOrEmpty(code))
//            {
//                MessageBox.Show("Please enter the 6-digit code.", "Required",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                txtOTP.Focus();
//                return;
//            }

//            if (code.Length != 6)
//            {
//                MessageBox.Show("Please enter a valid 6-digit code.", "Invalid Code",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                txtOTP.Focus();
//                return;
//            }

//            // Get TOTP secret
//            string totpSecret = SystemSettingsHelper.GetTOTPSecret();

//            if (string.IsNullOrEmpty(totpSecret))
//            {
//                MessageBox.Show(
//                    "2FA is enabled but no secret key found.\n\n" +
//                    "Please contact your system administrator.",
//                    "Configuration Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//                return;
//            }

//            // Verify TOTP code
//            if (TOTPHelper.VerifyCode(totpSecret, code))
//            {
//                isOTPVerified = true;

//                // Log successful verification
//                AuditLogger.LogEvent("Password Reset 2FA Verified",
//                    "2FA verification successful for password reset",
//                    ownerEmail, true);

//                MessageBox.Show(
//                    "Verification successful!\n\nYou can now set a new password.",
//                    "Success",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);

//                ShowPasswordResetPanel();
//            }
//            else
//            {
//                // Log failed attempt
//                AuditLogger.LogEvent("Password Reset 2FA Failed",
//                    "Invalid 2FA code during password reset",
//                    ownerEmail, false);

//                MessageBox.Show(
//                    "Invalid verification code.\n\n" +
//                    "Please check:\n" +
//                    "• Your device time is accurate\n" +
//                    "• You're using the current code\n" +
//                    "• You're using the correct authenticator account",
//                    "Verification Failed",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);

//                txtOTP.Clear();
//                txtOTP.Focus();
//            }
//        }

//        private void ShowPasswordResetPanel()
//        {
//            lblInstruction.Text = "Step 2: Enter your new password";
//            pnlOTPVerification.Visible = false;
//            pnlPasswordReset.Visible = true;
//            btnResetPassword.Enabled = true;
//            txtNewPassword.Focus();
//        }

//        private void BtnResetPassword_Click(object sender, EventArgs e)
//        {
//            // Verify OTP was checked first
//            if (!isOTPVerified)
//            {
//                MessageBox.Show(
//                    "Please verify your identity with 2FA first.",
//                    "Verification Required",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);
//                return;
//            }

//            string newPassword = txtNewPassword.Text;
//            string confirmPassword = txtConfirmPassword.Text;

//            // Validate inputs
//            if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
//            {
//                MessageBox.Show(
//                    "Please enter and confirm your new password.",
//                    "Required Fields",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);
//                return;
//            }

//            if (newPassword != confirmPassword)
//            {
//                MessageBox.Show(
//                    "Passwords do not match.\n\nPlease try again.",
//                    "Password Mismatch",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);
//                txtConfirmPassword.Clear();
//                txtConfirmPassword.Focus();
//                return;
//            }

//            // Validate password strength
//            if (newPassword.Length < 8)
//            {
//                MessageBox.Show(
//                    "Password must be at least 8 characters long.",
//                    "Weak Password",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);
//                return;
//            }

//            // Check for basic password complexity
//            bool hasUpper = false, hasLower = false, hasDigit = false;
//            foreach (char c in newPassword)
//            {
//                if (char.IsUpper(c)) hasUpper = true;
//                if (char.IsLower(c)) hasLower = true;
//                if (char.IsDigit(c)) hasDigit = true;
//            }

//            if (!hasUpper || !hasLower || !hasDigit)
//            {
//                DialogResult result = MessageBox.Show(
//                    "Your password should contain:\n" +
//                    "• At least one uppercase letter\n" +
//                    "• At least one lowercase letter\n" +
//                    "• At least one number\n\n" +
//                    "Do you want to use this password anyway?",
//                    "Weak Password",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Warning);

//                if (result == DialogResult.No)
//                {
//                    return;
//                }
//            }

//            try
//            {
//                // Hash the new password
//                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);

//                // Update the password in SystemSettings
//                bool success = SystemSettingsHelper.UpdateSetting("OwnerPasswordHash", hashedPassword);

//                if (success)
//                {
//                    // Log successful password reset
//                    AuditLogger.LogEvent("Password Reset Successful",
//                        "Owner password was reset successfully",
//                        ownerEmail, true);

//                    MessageBox.Show(
//                        "Password reset successful!\n\n" +
//                        "Please log in with your new password.",
//                        "Success",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);

//                    // Recommend enabling 2FA if not already enabled
//                    if (!totpEnabled)
//                    {
//                        DialogResult enableTOTP = MessageBox.Show(
//                            "For better security, we strongly recommend enabling " +
//                            "Two-Factor Authentication (2FA).\n\n" +
//                            "Would you like to enable 2FA now?",
//                            "Enable 2FA",
//                            MessageBoxButtons.YesNo,
//                            MessageBoxIcon.Question);

//                        if (enableTOTP == DialogResult.Yes)
//                        {
//                            using (TOTPSetupForm setupForm = new TOTPSetupForm(ownerEmail))
//                            {
//                                setupForm.ShowDialog();
//                            }
//                        }
//                    }

//                    this.DialogResult = DialogResult.OK;
//                    this.Close();
//                }
//                else
//                {
//                    MessageBox.Show(
//                        "Failed to update password.\n\n" +
//                        "Please check database connection and try again.",
//                        "Update Failed",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);

//                    AuditLogger.LogEvent("Password Reset Failed",
//                        "Failed to update password in database",
//                        ownerEmail, false);
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error resetting password:\n\n{ex.Message}",
//                    "Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);

//                AuditLogger.LogEvent("Password Reset Error",
//                    $"Exception during password reset: {ex.Message}",
//                    ownerEmail, false, ex.StackTrace);
//            }
//        }

//        private void BtnCancel_Click(object sender, EventArgs e)
//        {
//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to cancel password reset?",
//                "Cancel",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                AuditLogger.LogEvent("Password Reset Cancelled",
//                    "User cancelled password reset process",
//                    ownerEmail ?? "Unknown", true);

//                this.DialogResult = DialogResult.Cancel;
//                this.Close();
//            }
//        }
//    }
//}

using OtpNet;
using Siticone_hrms.Helpers;
using Siticone_hrms.Security;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Siticone_hrms
{
    public partial class PasswordResetForm : Form
    {
        // ── State ─────────────────────────────────────────────────────────────
        private string ownerEmail;
        private bool totpEnabled;
        private bool isOTPVerified = false;

        // Email OTP countdown timer
        private System.Windows.Forms.Timer _emailCountdownTimer;
        private int _emailCountdownSeconds = 0;

        // ── Constructor ───────────────────────────────────────────────────────
        public PasswordResetForm()
        {
            InitializeComponent();

            this.Load += PasswordResetForm_Load;
            btnVerifyOTP.Click += BtnVerifyOTP_Click;
            btnResetPassword.Click += BtnResetPassword_Click;
            btnCancel.Click += BtnCancel_Click;
            lblEmailCode.Click += LblEmailCode_Click;
            btnSendEmailCode.Click += BtnSendEmailCode_Click;

            // Paint handlers
            pnlLeft.Paint += PnlLeft_Paint;
            pnlRight.Paint += PnlRight_Paint;

            // Email countdown timer
            _emailCountdownTimer = new System.Windows.Forms.Timer();
            _emailCountdownTimer.Interval = 1000;
            _emailCountdownTimer.Tick += EmailCountdownTimer_Tick;
        }

        // ── Form Load ─────────────────────────────────────────────────────────
        private void PasswordResetForm_Load(object sender, EventArgs e)
        {
            ownerEmail = SystemSettingsHelper.GetOwnerEmail();
            totpEnabled = SystemSettingsHelper.IsTOTPEnabled();

            this.StartPosition = FormStartPosition.CenterScreen;

            // Style the email-code link
            lblEmailCode.Cursor = Cursors.Hand;
            lblEmailCode.ForeColor = Color.FromArgb(24, 116, 204);

            ConfigureInitialState();
        }

        // ── Initial State ─────────────────────────────────────────────────────
        private void ConfigureInitialState()
        {
            if (string.IsNullOrEmpty(ownerEmail))
            {
                MessageBox.Show(
                    "Owner account not configured.\n\nPlease run the initial setup first.",
                    "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Mask the email for privacy: o***@gmail.com
            lblEmailDisplay.Text = MaskEmail(ownerEmail);

            ShowVerificationPanel();

            if (!totpEnabled)
            {
                // No TOTP — warn but allow email OTP only
                lblOTPInstruction.Text =
                    "2FA is not enabled on this account.\r\n" +
                    "Use \"Email me the code instead\" to verify your identity.";
                txtOTP.Enabled = false;
                btnVerifyOTP.Enabled = false;
                lblEmailCode.Text = "📧  Email me the code instead";
            }
        }

        // ── Panel Paint — Left (dark blue, matches AdminLoginForm) ─────────────
        private void PnlLeft_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            Rectangle r = pnlLeft.ClientRectangle;
            int cx = r.Width / 2;

            // Blue radial glow — top
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(cx - 160, -60, 320, 280);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterPoint = new PointF(cx, 100);
                    pgb.CenterColor = Color.FromArgb(60, 24, 116, 204);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, path);
                }
            }
            // Bottom-right blush
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(r.Width - 140, r.Height - 140, 180, 180);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(28, 24, 116, 204);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, path);
                }
            }
            // Grid lines
            using (var pen = new Pen(Color.FromArgb(9, 85, 174, 250), 1f))
            {
                for (int x = 0; x <= r.Width; x += 32) g.DrawLine(pen, x, 0, x, r.Height);
                for (int y = 0; y <= r.Height; y += 32) g.DrawLine(pen, 0, y, r.Width, y);
            }

            // Lock icon (drawn as text glyph)
            int iconCy = 130;
            using (var font = new Font("Segoe UI Symbol", 42f, FontStyle.Regular, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.FromArgb(60, 85, 174, 250)))
            {
                const string icon = "🔒";
                SizeF sz = g.MeasureString(icon, font);
                g.DrawString(icon, font, brush, (r.Width - sz.Width) / 2f, iconCy - sz.Height / 2f);
            }

            int textY = iconCy + 72;

            // "Reset Password" heading
            using (var font = new Font("Segoe UI", 14f, FontStyle.Bold, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.White))
            {
                const string heading = "Reset Password";
                SizeF sz = g.MeasureString(heading, font);
                g.DrawString(heading, font, brush, (r.Width - sz.Width) / 2f, textY);
                textY += (int)sz.Height + 4;
            }

            // Separator line
            using (var lg = new LinearGradientBrush(
                new Point(20, textY), new Point(r.Width - 20, textY),
                Color.Transparent, Color.Transparent))
            {
                var cb = new ColorBlend(3)
                {
                    Colors = new[] { Color.Transparent, Color.FromArgb(64, 85, 174, 250), Color.Transparent },
                    Positions = new[] { 0f, 0.5f, 1f }
                };
                lg.InterpolationColors = cb;
                g.FillRectangle(lg, 20, textY, r.Width - 40, 1);
                textY += 14;
            }

            // Steps
            string[] steps = { "① Verify your identity", "② Set a new password", "③ Log in securely" };
            using (var font = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.FromArgb(160, 255, 255, 255)))
            {
                foreach (string step in steps)
                {
                    SizeF sz = g.MeasureString(step, font);
                    g.DrawString(step, font, brush, (r.Width - sz.Width) / 2f, textY);
                    textY += (int)sz.Height + 6;
                }
            }

            // Divider
            textY += 8;
            using (var lg = new LinearGradientBrush(
                new Point(20, textY), new Point(r.Width - 20, textY),
                Color.Transparent, Color.Transparent))
            {
                var cb = new ColorBlend(3)
                {
                    Colors = new[] { Color.Transparent, Color.FromArgb(40, 85, 174, 250), Color.Transparent },
                    Positions = new[] { 0f, 0.5f, 1f }
                };
                lg.InterpolationColors = cb;
                g.FillRectangle(lg, 20, textY, r.Width - 40, 1);
            }

            // Security tip
            using (var font = new Font("Segoe UI", 7.5f, FontStyle.Italic, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.FromArgb(90, 255, 255, 255)))
            {
                const string tip = "\"Your data is protected.\r\nOnly the registered owner\r\ncan reset this password.\"";
                SizeF sz = g.MeasureString(tip, font);
                g.DrawString(tip, font, brush,
                    (r.Width - sz.Width) / 2f,
                    r.Height - sz.Height - 36);
            }

            // Badge
            using (var font = new Font("Consolas", 7f, FontStyle.Regular, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.FromArgb(180, 255, 255, 255)))
            {
                const string badge = "HRMS  ·  v2.0  ·  2026";
                SizeF sz = g.MeasureString(badge, font);
                g.DrawString(badge, font, brush, (r.Width - sz.Width) / 2f, r.Height - 22f);
            }
        }

        // ── Panel Paint — Right (very subtle top accent line) ─────────────────
        private void PnlRight_Paint(object sender, PaintEventArgs e)
        {
            using (var lg = new LinearGradientBrush(
                new Rectangle(0, 0, pnlRight.Width, 3),
                Color.FromArgb(24, 116, 204),
                Color.FromArgb(42, 143, 224),
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(lg, 0, 0, pnlRight.Width, 3);
            }
        }

        // ── Show/Hide panels ──────────────────────────────────────────────────
        private void ShowVerificationPanel()
        {
            lblStepBadge.Text = "STEP 1 OF 2";
            lblMainHeading.Text = "Verify Your Identity";
            lblSubHeading.Text = "Confirm it's you before resetting your password.";
            pnlVerification.Visible = true;
            pnlPasswordReset.Visible = false;
        }

        private void ShowPasswordResetPanel()
        {
            lblStepBadge.Text = "STEP 2 OF 2";
            lblMainHeading.Text = "Set New Password";
            lblSubHeading.Text = "Choose a strong password for your account.";
            pnlVerification.Visible = false;
            pnlPasswordReset.Visible = true;
            txtNewPassword.Focus();
        }

        // ─────────────────────────────────────────────────────────────────────
        //  EMAIL CODE LINK — "Email me the code instead"
        // ─────────────────────────────────────────────────────────────────────
        private void LblEmailCode_Click(object sender, EventArgs e)
        {
            SendEmailOTP();
        }

        private void BtnSendEmailCode_Click(object sender, EventArgs e)
        {
            SendEmailOTP();
        }

        private void SendEmailOTP()
        {
            if (_emailCountdownSeconds > 0)
            {
                MessageBox.Show(
                    $"Please wait {_emailCountdownSeconds}s before requesting another code.",
                    "Please Wait", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lblEmailStatus.Text = "Sending…";
            lblEmailStatus.ForeColor = Color.FromArgb(24, 116, 204);
            lblEmailStatus.Visible = true;
            Application.DoEvents();

            var (success, error) = EmailOTPHelper.SendOTP(ownerEmail);

            if (success)
            {
                lblEmailStatus.Text = $"✓ Code sent to {MaskEmail(ownerEmail)}  (valid 10 min)";
                lblEmailStatus.ForeColor = Color.FromArgb(34, 139, 34);

                // Switch to email-code mode: enable the OTP box
                txtOTP.Enabled = true;
                btnVerifyOTP.Enabled = true;
                lblOTPInstruction.Text =
                    "Enter the 6-digit code sent to your email.\r\n" +
                    "It is valid for 10 minutes.";

                AuditLogger.LogEvent("Email OTP Sent",
                    "Password-reset email OTP sent to owner",
                    ownerEmail, true);

                // Cooldown: 60 s before they can request again
                _emailCountdownSeconds = 60;
                _emailCountdownTimer.Start();
                lblEmailCode.Text = $"📧  Resend in {_emailCountdownSeconds}s";
            }
            else
            {
                lblEmailStatus.Text = $"✗ Failed to send: {error}";
                lblEmailStatus.ForeColor = Color.FromArgb(200, 40, 40);
                AuditLogger.LogEvent("Email OTP Failed",
                    $"Failed to send password-reset email OTP: {error}",
                    ownerEmail, false);
            }
        }

        private void EmailCountdownTimer_Tick(object sender, EventArgs e)
        {
            _emailCountdownSeconds--;
            if (_emailCountdownSeconds <= 0)
            {
                _emailCountdownSeconds = 0;
                _emailCountdownTimer.Stop();
                lblEmailCode.Text = "📧  Email me the code instead";
            }
            else
            {
                lblEmailCode.Text = $"📧  Resend in {_emailCountdownSeconds}s";
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  VERIFY OTP BUTTON
        // ─────────────────────────────────────────────────────────────────────
        private void BtnVerifyOTP_Click(object sender, EventArgs e)
        {
            string code = txtOTP.Text.Trim();

            if (string.IsNullOrEmpty(code) || code.Length != 6)
            {
                ShowFieldError(txtOTP, "Please enter the full 6-digit code.");
                return;
            }

            // Try TOTP first (if enabled), then Email OTP
            bool verified = false;

            if (totpEnabled)
            {
                string totpSecret = SystemSettingsHelper.GetTOTPSecret();
                if (!string.IsNullOrEmpty(totpSecret))
                    verified = TOTPHelper.VerifyCode(totpSecret, code);
            }

            // Also accept email OTP regardless of totpEnabled
            if (!verified && EmailOTPHelper.HasActiveCode())
                verified = EmailOTPHelper.VerifyOTP(ownerEmail, code);

            if (verified)
            {
                isOTPVerified = true;
                lblEmailStatus.Text = "✓ Identity verified successfully.";
                lblEmailStatus.ForeColor = Color.FromArgb(34, 139, 34);
                lblEmailStatus.Visible = true;

                AuditLogger.LogEvent("Password Reset Verified",
                    "Identity verified for password reset", ownerEmail, true);

                System.Threading.Thread.Sleep(600);
                ShowPasswordResetPanel();
            }
            else
            {
                AuditLogger.LogEvent("Password Reset Verify Failed",
                    "Invalid code during password reset identity check", ownerEmail, false);

                lblEmailStatus.Text = "✗ Invalid or expired code. Try again.";
                lblEmailStatus.ForeColor = Color.FromArgb(200, 40, 40);
                lblEmailStatus.Visible = true;
                txtOTP.Clear();
                txtOTP.Focus();
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  RESET PASSWORD BUTTON
        // ─────────────────────────────────────────────────────────────────────
        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            if (!isOTPVerified)
            {
                MessageBox.Show("Please verify your identity first.",
                    "Verification Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newPass = txtNewPassword.Text;
            string confirmPass = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                ShowFieldError(txtNewPassword, "Please fill in both password fields.");
                return;
            }

            if (newPass != confirmPass)
            {
                ShowFieldError(txtConfirmPassword, "Passwords do not match.");
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            if (newPass.Length < 8)
            {
                ShowFieldError(txtNewPassword, "Password must be at least 8 characters.");
                return;
            }

            bool hasUpper = false, hasLower = false, hasDigit = false;
            foreach (char c in newPass)
            {
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsLower(c)) hasLower = true;
                if (char.IsDigit(c)) hasDigit = true;
            }

            if (!hasUpper || !hasLower || !hasDigit)
            {
                if (MessageBox.Show(
                    "Password should contain uppercase, lowercase, and a number.\n\nUse anyway?",
                    "Weak Password", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    return;
            }

            try
            {
                string hashed = BCrypt.Net.BCrypt.HashPassword(newPass);
                bool ok = SystemSettingsHelper.UpdateSetting("OwnerPasswordHash", hashed);

                if (ok)
                {
                    AuditLogger.LogEvent("Password Reset Successful",
                        "Owner password reset successfully", ownerEmail, true);

                    MessageBox.Show("Password reset successfully!\n\nPlease log in with your new password.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (!totpEnabled &&
                        MessageBox.Show(
                            "We strongly recommend enabling Two-Factor Authentication (2FA).\n\nEnable now?",
                            "Enable 2FA", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        using (var setup = new TOTPSetupForm(ownerEmail))
                            setup.ShowDialog();
                    }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update password. Check database connection.",
                        "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    AuditLogger.LogEvent("Password Reset Failed",
                        "DB update failed", ownerEmail, false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resetting password:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AuditLogger.LogEvent("Password Reset Error",
                    $"Exception: {ex.Message}", ownerEmail, false, ex.StackTrace);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  CANCEL
        // ─────────────────────────────────────────────────────────────────────
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Cancel password reset?", "Cancel",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                EmailOTPHelper.Invalidate();
                AuditLogger.LogEvent("Password Reset Cancelled",
                    "User cancelled password reset", ownerEmail ?? "Unknown", true);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  Helpers
        // ─────────────────────────────────────────────────────────────────────
        private static string MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return email;
            int at = email.IndexOf('@');
            if (at <= 1) return email;
            return email[0] + new string('*', Math.Min(at - 1, 4)) + email.Substring(at);
        }

        private static void ShowFieldError(Control ctrl, string message)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ctrl.Focus();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _emailCountdownTimer?.Stop();
            _emailCountdownTimer?.Dispose();
            base.OnFormClosed(e);
        }
    }
}