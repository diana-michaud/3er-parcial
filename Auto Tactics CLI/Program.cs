ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

Player player = new Player();
player.Army.TryAdd(new Unit("Guerrero", 12, 4, 1));
player.Army.TryAdd(new Unit("Arquero", 6, 2, 1));

// Cambia el índice entre 0, 2, 3 y 4 para probar cada oleada:
Battle battle = new Battle(player.Army, waves[0]);
view.ShowMessage("Combate contra la oleada 1");

while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}

view.ShowResult(battle);

