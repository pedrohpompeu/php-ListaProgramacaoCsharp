using System;

public class Atividade2
{
    public static void Main(string[] args)
    {
        int num, cal;

        Console.WriteLine("Informe um Número inteiro: ");
        num = int.Parse(Console.ReadLine());

        cal = (num % 2);

        if (cal == 0)
        {
            Console.WriteLine("O Número " + num + " é par");
        }
        else
        {
            Console.WriteLine("O Número " + num + " é impar");
        }
    }
}