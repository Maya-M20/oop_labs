using lab_2.Domain;

var factory = new StandardItemFactory();
var inventory = new Inventory();

var sword = factory.CreateWeapon("Однорукий меч", "Надежный для боя", 5);
var armour = factory.CreateArmour("Кожаный жилет", "Дает небольшую защиту", 3);
var potion = factory.CreatePotion("Лечебное зелье", "Восстанавливает силы после боя", 2);

inventory.AddItem(sword);
inventory.AddItem(armour);
inventory.AddItem(potion);

inventory.EquipWeapon(sword.Id);
inventory.EquipArmour(armour.Id);

var useResult = inventory.UseItem(potion.Id);
Console.WriteLine(useResult.Message);
Console.WriteLine(inventory.Describe());
