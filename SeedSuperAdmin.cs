//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Data.SqlClient;

//namespace Siticone_hrms
//{
//    public static class SeedSuperAdmin
//    {
//        public static void CreateOwnerIfNotExists()
//        {
//            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\AdminPc\\OneDrive\\Documents\\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";

//            string email = "hrms.jeffandjess@gmail.com";
//            string username = "Owner";
//            string rawPassword = "Temporary@2025";
//            string role = "SuperAdmin";

//            string passwordHash = BCrypt.Net.BCrypt.HashPassword(rawPassword);

//            using (SqlConnection con = new SqlConnection(connectionString))
//            {
//                con.Open();

//                // Check if owner already exists
//                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
//                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
//                checkCmd.Parameters.AddWithValue("@Email", email);

//                int exists = (int)checkCmd.ExecuteScalar();
//                if (exists > 0)
//                    return; // already created

//                // Insert owner
//                string insertQuery = @"
//                    INSERT INTO Users (Username, Email, PasswordHash, Role, IsActive, CreatedAt)
//                    VALUES (@Username, @Email, @PasswordHash, @Role, 1, GETDATE())";

//                SqlCommand insertCmd = new SqlCommand(insertQuery, con);
//                insertCmd.Parameters.AddWithValue("@Username", username);
//                insertCmd.Parameters.AddWithValue("@Email", email);
//                insertCmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
//                insertCmd.Parameters.AddWithValue("@Role", role);

//                insertCmd.ExecuteNonQuery();
//            }
//        }
//    }
//}


using System;
using Siticone_hrms.Helpers;

namespace Siticone_hrms
{
    /// <summary>
    /// Helper class to ensure owner account exists
    /// Refactored to use SystemSettings instead of Users table
    /// </summary>
    public static class SeedSuperAdmin
    {
        /// <summary>
        /// Creates owner account if it doesn't exist
        /// Now uses SystemSettings table instead of Users table
        /// </summary>
        public static void CreateOwnerIfNotExists()
        {
            try
            {
                // Check if owner already exists in SystemSettings
                string ownerEmail = SystemSettingsHelper.GetOwnerEmail();

                if (!string.IsNullOrEmpty(ownerEmail))
                {
                    // Owner exists, no need to seed
                    return;
                }

                // Owner doesn't exist - create default owner
                // NOTE: In production, you should change these default credentials!
                string defaultEmail = "admin@hrms.com";
                string defaultPassword = "Admin@123";
                string defaultFullName = "System Administrator";

                // Hash the password using BCrypt
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(defaultPassword);

                // Save to SystemSettings
                bool success = true;
                success &= SystemSettingsHelper.UpdateSetting("OwnerEmail", defaultEmail);
                success &= SystemSettingsHelper.UpdateSetting("OwnerPasswordHash", passwordHash);
                success &= SystemSettingsHelper.UpdateSetting("OwnerFullName", defaultFullName);
                success &= SystemSettingsHelper.UpdateSetting("FirstRunCompleted", "1");

                if (success)
                {
                    // Log the seeding
                    AuditLogger.LogEvent("Owner Seeded",
                        $"Default owner account created: {defaultEmail}",
                        defaultEmail, true);

                    // Optional: Show notification
                    // Uncomment if you want to notify user
                    /*
                    System.Windows.Forms.MessageBox.Show(
                        "Default owner account created:\n\n" +
                        $"Email: {defaultEmail}\n" +
                        $"Password: {defaultPassword}\n\n" +
                        "IMPORTANT: Please change these credentials immediately!",
                        "Default Account Created",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Warning
                    );
                    */
                }
                else
                {
                    AuditLogger.LogEvent("Owner Seed Failed",
                        "Failed to create default owner account", null, false);
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't crash the application
                AuditLogger.LogEvent("Owner Seed Error",
                    $"Error creating owner: {ex.Message}", null, false, ex.StackTrace);
            }
        }

        /// <summary>
        /// Migrates old Users table owner to SystemSettings
        /// Use this ONE TIME if you have existing data in Users table
        /// </summary>
        public static void MigrateOwnerFromUsersTable()
        {
            try
            {
                // Check if migration already done
                string existingEmail = SystemSettingsHelper.GetOwnerEmail();
                if (!string.IsNullOrEmpty(existingEmail))
                {
                    return; // Already migrated
                }

                // Try to get owner from old Users table
                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
                    AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;
                    Integrated Security=True;
                    Connect Timeout=30";

                using (System.Data.SqlClient.SqlConnection conn =
                    new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT TOP 1 Email, PasswordHash, Username 
                        FROM Users 
                        WHERE Role = 'Owner' OR Role = 'Admin' 
                        ORDER BY UserID ASC";

                    using (System.Data.SqlClient.SqlCommand cmd =
                        new System.Data.SqlClient.SqlCommand(query, conn))
                    {
                        using (System.Data.SqlClient.SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string email = reader["Email"].ToString();
                                string passwordHash = reader["PasswordHash"].ToString();
                                string username = reader["Username"].ToString();

                                // Migrate to SystemSettings
                                SystemSettingsHelper.UpdateSetting("OwnerEmail", email);
                                SystemSettingsHelper.UpdateSetting("OwnerPasswordHash", passwordHash);
                                SystemSettingsHelper.UpdateSetting("OwnerFullName", username);
                                SystemSettingsHelper.UpdateSetting("FirstRunCompleted", "1");

                                AuditLogger.LogEvent("Migration Complete",
                                    $"Owner migrated from Users table: {email}",
                                    email, true);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Migration failed, will fall back to CreateOwnerIfNotExists
                AuditLogger.LogEvent("Migration Failed",
                    $"Could not migrate from Users table: {ex.Message}",
                    null, false);
            }
        }
    }
}