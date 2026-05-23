using System.Runtime.CompilerServices;

namespace State_Example;

public class Button(string text)
{
    public string Text { get; init; } = text;

    private event Action? OnClick;

    public void Click()
    {
        Console.WriteLine($"Clicked {Text}");
        OnClick?.Invoke();
    }

    public void AddCallback(Action callback) => OnClick += callback;
    
    public void ClearCallbacks() => OnClick  = null;
    
    ~Button() => Console.WriteLine($"Button {Text} destroyed");
}