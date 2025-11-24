Color color1 = new(255, 125, 165);
Color fixedColor = Color.White();

color1.DisplayChannels();
Console.WriteLine();
fixedColor.DisplayChannels();
Console.ReadKey();



class Color
{
    public int RedChannel { get; }
    public int GreenChannel { get; }
    public int BlueChannel { get; }

    public void DisplayChannels()
    {
        Console.WriteLine($"Red: {RedChannel}");
        Console.WriteLine($"Green: {GreenChannel}");
        Console.WriteLine($"Blue: {BlueChannel}");
    }

    public Color(int red, int green, int blue)
    { 
        /* The Clamp method ensures the values are in the range of 0-255. 
        If it's lower than 0 it sets it to 0 adn if it's higher than 255 it sets it to 255*/
        RedChannel = Math.Clamp(red, 0, 255);
        GreenChannel = Math.Clamp(green, 0, 255);   
        BlueChannel = Math.Clamp(blue, 0, 255);
    }
    public static Color White() { return new(255, 255, 255); }
    public static Color Black() { return new(0, 0, 0); }
    public static Color Red() { return new(255, 0, 0); }
    public static Color Orange() { return new(255, 165, 0); }
    public static Color Yellow() { return new(255, 255, 0); }
    public static Color Green() { return new(0, 128, 0); }
    public static Color Blue() { return new(0, 0, 255); }
    public static Color Purple() { return new(128, 0, 128); }

}