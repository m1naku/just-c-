using work.Classes;
using work.Structures;

int wolfCount = Random.Shared.Next(1, 10);

var wolves = new List<Wolf>();

for (int i = 0; i < wolfCount; i++)
{
    wolves.Add(new Wolf());
}


var warrior = new Warrior("George");

Console.WriteLine($"{warrior.Name} vs {wolfCount} wolves");

for (int i = 0; i < wolfCount; i++)
{
    var wolf = wolves[i];

    Console.WriteLine($"Battle №{i + 1}");

    var fight = new Battle(warrior, wolf);
    
    fight.MainBattle();

    if (warrior.HealthPoints <= 0)
    {
        Console.WriteLine($"{warrior.Name} is dead. The wolves won! There are still wolves left: {wolfCount - i}");
        break;
    }

    if (i == wolfCount - 1)
    {
        Console.WriteLine($"The battle is over. {warrior.Name} won!");
        break;
    }

    Console.WriteLine("Move on to the next opponent");
}

