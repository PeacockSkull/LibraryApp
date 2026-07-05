using LibraryApp.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace LibraryApp.Repositories
{
    public class AuthorRepository : IRepository<Author>
    {
        private readonly string _connectionString;
        public AuthorRepository(string connectionString) => _connectionString = connectionString;

        public Author? GetById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand("SELECT Id, FirstName, LastName FROM Authors WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read()) return new Author { Id = reader.GetInt32(0), FirstName = reader.GetString(1), LastName = reader.GetString(2) };
            return null;
        }

        public IEnumerable<Author> GetAll()
        {
            var authors = new List<Author>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand("SELECT Id, FirstName, LastName FROM Authors ORDER BY LastName", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read()) authors.Add(new Author { Id = reader.GetInt32(0), FirstName = reader.GetString(1), LastName = reader.GetString(2) });
            return authors;
        }

        public int Add(Author author)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand("INSERT INTO Authors (FirstName, LastName) VALUES (@firstName, @lastName); SELECT last_insert_rowid()", connection);
            command.Parameters.AddWithValue("@firstName", author.FirstName);
            command.Parameters.AddWithValue("@lastName", author.LastName);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public bool Update(Author author)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand("UPDATE Authors SET FirstName = @firstName, LastName = @lastName WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@firstName", author.FirstName);
            command.Parameters.AddWithValue("@lastName", author.LastName);
            command.Parameters.AddWithValue("@id", author.Id);
            return command.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand("DELETE FROM Authors WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }
    }
}
