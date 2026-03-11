using System;

class Program
{
    static void Main()
    {
        int opcao = 0;

        while (opcao != 5)
        {
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1 - Somar");
            Console.WriteLine("2 - Subtrair");
            Console.WriteLine("3 - Multiplicar");
            Console.WriteLine("4 - Dividir");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine());

            if (opcao >= 1 && opcao <= 4)
            {
                Console.Write("Digite o primeiro número: ");
                double num1 = double.Parse(Console.ReadLine());

                Console.Write("Digite o segundo número: ");
                double num2 = double.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Resultado: " + (num1 + num2));
                        break;

                    case 2:
                        Console.WriteLine("Resultado: " + (num1 - num2));
                        break;

                    case 3:
                        Console.WriteLine("Resultado: " + (num1 * num2));
                        break;

                    case 4:
                        if (num2 == 0)
                            Console.WriteLine("Não dá para dividir por zero.");
                        else
                            Console.WriteLine("Resultado: " + (num1 / num2));
                        break;
                }
            }
            else if (opcao != 5)
            {
                Console.WriteLine("Opção inválida.");
            }

            Console.WriteLine();
        }

        Console.WriteLine("Programa finalizado.");
    }
}