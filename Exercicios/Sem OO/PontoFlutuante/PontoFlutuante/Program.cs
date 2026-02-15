//Fazer um programa que leia três valores com ponto flutuante de dupla precisão: A, B e C. Em seguida, calcule e 
//mostre:  
//a) a área do triângulo retângulo que tem A por base e C por altura.  
//b) a área do círculo de raio C. (pi = 3.14159)  
//c) a área do trapézio que tem A e B por bases e C por altura.  
//d) a área do quadrado que tem lado B.  
//e) a área do retângulo que tem lados A e B.

//Triângulo = (A × C) / 2
//Círculo    = 3.14159 × C²
//Trapézio   = ((A + B) × C) / 2
//Quadrado   = B²
//Retângulo  = A × B


using System.Globalization;

namespace PontoFlutuante {
    internal class Program {
        static void Main(string[] args) {

            double pi = 3.14159;

            Console.WriteLine("Valor A");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Valor B");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Valor C");
            double c = Convert.ToDouble(Console.ReadLine());

            double aTriangulo = (a * c) / 2;
            double aCirculo = pi * Math.Pow(c, 2);
            double aTrapezio = ((a + b) * c) / 2;
            double aQuadrado = Math.Pow(b, 2);
            double aRetangulo = a * b;

            Console.WriteLine("TRIANGULO " + aTriangulo.ToString("F3", CultureInfo.InvariantCulture));
            Console.WriteLine($"CIRCULO " + aCirculo.ToString("F3", CultureInfo.InvariantCulture));
            Console.WriteLine($"TRAPEZIO " + aTrapezio.ToString("F3", CultureInfo.InvariantCulture));
            Console.WriteLine($"QUADRADO " + aQuadrado.ToString("F3", CultureInfo.InvariantCulture));
            Console.WriteLine($"RETANGULO " + aRetangulo.ToString("F3", CultureInfo.InvariantCulture));
        }
    }
}
