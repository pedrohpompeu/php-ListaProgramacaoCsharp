using System;

public class Ativiade6
{
    public static void Main(string[] args)
    {
        int[] num = new int[5];

        for (int i = 0; i < num.Length; i++) {

            Console.WriteLine("Informe o "+(i+1)+"° Número :");
            num[i] = int.Parse(Console.ReadLine());

        }
        for (int i = num.Length -1; i >= 0; i--)
        {
            Console.Write(num[i]+", ");
        }
    }
}