//"Roses", "Dahlias", "Tulips", "Narcissus", "Gladiolus"

string flowers = Console.ReadLine();
double quantity = double.Parse(Console.ReadLine());
double budget = double.Parse(Console.ReadLine());
double price = 0;

if (flowers == "Roses")
{
    if (quantity > 80)
    {
        price = (quantity * 5) * 0.90;
    }
    else 
    {
        price = quantity * 5;
    }
}
if (flowers == "Dahlias")
{
    if (quantity > 90)
    {
        price = (quantity * 3.80) * 0.85;
    }
    else
    {
        price = quantity * 3.80;
    }
}
if (flowers == "Tulips")
{
    if (quantity > 80)
    {
        price = (quantity * 2.80) * 0.85;
    }
    else
    {
        price = quantity * 2.80;
    }
}
if (flowers == "Narcissus")
{
    if (quantity < 120)
    {
        price = (quantity * 3.00) * 1.15;
    }
    else
    {
        price = quantity * 3.00;
    }
}
if (flowers == "Gladiolus")
{
    if (quantity < 80)
    {
        price = (quantity * 2.50)* 1.20;
    }
    else
    {
        price = quantity * 2.50;
    }
}
if (budget >= price)
{
    Console.WriteLine($"Hey, you have a great garden with {quantity} {flowers} and {budget - price:f2} leva left.");
}
if (price > budget)
{
    Console.WriteLine($"Not enough money, you need {price - budget:f2} leva more.");
}