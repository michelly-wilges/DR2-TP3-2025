using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TP3_DR2.Exercicios 
{ 
    class Livro
    {
        public string Titulo;
        public string Autor;
        public int PaginasLidas;

        public void LerPaginas(int quantidade)
        {
            PaginasLidas += quantidade;
            Console.WriteLine($"Você leu {quantidade} páginas. Total lido: {PaginasLidas}.");
        }

        public void ExibirInformacoes()
        {
            Console.WriteLine($"Título: {Titulo}, Autor: {Autor}, Páginas lidas: {PaginasLidas}.");
        }

    }
    internal class Exercicio1
    {
        public static void Executar()
        {
            Console.WriteLine($@"
            ============================================================
               1 - Conceitos de Classe, Objeto, Campos e Métodos (C#)
            ============================================================

                                CONCEITOS FUNDAMENTAIS

            Classe:  É uma estrutura que define um tipo de objeto e funciona como um molde para criá-los.
                     Define quais características (atributos) e comportamentos (métodos) os objetos terão.
                     Exemplo: A classe ""Livro"" define o que todo livro deve ter e fazer.
            
            Objeto:  É uma instância concreta de uma classe.
                     Se a classe é o molde, o objeto é o item criado a partir desse molde.
                     Cada objeto tem seus próprios valores para os atributos.
                     Exemplo: ""Dom Casmurro"" e ""O Pequeno Príncipe"" são objetos diferentes da classe Livro.
            
            Campos (Atributos): São as características ou propriedades que descrevem o objeto.
                     Representam o estado do objeto.
                     São variáveis declaradas dentro da classe.
                     Exemplo: título, autor, número de páginas de um livro.
            
            Métodos: São as ações ou comportamentos que o objeto pode realizar. 
                     Representam o comportamento do objeto.
                     São funções declaradas dentro da classe. 
                     Podem manipular e utilizar os atributos do objeto.
                     Exemplo: exibir informações, avançar páginas, calcular progresso.


            ============================================================
                       CRIANDO UM OBJETO A PARTIR DA CLASSE
            ============================================================ 

                    Livro meuLivro = new Livro();
                    meuLivro.Titulo = ""O Pequeno Príncipe"";
                    meuLivro.Autor = ""Antoine de Saint-Exupéry"";
                    meuLivro.PaginasLidas = 0;

                    meuLivro.ExibirInformacoes();
                    meuLivro.LerPaginas(20);


            ============================================================
                        RELACIONANDO CONCEITOS COM O EXEMPLO
            ============================================================
                  Classe     - class Livro
                  Objeto     - Livro meuLivro = new Livro();
                  Atributos  - Titulo, Autor, PaginasLidas
                  Métodos    - LerPaginas() e ExibirInformacoes()");

        }
    }
}
