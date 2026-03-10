namespace Siticone_hrms
{
    partial class TOTPSetupForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlMain = new Guna.UI2.WinForms.Guna2Panel();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.btnVerify = new Guna.UI2.WinForms.Guna2Button();
            this.txtVerificationCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblVerifyLabel = new System.Windows.Forms.Label();
            this.pnlCurrentCode = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTimeRemaining = new System.Windows.Forms.Label();
            this.lblCurrentCode = new System.Windows.Forms.Label();
            this.btnCopySecret = new Guna.UI2.WinForms.Guna2Button();
            this.txtSecret = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSecretLabel = new System.Windows.Forms.Label();
            this.pnlQRCode = new System.Windows.Forms.Panel();
            this.lblQRPlaceholder = new System.Windows.Forms.Label();
            this.lblQRInfo = new System.Windows.Forms.Label();
            this.lblInstructions = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.timerCountdown = new System.Windows.Forms.Timer(this.components);
            this.pnlMain.SuspendLayout();
            this.pnlCurrentCode.SuspendLayout();
            this.pnlQRCode.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.BorderRadius = 15;
            this.pnlMain.Controls.Add(this.btnCancel);
            this.pnlMain.Controls.Add(this.btnVerify);
            this.pnlMain.Controls.Add(this.txtVerificationCode);
            this.pnlMain.Controls.Add(this.lblVerifyLabel);
            this.pnlMain.Controls.Add(this.pnlCurrentCode);
            this.pnlMain.Controls.Add(this.btnCopySecret);
            this.pnlMain.Controls.Add(this.txtSecret);
            this.pnlMain.Controls.Add(this.lblSecretLabel);
            this.pnlMain.Controls.Add(this.pnlQRCode);
            this.pnlMain.Controls.Add(this.lblQRInfo);
            this.pnlMain.Controls.Add(this.lblInstructions);
            this.pnlMain.Controls.Add(this.lblTitle);
            this.pnlMain.Location = new System.Drawing.Point(25, 25);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.ShadowDecoration.BorderRadius = 15;
            this.pnlMain.ShadowDecoration.Depth = 20;
            this.pnlMain.ShadowDecoration.Enabled = true;
            this.pnlMain.Size = new System.Drawing.Size(500, 700);
            this.pnlMain.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.BorderRadius = 8;
            this.btnCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(370, 625);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 50);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            // 
            // btnVerify
            // 
            this.btnVerify.BorderRadius = 8;
            this.btnVerify.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnVerify.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnVerify.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnVerify.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnVerify.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnVerify.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnVerify.ForeColor = System.Drawing.Color.White;
            this.btnVerify.Location = new System.Drawing.Point(240, 625);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.Size = new System.Drawing.Size(120, 50);
            this.btnVerify.TabIndex = 3;
            this.btnVerify.Text = "Verify";
            // 
            // txtVerificationCode
            // 
            this.txtVerificationCode.BorderRadius = 8;
            this.txtVerificationCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtVerificationCode.DefaultText = "";
            this.txtVerificationCode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtVerificationCode.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtVerificationCode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtVerificationCode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtVerificationCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtVerificationCode.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.txtVerificationCode.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtVerificationCode.Location = new System.Drawing.Point(30, 625);
            this.txtVerificationCode.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtVerificationCode.MaxLength = 6;
            this.txtVerificationCode.Name = "txtVerificationCode";
            this.txtVerificationCode.PlaceholderText = "000000";
            this.txtVerificationCode.SelectedText = "";
            this.txtVerificationCode.Size = new System.Drawing.Size(200, 50);
            this.txtVerificationCode.TabIndex = 2;
            this.txtVerificationCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblVerifyLabel
            // 
            this.lblVerifyLabel.AutoSize = true;
            this.lblVerifyLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVerifyLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblVerifyLabel.Location = new System.Drawing.Point(30, 595);
            this.lblVerifyLabel.Name = "lblVerifyLabel";
            this.lblVerifyLabel.Size = new System.Drawing.Size(219, 19);
            this.lblVerifyLabel.TabIndex = 20;
            this.lblVerifyLabel.Text = "Enter the 6-digit code to verify:";
            // 
            // pnlCurrentCode
            // 
            this.pnlCurrentCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.pnlCurrentCode.BorderRadius = 8;
            this.pnlCurrentCode.Controls.Add(this.lblTimeRemaining);
            this.pnlCurrentCode.Controls.Add(this.lblCurrentCode);
            this.pnlCurrentCode.Location = new System.Drawing.Point(30, 505);
            this.pnlCurrentCode.Name = "pnlCurrentCode";
            this.pnlCurrentCode.Size = new System.Drawing.Size(440, 70);
            this.pnlCurrentCode.TabIndex = 19;
            // 
            // lblTimeRemaining
            // 
            this.lblTimeRemaining.AutoSize = true;
            this.lblTimeRemaining.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTimeRemaining.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.lblTimeRemaining.Location = new System.Drawing.Point(15, 42);
            this.lblTimeRemaining.Name = "lblTimeRemaining";
            this.lblTimeRemaining.Size = new System.Drawing.Size(134, 19);
            this.lblTimeRemaining.TabIndex = 1;
            this.lblTimeRemaining.Text = "⏱ Refreshes in: 30s";
            // 
            // lblCurrentCode
            // 
            this.lblCurrentCode.AutoSize = true;
            this.lblCurrentCode.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCurrentCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblCurrentCode.Location = new System.Drawing.Point(15, 12);
            this.lblCurrentCode.Name = "lblCurrentCode";
            this.lblCurrentCode.Size = new System.Drawing.Size(208, 25);
            this.lblCurrentCode.TabIndex = 0;
            this.lblCurrentCode.Text = "Current Code: 123456";
            // 
            // btnCopySecret
            // 
            this.btnCopySecret.BorderRadius = 8;
            this.btnCopySecret.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCopySecret.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCopySecret.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCopySecret.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCopySecret.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnCopySecret.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCopySecret.ForeColor = System.Drawing.Color.White;
            this.btnCopySecret.Location = new System.Drawing.Point(380, 440);
            this.btnCopySecret.Name = "btnCopySecret";
            this.btnCopySecret.Size = new System.Drawing.Size(90, 45);
            this.btnCopySecret.TabIndex = 1;
            this.btnCopySecret.Text = "📋 Copy";
            // 
            // txtSecret
            // 
            this.txtSecret.BorderRadius = 8;
            this.txtSecret.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSecret.DefaultText = "";
            this.txtSecret.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSecret.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSecret.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSecret.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSecret.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.txtSecret.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSecret.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold);
            this.txtSecret.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSecret.Location = new System.Drawing.Point(30, 440);
            this.txtSecret.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSecret.Name = "txtSecret";
            this.txtSecret.PlaceholderText = "";
            this.txtSecret.ReadOnly = true;
            this.txtSecret.SelectedText = "";
            this.txtSecret.Size = new System.Drawing.Size(340, 45);
            this.txtSecret.TabIndex = 17;
            this.txtSecret.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSecretLabel
            // 
            this.lblSecretLabel.AutoSize = true;
            this.lblSecretLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSecretLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblSecretLabel.Location = new System.Drawing.Point(30, 410);
            this.lblSecretLabel.Name = "lblSecretLabel";
            this.lblSecretLabel.Size = new System.Drawing.Size(189, 19);
            this.lblSecretLabel.TabIndex = 16;
            this.lblSecretLabel.Text = "Or enter this key manually:";
            // 
            // pnlQRCode
            // 
            this.pnlQRCode.BackColor = System.Drawing.Color.White;
            this.pnlQRCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQRCode.Controls.Add(this.lblQRPlaceholder);
            this.pnlQRCode.Location = new System.Drawing.Point(150, 180);
            this.pnlQRCode.Name = "pnlQRCode";
            this.pnlQRCode.Size = new System.Drawing.Size(200, 200);
            this.pnlQRCode.TabIndex = 15;
            // 
            // lblQRPlaceholder
            // 
            this.lblQRPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblQRPlaceholder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblQRPlaceholder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.lblQRPlaceholder.Location = new System.Drawing.Point(0, 0);
            this.lblQRPlaceholder.Name = "lblQRPlaceholder";
            this.lblQRPlaceholder.Size = new System.Drawing.Size(198, 198);
            this.lblQRPlaceholder.TabIndex = 0;
            this.lblQRPlaceholder.Text = "Generating\r\nQR Code...";
            this.lblQRPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblQRInfo
            // 
            this.lblQRInfo.AutoSize = true;
            this.lblQRInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblQRInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblQRInfo.Location = new System.Drawing.Point(105, 390);
            this.lblQRInfo.Name = "lblQRInfo";
            this.lblQRInfo.Size = new System.Drawing.Size(279, 19);
            this.lblQRInfo.TabIndex = 14;
            this.lblQRInfo.Text = "Scan this with your authenticator app above";
            // 
            // lblInstructions
            // 
            this.lblInstructions.BackColor = System.Drawing.Color.Transparent;
            this.lblInstructions.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInstructions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblInstructions.Location = new System.Drawing.Point(30, 70);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(307, 53);
            this.lblInstructions.TabIndex = 1;
            this.lblInstructions.Text = "<b>1.</b> Install Google Authenticator, Authy, or similar app<br>\r\n<b>2.</b> Scan" +
    " the QR code or enter the key manually<br>\r\n<b>3.</b> Enter the 6-digit code fro" +
    "m your app to verify";
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(373, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🔐 Set Up Two-Factor Authentication";
            // 
            // timerCountdown
            // 
            this.timerCountdown.Interval = 1000;
            // 
            // TOTPSetupForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(550, 750);
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TOTPSetupForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TOTP Setup";
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlCurrentCode.ResumeLayout(false);
            this.pnlCurrentCode.PerformLayout();
            this.pnlQRCode.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlMain;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblInstructions;
        private System.Windows.Forms.Label lblQRInfo;
        private System.Windows.Forms.Panel pnlQRCode;
        private System.Windows.Forms.Label lblQRPlaceholder;
        private System.Windows.Forms.Label lblSecretLabel;
        private Guna.UI2.WinForms.Guna2TextBox txtSecret;
        private Guna.UI2.WinForms.Guna2Button btnCopySecret;
        private Guna.UI2.WinForms.Guna2Panel pnlCurrentCode;
        private System.Windows.Forms.Label lblCurrentCode;
        private System.Windows.Forms.Label lblTimeRemaining;
        private System.Windows.Forms.Label lblVerifyLabel;
        private Guna.UI2.WinForms.Guna2TextBox txtVerificationCode;
        private Guna.UI2.WinForms.Guna2Button btnVerify;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private System.Windows.Forms.Timer timerCountdown;
    }
}