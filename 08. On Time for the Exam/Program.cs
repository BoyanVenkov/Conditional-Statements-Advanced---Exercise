

int examHour = int.Parse(Console.ReadLine());
int examMinute = int.Parse(Console.ReadLine());
int arrHour = int.Parse(Console.ReadLine());
int arrMinute = int.Parse(Console.ReadLine());

int examTimeMinutes = examHour * 60 + examMinute; // izpit v minuti
int arriveTimeMinutes = arrHour * 60 + arrMinute; // pristigane v minuti

int timeDiff = examTimeMinutes - arriveTimeMinutes; // razlika vuv vremeto
int hours = timeDiff / 60;
int minutes = timeDiff % 60;

if (timeDiff == 0)
{
    Console.WriteLine("On time");
   
}

else if (timeDiff >= 1 && timeDiff <= 30)
{
    Console.WriteLine("On time");
    Console.WriteLine($"{minutes} minutes before the start");
}
else if (timeDiff > 30 && hours < 1)
{
    Console.WriteLine("Early");
    Console.WriteLine($"{minutes} minutes before the start");
}
else if (timeDiff >= 60)
{
    Console.WriteLine("Early");
    Console.WriteLine($"{Math.Abs(hours)}:{Math.Abs(minutes):d2} hours before the start");
}
if (arriveTimeMinutes > examTimeMinutes)
{
    if (arriveTimeMinutes - examTimeMinutes <= 30)
    {
        Console.WriteLine("Late");
        Console.WriteLine($"{Math.Abs(minutes):d2} minutes after the start");
    }
    else if (arriveTimeMinutes - examTimeMinutes > 30 && arriveTimeMinutes - examTimeMinutes < 60)
    {
        Console.WriteLine("Late");
        Console.WriteLine($"{Math.Abs(minutes):d2} minutes after the start");
    }
    else if (arriveTimeMinutes - examTimeMinutes > 60)
    {
        Console.WriteLine("Late");
        Console.WriteLine($"{Math.Abs(hours)}:{Math.Abs(minutes):d2} hours after the start");
    }
}
