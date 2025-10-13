namespace work.Classes;

public abstract class BaseCharacter
{
    // Поля класса
    private int _level = 1;
    private double _healthPoints;
    private double _damagePoints;

    // Конструктор для инициализации базовых значений
    protected BaseCharacter(double initialHealth, double initialDamage)
    {
        _healthPoints = initialHealth;
        _damagePoints = initialDamage;
    }

    // Свойства только для чтения
    public int Level => _level;
    public double HealthPoints => _healthPoints;
    public double DamagePoints => _damagePoints;

    // Абстрактный метод для увеличения характеристик при уровне
    protected abstract void IncreaseByLevel();

    // Общие методы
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
    
    public void GetDamage(double damage)
    {
        _healthPoints -= damage;
        if (_healthPoints <= 0)
            _healthPoints = 0;
    }
    
    protected void SetHealth(double health)
    {
        _healthPoints = health;
    }
    
    protected void SetDamage(double damage)
    {
        _damagePoints = damage;
    }
}