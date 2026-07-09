using LibraryApp.Models;
using LibraryApp.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace LibraryApp.ViewModels
{
    public class ReportViewModel : INotifyPropertyChanged
    {
        private readonly BookRepository _bookRepo;
        private readonly GenreRepository _genreRepo;

        private int _totalBooks;
        private int _notReadCount;
        private int _readingCount;
        private int _readCount;
        private string _topGenres = string.Empty;

        public int TotalBooks { get => _totalBooks; set { _totalBooks = value; OnPropertyChanged(); } }
        public int NotReadCount { get => _notReadCount; set { _notReadCount = value; OnPropertyChanged(); } }
        public int ReadingCount { get => _readingCount; set { _readingCount = value; OnPropertyChanged(); } }
        public int ReadCount { get => _readCount; set { _readCount = value; OnPropertyChanged(); } }
        public string TopGenres { get => _topGenres; set { _topGenres = value; OnPropertyChanged(); } }

        public RelayCommand ExportCommand { get; }
        public RelayCommand CloseCommand { get; }

        public event EventHandler? CloseRequested;
        public event PropertyChangedEventHandler? PropertyChanged;

        public ReportViewModel(string connectionString)
        {
            _bookRepo = new BookRepository(connectionString);
            _genreRepo = new GenreRepository(connectionString);

            ExportCommand = new RelayCommand(_ => ExportToTxt());
            CloseCommand = new RelayCommand(_ => CloseRequested?.Invoke(this, EventArgs.Empty));

            LoadReport();
        }

        private void LoadReport()
        {
            var allBooks = _bookRepo.GetAll();

            TotalBooks = allBooks.Count();
            NotReadCount = allBooks.Count(b => b.Status == BookStatus.NotRead);
            ReadingCount = allBooks.Count(b => b.Status == BookStatus.Reading);
            ReadCount = allBooks.Count(b => b.Status == BookStatus.Read);

            var topGenresList = allBooks
                .GroupBy(b => b.Genre?.Name ?? "Неизвестно")
                .Select(g => new { Genre = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(3)
                .ToList();

            TopGenres = topGenresList.Count > 0
                ? string.Join("\n", topGenresList.Select((g, i) => $"{i + 1}. {g.Genre} — {g.Count} книг"))
                : "Нет данных";
        }

        private void ExportToTxt()
        {
            try
            {
                var path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"Report_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt"
                );

                var lines = new List<string>
                {
                    "=== ОТЧЁТ ПО КОЛЛЕКЦИИ КНИГ ===",
                    $"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}",
                    "",
                    $"Всего книг: {TotalBooks}",
                    $"Не прочитано: {NotReadCount}",
                    $"Читается: {ReadingCount}",
                    $"Прочитано: {ReadCount}",
                    "",
                    "Топ-3 жанра:",
                    TopGenres,
                    "",
                    "=== КОНЕЦ ОТЧЁТА ==="
                };

                File.WriteAllLines(path, lines);
                Console.WriteLine($" Отчёт сохранён: {path}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Ошибка экспорта: {ex.Message}");
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
