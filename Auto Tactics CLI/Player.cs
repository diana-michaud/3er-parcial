public class Player
{
    public int Gold { get; private set; } 
    public void Earn(int amount)
    {
        if (amount > 0) ;
        {
    Gold += amount;
}
    }

    
public bool TrySpend (int amount)
{
    if (amount > Gold)
    {
        return false;
    }
    Gold -= amount;
    return true;
}

}