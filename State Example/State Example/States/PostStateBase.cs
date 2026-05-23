namespace State_Example;

public abstract class PostStateBase
{
    public Post post;
    public string name { get; init; }
    
    ~PostStateBase()
    {
        Console.WriteLine($"State {name} destroyed");
    }
}