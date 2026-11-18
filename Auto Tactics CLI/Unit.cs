public class Unit
{
    public string Name { get; }
    public int MaxHealth { get; }
    public int Damage { get; }

    public int Health { get; private set; }

    public bool IsAlive => Health > 0;

    public Unit(string name, int maxHealth, int damage)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Damage = damage;
    }

    public void TakeDamage(int amount)
    {
        Health = Math.Max(Health - amount, 0);
    }
}

