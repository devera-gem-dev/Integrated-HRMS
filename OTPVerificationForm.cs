//using System;
//using System.Windows.Forms;
//using System.Drawing;
//using Siticone_hrms.Security;

//namespace Siticone_hrms
//{
//    public partial class OTPVerificationForm : Form
//    {
//        public bool IsVerified { get; private set; } = false;
//        private string userEmail;
//        private bool totpAlreadyEnabled;
//        private string currentSecret;

//        public OTPVerificationForm(string email, bool totpEnabled)
//        {
//            InitializeComponent();
//            this.userEmail = email;
//            this.totpAlreadyEnabled = totpEnabled;

//            this.Load += OTPVerificationForm_Load;
//            btnSubmit.Click += BtnSubmit_Click;
//            btnSetup.Click += BtnSetup_Click;
//            btnReset.Click += BtnReset_Click;
//            btnSkip.Click += BtnSkip_Click;
//        }

//        private void OTPVerificationForm_Load(object sender, EventArgs e)
//        {
//            // Center the card panel
//            pnlCard.Location = new Point(
//                (this.ClientSize.Width - pnlCard.Width) / 2,
//                (this.ClientSize.Height - pnlCard.Height) / 2
//            );

//            ConfigureUI();
//        }

//        private void ConfigureUI()
//        {
//            if (totpAlreadyEnabled)
//            {
//                // User has TOTP enabled - show verification mode
//                lblTitle.Text = "Two-Factor Authentication";
//                lblSubtitle.Text = "Enter the 6-digit code from your authenticator app";
//                btnSubmit.Visible = true;
//                btnSubmit.Enabled = true;
//                btnSetup.Visible = false;
//                btnReset.Visible = true;
//                btnSkip.Visible = false;
//                txtOTP.Enabled = true;
//                txtOTP.Focus();

//                currentSecret = TOTPDatabaseHelper.GetTOTPSecret(userEmail);
//            }
//            else
//            {
//                // First time setup - show setup mode
//                lblTitle.Text = "Enable Two-Factor Authentication";
//                lblSubtitle.Text = "Add an extra layer of security to your account";
//                btnSubmit.Visible = false;
//                btnSetup.Visible = true;
//                btnReset.Visible = false;
//                btnSkip.Visible = true;
//                txtOTP.Enabled = false;
//            }
//        }

//        private void BtnSubmit_Click(object sender, EventArgs e)
//        {
//            string code = txtOTP.Text.Trim();

//            if (code.Length != 6)
//            {
//                MessageBox.Show("Please enter a valid 6-digit code.", "Invalid Code",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                txtOTP.Focus();
//                return;
//            }

//            // Verify TOTP code
//            if (TOTPHelper.VerifyCode(currentSecret, code))
//            {
//                IsVerified = true;
//                MessageBox.Show("Authentication successful!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                this.DialogResult = DialogResult.OK;
//                this.Close();
//            }
//            else
//            {
//                MessageBox.Show("Invalid code. Please try again.", "Verification Failed",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                txtOTP.Clear();
//                txtOTP.Focus();
//            }
//        }

//        private void BtnSetup_Click(object sender, EventArgs e)
//        {
//            // Open TOTP setup form
//            using (TOTPSetupForm setupForm = new TOTPSetupForm(userEmail))
//            {
//                if (setupForm.ShowDialog() == DialogResult.OK)
//                {
//                    // Setup completed successfully
//                    totpAlreadyEnabled = true;
//                    currentSecret = TOTPDatabaseHelper.GetTOTPSecret(userEmail);
//                    ConfigureUI();

//                    MessageBox.Show("Two-factor authentication has been enabled successfully!",
//                        "Setup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//            }
//        }

//        private void BtnReset_Click(object sender, EventArgs e)
//        {
//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to reset your two-factor authentication?\n\n" +
//                "This will disable your current authenticator and require you to set up a new one.",
//                "Reset 2FA",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning);

//            if (result == DialogResult.Yes)
//            {
//                // Disable TOTP
//                if (TOTPDatabaseHelper.DisableTOTP(userEmail))
//                {
//                    totpAlreadyEnabled = false;
//                    currentSecret = string.Empty;
//                    ConfigureUI();

//                    MessageBox.Show("Two-factor authentication has been disabled.\n\n" +
//                        "You can set it up again using the 'Setup Authenticator' button.",
//                        "2FA Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                else
//                {
//                    MessageBox.Show("Failed to reset two-factor authentication.", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }

//        private void BtnSkip_Click(object sender, EventArgs e)
//        {
//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to skip two-factor authentication setup?\n\n" +
//                "Note: This feature adds an important security layer to protect your account.",
//                "Skip 2FA Setup",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                IsVerified = true;
//                this.DialogResult = DialogResult.OK;
//                this.Close();
//            }
//        }
//    }
//}

//working bago lagyan ng forgot password
//using System;
//using System.Windows.Forms;
//using System.Drawing;
//using Siticone_hrms.Security;
//using Siticone_hrms.Helpers;

//namespace Siticone_hrms
//{
//    public partial class OTPVerificationForm : Form
//    {
//        public bool IsVerified { get; private set; } = false;
//        private string userEmail;
//        private bool totpAlreadyEnabled;
//        private string currentSecret;

//        public OTPVerificationForm(string email, bool totpEnabled)
//        {
//            InitializeComponent();
//            this.userEmail = email;
//            this.totpAlreadyEnabled = totpEnabled;

//            this.Load += OTPVerificationForm_Load;
//            btnSubmit.Click += BtnSubmit_Click;
//            btnSetup.Click += BtnSetup_Click;
//            btnReset.Click += BtnReset_Click;
//            btnSkip.Click += BtnSkip_Click;
//        }

//        private void OTPVerificationForm_Load(object sender, EventArgs e)
//        {
//            // Center the card panel
//            pnlCard.Location = new Point(
//                (this.ClientSize.Width - pnlCard.Width) / 2,
//                (this.ClientSize.Height - pnlCard.Height) / 2
//            );

//            ConfigureUI();
//        }

//        private void ConfigureUI()
//        {
//            if (totpAlreadyEnabled)
//            {
//                // User has TOTP enabled - show verification mode
//                lblTitle.Text = "Two-Factor Authentication";
//                lblSubtitle.Text = "Enter the 6-digit code from your authenticator app";
//                btnSubmit.Visible = true;
//                btnSubmit.Enabled = true;
//                btnSetup.Visible = false;
//                btnReset.Visible = true;
//                btnSkip.Visible = false;
//                txtOTP.Enabled = true;
//                txtOTP.Focus();

//                // Get secret from SystemSettings instead of Users table
//                currentSecret = SystemSettingsHelper.GetTOTPSecret();

//                // Check if secret is empty (corrupted state)
//                if (string.IsNullOrEmpty(currentSecret))
//                {
//                    MessageBox.Show(
//                        "2FA is enabled but no secret key found.\n\n" +
//                        "This usually happens if setup wasn't completed properly.\n" +
//                        "Please reset 2FA and set it up again.",
//                        "Configuration Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);

//                    // Automatically disable the corrupted 2FA
//                    SystemSettingsHelper.DisableTOTP();
//                    totpAlreadyEnabled = false;
//                    ConfigureUI(); // Reconfigure to show setup option
//                }
//            }
//            else
//            {
//                // First time setup - show setup mode
//                lblTitle.Text = "Enable Two-Factor Authentication";
//                lblSubtitle.Text = "Add an extra layer of security to your account";
//                btnSubmit.Visible = false;
//                btnSetup.Visible = true;
//                btnReset.Visible = false;
//                btnSkip.Visible = true;
//                txtOTP.Enabled = false;
//            }
//        }

//        private void BtnSubmit_Click(object sender, EventArgs e)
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

//            // Verify TOTP code
//            if (TOTPHelper.VerifyCode(currentSecret, code))
//            {
//                IsVerified = true;

//                // Log successful 2FA
//                AuditLogger.LogEvent("2FA Success",
//                    "Two-factor authentication verified",
//                    userEmail, true);

//                MessageBox.Show("Authentication successful!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);

//                this.DialogResult = DialogResult.OK;
//                this.Close();
//            }
//            else
//            {
//                // Log failed 2FA attempt
//                AuditLogger.LogEvent("2FA Failed",
//                    "Invalid 2FA code entered",
//                    userEmail, false);

//                MessageBox.Show(
//                    "Invalid code. Please try again.\n\n" +
//                    "If you're having trouble:\n" +
//                    "• Make sure your device time is accurate\n" +
//                    "• Use the current code (not expired)\n" +
//                    "• Check you're using the correct account in your app\n\n" +
//                    "If problems persist, click 'Reset 2FA' to set up again.",
//                    "Verification Failed",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);

//                txtOTP.Clear();
//                txtOTP.Focus();
//            }
//        }

//        private void BtnSetup_Click(object sender, EventArgs e)
//        {
//            // Open TOTP setup form
//            using (TOTPSetupForm setupForm = new TOTPSetupForm(userEmail))
//            {
//                if (setupForm.ShowDialog() == DialogResult.OK)
//                {
//                    // Setup completed successfully
//                    totpAlreadyEnabled = true;
//                    currentSecret = SystemSettingsHelper.GetTOTPSecret();
//                    ConfigureUI();

//                    MessageBox.Show(
//                        "Two-factor authentication has been enabled successfully!\n\n" +
//                        "You can now use your authenticator app to log in.",
//                        "Setup Complete",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);
//                }
//            }
//        }

//        private void BtnReset_Click(object sender, EventArgs e)
//        {
//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to reset your two-factor authentication?\n\n" +
//                "This will:\n" +
//                "• Disable your current authenticator\n" +
//                "• Remove the secret key from the system\n" +
//                "• Allow you to set up a new authenticator\n\n" +
//                "Do you want to continue?",
//                "Reset 2FA",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    // Disable TOTP using SystemSettings
//                    bool success = SystemSettingsHelper.DisableTOTP();

//                    if (success)
//                    {
//                        // Log the reset
//                        AuditLogger.LogEvent("2FA Reset",
//                            "Two-factor authentication was reset",
//                            userEmail, true);

//                        totpAlreadyEnabled = false;
//                        currentSecret = string.Empty;
//                        ConfigureUI();

//                        MessageBox.Show(
//                            "Two-factor authentication has been disabled successfully.\n\n" +
//                            "You can set it up again by clicking 'Setup Authenticator'.",
//                            "2FA Reset Complete",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information);
//                    }
//                    else
//                    {
//                        // More detailed error message
//                        MessageBox.Show(
//                            "Failed to reset two-factor authentication.\n\n" +
//                            "This could be due to:\n" +
//                            "• Database connection issues\n" +
//                            "• Permission problems\n" +
//                            "• Settings table not accessible\n\n" +
//                            "Please try again or contact support.",
//                            "Reset Failed",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Error);

//                        // Log the failure
//                        AuditLogger.LogEvent("2FA Reset Failed",
//                            "Failed to reset two-factor authentication",
//                            userEmail, false);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show(
//                        $"An error occurred while resetting 2FA:\n\n{ex.Message}\n\n" +
//                        "Please check the database connection and try again.",
//                        "Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);

//                    // Log the exception
//                    AuditLogger.LogEvent("2FA Reset Error",
//                        $"Exception during 2FA reset: {ex.Message}",
//                        userEmail, false, ex.StackTrace);
//                }
//            }
//        }

//        private void BtnSkip_Click(object sender, EventArgs e)
//        {
//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to skip two-factor authentication setup?\n\n" +
//                "Note: This feature adds an important security layer to protect your account.\n" +
//                "You can enable it later from the settings menu.",
//                "Skip 2FA Setup",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                IsVerified = true;

//                // Log that 2FA was skipped
//                AuditLogger.LogEvent("2FA Skipped",
//                    "User chose to skip 2FA setup",
//                    userEmail, true);

//                this.DialogResult = DialogResult.OK;
//                this.Close();
//            }
//        }
//    }
//}


//original

//using System;
//using System.Windows.Forms;
//using System.Drawing;
//using Siticone_hrms.Security;
//using Siticone_hrms.Helpers;

//namespace Siticone_hrms
//{
//    public partial class OTPVerificationForm : Form
//    {
//        public bool IsVerified { get; private set; } = false;
//        private string userEmail;
//        private bool totpAlreadyEnabled;
//        private string currentSecret;

//        public OTPVerificationForm(string email, bool totpEnabled)
//        {
//            InitializeComponent();
//            this.userEmail = email;
//            this.totpAlreadyEnabled = totpEnabled;

//            this.Load += OTPVerificationForm_Load;
//            btnSubmit.Click += BtnSubmit_Click;
//            btnSetup.Click += BtnSetup_Click;
//            btnReset.Click += BtnReset_Click;
//            btnSkip.Click += BtnSkip_Click;
//        }

//        private void OTPVerificationForm_Load(object sender, EventArgs e)
//        {
//            // Center the card panel
//            pnlCard.Location = new Point(
//                (this.ClientSize.Width - pnlCard.Width) / 2,
//                (this.ClientSize.Height - pnlCard.Height) / 2
//            );

//            ConfigureUI();
//        }

//        private void ConfigureUI()
//        {
//            if (totpAlreadyEnabled)
//            {
//                // User has TOTP enabled - show verification mode
//                // REMOVED: lblTitle.Text = "Two-Factor Authentication";
//                lblSubtitle.Text = "Enter the 6-digit code from your authenticator app";
//                btnSubmit.Visible = true;
//                btnSubmit.Enabled = true;
//                btnSetup.Visible = false;
//                btnReset.Visible = true;
//                btnSkip.Visible = false;
//                txtOTP.Enabled = true;
//                txtOTP.Focus();

//                // Get secret from SystemSettings instead of Users table
//                currentSecret = SystemSettingsHelper.GetTOTPSecret();

//                // Check if secret is empty (corrupted state)
//                if (string.IsNullOrEmpty(currentSecret))
//                {
//                    MessageBox.Show(
//                        "2FA is enabled but no secret key found.\n\n" +
//                        "This usually happens if setup wasn't completed properly.\n" +
//                        "Please reset 2FA and set it up again.",
//                        "Configuration Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);

//                    // Automatically disable the corrupted 2FA
//                    SystemSettingsHelper.DisableTOTP();
//                    totpAlreadyEnabled = false;
//                    ConfigureUI(); // Reconfigure to show setup option
//                }
//            }
//            else
//            {
//                // First time setup - show setup mode
//                // REMOVED: lblTitle.Text = "Enable Two-Factor Authentication";
//                lblSubtitle.Text = "Add an extra layer of security to your account";
//                btnSubmit.Visible = false;
//                btnSetup.Visible = true;
//                btnReset.Visible = false;
//                btnSkip.Visible = true;
//                txtOTP.Enabled = false;
//            }
//        }

//        private void BtnSubmit_Click(object sender, EventArgs e)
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

//            // Verify TOTP code
//            if (TOTPHelper.VerifyCode(currentSecret, code))
//            {
//                IsVerified = true;

//                // Log successful 2FA
//                AuditLogger.LogEvent("2FA Success",
//                    "Two-factor authentication verified",
//                    userEmail, true);

//                MessageBox.Show("Authentication successful!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);

//                this.DialogResult = DialogResult.OK;
//                this.Close();
//            }
//            else
//            {
//                // Log failed 2FA attempt
//                AuditLogger.LogEvent("2FA Failed",
//                    "Invalid 2FA code entered",
//                    userEmail, false);

//                MessageBox.Show(
//                    "Invalid code. Please try again.\n\n" +
//                    "If you're having trouble:\n" +
//                    "• Make sure your device time is accurate\n" +
//                    "• Use the current code (not expired)\n" +
//                    "• Check you're using the correct account in your app\n\n" +
//                    "If problems persist, click 'Reset 2FA' to set up again.",
//                    "Verification Failed",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);

//                txtOTP.Clear();
//                txtOTP.Focus();
//            }
//        }

//        private void BtnSetup_Click(object sender, EventArgs e)
//        {
//            // Open TOTP setup form
//            using (TOTPSetupForm setupForm = new TOTPSetupForm(userEmail))
//            {
//                if (setupForm.ShowDialog() == DialogResult.OK)
//                {
//                    // Setup completed successfully
//                    totpAlreadyEnabled = true;
//                    currentSecret = SystemSettingsHelper.GetTOTPSecret();
//                    ConfigureUI();

//                    MessageBox.Show(
//                        "Two-factor authentication has been enabled successfully!\n\n" +
//                        "You can now use your authenticator app to log in.",
//                        "Setup Complete",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);
//                }
//            }
//        }

//        private void BtnReset_Click(object sender, EventArgs e)
//        {
//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to reset your two-factor authentication?\n\n" +
//                "This will:\n" +
//                "• Disable your current authenticator\n" +
//                "• Remove the secret key from the system\n" +
//                "• Allow you to set up a new authenticator\n\n" +
//                "Do you want to continue?",
//                "Reset 2FA",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    // Disable TOTP using SystemSettings
//                    bool success = SystemSettingsHelper.DisableTOTP();

//                    if (success)
//                    {
//                        // Log the reset
//                        AuditLogger.LogEvent("2FA Reset",
//                            "Two-factor authentication was reset",
//                            userEmail, true);

//                        totpAlreadyEnabled = false;
//                        currentSecret = string.Empty;
//                        ConfigureUI();

//                        MessageBox.Show(
//                            "Two-factor authentication has been disabled successfully.\n\n" +
//                            "You can set it up again by clicking 'Setup Authenticator'.",
//                            "2FA Reset Complete",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information);
//                    }
//                    else
//                    {
//                        // More detailed error message
//                        MessageBox.Show(
//                            "Failed to reset two-factor authentication.\n\n" +
//                            "This could be due to:\n" +
//                            "• Database connection issues\n" +
//                            "• Permission problems\n" +
//                            "• Settings table not accessible\n\n" +
//                            "Please try again or contact support.",
//                            "Reset Failed",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Error);

//                        // Log the failure
//                        AuditLogger.LogEvent("2FA Reset Failed",
//                            "Failed to reset two-factor authentication",
//                            userEmail, false);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show(
//                        $"An error occurred while resetting 2FA:\n\n{ex.Message}\n\n" +
//                        "Please check the database connection and try again.",
//                        "Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);

//                    // Log the exception
//                    AuditLogger.LogEvent("2FA Reset Error",
//                        $"Exception during 2FA reset: {ex.Message}",
//                        userEmail, false, ex.StackTrace);
//                }
//            }
//        }

//        private void BtnSkip_Click(object sender, EventArgs e)
//        {
//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to skip two-factor authentication setup?\n\n" +
//                "Note: This feature adds an important security layer to protect your account.\n" +
//                "You can enable it later from the settings menu.",
//                "Skip 2FA Setup",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                IsVerified = true;

//                // Log that 2FA was skipped
//                AuditLogger.LogEvent("2FA Skipped",
//                    "User chose to skip 2FA setup",
//                    userEmail, true);

//                this.DialogResult = DialogResult.OK;
//                this.Close();
//            }
//        }
//    }
//}




using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Siticone_hrms.Security;
using Siticone_hrms.Helpers;

namespace Siticone_hrms
{
    public partial class OTPVerificationForm : Form
    {
        public bool IsVerified { get; private set; } = false;
        private string userEmail;
        private bool totpAlreadyEnabled;
        private string currentSecret;

        // ─────────────────────────────────────────────────────────────────────
        //  CONSTRUCTOR
        // ─────────────────────────────────────────────────────────────────────
        public OTPVerificationForm(string email, bool totpEnabled)
        {
            InitializeComponent();
            this.userEmail = email;
            this.totpAlreadyEnabled = totpEnabled;

            this.Load += OTPVerificationForm_Load;
            btnSubmit.Click += BtnSubmit_Click;
            btnSetup.Click += BtnSetup_Click;
            btnReset.Click += BtnReset_Click;
            btnSkip.Click += BtnSkip_Click;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  FORM LOAD
        // ─────────────────────────────────────────────────────────────────────
        private void OTPVerificationForm_Load(object sender, EventArgs e)
        {
            // Centre card on form
            pnlCard.Location = new Point(
                (this.ClientSize.Width - pnlCard.Width) / 2,
                (this.ClientSize.Height - pnlCard.Height) / 2);

            // Pill region + border paint on TOTP badge — EXACT same as login chips
            ApplyPillRegion(lblTotpBadge);
            lblTotpBadge.Paint += (s, pe) =>
                DrawChipBorder(pe.Graphics, (Label)s, Color.FromArgb(50, 85, 174, 250));

            ConfigureUI();
        }

        // ─────────────────────────────────────────────────────────────────────
        //  PNLBACKGROUND PAINT
        //  EXACT same technique as AdminLoginForm.PnlLeft_Paint:
        //    1. Top-left blue radial glow
        //    2. Grid lines 32px  rgba(85,174,250,0.035)
        //    3. Bottom-right corner blush
        //    4. Version badge — Consolas 7.5pt bottom-right
        // ─────────────────────────────────────────────────────────────────────
        private void PnlBackground_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            Rectangle r = pnlBackground.ClientRectangle;

            // 1. Top-left radial glow — rgba(24,116,204,0.22)
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(-80, -80, 380, 380);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterPoint = new PointF(0, 0);
                    pgb.CenterColor = Color.FromArgb(56, 24, 116, 204);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, path);
                }
            }

            // 2. Grid lines — rgba(85,174,250,0.035)  32px spacing
            using (var pen = new Pen(Color.FromArgb(9, 85, 174, 250), 1f))
            {
                for (int x = 0; x <= r.Width; x += 32) g.DrawLine(pen, x, 0, x, r.Height);
                for (int y = 0; y <= r.Height; y += 32) g.DrawLine(pen, 0, y, r.Width, y);
            }

            // 3. Bottom-right corner blush — rgba(24,116,204,0.11)
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(r.Width - 160, r.Height - 160, 220, 220);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(28, 24, 116, 204);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, path);
                }
            }

            // 4. Version badge — bottom-right  EXACT same as login
            using (var font = new Font("Consolas", 7.5f, FontStyle.Regular, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.FromArgb(38, 255, 255, 255)))
            {
                const string badge = "HRMS SYSTEM  ·  v2.0  ·  2026";
                SizeF sz = g.MeasureString(badge, font);
                g.DrawString(badge, font, brush, r.Width - sz.Width - 14f, r.Height - 22f);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  PNLCARD PAINT
        //  Draws the glassmorphism card surface:
        //    1. Rounded glass fill  rgba(255,255,255,0.035)
        //    2. Card border         rgba(85,174,250,0.13)
        //    3. Top accent stripe   3px gradient (EXACT login left-panel technique)
        //    4. Shield icon ring    double ring + glow (mirrors login logo-ring)
        //    5. Hairline divider    below subtitle  (EXACT login divider technique)
        // ─────────────────────────────────────────────────────────────────────
        private void PnlCard_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = pnlCard.ClientRectangle;
            const int radius = 16;

            // 1. Glass fill
            using (var path = RoundedRect(new Rectangle(0, 0, r.Width, r.Height), radius))
            using (var brush = new SolidBrush(Color.FromArgb(9, 255, 255, 255)))
                g.FillPath(brush, path);

            // 2. Card border  rgba(85,174,250,0.13)
            using (var path = RoundedRect(new Rectangle(0, 0, r.Width - 1, r.Height - 1), radius))
            using (var pen = new Pen(Color.FromArgb(33, 85, 174, 250), 1f))
                g.DrawPath(pen, path);

            // 3. Top accent stripe — EXACT same as login's pnlLeft glow technique
            //    transparent → rgba(85,174,250,0.45) → rgba(24,116,204,0.85) → back
            var stripeH = new Rectangle(0, 0, r.Width, 3);
            using (var lg = new LinearGradientBrush(
                new Point(0, 0), new Point(r.Width, 0),
                Color.Transparent, Color.Transparent))
            {
                var cb = new ColorBlend(5)
                {
                    Colors = new[]
                    {
                        Color.Transparent,
                        Color.FromArgb(115, 85, 174, 250),
                        Color.FromArgb(217, 24, 116, 204),
                        Color.FromArgb(115, 85, 174, 250),
                        Color.Transparent
                    },
                    Positions = new[] { 0f, 0.2f, 0.5f, 0.8f, 1f }
                };
                lg.InterpolationColors = cb;
                // clip stripe to top rounded corners
                using (var clipPath = RoundedRect(new Rectangle(0, 0, r.Width, 6), 3))
                {
                    g.SetClip(clipPath);
                    g.FillRectangle(lg, stripeH);
                    g.ResetClip();
                }
            }

            // 4. Shield icon circle — mirrors login logo-ring exactly
            //    Shield label sits at (197,16) 46×46 → centre = (220, 39)
            const int sx = 197, sy = 16, sd = 46;
            int scx = sx + sd / 2, scy = sy + sd / 2;
            int rOut = sd / 2 + 2, rIn = sd / 2 - 3;

            // Glow halo
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(scx - rOut - 12, scy - rOut - 12, (rOut + 12) * 2, (rOut + 12) * 2);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterPoint = new PointF(scx, scy);
                    pgb.CenterColor = Color.FromArgb(28, 85, 174, 250);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, path);
                }
            }

            // Inner fill circle (login logo inner circle style)
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(sx, sy, sd, sd);
                using (var lg = new LinearGradientBrush(
                    new Point(sx, sy), new Point(sx + sd, sy + sd),
                    Color.FromArgb(55, 15, 79, 168),
                    Color.FromArgb(28, 42, 143, 224)))
                    g.FillPath(lg, path);
            }

            // Outer crisp ring  1.5px  rgba(85,174,250,0.30) — EXACT login
            using (var pen = new Pen(Color.FromArgb(76, 85, 174, 250), 1.5f))
                g.DrawEllipse(pen, sx, sy, sd, sd);

            // Inner accent ring  1px  rgba(85,174,250,0.12) — EXACT login
            using (var pen = new Pen(Color.FromArgb(30, 85, 174, 250), 1f))
                g.DrawEllipse(pen, sx + 5, sy + 5, sd - 10, sd - 10);

            // 5. Hairline gradient divider — EXACT same as login divider
            //    Placed below subtitle at Y=158
            const int divY = 158;
            using (var lg = new LinearGradientBrush(
                new Point(20, divY), new Point(r.Width - 20, divY),
                Color.Transparent, Color.Transparent))
            {
                var cb = new ColorBlend(3)
                {
                    Colors = new[] { Color.Transparent,
                                        Color.FromArgb(64, 85, 174, 250),
                                        Color.Transparent },
                    Positions = new[] { 0f, 0.5f, 1f }
                };
                lg.InterpolationColors = cb;
                g.FillRectangle(lg, 20, divY, r.Width - 40, 1);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  CONFIGURE UI  (original logic preserved exactly)
        // ─────────────────────────────────────────────────────────────────────
        private void ConfigureUI()
        {
            if (totpAlreadyEnabled)
            {
                lblSubtitle.Text = "Enter the 6-digit code from your authenticator app";
                btnSubmit.Visible = true;
                btnSubmit.Enabled = true;
                btnSetup.Visible = false;
                btnReset.Visible = true;
                btnSkip.Visible = false;
                txtOTP.Enabled = true;
                txtOTP.Focus();

                currentSecret = SystemSettingsHelper.GetTOTPSecret();

                if (string.IsNullOrEmpty(currentSecret))
                {
                    MessageBox.Show(
                        "2FA is enabled but no secret key found.\n\n" +
                        "This usually happens if setup wasn't completed properly.\n" +
                        "Please reset 2FA and set it up again.",
                        "Configuration Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    SystemSettingsHelper.DisableTOTP();
                    totpAlreadyEnabled = false;
                    ConfigureUI();
                }
            }
            else
            {
                lblSubtitle.Text = "Add an extra layer of security to your account";
                btnSubmit.Visible = false;
                btnSetup.Visible = true;
                btnReset.Visible = false;
                btnSkip.Visible = true;
                txtOTP.Enabled = false;
            }

            // Ensure shield emoji renders above the painted circle
            lblShieldIcon.BringToFront();
        }

        // ─────────────────────────────────────────────────────────────────────
        //  VERIFY BUTTON
        // ─────────────────────────────────────────────────────────────────────
        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            string code = txtOTP.Text.Trim();

            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please enter the 6-digit code.", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOTP.Focus(); return;
            }

            if (code.Length != 6)
            {
                MessageBox.Show("Please enter a valid 6-digit code.", "Invalid Code",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOTP.Focus(); return;
            }

            if (TOTPHelper.VerifyCode(currentSecret, code))
            {
                IsVerified = true;
                AuditLogger.LogEvent("2FA Success",
                    "Two-factor authentication verified", userEmail, true);
                MessageBox.Show("Authentication successful!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                AuditLogger.LogEvent("2FA Failed", "Invalid 2FA code entered", userEmail, false);
                MessageBox.Show(
                    "Invalid code. Please try again.\n\n" +
                    "If you're having trouble:\n" +
                    "• Make sure your device time is accurate\n" +
                    "• Use the current code (not expired)\n" +
                    "• Check you're using the correct account in your app\n\n" +
                    "If problems persist, click 'Reset 2FA' to set up again.",
                    "Verification Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtOTP.Clear(); txtOTP.Focus();
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  SETUP BUTTON
        // ─────────────────────────────────────────────────────────────────────
        private void BtnSetup_Click(object sender, EventArgs e)
        {
            using (TOTPSetupForm setupForm = new TOTPSetupForm(userEmail))
            {
                if (setupForm.ShowDialog() == DialogResult.OK)
                {
                    totpAlreadyEnabled = true;
                    currentSecret = SystemSettingsHelper.GetTOTPSecret();
                    ConfigureUI();
                    MessageBox.Show(
                        "Two-factor authentication has been enabled successfully!\n\n" +
                        "You can now use your authenticator app to log in.",
                        "Setup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  RESET BUTTON
        // ─────────────────────────────────────────────────────────────────────
        private void BtnReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "Are you sure you want to reset your two-factor authentication?\n\n" +
                    "This will:\n" +
                    "• Disable your current authenticator\n" +
                    "• Remove the secret key from the system\n" +
                    "• Allow you to set up a new authenticator\n\n" +
                    "Do you want to continue?",
                    "Reset 2FA", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                != DialogResult.Yes) return;

            try
            {
                bool success = SystemSettingsHelper.DisableTOTP();
                if (success)
                {
                    AuditLogger.LogEvent("2FA Reset",
                        "Two-factor authentication was reset", userEmail, true);
                    totpAlreadyEnabled = false;
                    currentSecret = string.Empty;
                    ConfigureUI();
                    MessageBox.Show(
                        "Two-factor authentication has been disabled successfully.\n\n" +
                        "You can set it up again by clicking 'Setup Authenticator'.",
                        "2FA Reset Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Failed to reset two-factor authentication.\n\n" +
                        "This could be due to:\n" +
                        "• Database connection issues\n" +
                        "• Permission problems\n" +
                        "• Settings table not accessible\n\n" +
                        "Please try again or contact support.",
                        "Reset Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    AuditLogger.LogEvent("2FA Reset Failed",
                        "Failed to reset two-factor authentication", userEmail, false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred while resetting 2FA:\n\n{ex.Message}\n\n" +
                    "Please check the database connection and try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AuditLogger.LogEvent("2FA Reset Error",
                    $"Exception during 2FA reset: {ex.Message}",
                    userEmail, false, ex.StackTrace);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  SKIP BUTTON
        // ─────────────────────────────────────────────────────────────────────
        private void BtnSkip_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "Are you sure you want to skip two-factor authentication setup?\n\n" +
                    "Note: This feature adds an important security layer to protect your account.\n" +
                    "You can enable it later from the settings menu.",
                    "Skip 2FA Setup", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes) return;

            IsVerified = true;
            AuditLogger.LogEvent("2FA Skipped", "User chose to skip 2FA setup", userEmail, true);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ─────────────────────────────────────────────────────────────────────
        //  HELPERS  —  EXACT same as AdminLoginForm helpers
        // ─────────────────────────────────────────────────────────────────────
        private static void ApplyPillRegion(Label lbl)
        {
            if (lbl == null) return;
            int r = lbl.Height / 2;
            using (var path = RoundedRect(new Rectangle(0, 0, lbl.Width, lbl.Height), r))
                lbl.Region = new Region(path);
        }

        private static void DrawChipBorder(Graphics g, Label lbl, Color borderColor)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int r = lbl.Height / 2;
            using (var path = RoundedRect(new Rectangle(0, 0, lbl.Width - 1, lbl.Height - 1), r))
            using (var pen = new Pen(borderColor, 1f))
                g.DrawPath(pen, path);
        }

        private static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.X + rect.Width - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.X + rect.Width - d, rect.Y + rect.Height - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Y + rect.Height - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}