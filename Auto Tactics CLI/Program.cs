Unit warrior = new Unit("Guerrero", 12, 4);
List<Unit> row = new List<Unit>();
row.Add(warrior);
row.Add(warrior);

warrior.TakeDamage(5);
Console.WriteLine(row.Count);
Console.WriteLine(row[1].Health);