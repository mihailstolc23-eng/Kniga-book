using Npgsql;
using System;
using System.Windows.Forms;

namespace Kniga_book
{
    class Database
    {
        private static string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=password;Database=bookstore";

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }

        public void CheckConnection()
        {
            using (var connection = GetConnection())
            {
                try
                {
                    connection.Open();
                    MessageBox.Show("Connection successful!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
