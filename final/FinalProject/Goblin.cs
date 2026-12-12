class Goblin : Combatant
{
    public Goblin(string _name) : base("Goblin", _name, 50, false)
    {
        
    }

    public override void TakeDamage(int _damageTaken)
    {
        if (_damageTaken < 0)
            _damageTaken = 0;
        base.TakeDamage(_damageTaken);
    }

    public override void Attack(Combatant target)
    {
        Console.WriteLine($"{GetCombatant()} swings Rusty Knife at {target.GetCombatant()}!");
        target.TakeDamage(10);
    }

}