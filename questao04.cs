using System;

class Program
{
    static void Main()
    {
        string[] nomes = new string[5];
        double[] notas = new double[5];

        int total = 0;
        int opcao = 0;

        while (opcao != 4)
        {
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("3 - Média das notas");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:

                    if (total < 5)
                    {
                        Console.Write("Nome do aluno: ");
                        nomes[total] = Console.ReadLine();

                        Console.Write("Nota do aluno: ");
                        notas[total] = double.Parse(Console.ReadLine());

                        total++;
                    }
                    else
                    {
                        Console.WriteLine("Já foram cadastrados 5 alunos.");
                    }

                    break;

                case 2:

                    Console.WriteLine("\nLista de alunos:");

                    for (int i = 0; i < total; i++)
                    {
                        Console.WriteLine(nomes[i] + " - Nota: " + notas[i]);
                    }

                    break;

                case 3:

                    double soma = 0;

                    for (int i = 0; i < total; i++)
                    {
                        soma += notas[i];
                    }

                    if (total > 0)
                        Console.WriteLine("Média: " + (soma / total));
                    else
                        Console.WriteLine("Nenhum aluno cadastrado.");

                    break;

                case 4:
                    Console.WriteLine("Saindo...");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            Console.WriteLine();
        }
    }
}