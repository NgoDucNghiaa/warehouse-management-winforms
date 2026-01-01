using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace WarehouseManagement.Data
{
    public static class DatabaseHelper
    {
        private static string connectionString = "Server=localhost;Database=WarehouseManagement;Integrated Security=true;TrustServerCertificate=true;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool CreateDatabaseAndTables()
        {
            try
            {
                // Create database
                string masterConnString = "Server=localhost;Database=master;Integrated Security=true;TrustServerCertificate=true;";
                using (var connection = new SqlConnection(masterConnString))
                {
                    connection.Open();
                    
                    string checkDb = "SELECT COUNT(*) FROM sys.databases WHERE name = 'WarehouseManagement'";
                    using (var cmd = new SqlCommand(checkDb, connection))
                    {
                        if ((int)cmd.ExecuteScalar() == 0)
                        {
                            string createDb = "CREATE DATABASE WarehouseManagement";
                            using (var createCmd = new SqlCommand(createDb, connection))
                            {
                                createCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                // Create tables
                using (var connection = GetConnection())
                {
                    connection.Open();
                    
                    string createTables = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                        CREATE TABLE Users (
                            UserID INT PRIMARY KEY IDENTITY(1,1),
                            Username VARCHAR(50) UNIQUE NOT NULL,
                            Password VARCHAR(255) NOT NULL,
                            FullName NVARCHAR(100),
                            Role NVARCHAR(50) DEFAULT 'Staff'
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categories' AND xtype='U')
                        CREATE TABLE Categories (
                            CategoryID INT PRIMARY KEY IDENTITY(1,1),
                            CategoryName NVARCHAR(100) NOT NULL,
                            Description NVARCHAR(500)
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Units' AND xtype='U')
                        CREATE TABLE Units (
                            UnitID INT PRIMARY KEY IDENTITY(1,1),
                            UnitName NVARCHAR(50) NOT NULL
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
                        CREATE TABLE Products (
                            ProductID NVARCHAR(50) PRIMARY KEY,
                            ProductName NVARCHAR(200) NOT NULL,
                            CategoryID INT,
                            UnitID INT,
                            UnitPrice DECIMAL(18, 2) DEFAULT 0,
                            MinStock INT DEFAULT 0,
                            IsActive BIT DEFAULT 1
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Inventories' AND xtype='U')
                        CREATE TABLE Inventories (
                            ProductID NVARCHAR(50) PRIMARY KEY,
                            Quantity INT DEFAULT 0,
                            LastUpdated DATETIME DEFAULT GETDATE()
                        );
                    ";

                    using (var cmd = new SqlCommand(createTables, connection))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Insert sample data
                    string sampleData = @"
                        IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
                            INSERT INTO Users (Username, Password, FullName, Role) 
                            VALUES ('admin', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', N'Administrator', 'Admin');

                        IF NOT EXISTS (SELECT * FROM Categories WHERE CategoryName = N'Điện tử')
                            INSERT INTO Categories (CategoryName, Description) VALUES (N'Điện tử', N'Các sản phẩm điện tử');

                        IF NOT EXISTS (SELECT * FROM Units WHERE UnitName = N'Cái')
                            INSERT INTO Units (UnitName) VALUES (N'Cái');
                    ";

                    using (var cmd = new SqlCommand(sampleData, connection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}