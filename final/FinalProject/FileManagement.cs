using System.Runtime.CompilerServices;

class FileManagement
{
    private List<Combatant> _characterFile;
    private bool isFileThere;
    private string _filename;

    public FileManagement(List<Combatant> characterFile)
    {
        _characterFile = characterFile;
    }
    public void SaveGameFile()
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
            outputFile.WriteLine("CombatantType;Name;CurrentHealth;MaxHealth");

            foreach (Combatant data in _characterFile)
            {
                outputFile.WriteLine(data.GetFileString());
            }
        }

        Console.WriteLine($"Game saved to {_filename}");
    }



    public List<Combatant> LoadGameFile()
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
            return new List<Combatant>();
        }

        string[] lines = File.ReadAllLines(_filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The save file is empty.");
            return new List<Combatant>();
        }

        List<Combatant> loadedCombatants = new List<Combatant>();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(';');

            string combatantType = parts[0];
            string name = parts[1];
            int currentHealth = int.Parse(parts[2]);
            int maxHealth = int.Parse(parts[3]);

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
        return loadedCombatants;
    }

    public bool ValidGameFileChecker()
    {
        if (isFileThere)
        {
            return isFileThere;
        }
        else
        {
            Console.WriteLine("No save file detected!");
            return false;
        }
    }
}