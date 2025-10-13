namespace work.Classes;

using work.Structures;

public class Wolf : BaseCharacter
{
    // Массив только для чтения случайного размера (от 1 до 3)
    private readonly Meat[] _meatStach = new Meat[Random.Shared.Next(1, 3)];

    public Wolf() : base(50.0, Random.Shared.Next(20, 30))
    {
    }

    // Метод генерации добычи с волка
    public Meat[] LootIt()
    {
        if (HealthPoints != 0)
            throw new MethodAccessException("The method can only be called for an object with zero health!");
        
        for (var i = 0; i < _meatStach.Length; i++)
        {
            _meatStach[i] = new Meat((Random.Shared.NextDouble() * Random.Shared.Next(0, 50)), "Raw wolf meat");
        }

        return _meatStach;
    }

    protected override void IncreaseByLevel()
    {
        SetHealth(Math.Round(8.0 * (Math.Pow(HealthPoints, Math.E) + Math.Log2(HealthPoints)), 2));
    }
}