using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP3_DR2.Exercicios
{
    class Circulo
    {
        public double Raio;

        public Circulo(double raio)
        {
            this.Raio = raio;
        }

        public double CalcularArea()
        {
            return Math.PI * (Raio * Raio);
        }
    }

    class Esfera
    {
        public double Raio;

        public Esfera(double raio)
        {
            this.Raio = raio;
        }

        public double CalcularVolume()
        {
            return (4.0 / 3.0) * Math.PI * (Raio * Raio * Raio);
        }
    }

    internal class Exercicio4
    {
        public static void Executar()
        {
            Console.WriteLine($@"
            ============================================================
                              4 - Áreas e Volumes em C#
            ============================================================
            
                DEFININDO CLASSES DE FORMAS GEOMÉTRICAS

                1. Classe Circulo
                   Atributo: Raio (double)

                2. Classe Esfera
                   Atributo: Raio (double)

                IMPORTÂNCIA DO ATRIBUTO RAIO:

                Para o Círculo:
                  O raio é fundamental porque define o tamanho do círculo.
                  A partir dele, podemos calcular a área (π * r²).

                Para a Esfera:
                  O raio é essencial porque determina o tamanho da esfera.
                  Com ele, calculamos o volume (4/3 * π * r³).

                Em ambos os casos, o raio é a medida principal que
                caracteriza completamente a figura geométrica.

            ============================================================
            ");

            Console.WriteLine("  TESTANDO AS CLASSES");
            Console.WriteLine();

            // TESTE 1: CÍRCULO
            Console.WriteLine("  TESTE 1: CÍRCULO");
            Console.WriteLine();

            Circulo circulo1 = new Circulo(3.0);

            Console.WriteLine($"  Círculo criado com raio = {circulo1.Raio}");
            Console.WriteLine();

            double areaCirculo = circulo1.CalcularArea();
            Console.WriteLine($"  Área do círculo: {areaCirculo:F2}");
            Console.WriteLine();

            // TESTE 2: ESFERA
            Console.WriteLine("  TESTE 2: ESFERA");
            Console.WriteLine();

            Esfera esfera1 = new Esfera(5.0);

            Console.WriteLine($"  Esfera criada com raio = {esfera1.Raio}");
            Console.WriteLine();

            double volumeEsfera = esfera1.CalcularVolume();
            Console.WriteLine($"  Volume da esfera: {volumeEsfera:F2}");
            Console.WriteLine();

            Console.WriteLine("============================================================");
            Console.WriteLine("  TESTES ADICIONAIS COM DIFERENTES VALORES");
            Console.WriteLine();

            Console.WriteLine("  TESTANDO VÁRIOS CÍRCULOS:");
            Console.WriteLine();

            Circulo circulo2 = new Circulo(1.0);
            Circulo circulo3 = new Circulo(7.5);
            Circulo circulo4 = new Circulo(10.0);

            Console.WriteLine($"  Círculo (raio = {circulo2.Raio}): Área = {circulo2.CalcularArea():F2}");
            Console.WriteLine($"  Círculo (raio = {circulo3.Raio}): Área = {circulo3.CalcularArea():F2}");
            Console.WriteLine($"  Círculo (raio = {circulo4.Raio}): Área = {circulo4.CalcularArea():F2}");
            Console.WriteLine();

            // Criando múltiplas esferas
            Console.WriteLine("  TESTANDO VÁRIAS ESFERAS:");
            Console.WriteLine();

            Esfera esfera2 = new Esfera(2.0);
            Esfera esfera3 = new Esfera(4.5);
            Esfera esfera4 = new Esfera(8.0);

            Console.WriteLine($"  Esfera (raio = {esfera2.Raio}): Volume = {esfera2.CalcularVolume():F2}");
            Console.WriteLine($"  Esfera (raio = {esfera3.Raio}): Volume = {esfera3.CalcularVolume():F2}");
            Console.WriteLine($"  Esfera (raio = {esfera4.Raio}): Volume = {esfera4.CalcularVolume():F2}");
            Console.WriteLine();

            Console.WriteLine("  TESTANDO AS CLASSES DE FIGURAS");
            Console.WriteLine();

            Circulo circComp = new Circulo(5.0);
            Esfera esfComp = new Esfera(5.0);

            Console.WriteLine("  Usando o mesmo raio = 5.0 para círculo e esfera:");
            Console.WriteLine();
            Console.WriteLine($"  Área do círculo:    {circComp.CalcularArea():F2}, a área é bidimensional.");
            Console.WriteLine($"  Volume da esfera:   {esfComp.CalcularVolume():F2}, o volume é tridimensional.");
            Console.WriteLine();
        }
    }
}



