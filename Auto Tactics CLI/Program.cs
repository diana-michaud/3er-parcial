ConsoleView view = new ConsoleView();
Shop shop = new Shop();
Player player = new Player();

// 1. Comprar y vender
player.Earn(3);
shop.Refresh();
bool firstBuy = shop.TryBuy(0, player);
bool secondBuy = shop.TryBuy(0, player);
shop.Sell(0, player);
view.ShowMessage($"1. Comprar: {firstBuy} | Recomprar vacío: {secondBuy} | Oro tras vender: {player.Gold}");

// 2. Renovar hasta quedarse sin oro
for (int i = 0; i < 4; i++)
{
    int goldBefore = player.Gold;
    bool rerolled = shop.TryReroll(player);
    view.ShowMessage($"2. Reroll {i + 1}: {rerolled} | Oro: {goldBefore} -> {player.Gold}");
}

// 3. Fila llena
player.Earn(20);
shop.Refresh();
shop.TryBuy(0, player);
shop.TryBuy(1, player);
shop.TryBuy(2, player);

shop.Refresh();
int goldBeforeFull = player.Gold;
bool buyWhenFull = shop.TryBuy(0, player);
view.ShowMessage($"3. Compra con fila llena: {buyWhenFull} | Oro: {goldBeforeFull} -> {player.Gold}");