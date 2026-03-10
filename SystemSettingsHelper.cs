using System;
using System.Data.SqlClient;

namespace Siticone_hrms.Helpers
{
    public static class SystemSettingsHelper
    {
        private static string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;
              Integrated Security=True;
              Connect Timeout=30";

        /// <summary>
        /// Get a system setting value
        /// </summary>
        public static string GetSetting(string key)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT SettingValue FROM SystemSettings WHERE SettingKey = @Key";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Key", key);
                        object result = cmd.ExecuteScalar();
                        return result?.ToString() ?? string.Empty;
                    }
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Update a system setting value
        /// </summary>
        public static bool UpdateSetting(string key, string value)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE SystemSettings 
                        SET SettingValue = @Value, LastUpdated = GETDATE() 
                        WHERE SettingKey = @Key;
                        
                        IF @@ROWCOUNT = 0
                        BEGIN
                            INSERT INTO SystemSettings (SettingKey, SettingValue)
                            VALUES (@Key, @Value);
                        END";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Key", key);
                        cmd.Parameters.AddWithValue("@Value", value ?? string.Empty);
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
        /// Check if first run (setup needed)
        /// </summary>
        public static bool IsFirstRun()
        {
            string value = GetSetting("FirstRunCompleted");
            return value != "1";
        }

        /// <summary>
        /// Mark first run as completed
        /// </summary>
        public static void CompleteFirstRun()
        {
            UpdateSetting("FirstRunCompleted", "1");
        }

        // Owner-specific helpers
        public static string GetOwnerEmail() => GetSetting("OwnerEmail");
        public static string GetOwnerPasswordHash() => GetSetting("OwnerPasswordHash");
        public static string GetOwnerFullName() => GetSetting("OwnerFullName");
        public static bool IsTOTPEnabled() => GetSetting("TOTPEnabled") == "1";
        public static string GetTOTPSecret() => GetSetting("TOTPSecret");

        public static bool SetOwnerCredentials(string email, string passwordHash)
        {
            return UpdateSetting("OwnerEmail", email) &&
                   UpdateSetting("OwnerPasswordHash", passwordHash);
        }

        public static bool EnableTOTP(string secret)
        {
            return UpdateSetting("TOTPSecret", secret) &&
                   UpdateSetting("TOTPEnabled", "1");
        }

        public static bool DisableTOTP()
        {
            return UpdateSetting("TOTPSecret", "") &&
                   UpdateSetting("TOTPEnabled", "0");
        }
    }
}