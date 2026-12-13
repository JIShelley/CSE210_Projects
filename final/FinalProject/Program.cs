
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

        Console.Clear();
        Console.WriteLine("Welcome to the Tower Battle Game!");
        Console.WriteLine("Try to reach the highest level possible!");

        
        while (isGameRunning)
        {
            int choice = myMenu.MainMenu();

            switch (choice)
            {
                case 1 : //Continue game
                    if (isGameLoaded)
                    {
                        myCombat.CombatLoop();
                    }
                    else
                    {
                        Console.WriteLine("No save file has been loaded. Please load a save file or start a new game.");
                        Thread.Sleep(2000);
                    }
                    break;
                case 2 : //New Game
                    Console.Clear();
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
                    var (loadedHeroes, loadedTowerLevel) = myFile.LoadGameFile();
                    if (loadedHeroes.Count > 0)
                    {
                        heroParty.Clear();
                        heroParty.AddRange(loadedHeroes);
                        isGameLoaded = true;
                        Console.WriteLine("\nLoaded Heroes:");
                        foreach (var hero in heroParty)
                        {
                            Console.WriteLine(hero.GetStatusString());
                        }
                        Console.WriteLine("Select 'Continue Game' to resume your adventure.\n");
                    }
                    else
                    {
                        Console.WriteLine("Failed to load save.");
                    }
                    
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