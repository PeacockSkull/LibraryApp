using LibraryApp.Models;
using LibraryApp.Repositories;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace LibraryApp.ViewModels
{
    public class AuthorsViewModel : INotifyPropertyChanged
    {
        private readonly AuthorRepository _authorRepo;
        private readonly BookRepository _bookRepo;
        private ObservableCollection<Author> _authors = new();
        private Author? _selectedAuthor;
        private string _newAuthorName = string.Empty;
        private string _errorMessage = string.Empty;

        public ObservableCollection<Author> Authors
        {
            get => _authors;
            set
            {
                _authors = value;
                OnPropertyChanged();
            }
        }

        public Author? SelectedAuthor
        {
            get => _selectedAuthor;
            set
            {
                _selectedAuthor = value;
                OnPropertyChanged();
            }
        }

        public string NewAuthorName
        {
            get => _newAuthorName;
            set
            {
                _newAuthorName = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand AddAuthorCommand { get; }
        public RelayCommand DeleteAuthorCommand { get; }
        public RelayCommand LoadAuthorsCommand { get; }

        public AuthorsViewModel(string connectionString)
        {
            _authorRepo = new AuthorRepository(connectionString);
            _bookRepo = new BookRepository(connectionString);

            LoadAuthorsCommand = new RelayCommand(_ => LoadAuthors());
            AddAuthorCommand = new RelayCommand(_ => AddAuthor());
            DeleteAuthorCommand = new RelayCommand(_ => DeleteAuthor(), _ => SelectedAuthor != null);

            LoadAuthors();
        }

        private void LoadAuthors()
        {
            Authors.Clear();
            foreach (var author in _authorRepo.GetAll())
                Authors.Add(author);
        }

        private void AddAuthor()
        {
            if (string.IsNullOrWhiteSpace(NewAuthorName))
            {
                ErrorMessage = "Введите имя автора";
                return;
            }

            var parts = NewAuthorName.Split(' ');
            var author = new Author
            {
                FirstName = parts.Length > 1 ? parts[0] : NewAuthorName,
                LastName = parts.Length > 1 ? parts[^1] : string.Empty
            };

            _authorRepo.Add(author);
            NewAuthorName = string.Empty;
            ErrorMessage = string.Empty;
            LoadAuthors();
        }

        private void DeleteAuthor()
        {
            if (SelectedAuthor == null) return;

            var books = _bookRepo.GetAll();
            if (books.Any(b => b.AuthorId == SelectedAuthor.Id))
            {
                ErrorMessage = $"Автор \"{SelectedAuthor.FullName}\" используется в книгах. Удаление запрещено.";
                return;
            }

            _authorRepo.Delete(SelectedAuthor.Id);
            ErrorMessage = string.Empty;
            LoadAuthors();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
