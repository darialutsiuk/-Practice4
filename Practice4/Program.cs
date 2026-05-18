using Practice4;
Console.OutputEncoding = System.Text.Encoding.UTF8;

// ===== Завдання 1 — Хижак =====
Console.WriteLine("=== Завдання 1: Хижак ===\n");

var claws = new Claws("кератин", 45);
var teeth = new Teeth(32, "ікла");
var leopard = new Predator("Леопард", claws, teeth);

Console.WriteLine(leopard);
Console.WriteLine();

leopard.Growl();
leopard.Run();
leopard.Sleep();
leopard.FindFood();

// тест Equals
var claws2 = new Claws("кератин", 45);
var teeth2 = new Teeth(32, "ікла");
var leopard2 = new Predator("Леопард", claws2, teeth2);

Console.WriteLine($"\nleopard == leopard2: {leopard.Equals(leopard2)}");
Console.WriteLine($"claws == claws2: {claws.Equals(claws2)}");

// ===== Завдання 2 — Медіацентр =====
Console.WriteLine("\n=== Завдання 2: Медіацентр ===\n");

var materials = new List<LearningMaterial>
{
    new Article("A001", "Основи C#", 20, "Програмування"),
    new Article("A002", "ООП в деталях", 45, "Програмування"),
    new VideoLesson("V001", "Вступ до алгоритмів", 35, "basic"),
    new VideoLesson("V002", "Патерни проєктування", 60, "advanced"),
    new Article("A003", "Git для початківців", 15, "Інструменти"),
};

// вивід всіх матеріалів
foreach (var m in materials)
    Console.WriteLine(m.GetInfo());

// загальна кількість
Console.WriteLine($"\nВсього матеріалів: {LearningMaterial.GetTotalCount()}");

// сумарна тривалість
int total = 0;
foreach (var m in materials)
    total += m.Duration;
Console.WriteLine($"Сумарна тривалість: {total} хв");

// кількість довгих матеріалів
int longCount = 0;
foreach (var m in materials)
    if (m.IsLong()) longCount++;
Console.WriteLine($"Довгих матеріалів (>30 хв): {longCount}");

// тест Equals
Console.WriteLine($"\nA001 == A001: {materials[0].Equals(new Article("A001", "Основи C#", 20, "Програмування"))}");
Console.WriteLine($"A001 == A002: {materials[0].Equals(materials[1])}");
