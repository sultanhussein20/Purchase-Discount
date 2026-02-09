
Console.WriteLine("Enter your name:");
String name = Console.ReadLine();
int hour = DateTime.Now.Hour;
if (hour >=4 && hour <=11)
{
    Console.Write("Good morning");
}
else if(hour >11 && hour <=18)
{
    Console.Write("Good evening");
}
else if (hour>18 && hour < 24)
{
    Console.Write("Good night");
}
else
{
    Console.Write("The system is closed at this time.");
}

Console.WriteLine($" dir {name} Welcome to our store! Enter your invoice amount to receive your discount: \u263A");

double Price = Convert.ToDouble( Console.ReadLine());

if (Price >= 500)
{
    Console.WriteLine($"Your invoice after discount: {Price=Price- (Price *0.20)}");
}

else if(Price >=300 && Price<500)
{
    Console.WriteLine($"Your invoice after discount: {Price = Price - (Price * 0.10)}");
}

else if (Price < 300)
{
    Console.WriteLine($"Unfortunately, you did not receive a discount The value of your bill is: {Price}");
}

else if (Price < 0)
{
    Console.WriteLine("Incorrect value");
}