ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

// Fila a propósito: el Guerrero detrás del Arquero.
Player player = new Player();
player.Army.TryAdd(new Archer(1));
player.Army.TryAdd(new Warrior(1));

// La interpolación usa ToString: la unidad se convierte en texto sin ayuda de la vista.
view.ShowMessage($"Tu primera unidad: {player.Army.GetUnit(0)}");

Battle battle = new Battle(player.Army, waves[0]);
view.ShowMessage("Combate contra la oleada 1");

while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}
view.ShowResult(battle);