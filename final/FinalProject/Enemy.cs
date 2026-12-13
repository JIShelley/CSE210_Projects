using System.Runtime.CompilerServices;

class Enemy : Combatant
{
    
    private static Random _random = new Random();

    private static List<string> _goblinTypes = new List<string>
    {
        "Goblin Grunt", "Goblin Scout", "Goblin Warrior", "Goblin Shaman", "Goblin Rider"
    };

    private static List<string> _orcTypes = new List<string>
    {
        "Orc Brute", "Orc Warrior", "Orc Berserker", "Orc Chief"
    };

    private static List<string> _undeadTypes = new List<string>
    {
        "Undead Crawler", "Skeleton Archer", "Wraith", "Undead Knight"
    };

    private int _baseDamage;
    public Enemy(string enemyType) : base(enemyType, GetRandomName(enemyType), GetRandomHealth(enemyType), false)
    {
        _baseDamage = GetRandomDamage(enemyType);
    }

    private static string GetRandomName(string enemyType)
    {
        if (enemyType == "Goblin")
        {
            return _goblinTypes[_random.Next(_goblinTypes.Count)];
        }
        else if (enemyType == "Orc")
        {
            return _orcTypes[_random.Next(_orcTypes.Count)];
        }
        else if (enemyType == "Undead")
        {
            return _undeadTypes[_random.Next(_undeadTypes.Count)];
        }
        else
        {
            return "Unknown Enemy";
        }
    }

    private static int GetRandomHealth(string enemyType)
    {
        if (enemyType == "Goblin")
        {
            return _random.Next(30, 51);
        }
        else if (enemyType == "Orc")
        {
            return _random.Next(60, 81);
        }
        else if (enemyType == "Undead")
        {
            return _random.Next(45, 61);
        }
        else
        {
            return 50;
        }
    }

    private static int GetRandomDamage(string enemyType)
    {
        if (enemyType == "Goblin")
        {
            return _random.Next(8, 13);
        }
        else if (enemyType == "Orc")
        {
            return _random.Next(12, 18);
        }
        else if (enemyType == "Undead")
        {
            return _random.Next(10, 16);
        }
        else
        {
            return 10;
        }
    }
    public override void TakeDamage(int _damageTaken)
    {
        if (_isDefending)
        {
            Console.WriteLine($"{GetCombatant()} successfully blocks the attack!");
            _isDefending = false;
            return;
        }
        
        if (_damageTaken < 0)
            _damageTaken = 0;
        
        _currentHealth -= _damageTaken;
        if (_currentHealth < 0)
        {
            _currentHealth = 0;
        }

        Console.WriteLine($"{GetCombatant()} takes {_damageTaken} damage!");
    }

    public override void Attack(Combatant target)
    {
        Console.WriteLine($"{GetCombatant()} attacks {target.GetCombatant()}!");
        target.TakeDamage(_baseDamage);
    }

}