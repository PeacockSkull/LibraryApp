using Avalonia.Controls;
using LibraryApp.ViewModels;
using System;

namespace LibraryApp.Views.Reports;

public partial class ReportWindow : Window
{
    public ReportWindow(string connectionString)
    {
        InitializeComponent();
        DataContext = new ReportViewModel(connectionString);
        ((ReportViewModel)DataContext).CloseRequested += (s, e) => Close();
    }
}