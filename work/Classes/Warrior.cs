namespace work.Classes;

using work.Structures;

public class Warrior(string name)
{
    // Поля класса
    private int _level = 1;
    
    private double _healthPoints = 250.0;
    
    private double _damagePoints = 30;

    // Авто-свойства класса
    public string Name { get; private set; } = name;

    // Полные свойства, у которых имеются только get-тер
    // Это свойства только для чтения (Read-only)
    public int Level => _level;
    
    public double HealthPoints => _healthPoints;
    
    public double DamagePoints => _damagePoints;
    
    public bool LevelIncrease(int byHow)
    {
        if (_level <= 20)
        {
            _level += byHow; 
            IncreaseByLevel();
        }
        else
            return false;

        return true;
    }
    
    private void IncreaseByLevel()
    {
        _healthPoints = Math.Round(15.0 * (Math.Pow(_healthPoints, Math.E) + Math.Log2(_healthPoints)), 2);
        _damagePoints += 8;
    }
    
    public void GetDamage(double damage)
    {
        _healthPoints -= damage;
        if (_healthPoints <= 0)
            _healthPoints = 0;
    }
    
    public void GetLoot(Meat loot)
    {
        _healthPoints += loot.FoodValue/10;
    }
    
}
    