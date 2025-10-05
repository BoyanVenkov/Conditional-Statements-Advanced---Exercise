double num1 = double.Parse(Console.ReadLine());
double num2 = double.Parse(Console.ReadLine());
string input = Console.ReadLine();

double result = 0;

if (input == "+")
{
    result = num1 + num2;
    if (result % 2 == 0)
    {
        Console.WriteLine($"{num1} {input} {num2} = {result} - even");
    }
    else
    {
        Console.WriteLine($"{num1} {input} {num2} = {result} - odd");
    }
}
if (input == "-")
{
    result = num1 - num2;
    if (result % 2 == 0)
    {
        Console.WriteLine($"{num1} {input} {num2} = {result} - even");
    }
    else 
    {
        Console.WriteLine($"{num1} {input} {num2} = {result} - odd");
    }
}
if (input == "*")
{
    result = num1 * num2;
    if (result % 2 == 0)
    {
        Console.WriteLine($"{num1} {input} {num2} = {result} - even");
    }
    else 
    {
        Console.WriteLine($"{num1} {input} {num2} = {result} - odd");
    }
}
if (input == "/")
{
    if (num2 == 0)
    {
        Console.WriteLine($"Cannot divide {num1} by zero");
    }
    else
    {
        result = num1 / num2;
        Console.WriteLine($"{num1} / {num2} = {result:f2}");
    }
}
if (input == "%")
{
    result = num1 % num2;
    if (result % 2 == 0 || num2 == 0)
    {
        Console.WriteLine($"Cannot divide {num1} by zero");
    }
    else
    {
        Console.WriteLine($"{num1} % {num2} = {result}");
    }
}