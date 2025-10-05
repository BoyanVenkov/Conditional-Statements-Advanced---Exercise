string month = Console.ReadLine();
double daysBooked = double.Parse(Console.ReadLine());
double pricePerNightApartment = 0;
double pricePerNightStudio = 0;


if (month == "May" || month == "October")
{
    if (daysBooked > 7 && daysBooked <= 14)
    {
        pricePerNightStudio = (daysBooked * 50) * 0.95;
        pricePerNightApartment = daysBooked * 65;
    }
    else if (daysBooked > 14)
    {
        pricePerNightStudio = (daysBooked * 50) * 0.70;
        pricePerNightApartment = (daysBooked * 65) * 0.90;
    }
    else
    {
        pricePerNightApartment = daysBooked * 65;
        pricePerNightStudio = daysBooked * 50;
    }
}
if (month == "June" || month == "September")
{
    if (daysBooked > 14)
    {
        pricePerNightStudio = (daysBooked * 75.20) * 0.80;
        pricePerNightApartment = (daysBooked * 68.70) * 0.90;
    }
    else
    {
        pricePerNightStudio = daysBooked * 75.20;
        pricePerNightApartment = daysBooked * 68.70;
    }
}
if (month == "July" || month == "August")
{
    if (daysBooked > 14)
    {
        pricePerNightApartment = (daysBooked * 77) * 0.90;
        pricePerNightStudio = daysBooked * 76;
    }
    else
    {
        pricePerNightApartment = daysBooked * 77;
    }
}
Console.WriteLine($"Apartment: { pricePerNightApartment:f2} lv.");
Console.WriteLine($"Studio: { pricePerNightStudio:f2} lv.");
