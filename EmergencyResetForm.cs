using System;
using System.Windows.Forms;
using Siticone_hrms.Helpers;

namespace Siticone_hrms
{
    /// <summary>
    /// Emergency tool to reset TOTP when locked out
    /// REMOVE THIS IN PRODUCTION - FOR DEVELOPMENT ONLY
    /// </summary>
    public partial class EmergencyResetForm : Form
    {
        public EmergencyResetForm()
        {
            InitializeComponent();
            this.Load += EmergencyResetForm_Load;
            btnReset.Click += BtnReset_Click;
            btnClose.Click += (s, e) => this.Close();
        }

        private void EmergencyResetForm_Load(object sender, EventArgs e)
        {
            // Display current TOTP status
            RefreshStatus();
        }

        private void RefreshStatus()
        {
            try
            {
                string ownerEmail = SystemSettingsHelper.GetOwnerEmail();
                bool totpEnabled = SystemSettingsHelper.IsTOTPEnabled();
                string totpSecret = SystemSettingsHelper.GetTOTPSecret();

                txtStatus.Text = "=== CURRENT 2FA STATUS ===\r\n\r\n";
                txtStatus.Text += $"Owner Email: {ownerEmail}\r\n";
                txtStatus.Text += $"TOTP Enabled: {totpEnabled}\r\n";
                txtStatus.Text += $"TOTP Secret: {(string.IsNullOrEmpty(totpSecret) ? "(empty)" : totpSecret)}\r\n";
                txtStatus.Text += "\r\n";

                if (totpEnabled && string.IsNullOrEmpty(totpSecret))
                {
                    txtStatus.Text += "⚠️ WARNING: TOTP is enabled but no secret exists!\r\n";
                    txtStatus.Text += "This is a corrupted state. Click RESET to fix.\r\n";
                }
                else if (totpEnabled)
                {
                    txtStatus.Text += "✓ 2FA is properly configured.\r\n";
                }
                else
                {
                    txtStatus.Text += "ℹ️ 2FA is currently disabled.\r\n";
                }
            }
            catch (Exception ex)
            {
                txtStatus.Text = $"Error reading status:\r\n{ex.Message}";
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "This will FORCE DISABLE 2FA for the owner account.\n\n" +
                "Are you sure you want to continue?",
                "Emergency Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Force disable TOTP
                    bool success1 = SystemSettingsHelper.UpdateSetting("TOTPEnabled", "0");
                    bool success2 = SystemSettingsHelper.UpdateSetting("TOTPSecret", "");

                    if (success1 && success2)
                    {
                        // Log the emergency reset
                        AuditLogger.LogEvent("Emergency 2FA Reset",
                            "2FA was force disabled using emergency tool",
                            SystemSettingsHelper.GetOwnerEmail(), true);

                        MessageBox.Show(
                            "✓ 2FA has been force disabled!\n\n" +
                            "You can now log in without 2FA.\n" +
                            "You can set it up again from the settings.",
                            "Reset Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        RefreshStatus();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Failed to reset 2FA.\n\n" +
                            "Check database connection and try again.",
                            "Reset Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error during reset:\n\n{ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        #region Designer Code - Add to your Form Designer

        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnClose;

        private void InitializeComponent()
        {
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtStatus
            // 
            this.txtStatus.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtStatus.Location = new System.Drawing.Point(12, 12);
            this.txtStatus.Multiline = true;
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtStatus.Size = new System.Drawing.Size(460, 200);
            this.txtStatus.TabIndex = 0;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(12, 230);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(220, 40);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "⚠️ EMERGENCY RESET 2FA";
            this.btnReset.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClose.Location = new System.Drawing.Point(252, 230);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(220, 40);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // EmergencyResetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 291);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.txtStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EmergencyResetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Emergency 2FA Reset Tool";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}