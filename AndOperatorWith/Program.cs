//0 (or below) - Freezing
//From 0 to 5 - cold
//from 5 to 10 - chilly
// from 10 to 15 - cool
// from 15 to 28 - warm
// above 28 - boiling hot


Console.WriteLine("Enter the current temp");
int currentTemp = Int32.Parse(Console.ReadLine());

if(currentTemp <= 0)
{
	Console.WriteLine("Freezing");
}
else if (currentTemp > 0 && currentTemp < 5)
{
	Console.WriteLine(" Cool");
}
else if (currentTemp >= 15 && currentTemp < 28)
{
	Console.WriteLine("Warm");
}
else
{
	Console.WriteLine("Boiling hot");
}