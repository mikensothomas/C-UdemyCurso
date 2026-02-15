//Fazer um programa para ler o código de uma peça 1, o número de peças 1, o valor unitário de cada peça 1, o 
//código de uma peça 2, o número de peças 2 e o valor unitário de cada peça 2. Calcule e mostre o valor a ser pago.

using System;

namespace MyApp {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Código da peça 1");
            int codigopeca1 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Número da peça 1");
            int numeroPeca1 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Valor da peça 1");
            double valorPeca1 = Convert.ToDouble(Console.ReadLine()!);

            Console.WriteLine("Código da peça 2");
            int codigopeca2 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Número da peça 2");
            int numeroPeca2 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Valor da peça 2");
            double valorPeca2 = Convert.ToDouble(Console.ReadLine()!);

            double valorPagoPeca1 = valorPeca1 * numeroPeca1;
            double valorPagoPeca2 = numeroPeca2 * valorPeca2;

            double valorASerPago = valorPagoPeca1 + valorPagoPeca2;

            Console.WriteLine($"O valor a ser pago é: {valorASerPago:F2}");
        }
    }
}