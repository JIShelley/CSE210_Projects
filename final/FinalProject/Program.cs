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
        Combat myCombat = new Combat();

        List<Combatant> heroParty = new List<Combatant>();
        FileManagement myFile = new FileManagement(heroParty);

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
                    isGameLoaded = myMenu.CharacterMenu();
                    if (isGameLoaded)
                        myCombat.CombatLoop();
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