class Boss : Combatant
{
    private static Random _random = new Random();

    private static List<string> _bossTypes = new List<string>
    {
        "Goblin King", "Orc Warlord", "Dark Knight", "Dragon Whelp", "Lich Lord"
    };

    private int _baseDamage;

    public Boss() : base("Boss", GetRandomBossName(), GetRandomBossHealth(), false)
    {
        _baseDamage = GetRandomBossDamage();
    }

    private static string GetRandomBossName()
    {
        return _bossTypes[_random.Next(_bossTypes.Count)];
    }

    private static int GetRandomBossHealth()
    {
        return _random.Next(100, 151);
    }

    private static int GetRandomBossDamage()
    {
        return _random.Next(15, 26);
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
        Console.WriteLine($"{GetCombatant()} unleashes devastating attack on {target.GetCombatant()}!");
        target.TakeDamage(_baseDamage);
    }

}