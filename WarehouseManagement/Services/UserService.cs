using System.Data.SqlClient;
using WarehouseManagement.Data;
using WarehouseManagement.Models;

namespace WarehouseManagement.Services
{
    public class UserService
    {
        public User? Login(string username, string password)
        {
            string hashedPassword = DatabaseHelper.HashPassword(password);
            
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT UserID, Username, FullName, Role FROM Users WHERE Username = @username AND Password = @password";
                
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", hashedPassword);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserID = (int)reader["UserID"],
                                Username = (string)reader["Username"],
                                FullName = (string)reader["FullName"],
                                Role = (string)reader["Role"]
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool Register(string username, string password, string fullName, string role = "Staff")
        {
            try
            {
                string hashedPassword = DatabaseHelper.HashPassword(password);
                
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Users (Username, Password, FullName, Role) VALUES (@username, @password, @fullName, @role)";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", hashedPassword);
                        command.Parameters.AddWithValue("@fullName", fullName);
                        command.Parameters.AddWithValue("@role", role);
                        
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public bool IsUsernameExists(string username)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @username";
                
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    return (int)command.ExecuteScalar() > 0;
                }
            }
        }
    }
}