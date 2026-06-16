using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Linq;
using System.Collections.Generic;

namespace BibliotecaApp;

public partial class MainWindow : Window
{
    private MainWindowViewModel ViewModel { get; }

    public MainWindow()
    {
        InitializeComponent();
        
        // Configurar DataContext
        ViewModel = new MainWindowViewModel();
        DataContext = ViewModel;
        
        // Configurar eventos
        BtnAdicionar.Click += BtnAdicionar_Click;
        BtnRemover.Click += BtnRemover_Click;
        BtnEmprestar.Click += BtnEmprestar_Click;
        BtnDevolver.Click += BtnDevolver_Click;
        
        // Configurar pesquisa
        SearchBox.TextChanged += SearchBox_TextChanged;
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchTerm = SearchBox.Text?.ToLower() ?? "";
        
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            BooksGrid.ItemsSource = ViewModel.Books;
        }
        else
        {
            var filteredBooks = ViewModel.Books
                .Where(b => b.Title.ToLower().Contains(searchTerm) || 
                           b.Author.ToLower().Contains(searchTerm))
                .ToList();
            BooksGrid.ItemsSource = filteredBooks;
        }
    }

    private async void BtnAdicionar_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new Window
        {
            Title = "📖 Adicionar Novo Livro",
            Width = 450,
            Height = 300,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        var titleBox = new TextBox
        {
            PlaceholderText = "Digite o título do livro",
            Margin = new Avalonia.Thickness(0, 5, 0, 15)
        };

        var authorBox = new TextBox
        {
            PlaceholderText = "Digite o nome do autor",
            Margin = new Avalonia.Thickness(0, 5, 0, 20)
        };

        var saveButton = new Button
        {
            Content = "💾 Salvar Livro",
            Background = Avalonia.Media.Brushes.Green,
            Foreground = Avalonia.Media.Brushes.White,
            FontWeight = Avalonia.Media.FontWeight.Bold,
            Padding = new Avalonia.Thickness(20, 10),
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            MinWidth = 150
        };

        saveButton.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(titleBox.Text) || string.IsNullOrWhiteSpace(authorBox.Text))
            {
                ShowMessage("⚠️ Erro", "Preencha todos os campos!");
                return;
            }

            ViewModel.AddBook(titleBox.Text, authorBox.Text);
            dialog.Close();
        };

        dialog.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(30),
            Spacing = 10,
            Children =
            {
                new TextBlock 
                { 
                    Text = "📌 Título do Livro", 
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    FontSize = 14
                },
                titleBox,
                new TextBlock 
                { 
                    Text = "✍️ Autor", 
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    FontSize = 14
                },
                authorBox,
                saveButton
            }
        };

        await dialog.ShowDialog(this);
    }

    private void BtnRemover_Click(object? sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem is Book book)
        {
            ViewModel.RemoveBook(book);
        }
        else
        {
            ShowMessage("⚠️ Atenção", "Selecione um livro para remover!");
        }
    }

    private void BtnEmprestar_Click(object? sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem is Book book)
        {
            if (book.IsBorrowed)
            {
                ShowMessage("📤 Atenção", $"O livro '{book.Title}' já está emprestado!");
                return;
            }
            
            ViewModel.BorrowBook(book);
            ShowMessage("✅ Sucesso", $"Livro '{book.Title}' emprestado com sucesso!");
        }
        else
        {
            ShowMessage("⚠️ Atenção", "Selecione um livro para emprestar!");
        }
    }

    private void BtnDevolver_Click(object? sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem is Book book)
        {
            if (!book.IsBorrowed)
            {
                ShowMessage("📥 Atenção", $"O livro '{book.Title}' já está disponível!");
                return;
            }
            
            ViewModel.ReturnBook(book);
            ShowMessage("✅ Sucesso", $"Livro '{book.Title}' devolvido com sucesso!");
        }
        else
        {
            ShowMessage("⚠️ Atenção", "Selecione um livro para devolver!");
        }
    }

    private async void ShowMessage(string title, string message)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 350,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        var okButton = new Button
        {
            Content = "OK",
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            Padding = new Avalonia.Thickness(30, 8)
        };

        okButton.Click += (_, _) => dialog.Close();

        dialog.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(20),
            Spacing = 15,
            Children =
            {
                new TextBlock 
                { 
                    Text = message, 
                    FontSize = 14,
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                },
                okButton
            }
        };

        await dialog.ShowDialog(this);
    }
}