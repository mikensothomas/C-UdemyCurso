using System;
using System.Globalization;

namespace Exercicio1 {
    internal class Exercio1 {
        static void Main(string[] args) {
            string produto1 = "Computador";
            string produto2 = "Mesa de escritório";

            byte idade = 30;
            int codigo = 5290;
            char genero = 'M';

            double preco1 = 2100.0;
            double preco2 = 650.50;
            double media = 53.234567;

            Console.WriteLine("Proutos: ");
            Console.WriteLine($"{produto1}, cujo preço é {preco1:F2}");
            Console.WriteLine($"{produto2}, cujo preço é {preco2:F2}");
            Console.WriteLine($"Registro: {idade} de idade, código {codigo} e genero: {genero}");

            Console.WriteLine($"Média com oito casas decimais: {media:F8}");
            Console.WriteLine($"Arredondado (três casas decimais): {media:F3}");
            Console.WriteLine("Separador decimal invariant culture: " + media.ToString("F3", CultureInfo.InvariantCulture));
        }
    }
}