using System.Diagnostics.Contracts;

abstract class Warrior : Hero
{
    private int _baseArmorRating = 5;
    public Warrior(string _name) : base(_name, 200)
    {
    }

    public override void TakeDamage(int _damageTaken)
    {
        int _trueDamage = _damageTaken - _baseArmorRating;
        if (_trueDamage < 0)
            _trueDamage = 0;

        Console.WriteLine($"{GetHeroName}'s armor blocked {_damageTaken - _trueDamage}");
        base.TakeDamage(_trueDamage);
    }

    public override void Attack()
    {
        
    }

}