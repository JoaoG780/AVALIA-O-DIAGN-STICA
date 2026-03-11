using System;

class Program
{
    static void Main()
    {
        int inicio, fim;

        Console.Write("Digite o número inicial: ");
        inicio = int.Parse(Console.ReadLine());

        Console.Write("Digite o número final: ");
        fim = int.Parse(Console.ReadLine());

        while (inicio >= fim)
        {
            Console.WriteLine("O primeiro número precisa ser menor que o segundo.");

            Console.Write("Digite o número inicial novamente: ");
            inicio = int.Parse(Console.ReadLine());

            Console.Write("Digite o número final novamente: ");
            fim = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nNúmeros no intervalo:");

        for (int i = inicio; i <= fim; i++)
        {
            Console.WriteLine(i);
        }
    }
}