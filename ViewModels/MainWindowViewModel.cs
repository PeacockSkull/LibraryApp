using LibraryApp.Models;
using LibraryApp.Repositories;
using LibraryApp.Views.Reports;
using LibraryApp.Views.Windows;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Controls;

namespace LibraryApp.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly BookRepository _bookRepo;
        private readonly AuthorRepository _authorRepo;
        private readonly GenreRepository _genreRepo;
        private readonly string _connectionString;
        private readonly Window _ownerWindow;

        private ObservableCollection<Book> _books = new();
        private Book? _selectedBook;

        private string _newTitle = string.Empty;
        private string _newAuthor = string.Empty;
        private string _newGenre = string.Empty;
        private int _newYear = DateTime.Now.Year;
        private int _newPages = 100;
        private string _newStatus = "Не прочитана";
        private string _selectedStatus = "Все";

        private string _titleError = string.Empty;
        private string _authorError = string.Empty;
        private string _genreError = string.Empty;
        private string _yearError = string.Empty;
        private string _pagesError = string.Empty;
        private string _generalError = string.Empty;

        public AuthorsViewModel AuthorsVM { get; }
        public GenresViewModel GenresVM { get; }

        public ObservableCollection<Book> Books
        {
            get => _books;
            set
            {
                _books = value;
                OnPropertyChanged();
            }
        }

        public Book? SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged();
            }
        }

        public string NewTitle { get => _newTitle; set { _newTitle = value; OnPropertyChanged(); Validate(); } }
        public string NewAuthor { get => _newAuthor; set { _newAuthor = value; OnPropertyChanged(); Validate(); } }
        public string NewGenre { get => _newGenre; set { _newGenre = value; OnPropertyChanged(); Validate(); } }
        public int NewYear { get => _newYear; set { _newYear = value; OnPropertyChanged(); Validate(); } }
        public int NewPages { get => _newPages; set { _newPages = value; OnPropertyChanged(); Validate(); } }
        public string NewStatus { get => _newStatus; set { _newStatus = value; OnPropertyChanged(); } }
        public string SelectedStatus { get => _selectedStatus; set { _selectedStatus = value; OnPropertyChanged(); LoadBooks(); } }

        public string TitleError { get => _titleError; set { _titleError = value; OnPropertyChanged(); } }
        public string AuthorError { get => _authorError; set { _authorError = value; OnPropertyChanged(); } }
        public string GenreError { get => _genreError; set { _genreError = value; OnPropertyChanged(); } }
        public string YearError { get => _yearError; set { _yearError = value; OnPropertyChanged(); } }
        public string PagesError { get => _pagesError; set { _pagesError = value; OnPropertyChanged(); } }
        public string GeneralError { get => _generalError; set { _generalError = value; OnPropertyChanged(); } }

        public RelayCommand RefreshCommand { get; private set; }
        public RelayCommand DeleteBookCommand { get; private set; }
        public RelayCommand AddBookCommand { get; private set; }
        public RelayCommand EditBookCommand { get; private set; }
        public RelayCommand ShowReportCommand { get; private set; }

        public MainWindowViewModel(string connectionString, Window ownerWindow)
        {
            _connectionString = connectionString;
            _ownerWindow = ownerWindow;
            _bookRepo = new BookRepository(connectionString);
            _authorRepo = new AuthorRepository(connectionString);
            _genreRepo = new GenreRepository(connectionString);

            AuthorsVM = new AuthorsViewModel(connectionString);
            GenresVM = new GenresViewModel(connectionString);

            RefreshCommand = new RelayCommand(_ => LoadBooks());
            DeleteBookCommand = new RelayCommand(_ => DeleteBook(), _ => SelectedBook != null);
            EditBookCommand = new RelayCommand(_ => EditBook(), _ => SelectedBook != null);
            AddBookCommand = new RelayCommand(_ => AddBook(), _ => IsValid());
            ShowReportCommand = new RelayCommand(_ => ShowReport());

            LoadBooks();
        }

        private bool IsValid()
        {
            TitleError = string.IsNullOrWhiteSpace(NewTitle) ? "Введите название" : "";
            AuthorError = string.IsNullOrWhiteSpace(NewAuthor) ? "Введите автора" : "";
            GenreError = string.IsNullOrWhiteSpace(NewGenre) ? "Введите жанр" : "";
            YearError = (NewYear < 1450 || NewYear > DateTime.Now.Year) ? $"Год от 1450 до {DateTime.Now.Year}" : "";
            PagesError = (NewPages < 1 || NewPages > 10000) ? "Страниц от 1 до 10000" : "";

            return string.IsNullOrEmpty(TitleError) &&
                   string.IsNullOrEmpty(AuthorError) &&
                   string.IsNullOrEmpty(GenreError) &&
                   string.IsNullOrEmpty(YearError) &&
                   string.IsNullOrEmpty(PagesError);
        }

        private void Validate() => AddBookCommand?.RaiseCanExecuteChanged();

        private void LoadBooks()
        {
            try
            {
                var allBooks = _bookRepo.GetAll();
                var filtered = SelectedStatus switch
                {
                    "Не прочитана" => allBooks.Where(b => b.Status == BookStatus.NotRead),
                    "Читается" => allBooks.Where(b => b.Status == BookStatus.Reading),
                    "Прочитана" => allBooks.Where(b => b.Status == BookStatus.Read),
                    _ => allBooks
                };

                Books.Clear();
                foreach (var book in filtered)
                {
                    book.Author = _authorRepo.GetById(book.AuthorId);
                    book.Genre = _genreRepo.GetById(book.GenreId);
                    Books.Add(book);
                }
            }
            catch (Exception ex)
            {
                GeneralError = $" Ошибка загрузки книг: {ex.Message}";
            }
        }

        private void AddBook()
        {
            if (!IsValid()) return;

            try
            {
                var status = NewStatus switch
                {
                    "Не прочитана" => BookStatus.NotRead,
                    "Читается" => BookStatus.Reading,
                    "Прочитана" => BookStatus.Read,
                    _ => BookStatus.NotRead
                };

                var author = _authorRepo.GetAll().FirstOrDefault(a => a.FullName == NewAuthor);
                if (author == null)
                {
                    var parts = NewAuthor.Split(' ');
                    author = new Author
                    {
                        FirstName = parts.Length > 1 ? parts[0] : NewAuthor,
                        LastName = parts.Length > 1 ? parts[^1] : string.Empty
                    };
                    _authorRepo.Add(author);
                }

                var genre = _genreRepo.GetAll().FirstOrDefault(g => g.Name == NewGenre);
                if (genre == null)
                {
                    genre = new Genre { Name = NewGenre };
                    _genreRepo.Add(genre);
                }

                var book = new Book
                {
                    Title = NewTitle,
                    AuthorId = author.Id,
                    GenreId = genre.Id,
                    Year = NewYear,
                    Pages = NewPages,
                    Status = status,
                    Notes = "Добавлено через UI"
                };

                _bookRepo.Add(book);
                LoadBooks();

                NewTitle = string.Empty;
                NewAuthor = string.Empty;
                NewGenre = string.Empty;
                NewYear = DateTime.Now.Year;
                NewPages = 100;
                NewStatus = "Не прочитана";
            }
            catch (Exception ex)
            {
                GeneralError = $" Ошибка при добавлении книги: {ex.Message}";
            }
        }

        private void DeleteBook()
        {
            if (SelectedBook == null) return;

            try
            {
                _bookRepo.Delete(SelectedBook.Id);
                LoadBooks();
                SelectedBook = null;
            }
            catch (Exception ex)
            {
                GeneralError = $" Ошибка при удалении книги: {ex.Message}";
            }
        }

        private void EditBook()
        {
            if (SelectedBook == null) return;

            try
            {
                var window = new BookEditWindow(SelectedBook, _connectionString);
                window.ShowDialog(_ownerWindow);
                LoadBooks();
            }
            catch (Exception ex)
            {
                GeneralError = $" Ошибка при редактировании: {ex.Message}";
            }
        }

        private void ShowReport()
        {
            try
            {
                var window = new ReportWindow(_connectionString);
                window.ShowDialog(_ownerWindow);
            }
            catch (Exception ex)
            {
                GeneralError = $" Ошибка при открытии отчёта: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class RelayCommand : System.Windows.Input.ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object? parameter) => _execute(parameter);

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
