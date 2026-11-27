public class Battle
{
    private List<BattleEvent> log = new List<BattleEvent>();
    private int playerCursor = -1;
    private int enemyCursor = -1;
    private bool isPlayerTurn = true;

    public Army PlayerArmy { get; }
    public Army EnemyArmy { get; }

    public int TurnCount => log.Count;
    public bool IsOver => PlayerArmy.IsDefeated || EnemyArmy.IsDefeated;
    public bool PlayerWon => EnemyArmy.IsDefeated;
    public int SurvivorCount => EnemyArmy.GetAliveUnits().Count;

    public Battle(Army playerArmy, Army enemyArmy)
    {
        PlayerArmy = playerArmy;
        EnemyArmy = enemyArmy;
    }

    public BattleEvent NextTurn()
    {
        Army attackers;
        Army defenders;
        int lastCursor;

        if (isPlayerTurn)
        {
            attackers = PlayerArmy;
            defenders = EnemyArmy;
            lastCursor = playerCursor;
        }
        else
        {
            attackers = EnemyArmy;
            defenders = PlayerArmy;
            lastCursor = enemyCursor;
        }

        int cursor = FindNextAlive(attackers, lastCursor);
        Unit attacker = attackers.GetUnit(cursor);
        int combatPosition = attackers.GetCombatPosition(attacker);

        BattleEvent battleEvent;
        if (attacker.CanAttackFrom(combatPosition))
        {
            List<Unit> targets = attacker.Attack(defenders);
            battleEvent = new BattleEvent(attacker, targets, attacker.Damage, false);
        }
        else
        {
            battleEvent = new BattleEvent(attacker, new List<Unit>(), 0, true);
        }

        if (isPlayerTurn)
        {
            playerCursor = cursor;
        }
        else
        {
            enemyCursor = cursor;
        }
        isPlayerTurn = !isPlayerTurn;

        log.Add(battleEvent);
        return battleEvent;
    }

    private int FindNextAlive(Army army, int lastIndex)
    {
        int index = (lastIndex + 1) % army.Count;
        while (!army.GetUnit(index).IsAlive)
        {
            index = (index + 1) % army.Count;
        }
        return index;
    }
}

