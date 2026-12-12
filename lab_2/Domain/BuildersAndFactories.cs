namespace lab_2.Domain;

public interface IItemFactory
{
    Weapon CreateWeapon(string name, string description, int damage);
    Armour CreateArmour(string name, string description, int defense);
    Potion CreatePotion(string name, string description, int charges);
    QuestItem CreateQuestItem(string name, string description);
}

public sealed class StandardItemFactory : IItemFactory
{
    public Weapon CreateWeapon(string name, string description, int damage) => new(name, description, damage);
    
    public Armour CreateArmour(string name, string description, int defense) => new(name, description, defense);

    public Potion CreatePotion(string name, string description, int charges) => new(name, description, charges);

    public QuestItem CreateQuestItem(string name, string description) => new(name, description);
}

public sealed class WeaponBuilder
{
    private string _name = "Безымянное оружие";
    private string _description = "";
    private int _damage = 1;

    public WeaponBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public WeaponBuilder WithDescription(string description)
    {
        _description = description;
        return this;
    }

    public WeaponBuilder WithDamage(int damage)
    {
        _damage = damage;
        return this;
    }

    public Weapon Build() => new(_name, _description, _damage);
}

public sealed class ArmourBuilder
{
    private string _name = "Безымянная броня";
    private string _description = "";
    private int _defense = 1;

    public ArmourBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public ArmourBuilder WithDescription(string description)
    {
        _description = description;
        return this;
    }

    public ArmourBuilder WithDefense(int defense)
    {
        _defense = defense;
        return this;
    }

    public Armour Build() => new(_name, _description, _defense);
}