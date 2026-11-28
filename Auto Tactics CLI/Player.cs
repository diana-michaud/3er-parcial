public class Player
{
    private const int ArmyCapacity = 4;
    private const int StartingHealth = 15;

    public int Gold { get; private set; }
    public Army Army { get; }
    public int MaxHealth { get; }
    public int Health { get; private set; }

    public bool IsDefeated => Health == 0;

    public Player()
    {
        Army = new Army(ArmyCapacity);
        MaxHealth = StartingHealth;
        Health = StartingHealth;
    }

    public void Earn(int amount)
    {
        Gold += amount;
    }

    public bool TrySpend(int amount)
    {
        if (Gold < amount)
        {
            return false;
        }
        Gold -= amount;
        return true;
    }

    public void TakeDamage(int amount)
    {
        Health = Math.Max(Health - amount, 0);
    }
}