using LibraryApp.Models;
using LibraryApp.Repositories;
using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace LibraryApp.ViewModels
{
    public class BookEditViewModel : INotifyPropertyChanged
    {
        private readonly BookRepository _bookRepo;
        private readonly AuthorRepository _authorRepo;
        private readonly GenreRepository _genreRepo;
        private readonly Book _book;

        private string _title = string.Empty;
        private string _author = string.Empty;
        private string _genre = string.Empty;
        private string _year = string.Empty;
        private string _pages = string.Empty;
        private string _status = "Не прочитана";

        private string _titleError = string.Empty;
        private string _yearError = string.Empty;
        private string _pagesError = string.Empty;
        private string _generalError = string.Empty;

        public string Title { get => _title; set { _title = value; OnPropertyChanged(); Validate(); } }
        public string Author { get => _author; set { _author = value; OnPropertyChanged(); } }
        public string Genre { get => _genre; set { _genre = value; OnPropertyChanged(); } }
        public string Year { get => _year; set { _year = value; OnPropertyChanged(); Validate(); } }
        public string Pages { get => _pages; set { _pages = value; OnPropertyChanged(); Validate(); } }
        public string Status { get => _status; set { _status = value; OnPropertyChanged(); } }

        public string TitleError { get => _titleError; set { _titleError = value; OnPropertyChanged(); } }
        public string YearError { get => _yearError; set { _yearError = value; OnPropertyChanged(); } }
        public string PagesError { get => _pagesError; set { _pagesError = value; OnPropertyChanged(); } }
        public string GeneralError { get => _generalError; set { _generalError = value; OnPropertyChanged(); } }

        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }

        public event EventHandler? CloseRequested;
        public event PropertyChangedEventHandler? PropertyChanged;

        public BookEditViewModel(Book book, string connectionString)
        {
            _book = book;
            _bookRepo = new BookRepository(connectionString);
            _authorRepo = new AuthorRepository(connectionString);
            _genreRepo = new GenreRepository(connectionString);

            Title = book.Title;
            Author = book.Author?.FullName ?? "";
            Genre = book.Genre?.Name ?? "";
            Year = book.Year.ToString();
            Pages = book.Pages.ToString();
            Status = book.Status.ToString();

            SaveCommand = new RelayCommand(_ => Save(), _ => IsValid());
            CancelCommand = new RelayCommand(_ => CloseRequested?.Invoke(this, EventArgs.Empty));
        }

        private bool IsValid()
        {
            TitleError = string.IsNullOrWhiteSpace(Title) ? "Введите название" : "";
            YearError = (!int.TryParse(Year, out int y) || y < 1450 || y > DateTime.Now.Year) ? $"Год от 1450 до {DateTime.Now.Year}" : "";
            PagesError = (!int.TryParse(Pages, out int p) || p < 1 || p > 10000) ? "Страниц от 1 до 10000" : "";

            return string.IsNullOrEmpty(TitleError) &&
                   string.IsNullOrEmpty(YearError) &&
                   string.IsNullOrEmpty(PagesError);
        }

        private void Validate() => SaveCommand?.RaiseCanExecuteChanged();

        private void Save()
        {
            try
            {
                _book.Title = Title;

                var author = _authorRepo.GetAll().FirstOrDefault(a => a.FullName == Author);
                if (author == null)
                {
                    var parts = Author.Split(' ');
                    author = new Author
                    {
                        FirstName = parts.Length > 1 ? parts[0] : Author,
                        LastName = parts.Length > 1 ? parts[^1] : string.Empty
                    };
                    _authorRepo.Add(author);
                }
                _book.AuthorId = author.Id;

                var genre = _genreRepo.GetAll().FirstOrDefault(g => g.Name == Genre);
                if (genre == null)
                {
                    genre = new Genre { Name = Genre };
                    _genreRepo.Add(genre);
                }
                _book.GenreId = genre.Id;

                _book.Year = int.Parse(Year);
                _book.Pages = int.Parse(Pages);
                _book.Status = Status switch
                {
                    "Не прочитана" => BookStatus.NotRead,
                    "Читается" => BookStatus.Reading,
                    "Прочитана" => BookStatus.Read,
                    _ => BookStatus.NotRead
                };

                _bookRepo.Update(_book);
                CloseRequested?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                GeneralError = $" Ошибка сохранения: {ex.Message}";
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
