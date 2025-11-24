internal class Program
{
    private static void Main(string[] args)
    {
        Console.Title = "Hunting the Manticore";
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Clear();
        Console.WriteLine("Press any key to start the game...");
        Console.ReadKey(true);
        Console.Clear();
        Console.CursorVisible = false;
        Console.SetWindowSize(80, 25);
        Console.SetBufferSize(80, 25);

        Play();
        Console.Write("Do you wish to play again? (Y/N): ");
        string playAgain = Console.ReadLine() ?? string.Empty.ToUpper();
        if (playAgain == "Y")
        {
            Console.Clear();
            Play();
        }
        else if (playAgain == "N")
        {
            Console.Clear();
            Console.WriteLine("Thanks for playing! Press any key to exit...");
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Invalid input. Exiting game.");
        }
        Console.ReadKey();
    }

    static void Play()
    {
        Console.WriteLine("HUNTING THE MANTICORE");
        Console.WriteLine("The City of Consolas vs The Uncoded One");
        Console.WriteLine("A C# Adventure Game by Seg");
        Console.WriteLine("-------------------------------------------------------");
        Console.WriteLine();
        Console.WriteLine("The Manticore is hiding somewhere in the range of 1-100.");
        Console.WriteLine("Save Consolas before it's too late!");
        Console.WriteLine("-------------------------------------------------------");

        int manticoreHealth = 10;
        int cityHealth = 15;
        int manticoreLocation;
        int playerGuess;
        int round = 1;
        bool manticoreAlive = true;
        bool cityAlive = true;


        Random random = new Random();
        manticoreLocation = random.Next(1, 101);


        while (manticoreAlive && cityAlive)
        {
            DisplayStatus(round, cityHealth, manticoreHealth);
            int cannonDamage = CalculateCannonDamage(round);

            Console.Write("Enter desired cannon range(1-100): ");
            playerGuess = Convert.ToInt32(Console.ReadLine());

            ProcessTurn(playerGuess, manticoreLocation, ref cityHealth, ref manticoreHealth, cannonDamage);

            round++;

            if (manticoreHealth <= 0)
            {
                DisplayOutcome(true);
                manticoreAlive = false;
            }
            else if (cityHealth <= 0)
            {
                DisplayOutcome(false);
                cityAlive = false;
            }
            Console.WriteLine("-------------------------------------------------------");
        }
    }

    static void DisplayStatus(int round, int cityHealth, int manticoreHealth)
    {
        Console.WriteLine($"STATUS: Round: {round} | City Health: {cityHealth}/15 | Manticore Health: {manticoreHealth}/10");
    }

    static int CalculateCannonDamage(int round)
    {
        if (MultipleOfThreeAndFive(round))
        {
            Console.WriteLine("The cannon is expected to deal 10 damage this round!");
            return 10;
        }
        else if (MultipleOfThreeOrFive(round))
        {
            Console.WriteLine("The cannon is expected to deal 3 damage this round!");
            return 3;
        }
        else
        {
            Console.WriteLine("The cannon is expected to deal 1 damage this round!");
            return 1;
        }
    }

    static void DisplayOutcome(bool victory)
    {
        if (victory)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("The Manticore has been destroyed! The city of Consolas has been saved!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("The City of Consolas has been destroyed! The Uncoded One remains Supreme!!");
        }
    }

    static void ProcessTurn(int playerGuess, int manticoreLocation, ref int cityHealth, ref int manticoreHealth, int cannonDamage)
    {
        if (playerGuess > manticoreLocation)
        {
            Console.WriteLine("That round OVERSHOT the target");
            cityHealth--;
        }
        else if (playerGuess < manticoreLocation)
        {
            Console.WriteLine("That round FELL SHORT of the target");
            cityHealth--;
        }
        else
        {
            Console.WriteLine("That round was a direct HIT!");
            manticoreHealth -= cannonDamage;
        }
    }

    static bool MultipleOfThreeOrFive(int number)
    {
        return number % 3 == 0 || number % 5 == 0;
    }

    static bool MultipleOfThreeAndFive(int number)
    {
       return number % 3 == 0 && number % 5 == 0;
    }
}