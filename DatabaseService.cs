using System;
using System.Data;
using System.Threading;
using Dapper;
using Npgsql;

namespace App
{
    public class DatabaseService : MarshalByRefObject
    {
        private readonly string connectionString =
            "Host=localhost;Database=CS_HW_26;Username=postgres;";

        private IDbConnection CreateConnection()
        {
            return new NpgsqlConnection(connectionString);
        }

        public void CreateTable()
        {
            try
            {
                using var connection = CreateConnection();
                connection.Execute("""
                    CREATE TABLE IF NOT EXISTS persons (
                        id SERIAL PRIMARY KEY,
                        name TEXT NOT NULL
                    )
                """);
                Console.WriteLine("Table ready");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateTable error: {ex.Message}");
            }
        }

        public void CreatePerson(string name)
        {
            try
            {
                using var connection = CreateConnection();
                var id = connection.ExecuteScalar<int>(
                    "INSERT INTO persons(name) VALUES(@Name) RETURNING id",
                    new { Name = name }
                );
                Console.WriteLine($"Created person with id {id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create error: {ex.Message}");
            }
        }

        public void ReadPerson(int id)
        {
            try
            {
                using var connection = CreateConnection();
                var person = connection.QuerySingleOrDefault<Person>(
                    "SELECT id, name FROM persons WHERE id = @Id",
                    new { Id = id }
                );

                if (person == null)
                    Console.WriteLine("Person not found");
                else
                    Console.WriteLine($"Read person: {person.Id} {person.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Read error: {ex.Message}");
            }
        }

        public void UpdatePerson(int id, string name)
        {
            try
            {
                using var connection = CreateConnection();
                var rows = connection.Execute(
                    "UPDATE persons SET name = @Name WHERE id = @Id",
                    new { Id = id, Name = name }
                );
                Console.WriteLine(rows > 0 ? "Updated person" : "Update failed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Update error: {ex.Message}");
            }
        }

        public void DeletePerson(int id)
        {
            try
            {
                using var connection = CreateConnection();
                var rows = connection.Execute(
                    "DELETE FROM persons WHERE id = @Id",
                    new { Id = id }
                );
                Console.WriteLine(rows > 0 ? "Deleted person" : "Delete failed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Delete error: {ex.Message}");
            }
        }
    }
}