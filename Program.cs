namespace TP3_DR2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao;

            do
            {
                Console.Clear();
                Console.WriteLine($@"
                ============================================================
                        TP3 - Fundamentos de Desenvolvimento com C#        
                ============================================================

                    1  - Conceitos de Classe, Objeto, Campos e Métodos (C#)
                    2  - Venda de Show
                    3  - Matrícula de Faculdade
                    4  - Áreas e Volumes em C#

                 Digite o número do exercício para executar ou 0 para sair: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    opcao = -1; // Opção inválida
                }

                Console.Clear();

                switch (opcao)
                {
                    case 1:
                        Exercicios.Exercicio1.Executar();
                        break;
                    case 2:
                        Exercicios.Exercicio2.Executar();
                        break;
                    case 3:
                        Exercicios.Exercicio3.Executar();
                        break;
                    case 4:
                        Exercicios.Exercicio4.Executar();
                        break;
                    case 0:
                        Console.WriteLine("Saindo do programa...");
                        break;
                    default:
                        Console.WriteLine("Opção inválida, digite novamente.");
                        break;
                }
                if (opcao != 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Pressione qualquer tecla para retornar ao menu.");
                    Console.ReadKey();
                }
            } while (opcao != 0);
        }
    }
}
