// Tienda: ofrece tres unidades al azar y permite renovarlas.
public class Shop
{
    private const int OfferSlots = 3;
    private const int UnitTypeCount = 3;

    private List<Unit?> offers = new List<Unit?>();
    private Random random = new Random();

    public int RerollCost { get; } = 1;
    public int OfferCount => offers.Count;

    public Shop()
    {
        Refresh();
    }

    public void Refresh()
    {
        offers.Clear();
        for (int i = 0; i < OfferSlots; i++)
        {
            int typeIndex = random.Next(UnitTypeCount);
            offers.Add(CreateUnit(typeIndex));
        }
    }

    public Unit? GetOffer(int slot)
    {
        return offers[slot];
    }

    public bool TryBuy(int slot, Player player)
    {
        Unit? offer = offers[slot];
        if (offer == null || player.Army.IsFull)
        {
            return false;
        }

        if (!player.TrySpend(offer.Cost))
        {
            return false;
        }

        player.Army.TryAdd(offer);
        offers[slot] = null;
        return true;
    }

    public void Sell(int position, Player player)
    {
        if (position < 0 || position >= player.Army.Count)
        {
            return;
        }

        Unit removed = player.Army.RemoveAt(position);
        player.Earn(removed.Cost);
    }

    public bool TryReroll(Player player)
    {
        if (!player.TrySpend(RerollCost))
        {
            return false;
        }

        Refresh();
        return true;
    }

    private Unit CreateUnit(int typeIndex)
    {
        switch (typeIndex)
        {
            case 0:
                return new Warrior(1);
            case 1:
                return new Archer(1);
            default:
                return new Mage(1);
        }
    }
}