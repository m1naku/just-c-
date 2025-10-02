namespace work.Classes;

using work.Structures;

public class Wolf
{
    // Поля класса
    private int _level = 1;
    
    private double _healthPoints = 50.0;
    
    private double _damagePoints = Random.Shared.Next(20, 30);

    // Полные свойства, у которых имеются только get-тер
    // Это свойства только для чтения (Read-only)
    public int Level => _level;
    
    public double HealthPoints => _healthPoints;
    
    public double DamagePoints => _damagePoints;
    
    // Массив только для чтения случайного размера (от 1 до 10)
    private readonly Meat[] _meatStach = new Meat[Random.Shared.Next(1,3)];

    // Метод генерации добычи с волка
    public Meat[] LootIt()
    {
        if (_healthPoints != 0)
            throw new MethodAccessException("The method can only be called for an object with zero health.!");
        for (var i = 0; i < _meatStach.Length; i++)
        {
            _meatStach[i] = new Meat((Random.Shared.NextDouble()*Random.Shared.Next(0,50)), "Raw wolf meat");
        }

        return _meatStach;
    }
    
    public bool LevelIncrease(int byHow)
    {
        if (_level <= 20)
        {
            _level += byHow; 
            HealthIncreaseByLevel();
        }
        else
            return false;

        return true;
    }
    
    private void HealthIncreaseByLevel()
    {
        _healthPoints = Math.Round(8.0 * (Math.Pow(_healthPoints, Math.E) + Math.Log2(_healthPoints)), 2);
    }
    
    public void GetDamage(double damage)
    {
        _healthPoints -= damage;
            if (_healthPoints <= 0)
                _healthPoints = 0;
    }
    
}