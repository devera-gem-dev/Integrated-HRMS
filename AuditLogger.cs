using System;
using System.Data.SqlClient;

namespace Siticone_hrms.Helpers
{
    public static class AuditLogger
    {
        private static string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;
              Integrated Security=True;
              Connect Timeout=30";

        /// <summary>
        /// Logs an event to the SystemAuditLog table
        /// </summary>
        public static bool LogEvent(
            string eventType,
            string description,
            string userEmail = null,
            bool isSuccessful = true,
            string additionalInfo = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO SystemAuditLog 
                        (EventType, EventDescription, UserEmail, IsSuccessful, AdditionalInfo, EventTime)
                        VALUES 
                        (@EventType, @Description, @UserEmail, @IsSuccessful, @AdditionalInfo, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EventType", eventType);
                        cmd.Parameters.AddWithValue("@Description", description);
                        cmd.Parameters.AddWithValue("@UserEmail", (object)userEmail ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@IsSuccessful", isSuccessful);
                        cmd.Parameters.AddWithValue("@AdditionalInfo", (object)additionalInfo ?? DBNull.Value);

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Logs a login attempt
        /// </summary>
        public static void LogLoginAttempt(string email, bool success, string reason = null)
        {
            string eventType = success ? "Login Success" : "Login Failed";
            string description = success
                ? $"User {email} logged in successfully"
                : $"Failed login attempt for {email}: {reason}";

            LogEvent(eventType, description, email, success);
        }

        /// <summary>
        /// Logs a 2FA event
        /// </summary>
        public static void Log2FAEvent(string email, string action, bool success)
        {
            string description = $"2FA {action} for {email}";
            LogEvent("2FA", description, email, success);
        }

        /// <summary>
        /// Logs a settings change
        /// </summary>
        public static void LogSettingChange(string settingKey, string oldValue, string newValue, string changedBy)
        {
            string description = $"Setting '{settingKey}' changed from '{oldValue}' to '{newValue}'";
            LogEvent("Settings Change", description, changedBy, true);
        }
    }
}