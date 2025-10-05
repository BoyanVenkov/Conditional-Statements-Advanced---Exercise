double budget = double.Parse(Console.ReadLine());
string season = Console.ReadLine();
double expences = 0;


if (season == "summer" && budget <= 100)
{
    expences = budget - budget * 0.30;
    Console.WriteLine($"Somewhere in Bulgaria");
    Console.WriteLine($"Camp - {budget - expences:f2}");
}
if (season == "winter" && budget <= 100)
{
    expences = budget - budget * 0.70;
    Console.WriteLine($"Somewhere in Bulgaria");
    Console.WriteLine($"Hotel - {budget - expences:f2}");
}
if (season == "summer" && budget <= 1000 && budget > 100)
{
    expences = budget - budget * 0.40;
    Console.WriteLine($"Somewhere in Balkans");
    Console.WriteLine($"Camp - {budget - expences:f2}");
}
if (season == "winter" && budget <= 1000 && budget > 100)
{
    expences = budget - budget * 0.80;
    Console.WriteLine($"Somewhere in Balkans");
    Console.WriteLine($"Hotel - {budget - expences:f2}");
}
if (season == "winter" && budget > 1000)
{
    expences = budget - budget * 0.90;
    Console.WriteLine($"Somewhere in Europe");
    Console.WriteLine($"Hotel - {budget - expences:f2}");
}
if (season == "summer" && budget > 1000)
{
    expences = budget - budget * 0.90;
    Console.WriteLine($"Somewhere in Europe");
    Console.WriteLine($"Hotel - {budget - expences:f2}");
}