using System.Diagnostics;

class Menu
{
    private int _choice;
    
    public int MainMenu()
    {
        Console.WriteLine("What would you like to do?");
        Console.WriteLine("1. Continue Game");
        Console.WriteLine("2. New Game");
        Console.WriteLine("3. Load Save");
        Console.WriteLine("4. Exit Game");
        _choice = int.Parse(Console.ReadLine());

        return _choice;
    }

    public int CharacterMenu()
    {
        Console.WriteLine("Select your Hero's class!");
        Console.WriteLine("1. Warrior");
        Console.WriteLine("2. Mage");
        Console.WriteLine("3. Return to Main Menu");
        _choice = int.Parse(Console.ReadLine());

        return _choice;
    }
    public int CombatActionMenu()
    {
        Console.WriteLine("What would you like to do?");
        Console.WriteLine("1. Attack");
        Console.WriteLine("2. Defend");
        Console.WriteLine("3. Special Ability");
        Console.WriteLine("4. Inventory");
        _choice = int.Parse(Console.ReadLine());

        return _choice;
    }

    public int RestMenu()
    {
        Console.WriteLine("What would you like to do?");
        Console.WriteLine("1. Rest");
        Console.WriteLine("2. Access Shop");
        Console.WriteLine("3. Inventory");
        Console.WriteLine("4. Continue the Climb!");
        Console.WriteLine("5. Save Game");
        Console.WriteLine("6. Return to Main Menu");
        _choice = int.Parse(Console.ReadLine());

        return _choice;
    }
}