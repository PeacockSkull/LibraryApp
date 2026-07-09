using LibraryApp.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace LibraryApp.Repositories
{
    public class BookRepository : IRepository<Book>
    {
        private readonly string _connectionString;
        public BookRepository(string connectionString) => _connectionString = connectionString;

        public Book? GetById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var query = @"SELECT b.Id, b.Title, b.AuthorId, b.GenreId, b.Year, b.Pages, b.Status, b.Notes, a.FirstName, a.LastName, g.Name FROM Books b LEFT JOIN Authors a ON b.AuthorId = a.Id LEFT JOIN Genres g ON b.GenreId = g.Id WHERE b.Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read()) return MapBook(reader);
            return null;
        }

        public IEnumerable<Book> GetAll()
        {
            var books = new List<Book>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var query = @"SELECT b.Id, b.Title, b.AuthorId, b.GenreId, b.Year, b.Pages, b.Status, b.Notes, a.FirstName, a.LastName, g.Name FROM Books b LEFT JOIN Authors a ON b.AuthorId = a.Id LEFT JOIN Genres g ON b.GenreId = g.Id ORDER BY b.Title";
            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();
            while (reader.Read()) books.Add(MapBook(reader));
            return books;
        }

        public IEnumerable<Book> GetByStatus(BookStatus status)
        {
            var books = new List<Book>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var query = @"SELECT b.Id, b.Title, b.AuthorId, b.GenreId, b.Year, b.Pages, b.Status, b.Notes, a.FirstName, a.LastName, g.Name FROM Books b LEFT JOIN Authors a ON b.AuthorId = a.Id LEFT JOIN Genres g ON b.GenreId = g.Id WHERE b.Status = @status ORDER BY b.Title";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@status", (int)status);
            using var reader = command.ExecuteReader();
            while (reader.Read()) books.Add(MapBook(reader));
            return books;
        }

        public int Add(Book book)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();
                var query = @"INSERT INTO Books (Title, AuthorId, GenreId, Year, Pages, Status, Notes) VALUES (@title, @authorId, @genreId, @year, @pages, @status, @notes); SELECT last_insert_rowid()";
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@title", book.Title);
                command.Parameters.AddWithValue("@authorId", book.AuthorId);
                command.Parameters.AddWithValue("@genreId", book.GenreId);
                command.Parameters.AddWithValue("@year", book.Year);
                command.Parameters.AddWithValue("@pages", book.Pages);
                command.Parameters.AddWithValue("@status", (int)book.Status);
                command.Parameters.AddWithValue("@notes", book.Notes);
                return Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                throw;
            }
        }


        public bool Update(Book book)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();
                var query = @"UPDATE Books SET Title = @title, AuthorId = @authorId, GenreId = @genreId, Year = @year, Pages = @pages, Status = @status, Notes = @notes WHERE Id = @id";
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@title", book.Title);
                command.Parameters.AddWithValue("@authorId", book.AuthorId);
                command.Parameters.AddWithValue("@genreId", book.GenreId);
                command.Parameters.AddWithValue("@year", book.Year);
                command.Parameters.AddWithValue("@pages", book.Pages);
                command.Parameters.AddWithValue("@status", (int)book.Status);
                command.Parameters.AddWithValue("@notes", book.Notes);
                command.Parameters.AddWithValue("@id", book.Id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновлению книги в БД: {ex.Message}");
                throw;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();
                using var command = new SqliteCommand("DELETE FROM Books WHERE Id = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка удаления книги из БД: {ex.Message}");
                throw;
            }
        }

        private Book MapBook(SqliteDataReader reader)
        {
            return new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                AuthorId = reader.GetInt32(2),
                GenreId = reader.GetInt32(3),
                Year = reader.GetInt32(4),
                Pages = reader.GetInt32(5),
                Status = (BookStatus)reader.GetInt32(6),
                Notes = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                Author = !reader.IsDBNull(8) ? new Author { FirstName = reader.GetString(8), LastName = reader.GetString(9) } : null,
                Genre = !reader.IsDBNull(10) ? new Genre { Name = reader.GetString(10) } : null
            };
        }
    }
}
