namespace work.Classes;

using work.Structures;

public class Warrior : BaseCharacter
{
    // Авто-свойства класса
    public string Name { get; private set; }

    public Warrior(string name) : base(250.0, 30)
    {
        Name = name;
    }

    protected override void IncreaseByLevel()
    {
        SetHealth(Math.Round(15.0 * (Math.Pow(HealthPoints, Math.E) + Math.Log2(HealthPoints)), 2));
        SetDamage(DamagePoints + 8);
    }
    
    public void GetLoot(Meat loot)
    {
        SetHealth(HealthPoints + loot.FoodValue / 10);
    }
}
    