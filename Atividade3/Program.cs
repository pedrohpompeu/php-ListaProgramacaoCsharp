using System;

public class Atividade3
{
    public static void Main(string[] args)
    {
        double temp, cal;

        Console.WriteLine("---Conversão de Temperatura---");
        
        Console.WriteLine("Informe uma Temperatura em °C: ");
        temp = double.Parse(Console.ReadLine());

        cal = (temp * 1.8 + 32);

        Console.WriteLine("Essa temperatura em °F é " + cal + "°F");
    }
}