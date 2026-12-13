using System.Diagnostics;
using System.Transactions;
using System.Xml.Linq;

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

    public bool CharacterMenu()
    {
        List<Combatant> heroParty = new List<Combatant>();

        Console.WriteLine("Select your Hero's class!");
        Console.WriteLine("1. Warrior");
        Console.WriteLine("2. Mage");
        Console.WriteLine("3. Return to Main Menu");
        _choice = int.Parse(Console.ReadLine());

        Combatant newHero = null;

        if(_choice == 1)
            newHero = new Warrior();
        else if(_choice == 2)
            Console.WriteLine("Mage Class not implemented yet!");
        else if (_choice == 3)
            return false;
        
        if (newHero != null)
        {
            newHero.SetHeroName();
            heroParty.Clear();
            heroParty.Add(newHero);

            Console.WriteLine($"{newHero.GetStatusString()}");
        }
        return true;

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
        Console.WriteLine("You've arrive at the town!");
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

    public bool GameOverMenu()
    {
        Console.WriteLine("You Died");
        Console.WriteLine("1. Return to last Save");
        Console.WriteLine("2. Quit to Main Menu");
        _choice = int.Parse(Console.ReadLine());
        if (_choice == 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public int CheckpointMenu()
    {
        Console.WriteLine("You've reached a checkpoint!");
        Console.WriteLine("What would you like to do?");
        Console.WriteLine("1. Continue the Climb!");
        Console.WriteLine("2. Return to Town");
        Console.WriteLine("3. Save Progress");
        Console.WriteLine("4. Save and Exit to Main Menu");
        _choice = int.Parse(Console.ReadLine());

        return _choice;
    }
}