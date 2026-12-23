//Yeganeh Sohrabi
//Marbot be tamrin 4 C# ast. Mihkahim yek adad 4 raghami az karbar daryaft konim
//va makos adad ra namayesh dahim.
Console.Clear();
Console.Write("Adad 4 raghami mored nazar: ");
var number = Convert.ToInt32(Console.ReadLine());
var num1 = number % 10;
var num2 = (number/10) % 10;
var num3 = (number/100) % 10;
var num4 = (number/1000) % 10;
var makos = (num1 * 1000)+(num2 * 100)+(num3 * 10)+num4;
Console.WriteLine($"Makos Adad: {makos}");