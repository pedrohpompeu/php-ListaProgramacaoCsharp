using System;

public class Atividade8
{
    public static void Main(string[] args)
    {

        int[] vetA = new int[5];
        int[] vetB = new int[5];
        int[] vetC = new int[10];

        int indiceC = 0;

        for (int i = 0; i < vetA.Length; i++)
        {

            Console.WriteLine("Informe o " + (i + 1) + "° Número para o VetorA:");
            vetA[i] = int.Parse(Console.ReadLine());

        }

        for (int i = 0; i < vetB.Length; i++)
        {

            Console.WriteLine("Informe o " + (i + 1) + "° Número para o VetorB:");
            vetB[i] = int.Parse(Console.ReadLine());

        }

        for (int i = 0; i < 5; i++)
        {
            vetC[indiceC] = vetA[i];
            vetC[indiceC + 1] = vetB[i];
            indiceC += 2;
        }

        Console.WriteLine("VetorC preenchido:");

        for (int i = 0; i < vetC.Length; i++)
        {
            Console.Write(vetC[i] + ", ");
        }

    }
}