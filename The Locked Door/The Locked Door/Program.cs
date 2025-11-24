
Console.Write("Enter four digit numeric passcode to set up your door: ");
string currentPasscode = Console.ReadLine() ?? string.Empty;
Console.WriteLine();
Door door = new(currentPasscode)
{
    CurrentState = DoorState.ClosedLocked
};

Console.WriteLine("Performable Actions:\n1. Open door\n2. Close Door\n3. Lock Door\n4. Unlock Door\n5. Change Passcode\n6. Help");
Console.Write("The door is currently locked! What would you like to do? ");
string response = Console.ReadLine() ?? string.Empty;

while (true)
{
    switch (response)
    {
        case "1":
            door.OpenDoor();
            response = Console.ReadLine() ?? string.Empty;
            break;
        case "2":
            door.CloseDoor();
            response = Console.ReadLine() ?? string.Empty;
            break;
        case "3":
            door.LockDoor();
            response = Console.ReadLine() ?? string.Empty;
            break;
        case "4":
            door.UnlockDoor();
            response = Console.ReadLine() ?? string.Empty;
            break;
        case "5":
            door.ChangePasscode();
            response = Console.ReadLine() ?? string.Empty;
            break;
        case "6":
            door.DisplayHelp();
            response = Console.ReadLine() ?? string.Empty;
            break;
    }
}



class Door
{
    private string _passcode;
    public DoorState CurrentState { get; set; }
    public Door(string passcode)
    {
        _passcode = passcode;
    }

    public void OpenDoor()
    {
        if (CurrentState == DoorState.ClosedLocked)
        {
            Console.WriteLine("Door cannot be opened!");
            Console.Write("The door is currently locked! What would you like to do? ");
        }
        else
        {
            CurrentState = DoorState.Open;
            Console.Write("The door is currently open! What would you like to do? ");
        }
    }

    public void CloseDoor()
    {
        if (CurrentState == DoorState.Open)
        {
            CurrentState = DoorState.ClosedUnlocked;
            Console.Write("The door is currently closed! What would you like to do? ");
        }
        else
        {
            Console.Write("Door is already closed! What would you like to do? ");
        }

    }

    public void LockDoor()
    {
        if (CurrentState == DoorState.ClosedUnlocked || CurrentState == DoorState.ClosedLocked)
        {
            CurrentState = DoorState.ClosedLocked;
            Console.Write("The door is currently closed & locked! What would you like to do? ");
        }
        else
        {
            Console.Write("You need to close the door before it can be locked! What would you like to do? ");
        }

    }

    public void UnlockDoor()
    {
        if (CurrentState == DoorState.ClosedLocked)
        {
            Console.Write("Enter passcode to unlock door: ");
            string passcode = Console.ReadLine() ?? string.Empty;

            while (passcode != _passcode)
            {
                Console.WriteLine("Wrong Passcode!");
                Console.Write("Enter passcode to unlock door: ");
                passcode = Console.ReadLine() ?? string.Empty;
            }
            CurrentState = DoorState.ClosedUnlocked;
             Console.Write("The door is currently closed & unlocked! What would you like to do? ");
        }
        else
        {
            Console.Write("The door is already unlocked! What would you like to do? ");
        }

    }

    public void ChangePasscode()
    {
        Console.Write("Enter current passcode: ");
        string passcode = Console.ReadLine() ?? string.Empty;

        while (passcode != _passcode)
        {
            Console.Write("Enter current passcode: ");
            passcode = Console.ReadLine() ?? string.Empty;
        }

        Console.Write("Enter new passcode: ");
        string newPasscode = Console.ReadLine() ?? string.Empty;
        _passcode = newPasscode;

        Console.Write("Passcode has been changed! What would you like to do: ");
    }

    public void DisplayHelp()
    {
        Console.WriteLine("Performable Actions:\n1. Open door\n2. Close Door\n3. Lock Door\n4. Unlock Door\n5. Change Passcode");
    }
}

enum DoorState { Open, ClosedLocked, ClosedUnlocked }