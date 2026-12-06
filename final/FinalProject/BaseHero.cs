abstract class Hero : Combatant
{
    private string _heroClass;
    private string _name;
    private int _maxHealth;
    private int _currentHealth;
    public Hero(string name, int maxHealth)
    {
        _name = name;
        _maxHealth = maxHealth;
        _currentHealth = maxHealth;
    }
    public virtual void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        if (_currentHealth < 0)
            _currentHealth = 0;
        Console.WriteLine($" {_name} takes {damage} damage!");
    }
    public void SetHeroName()
    {
        Console.WriteLine("What would you like to call your Hero?");
        _name = Console.ReadLine();
    }

    public string GetHeroName()
    {
        return _name;
    }
    
    public virtual string GetHeroString()
    {
        return $"{_heroClass} {_name} HP: {_currentHealth}/{_maxHealth}";
    }

}