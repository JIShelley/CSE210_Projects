abstract class Combatant
{
    private string _combatantType;
    private string _name;
    private int _maxHealth;
    private int _currentHealth;
    private bool _isHero;

    public Combatant(string combatantType, string name, int maxHealth, bool isHero)
    {
        _combatantType = combatantType;
        _name = name;
        _maxHealth = maxHealth;
        _currentHealth = maxHealth;
        _isHero = isHero;
    }

    public string GetCombatant()
    {
        if (_isHero)
        {
            return $"{_name} the {_combatantType}";
        }
        else
        {
            return _combatantType;
        }
    }
    public string GetCombatantType()
    {
        return _combatantType;
    }

    public int GetCurrentHealth()
    {
        return _currentHealth;
    }

    public bool IsAlive()
    {
        return _currentHealth > 0;
    }
    public void SetHeroName()
    {
        Console.WriteLine("What would you like to call your Hero?");
        _name = Console.ReadLine();
    }
    
    public virtual string GetStatusString()
    {
            return $"{GetCombatant()} HP: {_currentHealth}/{_maxHealth}";
    }

        public virtual void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        if (_currentHealth < 0)
            _currentHealth = 0;

            Console.WriteLine($" {GetCombatant()} takes {damage} damage!");
  
    }

    public abstract void Attack(Combatant target);
    public abstract void Defend(Combatant target, int damage);

}