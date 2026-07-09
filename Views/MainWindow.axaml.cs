using Avalonia.Controls;
using LibraryApp.Data;
using LibraryApp.ViewModels;
using System;
using System.IO;

namespace LibraryApp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LibraryApp.db");
        var initializer = new DatabaseInitializer(dbPath);
        initializer.Initialize();
        DataContext = new MainWindowViewModel(initializer.GetConnectionString(), this);
    }
}