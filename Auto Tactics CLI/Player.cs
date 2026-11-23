// Jugador: su oro y su ejército.
public class Player
{
    private const int ArmyCapacity = 3;

    public int Gold { get; private set; }
    public Army Army { get; }

    public Player()
    {
        Gold = 0;
        Army = new Army(ArmyCapacity);
    }

    public void Earn(int amount)
    {
        Gold += amount;
    }

    public bool TrySpend(int amount)
    {
        // El oro nunca queda negativo: si no alcanza, no se gasta nada.
        if (amount > Gold)
        {
            return false;
        }
        Gold -= amount;
        return true;
    }
}