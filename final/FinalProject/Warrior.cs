
class Warrior : Combatant
{
    private int _baseArmorRating = 5;
    
    public Warrior() : base("Warrior", "Unnamed", 100, true)
    {
    }
    public Warrior(string _name) : base("Warrior", _name, 100, true)
    {
    }

    public override void TakeDamage(int _damageTaken)
    {
        if (_isDefending)
        {
            Console.WriteLine($"\n{GetCombatant()} successfully blocks the attack!");
            _isDefending = false;
            return;
        }
        
        int _trueDamage = _damageTaken - _baseArmorRating;
        if (_trueDamage < 0)
            _trueDamage = 0;

        Console.Clear();
        Console.WriteLine($"{GetCombatant()}'s armor blocked {_damageTaken - _trueDamage} damage!\n");
        Thread.Sleep(2000);
        
        _currentHealth -= _trueDamage;
        if (_currentHealth < 0)
        {
            _currentHealth = 0;
        }
        Console.WriteLine($"{GetCombatant()} takes {_trueDamage} damage!");
    }

    public override void Attack(Combatant _target)
    {
        Console.Clear();
        Console.WriteLine($"{GetCombatant()} swings Heavy Sword at {_target.GetCombatant()}!");
        Thread.Sleep(2000);
        _target.TakeDamage(15);
    }

}