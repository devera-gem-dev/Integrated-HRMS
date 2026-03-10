using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Siticone_hrms.Helpers;

namespace Siticone_hrms
{
    public partial class FirstRunSetupForm : Form
    {
        public FirstRunSetupForm()
        {
            InitializeComponent();

            // Wire up event handlers
            this.Load += FirstRunSetupForm_Load;
            btnComplete.Click += BtnComplete_Click;
            btnCancel.Click += BtnCancel_Click;

            // Add Enter key handling for form submission
            txtFullName.KeyDown += TextBox_KeyDown;
            txtEmail.KeyDown += TextBox_KeyDown;
            txtPassword.KeyDown += TextBox_KeyDown;
            txtConfirmPassword.KeyDown += TextBox_KeyDown;

            // Set UseSystemPasswordChar for password fields
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
        }

        private void FirstRunSetupForm_Load(object sender, EventArgs e)
        {
            txtFullName.Focus();
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnComplete_Click(sender, e);
            }
        }

        private void BtnComplete_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (!ValidateInputs())
                return;

            try
            {
                // Disable buttons to prevent double-click
                btnComplete.Enabled = false;
                btnCancel.Enabled = false;

                string fullName = txtFullName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text.Trim();

                // Hash the password using BCrypt (more secure than SHA256)
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

                // Save to SystemSettings
                bool success = true;
                success &= SystemSettingsHelper.UpdateSetting("OwnerEmail", email);
                success &= SystemSettingsHelper.UpdateSetting("OwnerPasswordHash", passwordHash);
                success &= SystemSettingsHelper.UpdateSetting("OwnerFullName", fullName);
                success &= SystemSettingsHelper.UpdateSetting("FirstRunCompleted", "1");

                if (success)
                {
                    MessageBox.Show(
                        "Setup completed successfully!\n\n" +
                        "Your owner account has been created.\n" +
                        "You can now log in with your credentials.",
                        "Setup Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Failed to save settings. Please try again.",
                        "Setup Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    btnComplete.Enabled = true;
                    btnCancel.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred during setup:\n\n{ex.Message}",
                    "Setup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                btnComplete.Enabled = true;
                btnCancel.Enabled = true;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to cancel the setup?\n\nThe application will close.",
                "Cancel Setup",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private bool ValidateInputs()
        {
            // Validate Full Name
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                ShowValidationError("Please enter your full name.", txtFullName);
                return false;
            }

            if (txtFullName.Text.Trim().Length < 2)
            {
                ShowValidationError("Full name must be at least 2 characters long.", txtFullName);
                return false;
            }

            // Validate Email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                ShowValidationError("Please enter your email address.", txtEmail);
                return false;
            }

            if (!IsValidEmail(txtEmail.Text.Trim()))
            {
                ShowValidationError("Please enter a valid email address.", txtEmail);
                return false;
            }

            // Validate Password
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowValidationError("Please enter a password.", txtPassword);
                return false;
            }

            if (txtPassword.Text.Length < 8)
            {
                ShowValidationError("Password must be at least 8 characters long.", txtPassword);
                return false;
            }

            // Validate Password Strength
            if (!IsStrongPassword(txtPassword.Text))
            {
                DialogResult result = MessageBox.Show(
                    "Your password is weak. For better security, it should contain:\n" +
                    "• At least one uppercase letter\n" +
                    "• At least one lowercase letter\n" +
                    "• At least one number\n\n" +
                    "Do you want to continue with this password?",
                    "Weak Password",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.No)
                {
                    txtPassword.Focus();
                    return false;
                }
            }

            // Validate Confirm Password
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                ShowValidationError("Please confirm your password.", txtConfirmPassword);
                return false;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ShowValidationError("Passwords do not match.", txtConfirmPassword);
                return false;
            }

            return true;
        }

        private void ShowValidationError(string message, Control control)
        {
            MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, pattern);
            }
            catch
            {
                return false;
            }
        }

        private bool IsStrongPassword(string password)
        {
            // Check for at least one uppercase, one lowercase, and one digit
            bool hasUpper = Regex.IsMatch(password, @"[A-Z]");
            bool hasLower = Regex.IsMatch(password, @"[a-z]");
            bool hasDigit = Regex.IsMatch(password, @"\d");

            return hasUpper && hasLower && hasDigit;
        }
    }
}