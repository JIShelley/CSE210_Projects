
using System.Collections;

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
        Console.Write("> ");
        _choice = int.Parse(Console.ReadLine());

        return _choice;
    }

    public int CharacterMenu()
    {
        Console.WriteLine("Select your Hero's class!");
        Console.WriteLine("1. Warrior");
        Console.WriteLine("2. Mage");
        Console.WriteLine("3. Return to Main Menu");
        Console.Write("> ");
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
        Console.Write("> ");
        _choice = int.Parse(Console.ReadLine());

        return _choice;
    }

    public int RestMenu()
    {
        Console.WriteLine("You've arrive at the town!");
        Console.WriteLine("What would you like to do?");
        Console.WriteLine("1. Rest");
        Console.WriteLine("2. Access Shop");
        Console.WriteLine("3. Inventory");
        Console.WriteLine("4. Continue the Climb!");
        Console.WriteLine("5. Save Game");
        Console.WriteLine("6. Return to Main Menu");
        Console.Write("> ");
        _choice = int.Parse(Console.ReadLine());

        return _choice;
    }

    public bool GameOverMenu()
    {
        bool continuePlaying = true;
        bool isValidChoice = false;
        
        while (!isValidChoice)
        {
            Console.Clear();
            Console.WriteLine("You Died");
            Thread.Sleep(3000);
            Console.WriteLine("=== GAME OVER ===");
            Thread.Sleep(2000);
            Console.WriteLine("1. Return to last Save");
            Console.WriteLine("2. Quit to Main Menu");
            Console.Write("> ");
            _choice = int.Parse(Console.ReadLine());
            switch (_choice)
            {
                case 1:
                    isValidChoice = true;
                    continuePlaying = true;
                    break;
                    
                case 2:
                    isValidChoice = true;
                    continuePlaying = false;
                    break;            
            
                default: 
                    Console.WriteLine("Invalid Choice. Please try again.");
                    break;
                
            }
        }
        return continuePlaying;
    }

    public int CheckpointMenu()
    {
        Console.Clear();
        Console.WriteLine("You've reached a checkpoint!");
        Thread.Sleep(2000);
        Console.WriteLine("What would you like to do?");
        Console.WriteLine("1. Continue the Climb!");
        Console.WriteLine("2. Return to Town");
        Console.WriteLine("3. Save Progress");
        Console.WriteLine("4. Save and Exit to Main Menu");
        Console.Write("> ");
        _choice = int.Parse(Console.ReadLine());

        return _choice;
    }
}