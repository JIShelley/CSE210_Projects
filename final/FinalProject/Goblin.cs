class Goblin : Combatant
{
    public Goblin() : base("Goblin", null, 50, false)
    {
    }

    public override void TakeDamage(int _damageTaken)
    {
        if (_isDefending)
        {
            Console.WriteLine($"{GetCombatant} successfully blocks the attack!");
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

        Console.WriteLine($"{GetCombatant} takes {_damageTaken} damage!");
    }

    public override void Attack(Combatant target)
    {
        Console.WriteLine($"{GetCombatant()} swings Rusty Knife at {target.GetCombatant()}!");
        target.TakeDamage(10);
    }

}