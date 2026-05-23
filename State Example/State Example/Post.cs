using System.Reflection;

namespace State_Example;

public class Post
{
    private PostStateBase currentState;
    private string content;

    public Post(string content)
    {
        this.content = content;
     
        Console.WriteLine($"New post:\n{content}\n");
        
        ChangeState<DraftState>();
    }
    
    public void ChangeState<T>() where T : PostStateBase, new()
    {
        currentState = new T();
        currentState.post = this;
        
        var methods = typeof(T).GetMethods(
            BindingFlags.DeclaredOnly |
            BindingFlags.Instance |
            BindingFlags.Public);

        Console.WriteLine($"Current state: {currentState.name}\n");
        
        UI.Instance.CreateButtons(methods, currentState);
    }
}