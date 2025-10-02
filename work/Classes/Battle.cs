namespace work.Classes;

using work.Structures;

public class Battle
{
    private readonly Warrior _warrior;
    
    private readonly Wolf _wolf;

    public Battle(Warrior warrior, Wolf wolf)
    {
        _warrior = warrior;
        _wolf = wolf;
    }

    public Warrior Warrior => _warrior;
    
    public Wolf Wolf => _wolf;

    public void MainBattle()
    {
        Console.WriteLine("Starting Battle");
        while (_warrior.HealthPoints > 0 && _wolf.HealthPoints > 0)
        {
            Attack(_warrior, _wolf);
        }

        AnnounceWinner();
    }

    private void Attack(Warrior warrior, Wolf wolf)
    {
        Console.WriteLine($"{warrior.Name} attacks the wolf ({wolf.HealthPoints} hp) with {warrior.DamagePoints} dmg");
        wolf.GetDamage(warrior.DamagePoints);
        Console.WriteLine($"Wolf's hp after attack: {wolf.HealthPoints}");

        Console.WriteLine(
            $"Wolf attacks the {warrior.Name} ({warrior.HealthPoints:F1} hp) with {wolf.DamagePoints} dmg");
        warrior.GetDamage(wolf.DamagePoints);
        Console.WriteLine($"Warrior's hp after attack: {warrior.HealthPoints:F1}");

        if (wolf.HealthPoints <= 0)
            CollectLoot();
    }

    private void CollectLoot()
    {
        Meat[] loot = _wolf.LootIt();
        Console.WriteLine($"Received {loot.Length} pieces of meat.");
        foreach (var meat in loot)
        {
            _warrior.GetLoot(meat);
            Console.WriteLine(
                $"Received {meat.FoodValue:F1} hp of meat. Now {_warrior.Name} has {_warrior.HealthPoints:F1} hp");
        }
    }

    private void AnnounceWinner()
    {
        if (_warrior.HealthPoints <= 0)
            Console.WriteLine($"The wolves are the winners of this battle!");
        else if (_wolf.HealthPoints <= 0)
            Console.WriteLine($"Warrior is the winner of this battle! Hp: {_warrior.HealthPoints:F1}");
        else
            Console.WriteLine("Draw!");
    }
}