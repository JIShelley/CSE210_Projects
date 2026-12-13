using System;
using System.Collections;
using System.Linq.Expressions;

class Program
{
    
    static void Main(string[] args)
    {
        bool isGameRunning = true;
        bool isGameLoaded = false;

        Menu myMenu = new Menu();
        Combatant newHero = null;
        List<Combatant> heroParty = new List<Combatant>();
        FileManagement myFile = new FileManagement(heroParty);

        Combat myCombat = new Combat(heroParty, myFile);

        Console.WriteLine("Welcome to the Tower Battle Game!");
        Console.WriteLine("Try to reach the highest level possible!");

        int choice = myMenu.MainMenu();
        while (isGameRunning)
        {
            switch (choice)
            {
                case 1 : //Continue game
                    if (isGameLoaded)
                    {
                        myCombat.CombatLoop();
                    }
                    else
                    {
                        Console.Write("No save file has been loaded. Please load a save file or start a new game.");
                    }
                    break;
                case 2 : //New Game
                    int heroChoice = myMenu.CharacterMenu();
                    
                    if (heroChoice == 1)
                    {
                        newHero = new Warrior();
                        newHero.SetHeroName();
                        heroParty.Clear();
                        heroParty.Add(newHero);
                        isGameLoaded = true;
                        Console.WriteLine($"{newHero.GetStatusString()}");
                        myCombat.CombatLoop();
                    }
                    else if (heroChoice == 2)
                    {
                        Console.WriteLine("Mage Class not implemented yet!");        
                    }
                    else if (heroChoice == 3)
                    {
                        break;
                    }
                    break;
                case 3 :
                    myFile.LoadGameFile();
                    break;
                case 4 :
                    Console.Write("Thank you for playing!");
                    isGameRunning = false;
                    break;
                default :
                    Console.WriteLine("Invalid Input. Please try again.");
                    return;
            }
        }

    }
}