
class FileManagement
{
    private List<Combatant> _characterFile;
    private string _filename;
    private int _towerLevel;

    public FileManagement(List<Combatant> characterFile)
    {
        _characterFile = characterFile;
    }
    public void SaveGameFile(int towerLevel)
    {
        if (string.IsNullOrEmpty(_filename))
        {
            Console.Write("What would you like to name this file?: ");
            _filename = Console.ReadLine();
            
            if (!_filename.EndsWith(".txt"))
            {
                _filename += ".txt";
            }
        }

        using (StreamWriter outputFile = new StreamWriter(_filename))
        {
            outputFile.WriteLine("TowerLevel;CombatantType;Name;CurrentHealth;MaxHealth");

            outputFile.WriteLine($"{towerLevel};HEADER;HEADER;0;0");

            foreach (Combatant data in _characterFile)
            {
                outputFile.WriteLine($"0;{data.GetFileString()}");
            }
        }

        Console.WriteLine($"Game saved to {_filename}");
    }

    public (List<Combatant> heroes, int towerLevel) LoadGameFile()
    {
        Console.WriteLine("What is the name of the file you would like to load?: ");
        _filename = Console.ReadLine();

        if (!_filename.EndsWith(".txt"))
        {
            _filename += ".txt";
        }

        if (!File.Exists(_filename))
        {
            Console.WriteLine($"File {_filename} not found!");
            return (new List<Combatant>(), 1);
        }

        string[] lines = File.ReadAllLines(_filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The save file is empty.");
            return (new List<Combatant>(), 1);
        }

        List<Combatant> loadedCombatants = new List<Combatant>();
        int loadedTowerLevel = 1;

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(';');

            if( i == 1 && parts[1] == "HEADER")
            {
                loadedTowerLevel = int.Parse(parts[0]);
                continue;
            }

            string combatantType = parts[1];
            string name = parts[2];
            int currentHealth = int.Parse(parts[3]);
            int maxHealth = int.Parse(parts[4]);

            Combatant hero = null;

            if (combatantType == "Warrior")
            {
                hero = new Warrior(name);
            }

            if (hero != null)
            {
                hero.SetCurrentHealth(currentHealth);
                loadedCombatants.Add(hero);
            }
        }
        Console.WriteLine($"Save file Successfully loaded!");
        return (loadedCombatants, loadedTowerLevel);
    }


}