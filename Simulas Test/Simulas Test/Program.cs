class Program
{
    static void Main(string[] args)
    {
        ChestState currentState = ChestState.Locked;
        Console.WriteLine("Welcome to the treasure chest simulator!");
        Console.WriteLine("Enter help to see all commands.");
        Console.WriteLine("Enter exit to quit the program.");
        Console.WriteLine("-----------------------------------");
        while (true)
        {
            Console.Write($"The chest is {currentState}. What would you like to do?  ");
            string input = Console.ReadLine() ?? string.Empty;
            input = input.ToLower();

            if (input == "help")
            {
                ShowHelp();
            }
            else if (input == "exit")
            {
                break;
            }
            else
            {
                try
                {
                    currentState = GetChestState(currentState, input);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        Console.WriteLine("Thank you for playing! Goodbye!");
        Console.ReadKey();
    }


    static ChestState GetChestState(ChestState currentState, string input)
    {
        return input switch
        {
            "unlock" when currentState == ChestState.Locked => ChestState.Unlocked,
            "open" when currentState == ChestState.Unlocked => ChestState.Open,
            "open" when currentState == ChestState.Closed => ChestState.Open,
            "close" when currentState == ChestState.Open => ChestState.Closed,
            "lock" when currentState == ChestState.Closed => ChestState.Locked,
            "lock" when currentState == ChestState.Unlocked => ChestState.Locked,
            _ => throw new ArgumentException("Invalid command")
        };
    }
    static void ShowHelp()
    {
        Console.WriteLine("Available commands: unlock, open, close, lock, help, exit");
        Console.WriteLine("unlock - Unlock the chest (only if it's locked)");
        Console.WriteLine("open - Open the chest (only if it's unlocked)");
        Console.WriteLine("close - Close the chest (only if it's open)");
        Console.WriteLine("lock - Lock the chest (only if it's closed)");
        Console.WriteLine("help - Show this help message");
        Console.WriteLine("exit - Exit the program");
    }
}

enum ChestState { Open, Closed, Locked, Unlocked }