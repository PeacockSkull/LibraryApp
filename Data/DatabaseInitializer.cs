using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace LibraryApp.Data
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;

        public DatabaseInitializer(string databasePath)
        {
            _connectionString = $"Data Source={databasePath}";
        }

        public void Initialize()
        {
            try
            {
                CreateTables();
                SeedData();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка инициализации БД: {ex.Message}");
                throw;
            }
        }

        private void CreateTables()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var createAuthorsTable = @"
                CREATE TABLE IF NOT EXISTS Authors (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL
                )";

            var createGenresTable = @"
                CREATE TABLE IF NOT EXISTS Genres (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE
                )";

            var createBooksTable = @"
                CREATE TABLE IF NOT EXISTS Books (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    AuthorId INTEGER NOT NULL,
                    GenreId INTEGER NOT NULL,
                    Year INTEGER NOT NULL,
                    Pages INTEGER NOT NULL,
                    Status INTEGER NOT NULL DEFAULT 0,
                    Notes TEXT,
                    FOREIGN KEY (AuthorId) REFERENCES Authors(Id) ON DELETE CASCADE,
                    FOREIGN KEY (GenreId) REFERENCES Genres(Id) ON DELETE CASCADE
                )";

            using var cmd1 = new SqliteCommand(createAuthorsTable, connection);
            cmd1.ExecuteNonQuery();

            using var cmd2 = new SqliteCommand(createGenresTable, connection);
            cmd2.ExecuteNonQuery();

            using var cmd3 = new SqliteCommand(createBooksTable, connection);
            cmd3.ExecuteNonQuery();
        }

        private void SeedData()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Очищаем ВСЕ таблицы перед вставкой
            using var clearCommand = new SqliteCommand("DELETE FROM Books; DELETE FROM Authors; DELETE FROM Genres;", connection);
            clearCommand.ExecuteNonQuery();

            // Сбрасываем автоинкремент (чтобы ID начинались с 1)
            using var resetAuthors = new SqliteCommand("DELETE FROM sqlite_sequence WHERE name='Authors';", connection);
            resetAuthors.ExecuteNonQuery();
            using var resetGenres = new SqliteCommand("DELETE FROM sqlite_sequence WHERE name='Genres';", connection);
            resetGenres.ExecuteNonQuery();
            using var resetBooks = new SqliteCommand("DELETE FROM sqlite_sequence WHERE name='Books';", connection);
            resetBooks.ExecuteNonQuery();

            // Вставляем жанры
            var insertGenre = new SqliteCommand("INSERT INTO Genres (Name) VALUES (@name)", connection);
            foreach (var genre in new[] { "Роман", "Детектив", "Фантастика", "Научная литература", "Поэзия" })
            {
                insertGenre.Parameters.Clear();
                insertGenre.Parameters.AddWithValue("@name", genre);
                insertGenre.ExecuteNonQuery();
            }

            // Вставляем авторов
            var insertAuthor = new SqliteCommand("INSERT INTO Authors (FirstName, LastName) VALUES (@firstName, @lastName)", connection);
            foreach (var (first, last) in new[] { ("Лев", "Толстой"), ("Фёдор", "Достоевский"), ("Джордж", "Оруэлл"), ("Михаил", "Булгаков") })
            {
                insertAuthor.Parameters.Clear();
                insertAuthor.Parameters.AddWithValue("@firstName", first);
                insertAuthor.Parameters.AddWithValue("@lastName", last);
                insertAuthor.ExecuteNonQuery();
            }

            // Вставляем книги
            var insertBook = new SqliteCommand(@"INSERT INTO Books (Title, AuthorId, GenreId, Year, Pages, Status, Notes) VALUES (@title, @authorId, @genreId, @year, @pages, @status, @notes)", connection);
            var books = new[] {
        ("Война и мир", 1, 1, 1869, 1225, 2, "Классика русской литературы"),
        ("Преступление и наказание", 2, 1, 1866, 671, 1, "В процессе чтения"),
        ("1984", 3, 3, 1949, 328, 0, "Планирую прочитать"),
        ("Мастер и Маргарита", 4, 1, 1967, 480, 2, "Любимая книга")
    };
            foreach (var (title, authorId, genreId, year, pages, status, notes) in books)
            {
                insertBook.Parameters.Clear();
                insertBook.Parameters.AddWithValue("@title", title);
                insertBook.Parameters.AddWithValue("@authorId", authorId);
                insertBook.Parameters.AddWithValue("@genreId", genreId);
                insertBook.Parameters.AddWithValue("@year", year);
                insertBook.Parameters.AddWithValue("@pages", pages);
                insertBook.Parameters.AddWithValue("@status", status);
                insertBook.Parameters.AddWithValue("@notes", notes);
                insertBook.ExecuteNonQuery();
            }
        }

        public string GetConnectionString() => _connectionString;
    }
}

