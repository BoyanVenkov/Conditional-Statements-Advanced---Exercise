using System.Runtime.InteropServices;

string film = Console.ReadLine();
double rows = double.Parse(Console.ReadLine());
double columns = double.Parse(Console.ReadLine());
double income = 0;

if (film == "Premiere")
{
    income = 12 * rows * columns;
    Console.WriteLine($"{income:f2} leva");
}
else if (film == "Normal")
{
    income = 7.50 * rows * columns;
    Console.WriteLine($"{income:f2} leva");
}
else if (film == "Discount")
{
    income = 5.00 * rows * columns;
    Console.WriteLine($"{income:f2} leva");
}