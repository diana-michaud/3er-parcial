Unit archer = new Unit("Arquero", 6, 2);   // vida 6
archer.TakeDamage(4);
archer.TakeDamage(4);
Console.WriteLine(archer.Health);
Console.WriteLine(archer.IsAlive);

Unit warrior = new Unit("Guerrero", 6, 2);   // vida 6
warrior.TakeDamage(4);
warrior.TakeDamage(4);
Console.WriteLine(warrior.Health);
Console.WriteLine(warrior.IsAlive);

Unit attacker = warrior;
Unit defender = archer;
int turn = 1;

while (attacker.IsAlive && defender.IsAlive)
{
    defender.TakeDamage(attacker.Damage);
    turn++;
}