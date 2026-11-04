using Auto_Tactics_CLI;

Unit warrior = new Unit("Guerrero", 12, 4);
warrior.TakeDamage(5); 
Console.WriteLine($"{warrior.Name}: {warrior.Health} de vida");

Console.WriteLine($"{warrior.Name}: {warrior.Damage} de vida"); 
Unit archer = new Unit("Archer", 6, 2);

archer.TakeDamage(warrior.Damage);

Console.WriteLine(warrior.Damage);

Console.WriteLine(warrior.Health);
Console.WriteLine(archer.Health);