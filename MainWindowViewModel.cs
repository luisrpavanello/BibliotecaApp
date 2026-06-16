using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

namespace BibliotecaApp;

public class MainWindowViewModel
{
    private const string FileName = "books.json";
    private int NextId = 1;

    public ObservableCollection<Book> Books { get; set; } = new();

    private int _availableBooks;
    public int AvailableBooks
    {
        get => _availableBooks;
        set
        {
            _availableBooks = value;
            OnPropertyChanged();
        }
    }

    private int _borrowedBooks;
    public int BorrowedBooks
    {
        get => _borrowedBooks;
        set
        {
            _borrowedBooks = value;
            OnPropertyChanged();
        }
    }

    public MainWindowViewModel()
    {
        LoadBooks();
        UpdateStatistics();
    }

    public void AddBook(string title, string author)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
            return;

        var newBook = new Book
        {
            Id = NextId++,
            Title = title.Trim(),
            Author = author.Trim()
        };

        Books.Add(newBook);
        SaveBooks();
        UpdateStatistics();
    }

    public void RemoveBook(Book book)
    {
        if (book != null)
        {
            Books.Remove(book);
            SaveBooks();
            UpdateStatistics();
        }
    }

    public void BorrowBook(Book book)
    {
        if (book != null && !book.IsBorrowed)
        {
            book.IsBorrowed = true;
            SaveBooks();
            UpdateStatistics();
        }
    }

    public void ReturnBook(Book book)
    {
        if (book != null && book.IsBorrowed)
        {
            book.IsBorrowed = false;
            SaveBooks();
            UpdateStatistics();
        }
    }

    private void UpdateStatistics()
    {
        AvailableBooks = Books.Count(b => !b.IsBorrowed);
        BorrowedBooks = Books.Count(b => b.IsBorrowed);
    }

    private void SaveBooks()
    {
        try
        {
            var json = JsonSerializer.Serialize(Books, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            File.WriteAllText(FileName, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao salvar: {ex.Message}");
        }
    }

    private void LoadBooks()
    {
        try
        {
            if (!File.Exists(FileName)) return;

            var json = File.ReadAllText(FileName);
            var books = JsonSerializer.Deserialize<List<Book>>(json);

            if (books == null) return;

            Books.Clear();
            foreach (var book in books)
            {
                Books.Add(book);
            }

            if (Books.Count > 0)
            {
                NextId = Books.Max(x => x.Id) + 1;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao carregar: {ex.Message}");
        }
    }

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
    }
}