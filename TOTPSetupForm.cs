//using System;
//using System.Drawing;
//using System.Windows.Forms;
//using Siticone_hrms.Security;
//using Siticone_hrms.Helpers;
//using QRCoder; // For QR Code generation

//namespace Siticone_hrms
//{
//    public partial class TOTPSetupForm : Form
//    {
//        private string userEmail;
//        private string secret;
//        private int timeRemaining;

//        public TOTPSetupForm(string email)
//        {
//            InitializeComponent();

//            this.userEmail = email;
//            this.secret = TOTPHelper.GenerateSecret();

//            // Wire up events
//            this.Load += TOTPSetupForm_Load;
//            btnVerify.Click += BtnVerify_Click;
//            btnCancel.Click += BtnCancel_Click;
//            btnCopySecret.Click += BtnCopySecret_Click;
//            txtVerificationCode.KeyDown += TxtVerificationCode_KeyDown;
//            timerCountdown.Tick += TimerCountdown_Tick;
//        }

//        private void TOTPSetupForm_Load(object sender, EventArgs e)
//        {
//            DisplaySetupInstructions();
//            timerCountdown.Start();
//            UpdateCurrentCode();
//            txtVerificationCode.Focus();
//        }

//        private void DisplaySetupInstructions()
//        {
//            // Display secret key (formatted for readability)
//            txtSecret.Text = FormatSecret(secret);

//            // Display current code for testing/verification
//            UpdateCurrentCode();

//            // Optional: If you have QRCoder library installed, generate QR code
//            // Otherwise, show the URI that can be manually entered
//            // GenerateQRCode();
//        }

//        private void UpdateCurrentCode()
//        {
//            string currentCode = TOTPHelper.GenerateCode(secret);
//            lblCurrentCode.Text = $"Current Code: {currentCode}";

//            // Calculate time remaining in current 30-second window
//            timeRemaining = 30 - (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 30);
//            lblTimeRemaining.Text = $"⏱ Refreshes in: {timeRemaining}s";
//        }

//        private void TimerCountdown_Tick(object sender, EventArgs e)
//        {
//            timeRemaining--;

//            if (timeRemaining <= 0)
//            {
//                // Code expired, generate new one
//                UpdateCurrentCode();
//            }
//            else
//            {
//                lblTimeRemaining.Text = $"⏱ Refreshes in: {timeRemaining}s";

//                // Change color when time is running out
//                if (timeRemaining <= 5)
//                {
//                    lblTimeRemaining.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60); // Red
//                }
//                else if (timeRemaining <= 10)
//                {
//                    lblTimeRemaining.ForeColor = System.Drawing.Color.FromArgb(241, 196, 15); // Yellow
//                }
//                else
//                {
//                    lblTimeRemaining.ForeColor = System.Drawing.Color.FromArgb(22, 160, 133); // Green
//                }
//            }
//        }

//        private string FormatSecret(string secret)
//        {
//            // Format secret in groups of 4 for readability
//            string formatted = "";
//            for (int i = 0; i < secret.Length; i += 4)
//            {
//                if (i > 0) formatted += " ";
//                formatted += secret.Substring(i, Math.Min(4, secret.Length - i));
//            }
//            return formatted;
//        }

//        private void BtnCopySecret_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                Clipboard.SetText(secret);
//                MessageBox.Show(
//                    "Secret key copied to clipboard!\n\n" +
//                    "You can now paste it into your authenticator app.",
//                    "Copied",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Failed to copy to clipboard: {ex.Message}",
//                    "Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//        }

//        private void TxtVerificationCode_KeyDown(object sender, KeyEventArgs e)
//        {
//            if (e.KeyCode == Keys.Enter)
//            {
//                e.SuppressKeyPress = true;
//                BtnVerify_Click(sender, e);
//            }
//        }

//        private void BtnVerify_Click(object sender, EventArgs e)
//        {
//            string code = txtVerificationCode.Text.Trim();

//            // Validation
//            if (string.IsNullOrEmpty(code))
//            {
//                MessageBox.Show(
//                    "Please enter the verification code.",
//                    "Required Field",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);
//                txtVerificationCode.Focus();
//                return;
//            }

//            if (code.Length != 6)
//            {
//                MessageBox.Show(
//                    "Please enter a valid 6-digit code.",
//                    "Invalid Code",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);
//                txtVerificationCode.Focus();
//                return;
//            }

//            // Verify the TOTP code
//            if (TOTPHelper.VerifyCode(secret, code))
//            {
//                // Save secret to database using SystemSettings
//                if (SystemSettingsHelper.EnableTOTP(secret))
//                {
//                    MessageBox.Show(
//                        "✓ Two-factor authentication setup complete!\n\n" +
//                        "From now on, you'll need to enter a code from your\n" +
//                        "authenticator app when logging in.",
//                        "Setup Complete",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);

//                    this.DialogResult = DialogResult.OK;
//                    this.Close();
//                }
//                else
//                {
//                    MessageBox.Show(
//                        "Verification successful, but failed to save settings.\n" +
//                        "Please try again.",
//                        "Save Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                }
//            }
//            else
//            {
//                MessageBox.Show(
//                    "Invalid code. Please try again.\n\n" +
//                    "Make sure:\n" +
//                    "• The code is from the correct account\n" +
//                    "• Your device time is accurate\n" +
//                    "• You're entering the current code (not expired)",
//                    "Verification Failed",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);

//                txtVerificationCode.Clear();
//                txtVerificationCode.Focus();
//            }
//        }

//        private void BtnCancel_Click(object sender, EventArgs e)
//        {
//            DialogResult result = MessageBox.Show(
//                "Are you sure you want to cancel setup?\n\n" +
//                "Two-factor authentication will not be enabled.",
//                "Cancel Setup",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (result == DialogResult.Yes)
//            {
//                this.DialogResult = DialogResult.Cancel;
//                this.Close();
//            }
//        }

//        protected override void OnFormClosing(FormClosingEventArgs e)
//        {
//            timerCountdown?.Stop();
//            timerCountdown?.Dispose();
//            base.OnFormClosing(e);
//        }

//        // Generate QR Code using QRCoder library
//        private void GenerateQRCode()
//        {
//            try
//            {
//                string qrUri = TOTPHelper.GenerateQRCodeUri(secret, userEmail, "Jeff n Jess HRMS");

//                // Using QRCoder library
//                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
//                using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrUri, QRCodeGenerator.ECCLevel.Q))
//                using (QRCode qrCode = new QRCode(qrCodeData))
//                {
//                    Bitmap qrCodeImage = qrCode.GetGraphic(10);
//                    PictureBox picQR = new PictureBox
//                    {
//                        Image = qrCodeImage,
//                        SizeMode = PictureBoxSizeMode.StretchImage,
//                        Dock = DockStyle.Fill
//                    };

//                    pnlQRCode.Controls.Clear();
//                    pnlQRCode.Controls.Add(picQR);
//                }
//            }
//            catch (Exception ex)
//            {
//                // Keep placeholder if QRCoder fails
//                lblQRPlaceholder.Text = $"QR Code Error:\n{ex.Message}";
//            }
//        }
//    }
//}

using System;
using System.Drawing;
using System.Windows.Forms;
using Siticone_hrms.Security;
using Siticone_hrms.Helpers;
using QRCoder;

namespace Siticone_hrms
{
    public partial class TOTPSetupForm : Form
    {
        private string userEmail;
        private string secret;
        private int timeRemaining;

        public TOTPSetupForm(string email)
        {
            InitializeComponent();

            this.userEmail = email;
            this.secret = TOTPHelper.GenerateSecret();

            // Wire up events
            this.Load += TOTPSetupForm_Load;
            btnVerify.Click += BtnVerify_Click;
            btnCancel.Click += BtnCancel_Click;
            btnCopySecret.Click += BtnCopySecret_Click;
            txtVerificationCode.KeyDown += TxtVerificationCode_KeyDown;
            timerCountdown.Tick += TimerCountdown_Tick;
        }

        private void TOTPSetupForm_Load(object sender, EventArgs e)
        {
            try
            {
                DisplaySetupInstructions();
                GenerateQRCode(); // Generate QR code
                timerCountdown.Start();
                UpdateCurrentCode();
                txtVerificationCode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading setup form: {ex.Message}",
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplaySetupInstructions()
        {
            // Display secret key (formatted for readability)
            txtSecret.Text = FormatSecret(secret);

            // Display current code for testing/verification
            UpdateCurrentCode();
        }

        private void UpdateCurrentCode()
        {
            string currentCode = TOTPHelper.GenerateCode(secret);
            lblCurrentCode.Text = $"Current Code: {currentCode}";

            // Calculate time remaining in current 30-second window
            timeRemaining = 30 - (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 30);
            lblTimeRemaining.Text = $"⏱ Refreshes in: {timeRemaining}s";
        }

        private void TimerCountdown_Tick(object sender, EventArgs e)
        {
            timeRemaining--;

            if (timeRemaining <= 0)
            {
                // Code expired, generate new one
                UpdateCurrentCode();
            }
            else
            {
                lblTimeRemaining.Text = $"⏱ Refreshes in: {timeRemaining}s";

                // Change color when time is running out
                if (timeRemaining <= 5)
                {
                    lblTimeRemaining.ForeColor = Color.FromArgb(231, 76, 60); // Red
                }
                else if (timeRemaining <= 10)
                {
                    lblTimeRemaining.ForeColor = Color.FromArgb(241, 196, 15); // Yellow
                }
                else
                {
                    lblTimeRemaining.ForeColor = Color.FromArgb(22, 160, 133); // Green
                }
            }
        }

        private string FormatSecret(string secret)
        {
            // Format secret in groups of 4 for readability
            string formatted = "";
            for (int i = 0; i < secret.Length; i += 4)
            {
                if (i > 0) formatted += " ";
                formatted += secret.Substring(i, Math.Min(4, secret.Length - i));
            }
            return formatted;
        }

        private void BtnCopySecret_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(secret);
                MessageBox.Show(
                    "Secret key copied to clipboard!\n\n" +
                    "You can now paste it into your authenticator app.",
                    "Copied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to copy to clipboard: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TxtVerificationCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnVerify_Click(sender, e);
            }
        }

        private void BtnVerify_Click(object sender, EventArgs e)
        {
            string code = txtVerificationCode.Text.Trim();

            // Validation
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show(
                    "Please enter the verification code.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtVerificationCode.Focus();
                return;
            }

            if (code.Length != 6 || !int.TryParse(code, out _))
            {
                MessageBox.Show(
                    "Please enter a valid 6-digit code.",
                    "Invalid Code",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtVerificationCode.Focus();
                return;
            }

            // Verify the TOTP code
            if (TOTPHelper.VerifyCode(secret, code))
            {
                // Save secret to SystemSettings
                if (SystemSettingsHelper.EnableTOTP(secret))
                {
                    MessageBox.Show(
                        "✓ Two-factor authentication setup complete!\n\n" +
                        "From now on, you'll need to enter a code from your\n" +
                        "authenticator app when logging in.",
                        "Setup Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Log the event
                    AuditLogger.LogEvent("2FA Enabled",
                        "Two-factor authentication enabled successfully",
                        userEmail, true);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Verification successful, but failed to save settings.\n" +
                        "Please try again.",
                        "Save Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    // Log the failure
                    AuditLogger.LogEvent("2FA Setup Failed",
                        "Failed to save TOTP settings",
                        userEmail, false);
                }
            }
            else
            {
                MessageBox.Show(
                    "Invalid code. Please try again.\n\n" +
                    "Make sure:\n" +
                    "• You've scanned the QR code or entered the secret key\n" +
                    "• The code is from the correct account\n" +
                    "• Your device time is accurate\n" +
                    "• You're entering the current code (not expired)",
                    "Verification Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtVerificationCode.Clear();
                txtVerificationCode.Focus();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel setup?\n\n" +
                "Two-factor authentication will not be enabled.",
                "Cancel Setup",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timerCountdown?.Stop();
            timerCountdown?.Dispose();
            base.OnFormClosing(e);
        }

        /// <summary>
        /// Generate QR Code using QRCoder library
        /// </summary>
        private void GenerateQRCode()
        {
            try
            {
                string qrUri = TOTPHelper.GenerateQRCodeUri(secret, userEmail, "Jeff n Jess HRMS");

                // Using QRCoder library
                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrUri, QRCodeGenerator.ECCLevel.Q))
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    // Generate QR code as bitmap with good size
                    Bitmap qrCodeImage = qrCode.GetGraphic(20);

                    // Create or find the PictureBox for QR code
                    PictureBox picQR;

                    if (pnlQRCode.Controls.Count > 0 && pnlQRCode.Controls[0] is PictureBox)
                    {
                        picQR = (PictureBox)pnlQRCode.Controls[0];
                    }
                    else
                    {
                        picQR = new PictureBox
                        {
                            SizeMode = PictureBoxSizeMode.Zoom,
                            Dock = DockStyle.Fill
                        };
                        pnlQRCode.Controls.Clear();
                        pnlQRCode.Controls.Add(picQR);
                    }

                    picQR.Image = qrCodeImage;

                    // Hide the placeholder label if it exists
                    if (lblQRPlaceholder != null)
                    {
                        lblQRPlaceholder.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                // Show error but allow manual entry
                if (lblQRPlaceholder != null)
                {
                    lblQRPlaceholder.Text = $"QR Code Error:\n{ex.Message}\n\nPlease enter the secret key manually";
                    lblQRPlaceholder.Visible = true;
                }
                else
                {
                    MessageBox.Show(
                        $"Could not generate QR code: {ex.Message}\n\n" +
                        "You can still set up 2FA by manually entering the secret key into your authenticator app.",
                        "QR Code Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }
    }
}