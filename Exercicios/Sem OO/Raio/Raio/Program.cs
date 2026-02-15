//Faça um programa para ler o valor do raio de um círculo, e depois mostrar o valor da área deste círculo com quatro 
//casas decimais conforme exemplos. 
//Fórmula da área: area = π.raio2
//Considere o valor de π = 3.14159

using System;

namespace MyApp {
    internal class Program {
        static void Main(string[] args) {
            float pi = 3.14159f;

            Console.Write("Digite o raio: ");
            double raio = Convert.ToDouble(Console.ReadLine()!);

            double a = pi * Math.Pow(raio, 2);
            Console.WriteLine($"A area do círculo é: {a:F4}");
        }
    }
}