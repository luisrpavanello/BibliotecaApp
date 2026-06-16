using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BibliotecaApp;

public class Book : INotifyPropertyChanged
{
    private int _id;
    private string _title = "";
    private string _author = "";
    private bool _isBorrowed;

    public int Id 
    { 
        get => _id; 
        set
        {
            _id = value;
            OnPropertyChanged();
        }
    }

    public string Title 
    { 
        get => _title; 
        set
        {
            _title = value;
            OnPropertyChanged();
        }
    }

    public string Author 
    { 
        get => _author; 
        set
        {
            _author = value;
            OnPropertyChanged();
        }
    }

    public bool IsBorrowed 
    { 
        get => _isBorrowed; 
        set
        {
            _isBorrowed = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}