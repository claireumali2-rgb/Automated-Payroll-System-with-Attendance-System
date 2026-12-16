
using AutomatedPayrollSystem.Database;
using MySql.Data.MySqlClient;
using System;

namespace AutomatedPayrollSystem.Services
{
    public class AdminSetup
    {
        public static bool CreateAdmin(
            string username,
            string password)
        {
            using (MySqlConnection connection =
                   DBConnection.GetConnection())
            {
                connection.Open();

                string checkQuery =
                    "SELECT COUNT(*) FROM users WHERE username = @username";

                using (MySqlCommand checkCommand =
                       new MySqlCommand(checkQuery, connection))
                {
                    checkCommand.Parameters.AddWithValue(
                        "@username", username);

                    int count = Convert.ToInt32(
                        checkCommand.ExecuteScalar());

                    if (count > 0)
                    {
                        return false;
                    }
                }

                string hashedPassword =
                    PasswordService.HashPassword(password);

                string insertQuery = @"
                    INSERT INTO users
                    (username, password_hash, role_id, account_status)
                    VALUES
                    (@username, @password_hash, 1, 'Active')";

                using (MySqlCommand command =
                       new MySqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@username", username);

                    command.Parameters.AddWithValue(
                        "@password_hash", hashedPassword);

                    command.ExecuteNonQuery();
                }

                return true;
            }
        }
    }
}
