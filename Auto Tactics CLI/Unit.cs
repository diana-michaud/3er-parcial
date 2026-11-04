namespace Auto_Tactics_CLI;

public class Unit
{
    public string Name;
    public int Health;
    public int Damage;

    public Unit(string Name, int Health, int Damage)
    {
        Name = Name;
        Health = Health;
        Damage = Damage;
    }
    
        public void TakeDamage(int amount)
        {
            Health -= amount;
        }
    }

