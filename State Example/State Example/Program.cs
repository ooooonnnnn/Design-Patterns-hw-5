using State_Example;

public class Program
{
    private Dictionary<ConsoleKey, uint> numKeys = new() 
    {
        {ConsoleKey.D0, 0},
        {ConsoleKey.D1, 1},
        {ConsoleKey.D2, 2},
        {ConsoleKey.D3, 3},
        {ConsoleKey.D4, 4},
        {ConsoleKey.D5, 5},
        {ConsoleKey.D6, 6},
        {ConsoleKey.D7, 7},
        {ConsoleKey.D8, 8},
        {ConsoleKey.D9, 9}
    };
    private Dictionary<ConsoleKey, uint> numPadKeys = new() 
    {
        {ConsoleKey.NumPad0, 0},
        {ConsoleKey.NumPad1, 1},
        {ConsoleKey.NumPad2, 2},
        {ConsoleKey.NumPad3, 3},
        {ConsoleKey.NumPad4, 4},
        {ConsoleKey.NumPad5, 5},
        {ConsoleKey.NumPad6, 6},
        {ConsoleKey.NumPad7, 7},
        {ConsoleKey.NumPad8, 8},
        {ConsoleKey.NumPad9, 9}
    };

    public void Run()
    {
        Console.WriteLine("Number keys to press buttons, other keys to exit\n");
        
        Post post = new("This is a cool post");
        
        bool exit = false;
        while (!exit)
        {
            var key = Console.ReadKey(true);

            uint number;
            if (numKeys.TryGetValue(key.Key, out number) ||
                numPadKeys.TryGetValue(key.Key, out number))
            {
                UI.Instance.ClickButton(number);
            }
            else
            {
                return;
            }
        }
        UI.Instance.ClickButton(0);
        UI.Instance.ClickButton(1);
    }

    public static void Main()
    {
        new Program().Run();
    }
}