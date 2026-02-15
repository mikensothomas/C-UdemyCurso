using System;
using System.Globalization;

namespace Exercicio2 {
    class Exercicio2 {
        static void Main(string[] args) {

            Console.WriteLine("Entre com seu nome completo? ");
            string? name = Console.ReadLine();

            Console.WriteLine("Quantos quartos tem na sua casa? ");
            int quarto = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Entre com o preço de um produto");
            double preco = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

            Console.WriteLine("Entre com seu nome, idade e altura (separados por espaço):");
            string[] vet = Console.ReadLine()!.Split(' ');
            string nome = vet[0];
            int idade = int.Parse(vet[1]);
            double altura = double.Parse(vet[2], CultureInfo.InvariantCulture);

            Console.WriteLine(name);
            Console.WriteLine(quarto);
            Console.WriteLine(preco.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine(nome);
            Console.WriteLine(idade);
            Console.WriteLine(altura.ToString("F2", CultureInfo.InvariantCulture));
        }


    }
}