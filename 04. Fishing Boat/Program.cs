double budget = double.Parse(Console.ReadLine());
string season = Console.ReadLine();
double squad = double.Parse(Console.ReadLine());

double rentFee = 0;

if (season == "Spring")
{
    if (squad <= 6)
    {
        rentFee = 3000 * 0.90;
    }
    else if (squad > 7 && squad <= 11)
    {
        rentFee = 3000 * 0.85;
    }
    else if (squad > 12)
    {
        rentFee = 3000 * 0.75;
    }
}
if (season == "Summer")
{
    if (squad <= 6)
    {
        rentFee = 4200 * 0.90;
    }
    else if (squad > 7 && squad <= 11)
    {
        rentFee = 4200 * 0.85;
    }
    else if (squad > 12)
    {
        rentFee = 4200 * 0.75;
    }
}
if (season == "Autumn")
{
    if (squad <= 6)
    {
        rentFee = 4200 * 0.90;
    }
    else if (squad > 7 && squad <= 11)
    {
        rentFee = 4200 * 0.85;
    }
    else if (squad > 12)
    {
        rentFee = 4200 * 0.75;
    }
}
if (season == "Winter")
{
    if (squad <= 6)
    {
        rentFee = 2600 * 0.90;
    }
    else if (squad > 7 && squad <= 11)
    {
        rentFee = 2600 * 0.85;
    }
    else if (squad > 12)
    {
        rentFee = 2600 * 0.75;
    }
}

if (squad % 2 == 0 && season != "Autumn")
{
    rentFee *= 0.95;
}
if (budget >= rentFee)
{
    Console.WriteLine($"Yes! You have {budget - rentFee:f2} leva left.");
}
if (rentFee > budget)
{
    Console.WriteLine($"Not enough money! You need {rentFee - budget:f2} leva.");
}