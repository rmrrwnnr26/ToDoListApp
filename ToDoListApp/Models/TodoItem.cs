using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ToDoListApp.Models;
public class TodoItem : INotifyPropertyChanged
{
    private bool _isDone; //выполнена ли задача

    public string Title { get; }

    public bool IsDone 
    {
        get => _isDone; //чтение значения поля
        set
        {
            if (_isDone == value) return;//ничего не изменилось
            _isDone = value;
            OnPropertyChanged();//обновление экрана
        }
    }

    public TodoItem(string title) => Title = title;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}