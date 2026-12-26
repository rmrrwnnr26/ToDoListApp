using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ToDoListApp.Models;

namespace ToDoListApp.ViewModels;
public class MainViewModel : INotifyPropertyChanged
{
    private string _newTitle = string.Empty; //текст поля ввода

    public string NewTitle
    {
        get => _newTitle;
        set
        {
            if (_newTitle == value) return;
            _newTitle = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<TodoItem> Items { get; } = new();

    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }

    public MainViewModel()
    {
        AddCommand = new Command(Add);
        DeleteCommand = new Command<TodoItem>(Delete);
    }

    private void Add()
    {
        if (string.IsNullOrWhiteSpace(NewTitle)) return; //если пусто ничего не добавляем

        Items.Add(new TodoItem(NewTitle.Trim()));
        NewTitle = string.Empty; //очистка поля
    }

    private void Delete(TodoItem item) => Items.Remove(item);

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}