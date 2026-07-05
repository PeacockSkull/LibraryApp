using LibraryApp.Models;
using LibraryApp.Repositories;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace LibraryApp.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly BookRepository _bookRepo;
        private readonly AuthorRepository _authorRepo;
        private readonly GenreRepository _genreRepo;

        private ObservableCollection<Book> _books = new();
        public ObservableCollection<Book> Books
        {
            get => _books;
            set
            {
                _books = value;
                OnPropertyChanged();
            }
        }

        private Book? _selectedBook;
        public Book? SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged();
                DeleteBookCommand?.RaiseCanExecuteChanged();
            }
        }

        private string _selectedStatus = "Все";
        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                _selectedStatus = value;
                OnPropertyChanged();
                LoadBooks();
            }
        }

        public RelayCommand RefreshCommand { get; private set; }
        public RelayCommand DeleteBookCommand { get; private set; }

        public MainWindowViewModel(string connectionString)
        {
            _bookRepo = new BookRepository(connectionString);
            _authorRepo = new AuthorRepository(connectionString);
            _genreRepo = new GenreRepository(connectionString);

            RefreshCommand = new RelayCommand(_ => LoadBooks());
            DeleteBookCommand = new RelayCommand(_ => DeleteBook(), _ => SelectedBook != null);

            LoadBooks();
        }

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
                Console.WriteLine($"⚠️ Ошибка загрузки книг: {ex.Message}");
            }
        }

        private void DeleteBook()
        {
            if (SelectedBook == null) return;

            try
            {
                _bookRepo.Delete(SelectedBook.Id);
                LoadBooks();
                Console.WriteLine($"✅ Книга \"{SelectedBook.Title}\" удалена");
                SelectedBook = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Ошибка при удалении книги: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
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

