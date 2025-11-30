using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP3_DR2.Exercicios
{

    class Matricula
    {
        public string nomeDoAluno;
        public string curso;
        public int numeroMatricula;
        public string situacao;
        public string dataInicial;

        public Matricula(string nomeDoAluno, string curso, int numeroMatricula, string dataInicial)
        {
            this.nomeDoAluno = nomeDoAluno;
            this.curso = curso;
            this.numeroMatricula = numeroMatricula;
            this.dataInicial = dataInicial;
            this.situacao = "Ativa";
        }

        public void Trancar()
        {
            situacao = "Trancada";
            Console.WriteLine($"  Matrícula {numeroMatricula} foi TRANCADA.");
        }

        // 2. Método para reativar matrícula
        public void Reativar()
        {
            situacao = "Ativa";
            Console.WriteLine($"  Matrícula {numeroMatricula} foi REATIVADA.");
        }

        // 3. Método para exibir informações
        public void ExibirInformacoes()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("     INFORMAÇÕES DA MATRÍCULA");
            Console.WriteLine("========================================");
            Console.WriteLine($"Número da Matrícula: {numeroMatricula}");
            Console.WriteLine($"Nome do Aluno: {nomeDoAluno}");
            Console.WriteLine($"Curso: {curso}");
            Console.WriteLine($"Situação: {situacao}");
            Console.WriteLine($"Data Inicial: {dataInicial}");
            Console.WriteLine("========================================");
            Console.WriteLine();
        }
    }

    internal class Exercicio3
    {
        public static void Executar()
        {
            Console.WriteLine($@"
            ============================================================
                             3 - Matrícula de Faculdade
            ============================================================

                            MODELAGEM DA CLASSE MATRICULA

                NomeDoAluno (string):
                Identifica quem é o estudante matriculado.

                Curso (string):
                Define em qual curso o aluno está matriculado.

                NumeroMatricula (int):
                Identificador único da matrícula (como um RA ou código).

                Situacao (string):
                Indica o status atual: Ativa, Trancada, Concluída, etc.
            
                DataInicial (string):
                Registra quando a matrícula foi iniciada.
            
            ============================================================
            ");
            Console.WriteLine($@"
                MÉTODOS DA CLASSE MATRICULA:

                1. Trancar():
                Altera a situação para 'Trancada'

                2. Reativar():
                Altera a situação para 'Ativa'

                3. ExibirInformacoes():
                Mostra todos os dados da matrícula

            ============================================================
                ");


            Console.WriteLine($@"
                TESTANDO A CLASSE MATRICULA: 
            ");

            // 1. Instanciando um objeto Matricula
            Console.WriteLine("  Criando uma nova matrícula...");
            Console.WriteLine();
            Matricula mat1 = new Matricula(
                "João Silva",
                "Engenharia de Software",
                202401,
                "01/02/2024"
            );

            // 2. Exibindo informações
            Console.WriteLine("  Matrícula criada! Situação atual: ");
            mat1.ExibirInformacoes();

            // 3. Testando método Trancar
            Console.WriteLine("  Trancando a matrícula...");
            Console.WriteLine();
            mat1.Trancar();
            Console.WriteLine();
            Console.WriteLine("  Situação após trancar: ");
            mat1.ExibirInformacoes();

            // 4. Testando método Reativar
            Console.WriteLine("  Reativando a matrícula...");
            Console.WriteLine();
            mat1.Reativar();
            Console.WriteLine();
            Console.WriteLine("  Situação após reativar:");
            mat1.ExibirInformacoes();

            Console.WriteLine("============================================================");
            Console.WriteLine("    TESTANDO COM MÚLTIPLAS MATRÍCULAS:");
            Console.WriteLine();

            Matricula mat2 = new Matricula("Maria Santos", "Medicina", 202402, "15/02/2024");
            Matricula mat3 = new Matricula("Pedro Costa", "Direito", 202403, "20/02/2024");

            Console.WriteLine("  Foram criadas 3 matrículas diferentes: ");
            Console.WriteLine();

            mat1.ExibirInformacoes();
            mat2.ExibirInformacoes();
            mat3.ExibirInformacoes();

            // Operações diferentes em cada matrícula
            Console.WriteLine("  Operações em cada matrícula:");
            Console.WriteLine();

            Console.WriteLine("  1. Mantendo matrícula 202401 (João) ATIVA");
            Console.WriteLine("  2. Trancando matrícula 202402 (Maria)");
            mat2.Trancar();
            Console.WriteLine("  3. Mantendo matrícula 202403 (Pedro) ATIVA");
            Console.WriteLine();

            Console.WriteLine("  Estado final de todas as matrículas:");
            mat1.ExibirInformacoes();
            mat2.ExibirInformacoes();
            mat3.ExibirInformacoes();

        }
    }
}
