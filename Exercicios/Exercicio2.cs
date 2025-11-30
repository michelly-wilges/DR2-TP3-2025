using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP3_DR2.Exercicios
{
    class Ingresso
    {
        private string nomeDoShow;
        private double preco;
        private int quantidadeDisponivel;

        public Ingresso(string nomeDoShow, double preco, int quantidadeDisponivel)
        {
            this.nomeDoShow = nomeDoShow;
            this.preco = preco;
            this.quantidadeDisponivel = quantidadeDisponivel;
        }

        public void AlterarNomeDoShow(string novoNome)
        {
            nomeDoShow = novoNome;
            Console.WriteLine($"  Nome do show alterado para: {nomeDoShow}");
        }

        public void AlterarPreco(double novoPreco)
        {
            preco = novoPreco;
            Console.WriteLine($"  Preço alterado para: R$ {preco:F2}");
        }

        public void AlterarQuantidade(int novaQuantidade)
        {
            quantidadeDisponivel = novaQuantidade;
            Console.WriteLine($"  Quantidade alterada para: {quantidadeDisponivel}");
        }

        public void ExibirInformacoes()
        {
            Console.WriteLine($@"
                Informações do Ingresso:

                Nome do Show: {nomeDoShow}
                Preço: R$ {preco:F2}
                Quantidade Disponível: {quantidadeDisponivel}");
        }



        public string GetNomeDoShow()
        {
            return nomeDoShow;
        }

        public double GetPreco()
        {
            return preco;
        }

        public int GetQuantidadeDisponivel()
        {
            return quantidadeDisponivel;
        }

        public void SetNomeDoShow(string novoNome)
        {
            nomeDoShow = novoNome;
        }

        public void SetPreco(double novoPreco)
        {
            preco = novoPreco;
        }

        public void SetQuantidadeDisponivel(int novaQtd)
        {
            quantidadeDisponivel = novaQtd;
        }
    }

    internal class Exercicio2
    {

        public static void Executar()
        {
            Console.WriteLine($@"
            ============================================================
                                 2 - Venda de Show
            ============================================================
            
            nomeDoShow: É importante para identificar qual show o ingresso se refere.
                      Sem ele, não saberíamos para qual evento o ingresso é válido.
      
            preco:    Define o valor que será cobrado pelo ingresso.
                      É essencial para o controle financeiro e para informar ao cliente
                      quanto ele pagará pelo ingresso.
      
            quantidadeDisponivel: Controla quantos ingressos ainda podem ser vendidos.
                      Evita vender mais ingressos do que a capacidade do evento e 
                      permite saber se o show está esgotado ou não.
            ");

            //Testando a Classe "Ingresso"
            Console.WriteLine("  TESTANDO A CLASSE INGRESSO: \n");
            // Criando um ingresso com construtor
            Ingresso ingresso1 = new Ingresso("Show do Coldplay", 350.0, 10000);

            Console.WriteLine("  Ingresso criado! Informações iniciais: ");
            ingresso1.ExibirInformacoes();

            // Testando os métodos de alteração
            Console.WriteLine("\n  Alterando preço e quantidade...\n");
            ingresso1.AlterarPreco(400.0);
            ingresso1.AlterarQuantidade(8500);

            Console.WriteLine("\n  Informações atualizadas: ");
            ingresso1.ExibirInformacoes();

            Console.WriteLine($@"
                ============================================================
                                     Getters & Setters
                ============================================================
            
                Permitem controlar como os dados são acessados e modificados
                Facilitam adicionar validações no futuro
                Tornam o código mais organizado e profissional
                ");

            Console.WriteLine("  TESTANDO GETTERS E SETTERS:\n");

            // Usando Setter
            Console.WriteLine("  Usando SetPreco para alterar o preço...");
            ingresso1.SetPreco(450.0);

            // Usando Getter
            Console.WriteLine($"  Lendo preço com GetPreco: R$ {ingresso1.GetPreco():F2}\n");

            // Usando Setter
            Console.WriteLine("  Usando SetQuantidadeDisponivel...");
            ingresso1.SetQuantidadeDisponivel(7000);

            // Usando Getter
            Console.WriteLine($"  Lendo quantidade com GetQuantidadeDisponivel: {ingresso1.GetQuantidadeDisponivel()} ingressos\n");

            Console.WriteLine("  Informações finais:");
            ingresso1.ExibirInformacoes();

            Console.WriteLine($@"
                ============================================================
                                  Utilidade de Construtores
                ============================================================
            
                Garante que todo ingresso seja criado com as informações obrigatórias
                Evita criar ingressos vazios ou incompletos
                É mais prático, já cria o objeto completo em uma única linha em vez
                de criar o objeto e depois chamar vários Set

                Exemplo:

                SEM construtor
                Ingresso ing = new Ingresso();
                ing.SetNomeDoShow(""Rock in Rio"");
                ing.SetPreco(250.0);
                ing.SetQuantidadeDisponivel(5000);

                COM construtor:
                Ingresso ing = new Ingresso(""Rock in Rio"", 250.0, 5000);
                ");

            Console.WriteLine("  TESTANDO O CONSTRUTOR:\n");

            // Criando vários ingressos com o construtor
            Ingresso show1 = new Ingresso("Rock in Rio 2025", 280.0, 15000);
            Ingresso show2 = new Ingresso("Iron Maiden", 320.0, 8000);
            Ingresso show3 = new Ingresso("Anitta", 180.0, 20000);

            Console.WriteLine("  3 ingressos criados com o construtor:");
            show1.ExibirInformacoes();
            show2.ExibirInformacoes();
            show3.ExibirInformacoes();
        }
    }
}
