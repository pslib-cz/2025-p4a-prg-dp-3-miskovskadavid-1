using AbstractFactory.Factory;
using AbstractFactory.Interfaces;



var factories = new List<IWordFactory>
{
    new ForestFactory(),
    new MountainFactory(),
    new LakeFactory()
};

var rnd = new Random();

while (true)
{
    var factory = factories[rnd.Next(factories.Count)];
    var location = factory.CreateLocation();
    var enemy = factory.CreateEnemy();

    Console.WriteLine($"Vstup do lokace: {location.Name}");
    Console.WriteLine($"Setkání s nepřítelem: {enemy.Name}");
    Console.WriteLine();
    Console.WriteLine("Stiskněte Enter pro pokračování...");
    Console.ReadLine();
}