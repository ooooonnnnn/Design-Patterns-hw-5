using System.Reflection;

namespace State_Example;

public class UI
{
    private List<Button> buttons = [];
    
    public static UI Instance
    {
        get
        {
            if (field == null) field = new UI();
            return field;
        }
    }

    /// <summary>
    /// Creates buttons and adds the methods as callbacks
    /// </summary>
    public void CreateButtons(MethodInfo[] methods, Object receiver)
    {
        //Clear old buttons
        buttons.ForEach(b => b.ClearCallbacks());
        
        //Create new buttons
        buttons = new();

        foreach (var method in methods)
        {
            var newButton = new Button(method.Name);
            var callback = method.CreateDelegate<Action>(receiver);
            newButton.AddCallback(callback);
            
            buttons.Add(newButton);
        }

        Console.WriteLine("Choose an action:");
        for (var i = 0; i < buttons.Count; i++)
        {
            var button = buttons[i];
            Console.WriteLine($"{i}: {button.Text}");
        }
        Console.WriteLine();
    }
    
    public void ClickButton(uint index)
    {
        if (index >= buttons.Count)
        {
            Console.WriteLine("Invalid button index");
            return;
        }
        buttons[(int)index].Click();
    }
}