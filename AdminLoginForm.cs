
//using System;
//using System.Windows.Forms;
//using Siticone_hrms.Security;
//using Siticone_hrms.Helpers;
//using Siticone_hrms.Forms;

//namespace Siticone_hrms
//{
//    public partial class AdminLoginForm : Form
//    {
//        // ✅ FIXED: All properties start empty/false for security
//        public static bool IsAuthenticated { get; private set; } = false;
//        public static string LoggedInRole { get; private set; } = string.Empty;
//        public static string LoggedInEmail { get; private set; } = string.Empty;

//        public AdminLoginForm()
//        {
//            InitializeComponent();
//            this.Load += AdminLoginForm_Load;
//            btnLogin.Click += BtnLogin_Click;
//            lblForgot.Click += LblForgot_Click;

//            // Add Privacy Policy event handler
//            lblPrivacyPolicy.LinkClicked += LblPrivacyPolicy_LinkClicked;

//            // Add Terms of Service event handler
//            lblTermsofService.LinkClicked += LblTermsofService_LinkClicked;

//            // Add close button event handler
//            if (btnClose != null)
//            {
//                btnClose.Click += BtnClose_Click;
//            }
//        }

//        private void AdminLoginForm_Load(object sender, EventArgs e)
//        {
//            if (pnlLeft != null && picLogo != null)
//            {
//                picLogo.Left = (pnlLeft.Width - picLogo.Width) / 2;
//                picLogo.Top = 50;
//            }

//            // Make forgot password label look clickable
//            if (lblForgot != null)
//            {
//                lblForgot.Cursor = Cursors.Hand;
//                lblForgot.ForeColor = System.Drawing.Color.FromArgb(94, 148, 255);
//            }

//            // Make Privacy Policy label look clickable
//            if (lblPrivacyPolicy != null)
//            {
//                lblPrivacyPolicy.Cursor = Cursors.Hand;
//                lblPrivacyPolicy.LinkColor = System.Drawing.Color.FromArgb(0, 0, 255);
//                lblPrivacyPolicy.ActiveLinkColor = System.Drawing.Color.FromArgb(0, 0, 200);
//                lblPrivacyPolicy.VisitedLinkColor = System.Drawing.Color.FromArgb(0, 0, 255);
//            }

//            // Make Terms of Service label look clickable
//            if (lblTermsofService != null)
//            {
//                lblTermsofService.Cursor = Cursors.Hand;
//                lblTermsofService.LinkColor = System.Drawing.Color.FromArgb(0, 0, 255);
//                lblTermsofService.ActiveLinkColor = System.Drawing.Color.FromArgb(0, 0, 200);
//                lblTermsofService.VisitedLinkColor = System.Drawing.Color.FromArgb(0, 0, 255);
//            }

//            // Position close button in upper right corner of pnlRight
//            if (btnClose != null && pnlRight != null)
//            {
//                btnClose.Location = new System.Drawing.Point(
//                    pnlRight.Width - btnClose.Width - 15,
//                    15);
//                btnClose.Cursor = Cursors.Hand;
//                btnClose.BringToFront();
//            }
//        }

//        private void BtnLogin_Click(object sender, EventArgs e)
//        {
//            // Reset authentication state
//            IsAuthenticated = false;
//            LoggedInRole = string.Empty;
//            LoggedInEmail = string.Empty;

//            string email = txtUsername.Text.Trim();
//            string password = txtPassword.Text.Trim();

//            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
//            {
//                MessageBox.Show("Please enter email and password.", "Validation Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            try
//            {
//                // Get owner credentials from SystemSettings
//                string ownerEmail = SystemSettingsHelper.GetOwnerEmail();
//                string storedHash = SystemSettingsHelper.GetOwnerPasswordHash();
//                bool totpEnabled = SystemSettingsHelper.IsTOTPEnabled();

//                // Check if owner email is configured
//                if (string.IsNullOrEmpty(ownerEmail) || string.IsNullOrEmpty(storedHash))
//                {
//                    MessageBox.Show(
//                        "Owner account not configured.\n\n" +
//                        "Please run the initial setup.",
//                        "Configuration Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                    return;
//                }

//                // Check if email matches
//                if (email.ToLower() != ownerEmail.ToLower())
//                {
//                    LogAuditEvent("Login Failed", "Invalid email", email, false);
//                    MessageBox.Show("Invalid email or password.", "Login Failed",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                // Verify password
//                if (!BCrypt.Net.BCrypt.Verify(password, storedHash))
//                {
//                    LogAuditEvent("Login Failed", "Invalid password", email, false);
//                    MessageBox.Show("Invalid email or password.", "Login Failed",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                // ✅ Password is correct - NOW set the role and email
//                LoggedInEmail = ownerEmail;
//                LoggedInRole = "Owner";

//                // Show TOTP verification form
//                using (OTPVerificationForm otpForm = new OTPVerificationForm(ownerEmail, totpEnabled))
//                {
//                    this.Hide();
//                    DialogResult otpResult = otpForm.ShowDialog();

//                    if (otpResult == DialogResult.OK && otpForm.IsVerified)
//                    {
//                        // ✅ Both password and 2FA verified - grant access
//                        IsAuthenticated = true;

//                        LogAuditEvent("Login Successful",
//                            "Owner logged in successfully",
//                            ownerEmail, true);

//                        // Update last login time
//                        SystemSettingsHelper.UpdateSetting("LastLoginTime",
//                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

//                        this.DialogResult = DialogResult.OK;
//                        this.Close();
//                    }
//                    else
//                    {
//                        // ❌ 2FA failed or cancelled - reset everything
//                        IsAuthenticated = false;
//                        LoggedInRole = string.Empty;
//                        LoggedInEmail = string.Empty;

//                        this.Show();
//                        LogAuditEvent("Login Cancelled",
//                            "2FA verification cancelled or failed",
//                            email, false);

//                        MessageBox.Show("Authentication cancelled.", "Info",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                // ❌ Error occurred - reset everything
//                IsAuthenticated = false;
//                LoggedInRole = string.Empty;
//                LoggedInEmail = string.Empty;

//                LogAuditEvent("Login Error", $"Exception: {ex.Message}", email, false);
//                MessageBox.Show($"Login error: {ex.Message}", "System Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void BtnClose_Click(object sender, EventArgs e)
//        {
//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to close the login form?\n\n" +
//                "You will not be logged in.",
//                "Close Login",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                // Log the cancellation
//                LogAuditEvent("Login Cancelled",
//                    "Owner closed the login form",
//                    "N/A", true);

//                this.DialogResult = DialogResult.Cancel;
//                this.Close();
//            }
//        }

//        private void LblForgot_Click(object sender, EventArgs e)
//        {
//            // Show confirmation dialog before proceeding to password reset
//            DialogResult result = MessageBox.Show(
//                "You are about to reset your password.\n\n" +
//                "Requirements:\n" +
//                "• Two-factor authentication code (if enabled)\n" +
//                "• A strong new password\n\n" +
//                "Do you want to continue?",
//                "Password Reset",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                try
//                {
//                    // Log the password reset attempt
//                    string ownerEmail = SystemSettingsHelper.GetOwnerEmail();
//                    LogAuditEvent("Password Reset Initiated",
//                        "User clicked forgot password",
//                        ownerEmail ?? "Unknown", true);

//                    // Open password reset form
//                    using (PasswordResetForm resetForm = new PasswordResetForm())
//                    {
//                        this.Hide();
//                        DialogResult resetResult = resetForm.ShowDialog();

//                        if (resetResult == DialogResult.OK)
//                        {
//                            // Password was reset successfully
//                            this.Show();
//                            MessageBox.Show(
//                                "Password has been reset successfully!\n\n" +
//                                "Please log in with your new password.",
//                                "Success",
//                                MessageBoxButtons.OK,
//                                MessageBoxIcon.Information);

//                            // Clear the password field for security
//                            txtPassword.Clear();
//                            txtUsername.Focus();
//                        }
//                        else
//                        {
//                            // Password reset was cancelled
//                            this.Show();
//                        }
//                    }
//                }
//                catch (Exception ex)
//                {
//                    this.Show();
//                    MessageBox.Show(
//                        $"An error occurred while opening password reset:\n\n{ex.Message}",
//                        "Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);

//                    LogAuditEvent("Password Reset Error",
//                        $"Exception opening reset form: {ex.Message}",
//                        "Unknown", false, ex.StackTrace);
//                }
//            }
//        }

//        // ✅ NEW: Privacy Policy Link Handler
//        private void LblPrivacyPolicy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            try
//            {
//                using (PrivacyPolicyForm privacyForm = new PrivacyPolicyForm())
//                {
//                    privacyForm.ShowDialog(this);
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error opening Privacy Policy:\n\n{ex.Message}",
//                    "Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//        }

//        // ✅ NEW: Terms of Service Link Handler
//        private void LblTermsofService_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            try
//            {
//                using (TermsOfServiceForm termsForm = new TermsOfServiceForm())
//                {
//                    termsForm.ShowDialog(this);
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error opening Terms of Service:\n\n{ex.Message}",
//                    "Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//        }

//        private void LogAuditEvent(string eventType, string description, string email, bool isSuccessful, string additionalInfo = null)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(additionalInfo))
//                {
//                    AuditLogger.LogEvent(eventType, description, email, isSuccessful);
//                }
//                else
//                {
//                    AuditLogger.LogEvent(eventType, description, email, isSuccessful, additionalInfo);
//                }
//            }
//            catch
//            {
//                // Silent fail - don't interrupt login process
//            }
//        }

//        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
//        {

//        }

//        // Keep original empty event handlers for compatibility
//        private void lblPrivacyPolicy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            // This is now handled by LblPrivacyPolicy_LinkClicked above
//        }

//        private void lblTermsofService_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            // This is now handled by LblTermsofService_LinkClicked above
//        }
//    }
//}






//original

//using System;
//using System.Windows.Forms;
//using Siticone_hrms.Security;
//using Siticone_hrms.Helpers;
//using Siticone_hrms.Forms;

//namespace Siticone_hrms
//{
//    public partial class AdminLoginForm : Form
//    {
//        // ✅ Authentication state — all start empty/false for security
//        public static bool IsAuthenticated { get; private set; } = false;
//        public static string LoggedInRole { get; private set; } = string.Empty;
//        public static string LoggedInEmail { get; private set; } = string.Empty;

//        // 🔒 Lockout configuration
//        private const int MAX_ATTEMPTS = 3;
//        private const int LOCKOUT_MINUTES = 5;

//        // 🔒 Lockout state (static so it survives form hide/show)
//        private static int _failedAttempts = 0;
//        private static DateTime _lockoutEndTime = DateTime.MinValue;

//        // UI helpers — created entirely in code, NO designer change required
//        private System.Windows.Forms.Timer _lockoutTimer;
//        private Label _statusLabel;

//        // ─────────────────────────────────────────────────────────────
//        //  CONSTRUCTOR
//        // ─────────────────────────────────────────────────────────────
//        public AdminLoginForm()
//        {
//            InitializeComponent();

//            // Wire events
//            this.Load += AdminLoginForm_Load;
//            btnLogin.Click += BtnLogin_Click;
//            lblForgot.Click += LblForgot_Click;
//            lblPrivacyPolicy.LinkClicked += LblPrivacyPolicy_LinkClicked;
//            lblTermsofService.LinkClicked += LblTermsofService_LinkClicked;
//            if (btnClose != null)
//                btnClose.Click += BtnClose_Click;

//            // Countdown timer
//            _lockoutTimer = new System.Windows.Forms.Timer();
//            _lockoutTimer.Interval = 1000;
//            _lockoutTimer.Tick += LockoutTimer_Tick;

//            // ✅ Status label — created in code so no designer control needed
//            _statusLabel = new Label
//            {
//                AutoSize = false,
//                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
//                Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Bold),
//                // Semi-transparent dark pill background so text is always readable
//                // over any photo/dark background
//                BackColor = System.Drawing.Color.FromArgb(180, 20, 20, 20),
//                ForeColor = System.Drawing.Color.White,
//                Visible = false,
//                Height = 48,
//                Width = 300,
//                Padding = new Padding(6, 4, 6, 4)
//            };
//            this.Controls.Add(_statusLabel);
//        }

//        // ─────────────────────────────────────────────────────────────
//        //  FORM LOAD
//        // ─────────────────────────────────────────────────────────────
//        private void AdminLoginForm_Load(object sender, EventArgs e)
//        {
//            if (pnlLeft != null && picLogo != null)
//            {
//                picLogo.Left = (pnlLeft.Width - picLogo.Width) / 2;
//                picLogo.Top = 50;
//            }

//            if (lblForgot != null)
//            {
//                lblForgot.Cursor = Cursors.Hand;
//                lblForgot.ForeColor = System.Drawing.Color.FromArgb(94, 148, 255);
//            }

//            StyleLinkLabel(lblPrivacyPolicy);
//            StyleLinkLabel(lblTermsofService);

//            if (btnClose != null && pnlRight != null)
//            {
//                btnClose.Location = new System.Drawing.Point(
//                    pnlRight.Width - btnClose.Width - 15, 15);
//                btnClose.Cursor = Cursors.Hand;
//                btnClose.BringToFront();
//            }

//            // ✅ Place the status label just above btnLogin, inside the same parent panel
//            PositionStatusLabel();

//            // Resume lockout if it was already active (form was hidden and re-shown)
//            if (IsLockedOut())
//                ApplyLockoutUI();
//        }

//        private void PositionStatusLabel()
//        {
//            if (_statusLabel == null || btnLogin == null) return;

//            Control parent = btnLogin.Parent ?? (Control)this;

//            if (_statusLabel.Parent != parent)
//            {
//                if (_statusLabel.Parent != null)
//                    _statusLabel.Parent.Controls.Remove(_statusLabel);
//                parent.Controls.Add(_statusLabel);
//            }

//            _statusLabel.Width = btnLogin.Width;
//            _statusLabel.Left = btnLogin.Left;
//            _statusLabel.Top = btnLogin.Top + btnLogin.Height + 4;
//            _statusLabel.BringToFront();
//        }

//        private static void StyleLinkLabel(LinkLabel lbl)
//        {
//            if (lbl == null) return;
//            lbl.Cursor = Cursors.Hand;
//            lbl.LinkColor = System.Drawing.Color.FromArgb(0, 0, 255);
//            lbl.ActiveLinkColor = System.Drawing.Color.FromArgb(0, 0, 200);
//            lbl.VisitedLinkColor = System.Drawing.Color.FromArgb(0, 0, 255);
//        }

//        // ─────────────────────────────────────────────────────────────
//        //  LOCKOUT HELPERS
//        // ─────────────────────────────────────────────────────────────

//        private bool IsLockedOut() =>
//            _failedAttempts >= MAX_ATTEMPTS && DateTime.Now < _lockoutEndTime;

//        private void ApplyLockoutUI()
//        {
//            btnLogin.Enabled = false;
//            txtUsername.Enabled = false;
//            txtPassword.Enabled = false;
//            if (!_lockoutTimer.Enabled)
//                _lockoutTimer.Start();
//            UpdateCountdownLabel();
//        }

//        private void LiftLockoutUI()
//        {
//            _lockoutTimer.Stop();
//            _failedAttempts = 0;

//            btnLogin.Enabled = true;
//            txtUsername.Enabled = true;
//            txtPassword.Enabled = true;

//            txtPassword.Clear();
//            txtUsername.Clear();
//            txtUsername.Focus();

//            if (_statusLabel != null)
//                _statusLabel.Visible = false;
//        }

//        private void LockoutTimer_Tick(object sender, EventArgs e)
//        {
//            if (!IsLockedOut())
//                LiftLockoutUI();
//            else
//                UpdateCountdownLabel();
//        }

//        private void UpdateCountdownLabel()
//        {
//            if (_statusLabel == null) return;
//            TimeSpan left = _lockoutEndTime - DateTime.Now;
//            if (left < TimeSpan.Zero) left = TimeSpan.Zero;

//            // Bright red pill — clearly visible on dark/photo background
//            _statusLabel.BackColor = System.Drawing.Color.FromArgb(200, 180, 30, 30);
//            _statusLabel.ForeColor = System.Drawing.Color.White;
//            _statusLabel.Text =
//                $"⛔ Too many failed attempts.\n" +
//                $"Login disabled for {left.Minutes:D2}:{left.Seconds:D2} — try Forgot Password.";
//            _statusLabel.Visible = true;
//        }

//        private void ShowAttemptsWarning()
//        {
//            if (_statusLabel == null) return;
//            int left = MAX_ATTEMPTS - _failedAttempts;

//            // Bright amber pill — clearly visible on dark/photo background
//            _statusLabel.BackColor = System.Drawing.Color.FromArgb(200, 160, 90, 0);
//            _statusLabel.ForeColor = System.Drawing.Color.White;
//            _statusLabel.Text = $"⚠ Invalid credentials. {left} attempt(s) left before lockout.";
//            _statusLabel.Visible = true;
//        }

//        // ─────────────────────────────────────────────────────────────
//        //  LOGIN BUTTON
//        // ─────────────────────────────────────────────────────────────
//        private void BtnLogin_Click(object sender, EventArgs e)
//        {
//            if (IsLockedOut()) { UpdateCountdownLabel(); return; }

//            IsAuthenticated = false;
//            LoggedInRole = string.Empty;
//            LoggedInEmail = string.Empty;

//            string email = txtUsername.Text.Trim();
//            string password = txtPassword.Text.Trim();

//            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
//            {
//                MessageBox.Show("Please enter email and password.", "Validation Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            try
//            {
//                string ownerEmail = SystemSettingsHelper.GetOwnerEmail();
//                string storedHash = SystemSettingsHelper.GetOwnerPasswordHash();
//                bool totpEnabled = SystemSettingsHelper.IsTOTPEnabled();

//                if (string.IsNullOrEmpty(ownerEmail) || string.IsNullOrEmpty(storedHash))
//                {
//                    MessageBox.Show("Owner account not configured.\n\nPlease run the initial setup.",
//                        "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                bool emailOk = string.Equals(email, ownerEmail, StringComparison.OrdinalIgnoreCase);
//                bool passwordOk = emailOk && BCrypt.Net.BCrypt.Verify(password, storedHash);

//                if (!emailOk || !passwordOk)
//                {
//                    _failedAttempts++;
//                    LogAuditEvent("Login Failed",
//                        $"Invalid credentials — attempt {_failedAttempts}/{MAX_ATTEMPTS}",
//                        email, false);

//                    if (_failedAttempts >= MAX_ATTEMPTS)
//                    {
//                        _lockoutEndTime = DateTime.Now.AddMinutes(LOCKOUT_MINUTES);
//                        LogAuditEvent("Account Locked",
//                            $"Locked for {LOCKOUT_MINUTES} min after {MAX_ATTEMPTS} failed attempts.",
//                            email, false);

//                        ApplyLockoutUI();

//                        MessageBox.Show(
//                            $"Too many failed login attempts.\n\n" +
//                            $"For your security, login is disabled for {LOCKOUT_MINUTES} minutes.\n\n" +
//                            $"If you forgot your password, use the \"Forgot Password\" link below.",
//                            "Account Temporarily Locked",
//                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
//                    }
//                    else
//                    {
//                        ShowAttemptsWarning();
//                        MessageBox.Show("Invalid email or password.", "Login Failed",
//                            MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }

//                    txtPassword.Clear();
//                    txtPassword.Focus();
//                    return;
//                }

//                // ✅ Credentials correct — reset counter
//                _failedAttempts = 0;
//                if (_statusLabel != null) _statusLabel.Visible = false;

//                LoggedInEmail = ownerEmail;
//                LoggedInRole = "Owner";

//                using (OTPVerificationForm otpForm = new OTPVerificationForm(ownerEmail, totpEnabled))
//                {
//                    this.Hide();
//                    DialogResult otpResult = otpForm.ShowDialog();

//                    if (otpResult == DialogResult.OK && otpForm.IsVerified)
//                    {
//                        IsAuthenticated = true;
//                        LogAuditEvent("Login Successful", "Owner logged in successfully", ownerEmail, true);
//                        SystemSettingsHelper.UpdateSetting("LastLoginTime",
//                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

//                        this.DialogResult = DialogResult.OK;
//                        this.Close();
//                    }
//                    else
//                    {
//                        IsAuthenticated = false;
//                        LoggedInRole = string.Empty;
//                        LoggedInEmail = string.Empty;

//                        this.Show();
//                        LogAuditEvent("Login Cancelled", "2FA cancelled or failed", email, false);
//                        MessageBox.Show("Authentication cancelled.", "Info",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                IsAuthenticated = false;
//                LoggedInRole = string.Empty;
//                LoggedInEmail = string.Empty;

//                LogAuditEvent("Login Error", $"Exception: {ex.Message}", email, false);
//                MessageBox.Show($"Login error: {ex.Message}", "System Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        // ─────────────────────────────────────────────────────────────
//        //  CLOSE BUTTON
//        // ─────────────────────────────────────────────────────────────
//        private void BtnClose_Click(object sender, EventArgs e)
//        {
//            if (MessageBox.Show(
//                    "Are you sure you want to close?\n\nYou will not be logged in.",
//                    "Close Login", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
//                == DialogResult.Yes)
//            {
//                LogAuditEvent("Login Cancelled", "Owner closed the login form", "N/A", true);
//                this.DialogResult = DialogResult.Cancel;
//                this.Close();
//            }
//        }

//        // ─────────────────────────────────────────────────────────────
//        //  FORGOT PASSWORD
//        // ─────────────────────────────────────────────────────────────
//        private void LblForgot_Click(object sender, EventArgs e)
//        {
//            if (MessageBox.Show(
//                    "Forgot your password?\n\n" +
//                    "This system is exclusively accessible by the registered owner.\n\n" +
//                    "To reset your password you will need:\n" +
//                    "  • Your registered owner email address\n" +
//                    "  • Your two-factor authentication code (if enabled)\n\n" +
//                    "Do you want to proceed?",
//                    "Password Reset — Owner Only",
//                    MessageBoxButtons.YesNo, MessageBoxIcon.Question)
//                != DialogResult.Yes) return;

//            try
//            {
//                string ownerEmail = SystemSettingsHelper.GetOwnerEmail();
//                LogAuditEvent("Password Reset Initiated", "Owner clicked forgot password",
//                    ownerEmail ?? "Unknown", true);

//                using (PasswordResetForm resetForm = new PasswordResetForm())
//                {
//                    this.Hide();
//                    DialogResult result = resetForm.ShowDialog();
//                    this.Show();

//                    if (result == DialogResult.OK)
//                    {
//                        // ✅ Clear any active lockout after successful password reset
//                        _failedAttempts = 0;
//                        _lockoutEndTime = DateTime.MinValue;
//                        LiftLockoutUI();

//                        MessageBox.Show(
//                            "Password reset successfully!\n\nPlease log in with your new password.",
//                            "Password Reset Successful",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);

//                        txtPassword.Clear();
//                        txtUsername.Focus();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                this.Show();
//                MessageBox.Show($"Error opening password reset:\n\n{ex.Message}",
//                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                LogAuditEvent("Password Reset Error", $"Exception: {ex.Message}",
//                    "Unknown", false, ex.StackTrace);
//            }
//        }

//        // ─────────────────────────────────────────────────────────────
//        //  PRIVACY POLICY & TERMS
//        // ─────────────────────────────────────────────────────────────
//        private void LblPrivacyPolicy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            try { using (var f = new PrivacyPolicyForm()) f.ShowDialog(this); }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening Privacy Policy:\n{ex.Message}",
//                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void LblTermsofService_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            try { using (var f = new TermsOfServiceForm()) f.ShowDialog(this); }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening Terms of Service:\n{ex.Message}",
//                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        // ─────────────────────────────────────────────────────────────
//        //  AUDIT LOGGER
//        // ─────────────────────────────────────────────────────────────
//        private void LogAuditEvent(string eventType, string description, string email,
//            bool isSuccessful, string additionalInfo = null)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(additionalInfo))
//                    AuditLogger.LogEvent(eventType, description, email, isSuccessful);
//                else
//                    AuditLogger.LogEvent(eventType, description, email, isSuccessful, additionalInfo);
//            }
//            catch { /* Silent fail — never interrupt login */ }
//        }

//        // ─────────────────────────────────────────────────────────────
//        //  DESIGNER / LEGACY STUBS
//        // ─────────────────────────────────────────────────────────────
//        private void guna2HtmlLabel1_Click(object sender, EventArgs e) { }
//        private void lblPrivacyPolicy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }
//        private void lblTermsofService_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }
//    }
//}





//using System;
//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Drawing.Imaging;
//using System.Windows.Forms;
//using Siticone_hrms.Security;
//using Siticone_hrms.Helpers;
//using Siticone_hrms.Forms;

//namespace Siticone_hrms
//{
//    public partial class AdminLoginForm : Form
//    {
//        public static bool IsAuthenticated { get; private set; } = false;
//        public static string LoggedInRole { get; private set; } = string.Empty;
//        public static string LoggedInEmail { get; private set; } = string.Empty;

//        private const int MAX_ATTEMPTS = 3;
//        private const int LOCKOUT_MINUTES = 5;
//        private static int _failedAttempts = 0;
//        private static DateTime _lockoutEndTime = DateTime.MinValue;

//        private System.Windows.Forms.Timer _lockoutTimer;
//        private Label _statusLabel;

//        // ── cached circular logo bitmap ───────────────────────────────────────
//        // Built once in PnlLeft_Paint on first call, reused on repaints
//        private Bitmap _circularLogo = null;
//        private const int LOGO_DIAMETER = 160;   // size of clipped circle

//        // ─────────────────────────────────────────────────────────────────────
//        //  CONSTRUCTOR
//        // ─────────────────────────────────────────────────────────────────────
//        public AdminLoginForm()
//        {
//            InitializeComponent();

//            this.Load += AdminLoginForm_Load;
//            btnLogin.Click += BtnLogin_Click;
//            lblForgot.Click += LblForgot_Click;
//            lblPrivacyPolicy.LinkClicked += LblPrivacyPolicy_LinkClicked;
//            lblTermsofService.LinkClicked += LblTermsofService_LinkClicked;
//            if (btnClose != null)
//                btnClose.Click += BtnClose_Click;

//            _lockoutTimer = new System.Windows.Forms.Timer();
//            _lockoutTimer.Interval = 1000;
//            _lockoutTimer.Tick += LockoutTimer_Tick;

//            _statusLabel = new Label
//            {
//                AutoSize = false,
//                TextAlign = ContentAlignment.MiddleCenter,
//                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
//                BackColor = Color.FromArgb(180, 20, 20, 20),
//                ForeColor = Color.White,
//                Visible = false,
//                Height = 48,
//                Padding = new Padding(6, 4, 6, 4)
//            };
//            this.Controls.Add(_statusLabel);
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  FORM LOAD
//        // ─────────────────────────────────────────────────────────────────────
//        private void AdminLoginForm_Load(object sender, EventArgs e)
//        {
//            // Build the circular logo bitmap from the resource
//            BuildCircularLogo();

//            // Pill borders on chips
//            ApplyPillRegion(lblSecureChip);
//            ApplyPillRegion(lbl2FAChip);
//            lblSecureChip.Paint += (s, pe) => DrawChipBorder(pe.Graphics, (Label)s, Color.FromArgb(38, 24, 116, 204));
//            lbl2FAChip.Paint += (s, pe) => DrawChipBorder(pe.Graphics, (Label)s, Color.FromArgb(26, 0, 0, 0));

//            StyleLinkLabel(lblPrivacyPolicy);
//            StyleLinkLabel(lblTermsofService);

//            if (btnClose != null && pnlRight != null)
//            {
//                btnClose.Location = new Point(pnlRight.Width - btnClose.Width - 15, 15);
//                btnClose.BringToFront();
//            }

//            PositionStatusLabel();
//            if (IsLockedOut()) ApplyLockoutUI();
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  BUILD CIRCULAR LOGO
//        //  Clips the company logo image into a smooth anti-aliased circle
//        //  of LOGO_DIAMETER pixels, with a transparent background.
//        // ─────────────────────────────────────────────────────────────────────
//        private void BuildCircularLogo()
//        {
//            // Source image from the hidden guna2PictureBox1
//            Image src = guna2PictureBox1.Image;
//            if (src == null) return;

//            int d = LOGO_DIAMETER;
//            _circularLogo = new Bitmap(d, d, PixelFormat.Format32bppArgb);

//            using (Graphics g = Graphics.FromImage(_circularLogo))
//            {
//                g.SmoothingMode = SmoothingMode.AntiAlias;
//                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
//                g.Clear(Color.Transparent);

//                // Clip to circle
//                using (var path = new GraphicsPath())
//                {
//                    path.AddEllipse(0, 0, d, d);
//                    g.SetClip(path);
//                }

//                // Scale source to fill the circle square
//                g.DrawImage(src, 0, 0, d, d);
//            }
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  PNLLEFT PAINT
//        //  Everything on the left panel is drawn here so it is perfectly
//        //  horizontally centred regardless of panel width.
//        //
//        //  Layout (panel = 350 × 550, cx = 175):
//        //    Y= 80   top blue radial glow ellipse
//        //    Y=100   outer ring  Ø176  cx=175  cy=188
//        //    Y=108   circular logo  Ø160  inside the ring
//        //    Y=296   "Jeff & Jess"        bold 13pt white
//        //    Y=322   "HARDWARE & CONST. SUPPLIES"  7.5pt dim caps
//        //    Y=350   hairline gradient divider
//        //    Y=362   tagline italic 8.5pt very dim
//        //    Y=524   version badge (Consolas)
//        // ─────────────────────────────────────────────────────────────────────
//        private void PnlLeft_Paint(object sender, PaintEventArgs e)
//        {
//            Graphics g = e.Graphics;
//            g.SmoothingMode = SmoothingMode.AntiAlias;
//            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
//            Rectangle r = pnlLeft.ClientRectangle;

//            // Centre x of the panel
//            int cx = r.Width / 2;  // 175

//            // ── 1. Blue radial glow — top ─────────────────────────────────────
//            using (var path = new GraphicsPath())
//            {
//                path.AddEllipse(cx - 160, -60, 320, 280);
//                using (var pgb = new PathGradientBrush(path))
//                {
//                    pgb.CenterPoint = new PointF(cx, 100);
//                    pgb.CenterColor = Color.FromArgb(60, 24, 116, 204);
//                    pgb.SurroundColors = new[] { Color.Transparent };
//                    g.FillPath(pgb, path);
//                }
//            }

//            // ── 2. Bottom-right corner blush ──────────────────────────────────
//            using (var path = new GraphicsPath())
//            {
//                path.AddEllipse(r.Width - 140, r.Height - 140, 180, 180);
//                using (var pgb = new PathGradientBrush(path))
//                {
//                    pgb.CenterColor = Color.FromArgb(28, 24, 116, 204);
//                    pgb.SurroundColors = new[] { Color.Transparent };
//                    g.FillPath(pgb, path);
//                }
//            }

//            // ── 3. Subtle grid lines ──────────────────────────────────────────
//            using (var pen = new Pen(Color.FromArgb(9, 85, 174, 250), 1f))
//            {
//                for (int x = 0; x <= r.Width; x += 32) g.DrawLine(pen, x, 0, x, r.Height);
//                for (int y = 0; y <= r.Height; y += 32) g.DrawLine(pen, 0, y, r.Width, y);
//            }

//            // ── 4. Logo ring + circle-clipped logo ────────────────────────────
//            //    Ring centre: cx=175, cy=188  (vertical: 100..276 = 176px block)
//            int cy = 188;
//            int rOut = 92;   // outer ring radius
//            int rIn = 86;   // inner accent ring radius

//            // Glow halo behind ring
//            using (var path = new GraphicsPath())
//            {
//                path.AddEllipse(cx - rOut - 16, cy - rOut - 16, (rOut + 16) * 2, (rOut + 16) * 2);
//                using (var pgb = new PathGradientBrush(path))
//                {
//                    pgb.CenterPoint = new PointF(cx, cy);
//                    pgb.CenterColor = Color.FromArgb(28, 85, 174, 250);
//                    pgb.SurroundColors = new[] { Color.Transparent };
//                    g.FillPath(pgb, path);
//                }
//            }

//            // Outer crisp ring  1.5px  rgba(85,174,250,0.30)
//            using (var pen = new Pen(Color.FromArgb(76, 85, 174, 250), 1.5f))
//                g.DrawEllipse(pen, cx - rOut, cy - rOut, rOut * 2, rOut * 2);

//            // Inner accent ring  1px  rgba(85,174,250,0.12)
//            using (var pen = new Pen(Color.FromArgb(30, 85, 174, 250), 1f))
//                g.DrawEllipse(pen, cx - rIn + 6, cy - rIn + 6, (rIn - 6) * 2, (rIn - 6) * 2);

//            // Draw circle-clipped logo centred on (cx, cy)
//            if (_circularLogo != null)
//            {
//                int half = LOGO_DIAMETER / 2;
//                g.DrawImage(_circularLogo, cx - half, cy - half, LOGO_DIAMETER, LOGO_DIAMETER);
//            }

//            // ── 5. Brand name — centred under ring ───────────────────────────
//            //    Top of text block: cy + rOut + 16 = 188 + 92 + 16 = 296
//            int textY = cy + rOut + 16;

//            using (var font = new Font("Segoe UI", 13f, FontStyle.Bold, GraphicsUnit.Point))
//            using (var brush = new SolidBrush(Color.White))
//            {
//                const string name = "Jeff & Jess";
//                SizeF sz = g.MeasureString(name, font);
//                g.DrawString(name, font, brush, (r.Width - sz.Width) / 2f, textY);
//                textY += (int)sz.Height + 2;
//            }

//            // ── 6. Brand sub — "HARDWARE & CONST. SUPPLIES" ──────────────────
//            using (var font = new Font("Segoe UI", 7.5f, FontStyle.Regular, GraphicsUnit.Point))
//            using (var brush = new SolidBrush(Color.FromArgb(75, 255, 255, 255)))
//            {
//                const string sub = "HARDWARE  &  CONST. SUPPLIES";
//                SizeF sz = g.MeasureString(sub, font);
//                g.DrawString(sub, font, brush, (r.Width - sz.Width) / 2f, textY);
//                textY += (int)sz.Height + 12;
//            }

//            // ── 7. Hairline gradient divider ──────────────────────────────────
//            using (var lg = new LinearGradientBrush(
//                new Point(20, textY), new Point(r.Width - 20, textY),
//                Color.Transparent, Color.Transparent))
//            {
//                var cb = new ColorBlend(3)
//                {
//                    Colors = new[] { Color.Transparent,
//                                        Color.FromArgb(64, 85, 174, 250),
//                                        Color.Transparent },
//                    Positions = new[] { 0f, 0.5f, 1f }
//                };
//                lg.InterpolationColors = cb;
//                g.FillRectangle(lg, 20, textY, r.Width - 40, 1);
//                textY += 14;
//            }

//            // ── 8. Tagline italic ─────────────────────────────────────────────
//            using (var font = new Font("Segoe UI", 8.5f, FontStyle.Italic, GraphicsUnit.Point))
//            using (var brush = new SolidBrush(Color.FromArgb(50, 255, 255, 255)))
//            {
//                const string tag = "\"Building Your Dreams Into Reality\"";
//                SizeF sz = g.MeasureString(tag, font);
//                g.DrawString(tag, font, brush, (r.Width - sz.Width) / 2f, textY);
//            }

//            // ── 9. Version badge — bottom centre ──────────────────────────────
//            using (var font = new Font("Consolas", 7.5f, FontStyle.Regular, GraphicsUnit.Point))
//            using (var brush = new SolidBrush(Color.FromArgb(38, 255, 255, 255)))
//            {
//                const string badge = "HRMS SYSTEM  ·  v2.0  ·  2026";
//                SizeF sz = g.MeasureString(badge, font);
//                g.DrawString(badge, font, brush, (r.Width - sz.Width) / 2f, r.Height - 26f);
//            }
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  CHIP HELPERS
//        // ─────────────────────────────────────────────────────────────────────
//        private static void ApplyPillRegion(Label lbl)
//        {
//            if (lbl == null) return;
//            int r = lbl.Height / 2;
//            using (var path = RoundedRect(new Rectangle(0, 0, lbl.Width, lbl.Height), r))
//                lbl.Region = new Region(path);
//        }

//        private static void DrawChipBorder(Graphics g, Label lbl, Color borderColor)
//        {
//            g.SmoothingMode = SmoothingMode.AntiAlias;
//            int r = lbl.Height / 2;
//            var rect = new Rectangle(0, 0, lbl.Width - 1, lbl.Height - 1);
//            using (var path = RoundedRect(rect, r))
//            using (var pen = new Pen(borderColor, 1f))
//                g.DrawPath(pen, path);
//        }

//        private static GraphicsPath RoundedRect(Rectangle rect, int radius)
//        {
//            int d = radius * 2;
//            var path = new GraphicsPath();
//            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
//            path.AddArc(rect.X + rect.Width - d, rect.Y, d, d, 270, 90);
//            path.AddArc(rect.X + rect.Width - d, rect.Y + rect.Height - d, d, d, 0, 90);
//            path.AddArc(rect.X, rect.Y + rect.Height - d, d, d, 90, 90);
//            path.CloseFigure();
//            return path;
//        }

//        private void PositionStatusLabel()
//        {
//            if (_statusLabel == null || btnLogin == null) return;
//            Control parent = btnLogin.Parent ?? (Control)this;
//            if (_statusLabel.Parent != parent)
//            {
//                _statusLabel.Parent?.Controls.Remove(_statusLabel);
//                parent.Controls.Add(_statusLabel);
//            }
//            _statusLabel.Width = btnLogin.Width;
//            _statusLabel.Left = btnLogin.Left;
//            _statusLabel.Top = btnLogin.Top + btnLogin.Height + 6;
//            _statusLabel.BringToFront();
//        }

//        private static void StyleLinkLabel(SiticoneNetFrameworkUI.SiticoneLinkedLabel lbl)
//        {
//            if (lbl == null) return;
//            lbl.Cursor = Cursors.Hand;
//            lbl.LinkColor = Color.FromArgb(24, 116, 204);
//            lbl.ActiveLinkColor = Color.FromArgb(10, 60, 140);
//            lbl.VisitedLinkColor = Color.FromArgb(24, 116, 204);
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  LOCKOUT
//        // ─────────────────────────────────────────────────────────────────────
//        private bool IsLockedOut() =>
//            _failedAttempts >= MAX_ATTEMPTS && DateTime.Now < _lockoutEndTime;

//        private void ApplyLockoutUI()
//        {
//            btnLogin.Enabled = txtUsername.Enabled = txtPassword.Enabled = false;
//            if (!_lockoutTimer.Enabled) _lockoutTimer.Start();
//            UpdateCountdownLabel();
//        }

//        private void LiftLockoutUI()
//        {
//            _lockoutTimer.Stop();
//            _failedAttempts = 0;
//            btnLogin.Enabled = txtUsername.Enabled = txtPassword.Enabled = true;
//            txtPassword.Clear(); txtUsername.Clear(); txtUsername.Focus();
//            if (_statusLabel != null) _statusLabel.Visible = false;
//        }

//        private void LockoutTimer_Tick(object sender, EventArgs e)
//        {
//            if (!IsLockedOut()) LiftLockoutUI(); else UpdateCountdownLabel();
//        }

//        private void UpdateCountdownLabel()
//        {
//            if (_statusLabel == null) return;
//            TimeSpan left = _lockoutEndTime - DateTime.Now;
//            if (left < TimeSpan.Zero) left = TimeSpan.Zero;
//            _statusLabel.BackColor = Color.FromArgb(200, 180, 30, 30);
//            _statusLabel.ForeColor = Color.White;
//            _statusLabel.Text =
//                $"⛔ Too many failed attempts.\n" +
//                $"Login disabled for {left.Minutes:D2}:{left.Seconds:D2} — try Forgot Password.";
//            _statusLabel.Visible = true;
//        }

//        private void ShowAttemptsWarning()
//        {
//            if (_statusLabel == null) return;
//            int left = MAX_ATTEMPTS - _failedAttempts;
//            _statusLabel.BackColor = Color.FromArgb(200, 160, 90, 0);
//            _statusLabel.ForeColor = Color.White;
//            _statusLabel.Text = $"⚠ Invalid credentials. {left} attempt(s) left before lockout.";
//            _statusLabel.Visible = true;
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  LOGIN
//        // ─────────────────────────────────────────────────────────────────────
//        private void BtnLogin_Click(object sender, EventArgs e)
//        {
//            if (IsLockedOut()) { UpdateCountdownLabel(); return; }

//            IsAuthenticated = false;
//            LoggedInRole = string.Empty;
//            LoggedInEmail = string.Empty;

//            string email = txtUsername.Text.Trim();
//            string password = txtPassword.Text.Trim();

//            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
//            {
//                MessageBox.Show("Please enter email and password.", "Validation Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            try
//            {
//                string ownerEmail = SystemSettingsHelper.GetOwnerEmail();
//                string storedHash = SystemSettingsHelper.GetOwnerPasswordHash();
//                bool totpEnabled = SystemSettingsHelper.IsTOTPEnabled();

//                if (string.IsNullOrEmpty(ownerEmail) || string.IsNullOrEmpty(storedHash))
//                {
//                    MessageBox.Show("Owner account not configured.\n\nPlease run the initial setup.",
//                        "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                bool emailOk = string.Equals(email, ownerEmail, StringComparison.OrdinalIgnoreCase);
//                bool passwordOk = emailOk && BCrypt.Net.BCrypt.Verify(password, storedHash);

//                if (!emailOk || !passwordOk)
//                {
//                    _failedAttempts++;
//                    LogAuditEvent("Login Failed",
//                        $"Invalid credentials — attempt {_failedAttempts}/{MAX_ATTEMPTS}", email, false);

//                    if (_failedAttempts >= MAX_ATTEMPTS)
//                    {
//                        _lockoutEndTime = DateTime.Now.AddMinutes(LOCKOUT_MINUTES);
//                        LogAuditEvent("Account Locked",
//                            $"Locked for {LOCKOUT_MINUTES} min after {MAX_ATTEMPTS} failed attempts.",
//                            email, false);
//                        ApplyLockoutUI();
//                        MessageBox.Show(
//                            $"Too many failed login attempts.\n\nFor your security, login is disabled " +
//                            $"for {LOCKOUT_MINUTES} minutes.\n\nIf you forgot your password, use the " +
//                            $"\"Forgot Password\" link below.",
//                            "Account Temporarily Locked", MessageBoxButtons.OK, MessageBoxIcon.Stop);
//                    }
//                    else
//                    {
//                        ShowAttemptsWarning();
//                        MessageBox.Show("Invalid email or password.", "Login Failed",
//                            MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }

//                    txtPassword.Clear(); txtPassword.Focus();
//                    return;
//                }

//                _failedAttempts = 0;
//                if (_statusLabel != null) _statusLabel.Visible = false;

//                LoggedInEmail = ownerEmail;
//                LoggedInRole = "Owner";

//                using (OTPVerificationForm otpForm = new OTPVerificationForm(ownerEmail, totpEnabled))
//                {
//                    this.Hide();
//                    DialogResult otpResult = otpForm.ShowDialog();

//                    if (otpResult == DialogResult.OK && otpForm.IsVerified)
//                    {
//                        IsAuthenticated = true;
//                        LogAuditEvent("Login Successful", "Owner logged in successfully", ownerEmail, true);
//                        SystemSettingsHelper.UpdateSetting("LastLoginTime",
//                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
//                        this.DialogResult = DialogResult.OK;
//                        this.Close();
//                    }
//                    else
//                    {
//                        IsAuthenticated = false;
//                        LoggedInRole = string.Empty;
//                        LoggedInEmail = string.Empty;
//                        this.Show();
//                        LogAuditEvent("Login Cancelled", "2FA cancelled or failed", email, false);
//                        MessageBox.Show("Authentication cancelled.", "Info",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                IsAuthenticated = false;
//                LoggedInRole = string.Empty;
//                LoggedInEmail = string.Empty;
//                LogAuditEvent("Login Error", $"Exception: {ex.Message}", email, false);
//                MessageBox.Show($"Login error: {ex.Message}", "System Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  CLOSE
//        // ─────────────────────────────────────────────────────────────────────
//        private void BtnClose_Click(object sender, EventArgs e)
//        {
//            if (MessageBox.Show("Are you sure you want to close?\n\nYou will not be logged in.",
//                    "Close Login", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
//            {
//                LogAuditEvent("Login Cancelled", "Owner closed the login form", "N/A", true);
//                this.DialogResult = DialogResult.Cancel;
//                this.Close();
//            }
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  FORGOT PASSWORD
//        // ─────────────────────────────────────────────────────────────────────
//        private void LblForgot_Click(object sender, EventArgs e)
//        {
//            if (MessageBox.Show(
//                    "Forgot your password?\n\nThis system is exclusively accessible by the registered owner.\n\n" +
//                    "To reset your password you will need:\n" +
//                    "  • Your registered owner email address\n" +
//                    "  • Your two-factor authentication code (if enabled)\n\nDo you want to proceed?",
//                    "Password Reset — Owner Only",
//                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

//            try
//            {
//                string ownerEmail = SystemSettingsHelper.GetOwnerEmail();
//                LogAuditEvent("Password Reset Initiated", "Owner clicked forgot password",
//                    ownerEmail ?? "Unknown", true);

//                using (PasswordResetForm resetForm = new PasswordResetForm())
//                {
//                    this.Hide();
//                    DialogResult result = resetForm.ShowDialog();
//                    this.Show();

//                    if (result == DialogResult.OK)
//                    {
//                        _failedAttempts = 0;
//                        _lockoutEndTime = DateTime.MinValue;
//                        LiftLockoutUI();
//                        MessageBox.Show("Password reset successfully!\n\nPlease log in with your new password.",
//                            "Password Reset Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                        txtPassword.Clear(); txtUsername.Focus();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                this.Show();
//                MessageBox.Show($"Error opening password reset:\n\n{ex.Message}",
//                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                LogAuditEvent("Password Reset Error", $"Exception: {ex.Message}",
//                    "Unknown", false, ex.StackTrace);
//            }
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  PRIVACY / TERMS
//        // ─────────────────────────────────────────────────────────────────────
//        private void LblPrivacyPolicy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            try { using (var f = new PrivacyPolicyForm()) f.ShowDialog(this); }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening Privacy Policy:\n{ex.Message}", "Error",
//                MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void LblTermsofService_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            try { using (var f = new TermsOfServiceForm()) f.ShowDialog(this); }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error opening Terms of Service:\n{ex.Message}", "Error",
//                MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  AUDIT
//        // ─────────────────────────────────────────────────────────────────────
//        private void LogAuditEvent(string eventType, string description, string email,
//            bool isSuccessful, string additionalInfo = null)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(additionalInfo))
//                    AuditLogger.LogEvent(eventType, description, email, isSuccessful);
//                else
//                    AuditLogger.LogEvent(eventType, description, email, isSuccessful, additionalInfo);
//            }
//            catch { }
//        }

//        // ─────────────────────────────────────────────────────────────────────
//        //  DESIGNER / LEGACY STUBS
//        // ─────────────────────────────────────────────────────────────────────
//        private void guna2HtmlLabel1_Click(object sender, EventArgs e) { }
//        private void lblPrivacyPolicy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }
//        private void lblTermsofService_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }

//        // ─────────────────────────────────────────────────────────────────────
//        //  DISPOSE  — clean up cached circular logo bitmap
//        // ─────────────────────────────────────────────────────────────────────
//        protected override void OnFormClosed(FormClosedEventArgs e)
//        {
//            _circularLogo?.Dispose();
//            _circularLogo = null;
//            base.OnFormClosed(e);
//        }
//    }
//}



using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Siticone_hrms.Security;
using Siticone_hrms.Helpers;
using Siticone_hrms.Forms;

namespace Siticone_hrms
{
    public partial class AdminLoginForm : Form
    {
        public static bool IsAuthenticated { get; private set; } = false;
        public static string LoggedInRole { get; private set; } = string.Empty;
        public static string LoggedInEmail { get; private set; } = string.Empty;

        private const int MAX_ATTEMPTS = 3;
        private const int LOCKOUT_MINUTES = 5;
        private static int _failedAttempts = 0;
        private static DateTime _lockoutEndTime = DateTime.MinValue;

        private System.Windows.Forms.Timer _lockoutTimer;
        private Label _statusLabel;

        // ── cached circular logo bitmap ───────────────────────────────────────
        // Built once in PnlLeft_Paint on first call, reused on repaints
        private Bitmap _circularLogo = null;
        private const int LOGO_DIAMETER = 160;   // size of clipped circle

        // ─────────────────────────────────────────────────────────────────────
        //  CONSTRUCTOR
        // ─────────────────────────────────────────────────────────────────────
        public AdminLoginForm()
        {
            InitializeComponent();

            this.Load += AdminLoginForm_Load;
            btnLogin.Click += BtnLogin_Click;
            lblForgot.Click += LblForgot_Click;
            lblPrivacyPolicy.LinkClicked += LblPrivacyPolicy_LinkClicked;
            lblTermsofService.LinkClicked += LblTermsofService_LinkClicked;
            if (btnClose != null)
                btnClose.Click += BtnClose_Click;

            _lockoutTimer = new System.Windows.Forms.Timer();
            _lockoutTimer.Interval = 1000;
            _lockoutTimer.Tick += LockoutTimer_Tick;

            _statusLabel = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(42, 32, 32),   // opaque dark — no alpha channel
                ForeColor = Color.White,
                Visible = false,
                Height = 48,
                Padding = new Padding(6, 4, 6, 4)
            };
            this.Controls.Add(_statusLabel);
        }

        // ─────────────────────────────────────────────────────────────────────
        //  FORM LOAD
        // ─────────────────────────────────────────────────────────────────────
        private void AdminLoginForm_Load(object sender, EventArgs e)
        {
            // Build the circular logo bitmap from the resource
            BuildCircularLogo();

            // Pill borders on chips
            ApplyPillRegion(lblSecureChip);
            ApplyPillRegion(lbl2FAChip);
            lblSecureChip.Paint += (s, pe) => DrawChipBorder(pe.Graphics, (Label)s, Color.FromArgb(38, 24, 116, 204));
            lbl2FAChip.Paint += (s, pe) => DrawChipBorder(pe.Graphics, (Label)s, Color.FromArgb(26, 0, 0, 0));

            StyleLinkLabel(lblPrivacyPolicy);
            StyleLinkLabel(lblTermsofService);

            if (btnClose != null && pnlRight != null)
            {
                btnClose.Location = new Point(pnlRight.Width - btnClose.Width - 15, 15);
                btnClose.BringToFront();
            }

            PositionStatusLabel();
            if (IsLockedOut()) ApplyLockoutUI();
        }

        // ─────────────────────────────────────────────────────────────────────
        //  BUILD CIRCULAR LOGO
        //  Clips the company logo image into a smooth anti-aliased circle
        //  of LOGO_DIAMETER pixels, with a transparent background.
        // ─────────────────────────────────────────────────────────────────────
        private void BuildCircularLogo()
        {
            // Source image from the hidden guna2PictureBox1
            Image src = guna2PictureBox1.Image;
            if (src == null) return;

            int d = LOGO_DIAMETER;
            _circularLogo = new Bitmap(d, d, PixelFormat.Format32bppArgb);

            using (Graphics g = Graphics.FromImage(_circularLogo))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.Clear(Color.Transparent);

                // Clip to circle
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(0, 0, d, d);
                    g.SetClip(path);
                }

                // Scale source to fill the circle square
                g.DrawImage(src, 0, 0, d, d);
            }
        }
        private void PnlLeft_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            Rectangle r = pnlLeft.ClientRectangle;

            // Centre x of the panel
            int cx = r.Width / 2;  // 175

            // ── 1. Blue radial glow — top ─────────────────────────────────────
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

            // ── 2. Bottom-right corner blush ──────────────────────────────────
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

            // ── 3. Subtle grid lines ──────────────────────────────────────────
            using (var pen = new Pen(Color.FromArgb(9, 85, 174, 250), 1f))
            {
                for (int x = 0; x <= r.Width; x += 32) g.DrawLine(pen, x, 0, x, r.Height);
                for (int y = 0; y <= r.Height; y += 32) g.DrawLine(pen, 0, y, r.Width, y);
            }

            // ── 4. Logo ring + circle-clipped logo ────────────────────────────
            //    Ring centre: cx=175, cy=188  (vertical: 100..276 = 176px block)
            int cy = 188;
            int rOut = 92;   // outer ring radius
            int rIn = 86;   // inner accent ring radius

            // Glow halo behind ring
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(cx - rOut - 16, cy - rOut - 16, (rOut + 16) * 2, (rOut + 16) * 2);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterPoint = new PointF(cx, cy);
                    pgb.CenterColor = Color.FromArgb(28, 85, 174, 250);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, path);
                }
            }
            using (var pen = new Pen(Color.FromArgb(76, 85, 174, 250), 1.5f))
                g.DrawEllipse(pen, cx - rOut, cy - rOut, rOut * 2, rOut * 2);
            using (var pen = new Pen(Color.FromArgb(30, 85, 174, 250), 1f))
                g.DrawEllipse(pen, cx - rIn + 6, cy - rIn + 6, (rIn - 6) * 2, (rIn - 6) * 2);
            if (_circularLogo != null)
            {
                int half = LOGO_DIAMETER / 2;
                g.DrawImage(_circularLogo, cx - half, cy - half, LOGO_DIAMETER, LOGO_DIAMETER);
            }
            int textY = cy + rOut + 16;

            using (var font = new Font("Segoe UI", 13f, FontStyle.Bold, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.White))
            {
                const string name = "Jeff & Jess";
                SizeF sz = g.MeasureString(name, font);
                g.DrawString(name, font, brush, (r.Width - sz.Width) / 2f, textY);
                textY += (int)sz.Height + 2;
            }
            using (var font = new Font("Segoe UI", 7.5f, FontStyle.Regular, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.White))
            {
                const string sub = "HARDWARE  &  CONST. SUPPLIES";
                SizeF sz = g.MeasureString(sub, font);
                g.DrawString(sub, font, brush, (r.Width - sz.Width) / 2f, textY);
                textY += (int)sz.Height + 12;
            }
            using (var lg = new LinearGradientBrush(
                new Point(20, textY), new Point(r.Width - 20, textY),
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
                g.FillRectangle(lg, 20, textY, r.Width - 40, 1);
                textY += 14;
            }
            using (var font = new Font("Segoe UI", 8.5f, FontStyle.Italic, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.White))
            {
                const string tag = "\"Building Your Dreams Into Reality\"";
                SizeF sz = g.MeasureString(tag, font);
                g.DrawString(tag, font, brush, (r.Width - sz.Width) / 2f, textY);
            }
            using (var font = new Font("Consolas", 7.5f, FontStyle.Regular, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.White))
            {
                const string badge = "HRMS SYSTEM  ·  v2.0  ·  2026";
                SizeF sz = g.MeasureString(badge, font);
                g.DrawString(badge, font, brush, (r.Width - sz.Width) / 2f, r.Height - 26f);
            }
        }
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
            var rect = new Rectangle(0, 0, lbl.Width - 1, lbl.Height - 1);
            using (var path = RoundedRect(rect, r))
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
        private void PositionStatusLabel()
        {
            if (_statusLabel == null || btnLogin == null) return;
            Control parent = btnLogin.Parent ?? (Control)this;
            if (_statusLabel.Parent != parent)
            {
                _statusLabel.Parent?.Controls.Remove(_statusLabel);
                parent.Controls.Add(_statusLabel);
            }
            _statusLabel.Width = btnLogin.Width;
            _statusLabel.Left = btnLogin.Left;
            _statusLabel.Top = btnLogin.Top + btnLogin.Height + 6;
            _statusLabel.BringToFront();
        }
        private static void StyleLinkLabel(SiticoneNetFrameworkUI.SiticoneLinkedLabel lbl)
        {
            if (lbl == null) return;
            lbl.Cursor = Cursors.Hand;
            lbl.LinkColor = Color.FromArgb(24, 116, 204);
            lbl.ActiveLinkColor = Color.FromArgb(10, 60, 140);
            lbl.VisitedLinkColor = Color.FromArgb(24, 116, 204);
        }
        private bool IsLockedOut() =>
            _failedAttempts >= MAX_ATTEMPTS && DateTime.Now < _lockoutEndTime;

        private void ApplyLockoutUI()
        {
            btnLogin.Enabled = txtUsername.Enabled = txtPassword.Enabled = false;
            if (!_lockoutTimer.Enabled) _lockoutTimer.Start();
            UpdateCountdownLabel();
        }

        private void LiftLockoutUI()
        {
            _lockoutTimer.Stop();
            _failedAttempts = 0;
            btnLogin.Enabled = txtUsername.Enabled = txtPassword.Enabled = true;
            txtPassword.Clear(); txtUsername.Clear(); txtUsername.Focus();
            if (_statusLabel != null) _statusLabel.Visible = false;
        }
        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            if (!IsLockedOut()) LiftLockoutUI(); else UpdateCountdownLabel();
        }
        private void UpdateCountdownLabel()
        {
            if (_statusLabel == null) return;
            TimeSpan left = _lockoutEndTime - DateTime.Now;
            if (left < TimeSpan.Zero) left = TimeSpan.Zero;
            _statusLabel.BackColor = Color.FromArgb(130, 28, 28);
            _statusLabel.ForeColor = Color.White;
            _statusLabel.Text =
                $"⛔ Too many failed attempts.\n" +
                $"Login disabled for {left.Minutes:D2}:{left.Seconds:D2} — try Forgot Password.";
            _statusLabel.Visible = true;
        }
        private void ShowAttemptsWarning()
        {
            if (_statusLabel == null) return;
            int left = MAX_ATTEMPTS - _failedAttempts;
            _statusLabel.BackColor = Color.FromArgb(110, 72, 20);
            _statusLabel.ForeColor = Color.White;
            _statusLabel.Text = $"⚠ Invalid credentials. {left} attempt(s) left before lockout.";
            _statusLabel.Visible = true;
        }
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (IsLockedOut()) { UpdateCountdownLabel(); return; }

            IsAuthenticated = false;
            LoggedInRole = string.Empty;
            LoggedInEmail = string.Empty;

            string email = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter email and password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string ownerEmail = SystemSettingsHelper.GetOwnerEmail();
                string storedHash = SystemSettingsHelper.GetOwnerPasswordHash();
                bool totpEnabled = SystemSettingsHelper.IsTOTPEnabled();

                if (string.IsNullOrEmpty(ownerEmail) || string.IsNullOrEmpty(storedHash))
                {
                    MessageBox.Show("Owner account not configured.\n\nPlease run the initial setup.",
                        "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool emailOk = string.Equals(email, ownerEmail, StringComparison.OrdinalIgnoreCase);
                bool passwordOk = emailOk && BCrypt.Net.BCrypt.Verify(password, storedHash);

                if (!emailOk || !passwordOk)
                {
                    _failedAttempts++;
                    LogAuditEvent("Login Failed",
                        $"Invalid credentials — attempt {_failedAttempts}/{MAX_ATTEMPTS}", email, false);

                    if (_failedAttempts >= MAX_ATTEMPTS)
                    {
                        _lockoutEndTime = DateTime.Now.AddMinutes(LOCKOUT_MINUTES);
                        LogAuditEvent("Account Locked",
                            $"Locked for {LOCKOUT_MINUTES} min after {MAX_ATTEMPTS} failed attempts.",
                            email, false);
                        ApplyLockoutUI();
                        MessageBox.Show(
                            $"Too many failed login attempts.\n\nFor your security, login is disabled " +
                            $"for {LOCKOUT_MINUTES} minutes.\n\nIf you forgot your password, use the " +
                            $"\"Forgot Password\" link below.",
                            "Account Temporarily Locked", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                    else
                    {
                        ShowAttemptsWarning();
                        MessageBox.Show("Invalid email or password.", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    txtPassword.Clear(); txtPassword.Focus();
                    return;
                }

                _failedAttempts = 0;
                if (_statusLabel != null) _statusLabel.Visible = false;

                LoggedInEmail = ownerEmail;
                LoggedInRole = "Owner";

                using (OTPVerificationForm otpForm = new OTPVerificationForm(ownerEmail, totpEnabled))
                {
                    this.Hide();
                    DialogResult otpResult = otpForm.ShowDialog();

                    if (otpResult == DialogResult.OK && otpForm.IsVerified)
                    {
                        IsAuthenticated = true;
                        LogAuditEvent("Login Successful", "Owner logged in successfully", ownerEmail, true);
                        SystemSettingsHelper.UpdateSetting("LastLoginTime",
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        IsAuthenticated = false;
                        LoggedInRole = string.Empty;
                        LoggedInEmail = string.Empty;
                        this.Show();
                        LogAuditEvent("Login Cancelled", "2FA cancelled or failed", email, false);
                        MessageBox.Show("Authentication cancelled.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                IsAuthenticated = false;
                LoggedInRole = string.Empty;
                LoggedInEmail = string.Empty;
                LogAuditEvent("Login Error", $"Exception: {ex.Message}", email, false);
                MessageBox.Show($"Login error: {ex.Message}", "System Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close?\n\nYou will not be logged in.",
                    "Close Login", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LogAuditEvent("Login Cancelled", "Owner closed the login form", "N/A", true);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
        private void LblForgot_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "Forgot your password?\n\nThis system is exclusively accessible by the registered owner.\n\n" +
                    "To reset your password you will need:\n" +
                    "  • Your registered owner email address\n" +
                    "  • Your two-factor authentication code (if enabled)\n\nDo you want to proceed?",
                    "Password Reset — Owner Only",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                string ownerEmail = SystemSettingsHelper.GetOwnerEmail();
                LogAuditEvent("Password Reset Initiated", "Owner clicked forgot password",
                    ownerEmail ?? "Unknown", true);

                using (PasswordResetForm resetForm = new PasswordResetForm())
                {
                    this.Hide();
                    DialogResult result = resetForm.ShowDialog();
                    this.Show();

                    if (result == DialogResult.OK)
                    {
                        _failedAttempts = 0;
                        _lockoutEndTime = DateTime.MinValue;
                        LiftLockoutUI();
                        MessageBox.Show("Password reset successfully!\n\nPlease log in with your new password.",
                            "Password Reset Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtPassword.Clear(); txtUsername.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                this.Show();
                MessageBox.Show($"Error opening password reset:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogAuditEvent("Password Reset Error", $"Exception: {ex.Message}",
                    "Unknown", false, ex.StackTrace);
            }
        }
        private void LblPrivacyPolicy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try { using (var f = new PrivacyPolicyForm()) f.ShowDialog(this); }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Privacy Policy:\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LblTermsofService_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try { using (var f = new TermsOfServiceForm()) f.ShowDialog(this); }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Terms of Service:\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LogAuditEvent(string eventType, string description, string email,
            bool isSuccessful, string additionalInfo = null)
        {
            try
            {
                if (string.IsNullOrEmpty(additionalInfo))
                    AuditLogger.LogEvent(eventType, description, email, isSuccessful);
                else
                    AuditLogger.LogEvent(eventType, description, email, isSuccessful, additionalInfo);
            }
            catch { }
        }
        private void guna2HtmlLabel1_Click(object sender, EventArgs e) { }
        private void lblPrivacyPolicy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }
        private void lblTermsofService_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _circularLogo?.Dispose();
            _circularLogo = null;
            base.OnFormClosed(e);
        }
    }
}