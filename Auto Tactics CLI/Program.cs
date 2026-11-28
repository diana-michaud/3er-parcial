BossPhase phase = BossPhase.Calm;
int health = 10;

while (phase != BossPhase.Dead)
{
    switch (phase)
    {
        case BossPhase.Calm:
            health -= 4;
            Console.WriteLine($"Calma. Vida: {health}");
            phase = BossPhase.Enraged;
            break;
        case BossPhase.Enraged:
            health -= 4;
            Console.WriteLine($"Furia. Vida: {health}");
            if (health <= 0)
            {
                phase = BossPhase.Dead;
            }
            break;
    }
}
Console.WriteLine("El jefe cae");

public enum BossPhase
{
    Calm,
    Enraged,
    Dead
}