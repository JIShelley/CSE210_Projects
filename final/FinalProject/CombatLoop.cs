class Combat
{
    private List<Combatant> _heroes;
    private Combatant _enemy;
    private Menu _menu;
    private FileManagement _fileManager;
    private int _towerLevel;
    private bool _isCombatActive;


    public Combat(List<Combatant> heroes, FileManagement fileManager)
    {
        _heroes = heroes;
        _menu = new Menu();
        _fileManager = fileManager;
        _towerLevel = 1;
    }
    
    public void CombatLoop()
    {
        Console.Clear();
        Console.WriteLine($"\n=== Entering the tower - Floor Level {_towerLevel} ===\n");
        Console.WriteLine("Prepare for battle...");
        Thread.Sleep(3000);
        
        while (_heroes[0].IsAlive())
        {
            SpawnEnemy();
            Thread.Sleep(2000);
            RunBattle();
            
            if (!_heroes[0].IsAlive())
            {
                bool continuePlaying = _menu.GameOverMenu();
                if (!continuePlaying)
                    return;
                continue;
            }
        
        _towerLevel++;
        Console.WriteLine($"Victory! You ascend to Tower Floor Level {_towerLevel}!");

            if ((_towerLevel - 1) % 5 == 0)
            {
                bool continuePlaying = RestStop();
                if (!continuePlaying)
                {
                    return;
                }
            }
            else
            {
                Console.WriteLine("Press any key to continue climbing...");
                Console.ReadKey();
            }


        }
    }

    public int GetTowerLevel() //For increasing enemy difficulty based on progress. Yet to be implemented.
    {
        return _towerLevel;
    }
    
    public void RunBattle()
    {
        _isCombatActive = true;
        while (_isCombatActive)
        {   
            DisplayCombatStatus();
            PlayerTurn();

            if (!_enemy.IsAlive())
            {
                Console.WriteLine($"\n{_enemy.GetCombatant()} has been defeated!");
                _isCombatActive = false;
                break;
            }

            EnemyTurn();

            if (!_heroes[0].IsAlive())
            {
                _isCombatActive = false;
                break;
            }
        }
    }

    public void SpawnEnemy()
    {
        bool isBoss = _towerLevel % 5 == 0;

        if (isBoss)
        {
            _enemy = new Boss();
            Console.Clear();
            Console.WriteLine($"=== Tower level {_towerLevel} BOSS ENCOUNTER ===");
            Console.WriteLine($"A powerful enemy approaches!");
            Thread.Sleep(2000);
            Console.WriteLine($"A {_enemy.GetCombatant()} stands in your way!");
        }
        else
        {
            string enemyType;
            int enemyCycle = (_towerLevel - 1) % 15;

            if (enemyCycle < 5)
            {
                enemyType = "Goblin";
            }
            
            else if (enemyCycle < 10)
            {
                enemyType = "Orc";
            }
            else
            {
                enemyType = "Undead";
            }

            _enemy = new Enemy(enemyType);

            Console.Clear();
            Console.WriteLine($"=== Tower level {_towerLevel} ===");
            Console.WriteLine($"A {_enemy.GetCombatant()} appears!");
            Console.WriteLine($"HP: {_enemy.GetCurrentHealth()}");
        }
    }

    public void EnemyTurn()
    {
        Console.WriteLine($"\nIt's the {_enemy.GetCombatant()}'s turn!");
        _enemy.SetDefending(true);

        if (_enemy.IsDefending())
        {
            Console.WriteLine($"{_enemy.GetCombatant()} takes a defensive stance!");
        }
        else
        {
        _enemy.Attack(_heroes[0]);
        }
    }

    public void PlayerTurn()
    {
        Console.WriteLine($"\n{_heroes[0].GetCombatant()}'s turn!");
        bool isValidChoice = false;

        while (!isValidChoice)
        {
            int action = _menu.CombatActionMenu();
            switch (action)
            {
                case 1: 
                    _heroes[0].Attack(_enemy);
                    isValidChoice = true;
                    break;
                case 2: 
                    _heroes[0].SetDefending(true);
                    isValidChoice = true;
                    break;
                case 3: 
                    Console.WriteLine("Special Abilities coming soon!");
                    break;
                case 4: 
                    Console.WriteLine("Inventory coming soon!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    public void DisplayCombatStatus()
    {
        Console.Clear();
        Console.WriteLine("\n=== Battle Status ===");
        Console.WriteLine(_heroes[0].GetStatusString());
        Console.WriteLine(_enemy.GetStatusString());
        Console.WriteLine("=====================");
    }
    public bool RestStop()
    {
        bool continuePlaying = true;
        bool validChoice = false;
        
        int choice = _menu.CheckpointMenu();

        while (!validChoice)
        {
            switch (choice)
            {
                case 1:
                    _heroes[0].SetCurrentHealth(_heroes[0].GetCurrentHealth() + 50);
                    Console.WriteLine($"\n{_heroes[0].GetCombatant()} rests and recovers health!");
                    Console.WriteLine(_heroes[0].GetStatusString());
                    break;
                case 2:
                    Console.WriteLine("Shop coming soon!");
                    break;
                case 3:
                    Console.WriteLine("Inventory coming soon!");
                    break;
                case 4:
                    validChoice = true;
                    continuePlaying = true;
                    break;
                case 5:
                    _fileManager.SaveGameFile();
                    break;
                case 6:
                    _fileManager.SaveGameFile();
                    Console.WriteLine("Saving...");
                    Thread.Sleep(2000);
                    Console.WriteLine("Save complete!\nReturning to main menu...");
                    Thread.Sleep(2000);
                    validChoice = true;
                    continuePlaying = false;
                    break;
                default:
                    Console.WriteLine("Invalid Choice. Please try again.");
                    break;
            }
        }
        return continuePlaying;
    }

    public bool GameOverMenu()
    {
        bool continuePlaying = true;
        bool validChoice = false;

        while (!validChoice)
        {
            bool choice = _menu.GameOverMenu();
            if (choice == true)
            {
                Console.WriteLine("\n Loading Last Save...");
                List<Combatant> loadedHeroes = _fileManager.LoadGameFile();
                if (loadedHeroes.Count > 0)
                {
                    _heroes.Clear();
                    _heroes.AddRange(loadedHeroes);
                    _towerLevel = 1;
                    Console.WriteLine($"Welcome Back, {_heroes[0].GetCombatant()}!");
                    validChoice = true;
                    continuePlaying = true;
                }
                else
                {
                    Console.WriteLine("No save file found. Returning to main menu.");
                    validChoice = true;
                    continuePlaying = false;
                }
            }
            else if (choice == false)
            {
                Console.WriteLine("Returning to main menu...");
                validChoice = true;
                continuePlaying = false;
            }
            else
            {
                Console.WriteLine("Invalid Choice Please try again.");
            }

        }
        return continuePlaying;
    }


}
