using System;

public class Atividade5
{
    public static void Main(string[] args)
    {

        int num, a = -1, b = 1;

        Console.WriteLine("---Sequência de Fibonacci---");

        Console.WriteLine("Informe um número inteiro: ");
        num = int.Parse(Console.ReadLine());

        for (int i = 0; i < num; i++) {

            int proximo = a + b;
            Console.Write(proximo + ", ");
            a = b;
            b = proximo;
        }
    }
}