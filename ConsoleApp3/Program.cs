using ConsoleApp3;

Item silah1 = new Item("Silah1", "qılınc", 50, false);
Item silah2 = new Item("Silah2", "Xencer", 30, false);
Item silah3= new Item("Silah3","balta",15, false);
Item[] items = {silah1, silah2, silah3};
Inventory inventory= new Inventory(items);
Item item = items[1];
items[1].Use();
Console.WriteLine(silah2.IsRare());
GameStats.ShowStats();
object boxed=silah2;
Console.WriteLine(boxed);
Item unboxed = (Item)boxed;
IUsable usable = (IUsable)silah2;
usable.Use();
