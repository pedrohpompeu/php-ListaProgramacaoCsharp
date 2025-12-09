using System;
using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class Atividade4
{
    public static void Main(string[] args)
    {
        int num;

        Console.WriteLine("---Calculo Fatorial---");

        Console.WriteLine("Informe um número a ser fatorado: ");
        num = int.Parse(Console.ReadLine());

        int fatorial = num, count = 1;
        if (num == 0)
        {
            Console.WriteLine("0! é igual a 1");
        }
        else
        {
            while (count < num)
            {
                fatorial *= (num - count);
                Console.WriteLine(num + "! = " + (fatorial / (num - count)) + "*" + (num - count) + "=" + fatorial);
                count++;
            }

            Console.WriteLine("O fatorial de " + num + "! é " + fatorial);
        }
    }
}