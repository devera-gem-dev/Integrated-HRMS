using System;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;

namespace Siticone_hrms.Helpers
{
    /// <summary>
    /// Generates and sends a one-time email verification code for password reset.
    /// Configure your SMTP settings in SystemSettings (or hard-code below for now).
    /// </summary>
    public static class EmailOTPHelper
    {
        // ── SMTP Configuration ────────────────────────────────────────────────
        // You can pull these from SystemSettingsHelper or appsettings later.
        // For Gmail: enable "App Passwords" in your Google Account security settings.
        private const string SMTP_HOST = "smtp.gmail.com";
        private const int SMTP_PORT = 587;
        private const bool SMTP_SSL = true;

        // ⚠ Replace these with your actual sender credentials:
        private const string SENDER_EMAIL = "hrms.jeffandjess@gmail.com";
        private const string SENDER_PASS = "mfaltnfxfaczxhjs";
        private const string SENDER_NAME = "Jeff & Jess HRMS";

        // ── OTP State (in-memory, single-session) ─────────────────────────────
        private static string _currentCode = null;
        private static DateTime _codeExpiry = DateTime.MinValue;
        private static string _codeRecipientEmail = null;
        private const int CODE_VALID_MINUTES = 10;

        // ─────────────────────────────────────────────────────────────────────
        //  Generate a cryptographically-random 6-digit code
        // ─────────────────────────────────────────────────────────────────────
        private static string GenerateCode()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] bytes = new byte[4];
                rng.GetBytes(bytes);
                uint value = BitConverter.ToUInt32(bytes, 0) % 1_000_000;
                return value.ToString("D6");
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  Send a new OTP to the owner's email
        //  Returns (success, errorMessage)
        // ─────────────────────────────────────────────────────────────────────
        public static (bool Success, string Error) SendOTP(string recipientEmail)
        {
            if (string.IsNullOrWhiteSpace(recipientEmail))
                return (false, "No recipient email configured.");

            _currentCode = GenerateCode();
            _codeExpiry = DateTime.Now.AddMinutes(CODE_VALID_MINUTES);
            _codeRecipientEmail = recipientEmail.ToLowerInvariant();

            string subject = "HRMS Password Reset — Verification Code";
            string body = BuildEmailBody(_currentCode, CODE_VALID_MINUTES);

            try
            {
                using (var client = new SmtpClient(SMTP_HOST, SMTP_PORT))
                {
                    client.EnableSsl = SMTP_SSL;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(SENDER_EMAIL, SENDER_PASS);
                    client.Timeout = 15_000; // 15 s

                    var msg = new MailMessage
                    {
                        From = new MailAddress(SENDER_EMAIL, SENDER_NAME),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };
                    msg.To.Add(new MailAddress(recipientEmail));

                    client.Send(msg);
                }
                return (true, null);
            }
            catch (Exception ex)
            {
                // Clear the code on failure so it can't be guessed
                _currentCode = null;
                return (false, ex.Message);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  Verify a code entered by the user
        // ─────────────────────────────────────────────────────────────────────
        public static bool VerifyOTP(string recipientEmail, string enteredCode)
        {
            if (string.IsNullOrWhiteSpace(_currentCode)) return false;
            if (DateTime.Now > _codeExpiry) return false;
            if (!string.Equals(recipientEmail, _codeRecipientEmail,
                    StringComparison.OrdinalIgnoreCase)) return false;

            bool match = string.Equals(
                _currentCode.Trim(),
                enteredCode?.Trim(),
                StringComparison.Ordinal);

            if (match) Invalidate(); // single-use
            return match;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  Check whether a valid (unexpired) code exists
        // ─────────────────────────────────────────────────────────────────────
        public static bool HasActiveCode() =>
            _currentCode != null && DateTime.Now <= _codeExpiry;

        public static DateTime CodeExpiry => _codeExpiry;

        // ─────────────────────────────────────────────────────────────────────
        //  Invalidate (clear) the current code
        // ─────────────────────────────────────────────────────────────────────
        public static void Invalidate()
        {
            _currentCode = null;
            _codeExpiry = DateTime.MinValue;
            _codeRecipientEmail = null;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  HTML email template
        // ─────────────────────────────────────────────────────────────────────
        private static string BuildEmailBody(string code, int validMinutes) => $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='utf-8'>
  <meta name='viewport' content='width=device-width,initial-scale=1'>
</head>
<body style='margin:0;padding:0;background:#f4f6fb;font-family:Segoe UI,Arial,sans-serif;'>
  <table width='100%' cellpadding='0' cellspacing='0'>
    <tr>
      <td align='center' style='padding:40px 16px;'>
        <table width='480' cellpadding='0' cellspacing='0'
               style='background:#fff;border-radius:16px;overflow:hidden;
                      box-shadow:0 4px 24px rgba(0,0,0,.08);'>

          <!-- Header -->
          <tr>
            <td style='background:linear-gradient(135deg,#040610 0%,#08122c 100%);
                       padding:36px 40px 28px;text-align:center;'>
              <div style='font-size:22px;font-weight:700;color:#fff;
                          letter-spacing:.5px;margin-bottom:4px;'>
                Jeff &amp; Jess
              </div>
              <div style='font-size:10px;color:rgba(255,255,255,.45);
                          letter-spacing:2px;text-transform:uppercase;'>
                Hardware &amp; Const. Supplies · HRMS
              </div>
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style='padding:36px 40px 20px;'>
              <p style='margin:0 0 8px;font-size:15px;color:#555;'>
                Hello, <strong>Owner</strong>
              </p>
              <p style='margin:0 0 28px;font-size:14px;color:#888;line-height:1.6;'>
                We received a password reset request for your HRMS account.
                Use the code below to verify your identity. It expires in
                <strong>{validMinutes} minutes</strong>.
              </p>

              <!-- Code block -->
              <div style='background:#f0f4ff;border:2px dashed #1874cc;
                          border-radius:12px;padding:24px;text-align:center;
                          margin-bottom:28px;'>
                <div style='font-size:38px;font-weight:800;letter-spacing:10px;
                            color:#0f4fa8;font-family:Consolas,monospace;'>
                  {code}
                </div>
                <div style='font-size:12px;color:#aaa;margin-top:8px;'>
                  One-time code — do not share this with anyone
                </div>
              </div>

              <p style='margin:0;font-size:13px;color:#bbb;line-height:1.6;'>
                If you did not request a password reset, you can safely ignore
                this email. Your password will not change.
              </p>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style='padding:16px 40px 32px;border-top:1px solid #f0f0f0;
                       text-align:center;'>
              <div style='font-size:11px;color:#ccc;'>
                © 2026 Jeff And Jess Hardware And Construction Supplies
              </div>
            </td>
          </tr>

        </table>
      </td>
    </tr>
  </table>
</body>
</html>";
    }
}