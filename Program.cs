using System;
using System.Windows.Forms;
using Siticone_hrms.Helpers;

namespace Siticone_hrms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);


                if (!CheckDatabaseConnection())
                {
                    MessageBox.Show(
                        "Cannot connect to the database.\n\n" +
                        "Please ensure the database file exists and is accessible.",
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                if (SystemSettingsHelper.IsFirstRun())
                {

                    using (FirstRunSetupForm setupForm = new FirstRunSetupForm())
                    {
                        DialogResult result = setupForm.ShowDialog();

                        if (result != DialogResult.OK)
                        {
                            MessageBox.Show(
                                "Setup is required to use the application.\n\n" +
                                "The application will now close.",
                                "Setup Required",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                            return;
                        }

                        
                        AuditLogger.LogEvent("First Run Complete",
                            "Initial system setup completed",
                            SystemSettingsHelper.GetOwnerEmail(), true);
                    }
                }
                else
                {                
                    EnsureOwnerExists();
                }               
                Application.Run(new Facerecognitionkioskmode());
            }
            catch (Exception ex)
            {
                try
                {
                    AuditLogger.LogEvent("Critical Error",
                        $"Application startup failed: {ex.Message}",
                        null, false, ex.StackTrace);
                }
                catch { }
                MessageBox.Show(
                    "An unexpected error occurred:\n\n" + ex.Message + "\n\n" +
                    "The application will now close.",
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private static bool CheckDatabaseConnection()
        {
            try
            {
                string testValue = SystemSettingsHelper.GetSetting("FirstRunCompleted");
                return true;
            }
            catch
            {
                return false;
            }
        }
        private static void EnsureOwnerExists()
        {
            try
            {
                string ownerEmail = SystemSettingsHelper.GetOwnerEmail();
                if (string.IsNullOrEmpty(ownerEmail))
                {
                    AuditLogger.LogEvent("Owner Missing",
                        "Owner account not found, forcing setup", null, false);

                    SystemSettingsHelper.UpdateSetting("FirstRunCompleted", "0");
                }
            }
            catch
            {
                
            }
        }
    }
}