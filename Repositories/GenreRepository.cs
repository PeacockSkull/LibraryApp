using LibraryApp.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace LibraryApp.Repositories
{
    public class GenreRepository : IRepository<Genre>
    {
        private readonly string _connectionString;
        public GenreRepository(string connectionString) => _connectionString = connectionString;

        public Genre? GetById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand("SELECT Id, Name FROM Genres WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read()) return new Genre { Id = reader.GetInt32(0), Name = reader.GetString(1) };
            return null;
        }

        public IEnumerable<Genre> GetAll()
        {
            var genres = new List<Genre>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand("SELECT Id, Name FROM Genres ORDER BY Name", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read()) genres.Add(new Genre { Id = reader.GetInt32(0), Name = reader.GetString(1) });
            return genres;
        }

        public int Add(Genre genre)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand("INSERT INTO Genres (Name) VALUES (@name); SELECT last_insert_rowid()", connection);
            command.Parameters.AddWithValue("@name", genre.Name);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public bool Update(Genre genre)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand("UPDATE Genres SET Name = @name WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@name", genre.Name);
            command.Parameters.AddWithValue("@id", genre.Id);
            return command.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand("DELETE FROM Genres WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }
    }
}