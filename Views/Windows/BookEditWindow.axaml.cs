using Avalonia.Controls;
using LibraryApp.Models;
using LibraryApp.ViewModels;
using System;

namespace LibraryApp.Views.Windows;

public partial class BookEditWindow : Window
{
    public BookEditWindow(Book book, string connectionString)
    {
        InitializeComponent();
        DataContext = new BookEditViewModel(book, connectionString);
        ((BookEditViewModel)DataContext).CloseRequested += (s, e) => Close();
    }
}