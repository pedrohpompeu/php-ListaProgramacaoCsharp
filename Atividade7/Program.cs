using System;

public class Atividade7
{
    public static void Main(string[] args)
    {

        int[] num = new int[10];
        int soma = 0;

        Console.WriteLine("---Média Aritmética---");

        for (int i = 0; i < num.Length; i++)
        {

            Console.WriteLine("Informe o " + (i + 1) + "° Número :");
            num[i] = int.Parse(Console.ReadLine());

            soma += num[i];
          
        }

        double media = (soma) / num.Length;
        string maioresValores = "Os maisores valores são:";
        foreach (var n in num)
        {
            if(n > media) maioresValores += $"{n}, ";
        }


        Console.WriteLine("A Media é:"+media+$"\n{maioresValores}");

    }
}