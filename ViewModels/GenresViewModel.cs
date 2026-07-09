using LibraryApp.Models;
using LibraryApp.Repositories;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace LibraryApp.ViewModels
{
    public class GenresViewModel : INotifyPropertyChanged
    {
        private readonly GenreRepository _genreRepo;
        private readonly BookRepository _bookRepo;
        private ObservableCollection<Genre> _genres = new();
        private Genre? _selectedGenre;
        private string _newGenreName = string.Empty;
        private string _errorMessage = string.Empty;

        public ObservableCollection<Genre> Genres
        {
            get => _genres;
            set
            {
                _genres = value;
                OnPropertyChanged();
            }
        }

        public Genre? SelectedGenre
        {
            get => _selectedGenre;
            set
            {
                _selectedGenre = value;
                OnPropertyChanged();
            }
        }

        public string NewGenreName
        {
            get => _newGenreName;
            set
            {
                _newGenreName = value;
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

        public RelayCommand AddGenreCommand { get; }
        public RelayCommand DeleteGenreCommand { get; }
        public RelayCommand LoadGenresCommand { get; }

        public GenresViewModel(string connectionString)
        {
            _genreRepo = new GenreRepository(connectionString);
            _bookRepo = new BookRepository(connectionString);

            LoadGenresCommand = new RelayCommand(_ => LoadGenres());
            AddGenreCommand = new RelayCommand(_ => AddGenre());
            DeleteGenreCommand = new RelayCommand(_ => DeleteGenre(), _ => SelectedGenre != null);

            LoadGenres();
        }

        private void LoadGenres()
        {
            Genres.Clear();
            foreach (var genre in _genreRepo.GetAll())
                Genres.Add(genre);
        }

        private void AddGenre()
        {
            if (string.IsNullOrWhiteSpace(NewGenreName))
            {
                ErrorMessage = "Введите название жанра";
                return;
            }

            var genre = new Genre { Name = NewGenreName };
            _genreRepo.Add(genre);
            NewGenreName = string.Empty;
            ErrorMessage = string.Empty;
            LoadGenres();
        }

        private void DeleteGenre()
        {
            if (SelectedGenre == null) return;

            var books = _bookRepo.GetAll();
            if (books.Any(b => b.GenreId == SelectedGenre.Id))
            {
                ErrorMessage = $"Жанр \"{SelectedGenre.Name}\" используется в книгах. Удаление запрещено.";
                return;
            }

            _genreRepo.Delete(SelectedGenre.Id);
            ErrorMessage = string.Empty;
            LoadGenres();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
