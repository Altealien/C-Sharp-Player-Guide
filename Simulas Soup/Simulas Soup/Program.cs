class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Order();
            Console.Write("Would you like to order again?(y/n)? ");
            string response = Console.ReadLine() ?? string.Empty;
            response = response.ToLower();
            Console.WriteLine();

            if (response == "n" || response == "no")
            {
                break;
            }
        }
        Console.WriteLine("Thank you for ordering! See you next time.");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static void Order()
    {
        (SoupType soup, MainIngredient ingredient, Seasoning seasoning) soup = GetSoup();
        Console.WriteLine();
        Console.WriteLine($"You ordered: {soup.seasoning} {soup.ingredient} {soup.soup}");
    }
    static (SoupType, MainIngredient, Seasoning) GetSoup()
    {
        SoupType soupType = GetSoupType();
        MainIngredient mainIngredient = GetMainIngredient();
        Seasoning seasoning = GetSeasoning();
        return (soupType, mainIngredient, seasoning);
    }

    static SoupType GetSoupType()
    {
        Console.WriteLine($"Types of Soup: {SoupType.Soup}, {SoupType.Stew}, {SoupType.Gumbo}");
        Console.Write("What type of soup do you want? ");
        string input = Console.ReadLine() ?? string.Empty;
        input = input.ToLower();

        return input switch
        {
            "soup" => SoupType.Soup,
            "stew" => SoupType.Stew,
            "gumbo" => SoupType.Gumbo,
            _ => throw new ArgumentException("Invalid command")
        };
    }

    static MainIngredient GetMainIngredient()
    {
        Console.WriteLine($"Types of Ingredient: {MainIngredient.Carrot}, {MainIngredient.Chicken}, {MainIngredient.Mushroom}, {MainIngredient.Potatoe} ");
        Console.Write("What type of ingredient do you want? ");
        string input = Console.ReadLine() ?? string.Empty;
        input = input.ToLower();

        return input switch
        {
            "carrots" => MainIngredient.Carrot,
            "chicken" => MainIngredient.Chicken,
            "mushrooms" => MainIngredient.Mushroom,
            "potatoes" => MainIngredient.Potatoe,
            _ => throw new ArgumentException("Invalid command")
        };
    }

    static Seasoning GetSeasoning()
    {
        Console.WriteLine($"Types of Seasoning: {Seasoning.Salty}, {Seasoning.Spicy}, {Seasoning.Sweet}");
        Console.Write("What type of seasoning do you want? ");
        string input = Console.ReadLine() ?? string.Empty;
        input = input.ToLower();

        return input switch
        {
            "salty" => Seasoning.Salty,
            "spicy" => Seasoning.Spicy,
            "sweet" => Seasoning.Sweet,
            _ => throw new ArgumentException("Invalid command")
        };
    }
}


enum SoupType { Soup, Stew, Gumbo };
enum MainIngredient { Mushroom, Chicken, Carrot, Potatoe };
enum Seasoning { Spicy, Salty, Sweet };