class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Welcome to Vin's Arrows!");
            Console.WriteLine("Please select the type of arrow you want to order:");
            Console.WriteLine("1. Elite Arrow\n2. Beginner Arrow\n3. Marksman Arrow\n4. Custom Arrow\n5. Exit");
            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    Arrow eliteArrow = Arrow.CreateEliteArrow();
                    Console.WriteLine($"Your Elite Arrow costs {eliteArrow.GetCost()} gold.");
                    break;
                case "2":
                    Arrow beginnerArrow = Arrow.CreateBeginnerArrow();
                    Console.WriteLine($"Your Beginner Arrow costs {beginnerArrow.GetCost()} gold.");
                    break;
                case "3":
                    Arrow marksmanArrow = Arrow.CreateMarksmanArrow();
                    Console.WriteLine($"Your Marksman Arrow costs {marksmanArrow.GetCost()} gold.");
                    break;
                case "4":
                    ArrowHead arrowHead = PromptForArrowHead();
                    Fletching fletching = PromptForFletching();
                    float shaftLength = PromptForShaftLength();

                    Arrow arrow = new(arrowHead, fletching, shaftLength);
                    Console.WriteLine($"Your custom arrow costs {arrow.GetCost()} gold.");
                    break;
            }
            Console.Write("Would you like to place another order?(y/n) ");
            string response = Console.ReadLine() ?? string.Empty;
            response = response.ToLower();
            if (response == "n" || response == "no")
            {
                break;
            }
        }
        Console.WriteLine("Thank you for shopping at Vin's Arrows!");
        Console.ReadKey();
    }
    private static ArrowHead PromptForArrowHead()
    {
        Console.WriteLine("Types of arrowheads: Steel, Wood, Obsidian");
        Console.Write("What type of arrowhead do you want? ");
        string response = Console.ReadLine() ?? string.Empty;
        response = response.ToLower();

        return response switch
        {
            "steel" => ArrowHead.Steel,
            "wood" => ArrowHead.Wood,
            "obsidian" => ArrowHead.Obsidian,
            _ => throw new ArgumentException("Invalid Command")
        };
    }
    private static Fletching PromptForFletching()
    {
        Console.WriteLine("Types of fletching: Plastic, Turkey Feathers/TF, Goose Feathers/GF");
        Console.Write("What type of fletching do you want? ");
        string response = Console.ReadLine() ?? string.Empty;
        response = response.ToLower();

        return response switch
        {
            "plastic" => Fletching.Plastic,
            "turkey feathers" => Fletching.Turkey_Feathers,
            "tf" => Fletching.Turkey_Feathers,
            "goose feathers" => Fletching.Goose_Feathers,
            "gf" => Fletching.Goose_Feathers,
            _ => throw new ArgumentException("Invalid Command")
        };
    }
    private static float PromptForShaftLength()
    {
        Console.Write("What length do you want the shaft to be(60-100cm)? ");
        float response = Convert.ToSingle(Console.ReadLine());
        while (response < 60 || response > 100)
        {
            Console.WriteLine("Invalid Length");
            Console.Write("What length do you want the shaft to be(60-100cm)? ");
            response = Convert.ToSingle(Console.ReadLine());
        }
        return response;
    }
}

class Arrow
{
    private ArrowHead _arrowHead;
    private Fletching _fletching;
    private float _length;

    public Arrow(ArrowHead arrowHead, Fletching fletching, float length)
    {
        _arrowHead = arrowHead;
        _fletching = fletching;
        _length = length;
    }

    public static Arrow CreateEliteArrow()
    {
        return new Arrow(ArrowHead.Steel, Fletching.Plastic, 95f);
    }
    public static Arrow CreateBeginnerArrow()
    {
        return new Arrow(ArrowHead.Wood, Fletching.Goose_Feathers, 75f);
    }
    public static Arrow CreateMarksmanArrow()
    {
        return new Arrow(ArrowHead.Steel, Fletching.Goose_Feathers, 65f);
    }
    public ArrowHead ArrowHead
    {
        get => _arrowHead;
        set => _arrowHead = value;
    }

    public Fletching Fletching
    {
        get => _fletching;
        set => _fletching = value;
    }
    public float Length
    {
        get => _length;
        set => _length = value;
    }
    public float GetCost()
    {
        float cost = 0f;

        switch (_arrowHead)
        {
            case ArrowHead.Steel:
                cost += 10;
                break;
            case ArrowHead.Wood:
                cost += 3;
                break;
            case ArrowHead.Obsidian:
                cost += 5;
                break;
            default:
                break;
        }

        switch (_fletching)
        {
            case Fletching.Plastic:
                cost += 10;
                break;
            case Fletching.Goose_Feathers:
                cost += 3;
                break;
            case Fletching.Turkey_Feathers:
                cost += 5;
                break;
            default:
                break;
        }

        cost += _length * 0.05f;
        return cost;
    }
}

enum ArrowHead { Steel, Obsidian, Wood };
enum Fletching { Plastic, Turkey_Feathers, Goose_Feathers };