namespace work.Structures;

public struct Meat(double foodValue, string name)
{
    public double FoodValue { get; private set; } = foodValue;

    public string Name { get; private set; } = name;
}