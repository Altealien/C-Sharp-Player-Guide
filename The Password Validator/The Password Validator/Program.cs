Console.WriteLine("This Console App checks the validity of your password.");
while (true)
{
    Console.Write("Enter password: ");
    string password = Console.ReadLine() ?? string.Empty;

    PasswordValidator validator = new(password);
    if (validator.IsValid())
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("The Password is valid!");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
    }
    else
    {

        Console.WriteLine("This is an invalid password.");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
    }
}


class PasswordValidator
{
    private string _password;

    public PasswordValidator(string password)
    {
        _password = password;
    }

    public bool IsValid()
    {
        return IsCorrectLength() && ContainsUpper() && ContainsLower() && ContainsNumber() && ContainsException();
    }

    private bool IsCorrectLength()
    {
        int passwordLength = _password.Length;
        if (passwordLength < 6 || passwordLength > 13)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("The Password Length needs to be 6 - 13 characters long.");
            return false;
        }
        return true;
    }

    private bool ContainsUpper()
    {
        foreach (char character in _password)
        {
            if (char.IsUpper(character))
            {
                return true;
            }
        }
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Password must have at least one Upper case character!");
        return false;
    }

    private bool ContainsLower()
    {
        foreach (char character in _password)
        {
            if (char.IsLower(character))
            {
                return true;
            }
        }
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Password must have at least one Lower case character!");
        return false;
    }

    private bool ContainsNumber()
    {
        foreach (char character in _password)
        {
            if (char.IsDigit(character))
            {
                return true;
            }
        }
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Password must have at least one digit!");
        return false;
    }

    private bool ContainsException()
    {
        foreach (char character in _password)
        {
            if (character == 'T' || character == '&')
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Password cannot contain T or & ");
                return false;
            }
        }
        return true;
    }
}