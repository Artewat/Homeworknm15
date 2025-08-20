using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=OnlineStore;Trusted_Connection=True;TrustServerCertificate=True;";

        using var connection = new SqlConnection(connectionString);
        connection.Open();

        string sql = "SELECT Name, Price FROM dbo.Products ORDER BY Id";

        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            string name = reader.GetString(0);
            decimal price = reader.GetDecimal(1);
            Console.WriteLine($"Название: {name}, Цена: {price:F2}");
        }
    }
}
