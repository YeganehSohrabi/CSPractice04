//Yeganeh Sohrabi
//Marbot be tamrin 4 C# ast. Mihkahim yek adad 4 raghami az karbar daryaft konim
//va makos adad ra namayesh dahim.
Console.Clear();
try
{
    Console.Write("Adad 4 raghami mored nazar: ");
    var number = Convert.ToInt32(Console.ReadLine());
    var num1 = number % 10;
    var num2 = number % 100 / 10;
    var num3 = number % 1000 / 100;
    var num4 = number / 1000;
    Console.Write($"Makos Adad: {num1}");
    Console.Write(num2);
    Console.Write(num3);
    Console.WriteLine(num4);
}
//Khat 11 ta 14 ro mitonim benevisim: 
//console.writeline($"Makos Adad: {num1}{num2}{num3}{num4}");
catch (FormatException)
{
    Console.WriteLine("Adad vared kon😤");
}
catch (OverflowException)
{
    Console.WriteLine("Ohhh che khabareh! Adad kochik tar vared kon😉");
}
catch
{
    Console.WriteLine("Man nemidonam chi kar kardi vali ghati kardam🤯");
}
finally
{
    Console.WriteLine("khasteh nabashi😉");
}