
double num1 = int.Parse(Console.ReadLine());
double num2 = int.Parse(Console.ReadLine());
char action = char.Parse(Console.ReadLine());

if (action == '/' && num2 == 0)
{
    Console.WriteLine($"Cannot divide {num1} by zero");
    return;
}
if (action == '%' && num2 == 0)
{
    Console.WriteLine($"Cannot divide {num1} by zero");
    return;
}

double delenie = num1 / num2;
double modulnoDelenie = num1 % num2;
double sabirane = num1 + num2;
double izvajdane = num1 - num2;
double umnojenie = num1 * num2;
double evenOddSabirane = sabirane % 2;
double evenOddIzvajdane = izvajdane % 2;
double evenOddUmnojenie = umnojenie % 2;

if (action == '+')
{
    if (evenOddSabirane == 0)
    {
        Console.WriteLine($"{num1} + {num2} = {sabirane} - even");
    }
    else if (evenOddSabirane != 0)
    {
        Console.WriteLine($"{num1} + {num2} = {sabirane} - odd");
    }
}
if (action == '-')
{
    if (evenOddIzvajdane == 0)
    {
        Console.WriteLine($"{num1} - {num2} = {izvajdane} - even");
    }
    else if (evenOddIzvajdane != 0)
    {
        Console.WriteLine($"{num1} - {num2} = {izvajdane} - odd");
    }
}
if (action == '*')
{
    if (evenOddUmnojenie == 0)
    {
        Console.WriteLine($"{num1} * {num2} = {umnojenie} - even");
    }
    else if (evenOddUmnojenie != 0)
    {
        Console.WriteLine($"{num1} * {num2} = {umnojenie} - odd");
    }
}
if (action == '/')
{
    if (num2 == 0)
    {
        Console.WriteLine($"Cannot divide {num1} by zero");
    }
    Console.WriteLine($"{num1} / {num2} = {delenie:f2} ");
}
if (action == '%')
{
    Console.WriteLine($"{num1} % {num2} = {modulnoDelenie}");
}