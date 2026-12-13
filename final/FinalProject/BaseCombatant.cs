abstract class Combatant
{
    private string _combatantType;
    private string _name;
    private int _maxHealth;
    protected int _currentHealth;
    private bool _isHero;
    protected bool _isDefending = false;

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
            return _name;
        }
    }
    public string GetCombatantType()
    {
        return _combatantType;
    }

    public int SetCurrentHealth(int loadedHealth)
    {
        return _currentHealth = loadedHealth;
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
        Console.Clear();
        Console.WriteLine("What would you like to call your Hero?");
        Console.Write("> ");
        _name = Console.ReadLine();
    }
    
    public void SetDefending(bool isDefending)
    {
        if (_isHero)
        {
            _isDefending = isDefending;
        }
        else
        {
            Random random = new Random();
            int numberRoll = random.Next(1, 11);
            if (numberRoll >= 9)
            {
                _isDefending = isDefending;
            }
        }
        if (isDefending)
        {
            Console.WriteLine($"{GetCombatant()} takes a defensive stance!");
        }
    }

    public bool IsDefending()
    {
        return _isDefending;
    }
    public virtual string GetStatusString()
    {
            return $"\n{GetCombatant()} HP: {_currentHealth}/{_maxHealth}";
    }

    public void Heal(int amount)
    {
        _currentHealth += amount;
        if (_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
    }

    public virtual void TakeDamage(int damage)
    {
        if (_isDefending)
        {
            Console.WriteLine($"{GetCombatant} blocks the attack");
            _isDefending = false;
            return;
        }
        
        _currentHealth -= damage;
        if (_currentHealth < 0)
            _currentHealth = 0;
        Console.WriteLine($" {GetCombatant()} takes {damage} damage!");
        
    }

    public virtual string GetFileString() //For saving to file
    {
        return $"{_combatantType};{_name};{_currentHealth};{_maxHealth}";
    }

    public abstract void Attack(Combatant target);

}