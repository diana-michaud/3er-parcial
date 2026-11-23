Unit warrior = new Unit("Guerrero", 12, 4);
List<Unit> row = new List<Unit>();
row.Add(warrior);
row.Add(warrior);

warrior.TakeDamage(5);
Console.WriteLine(row.Count);
Console.WriteLine(row[1].Health);

Army army = new Army(3);
army.TryAdd(new Unit("Guerrero 1", 12, 4));
army.TryAdd(new Unit("Arquero 2", 8, 6));

Console.WriteLine("Antes: " + army.GetUnit(0).Name);
army.Swap(0, 1);
Console.WriteLine("Después: " + army.GetUnit(0).Name);

public List<Unit> GetAliveUnits()
{
    List<Unit> alive = new List<Unit>();
    foreach (Unit unit in units)
    {
        if (unit.IsAlive)
        {
            alive.Add(unit);
        }
    }
    return alive;
}