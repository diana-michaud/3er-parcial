ConsoleView view = new ConsoleView();

List<Unit> units = new List<Unit>
{
    new Warrior(1),
    new Archer(1),
    new Mage(1)
};

foreach (Unit unit in units)
{
    view.ShowMessage($"{unit.Name} | Costo {unit.Cost} | Desde el frente: {unit.CanAttackFrom(0)} | Desde la posición 2: {unit.CanAttackFrom(1)}");
}

List<Army> waves = new WaveData().CreateWaves();

Player player = new Player();
player.Army.TryAdd(new Warrior(1));
player.Army.TryAdd(new Archer(1));

Battle battle = new Battle(player.Army, waves[ 1 ]);
view.ShowMessage("Combate contra la oleada 2");

while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}

view.ShowResult(battle);