
class Warrior : Combatant
{
    private int _baseArmorRating = 5;
    public Warrior(string _name) : base("Warrior", _name, 100, true)
    {
    }

    public override void TakeDamage(int _damageTaken)
    {
        int _trueDamage = _damageTaken - _baseArmorRating;
        if (_trueDamage < 0)
            _trueDamage = 0;

        Console.WriteLine($"{GetCombatant}'s armor blocked {_damageTaken - _trueDamage}!");
        base.TakeDamage(_trueDamage);
    }

    public override void Attack(Combatant _target)
    {
        Console.WriteLine($"{GetCombatant()} swings heavy sword at {_target.GetCombatant()}!");
        _target.TakeDamage(15);
    }

    public override void Defend(Combatant _target, int _damageTaken)
    {
        Console.WriteLine($"{GetCombatant} successfully defends against {GetCombatant}'s attack!");
        _damageTaken = 0;
        _target.TakeDamage(_damageTaken);
    }

}