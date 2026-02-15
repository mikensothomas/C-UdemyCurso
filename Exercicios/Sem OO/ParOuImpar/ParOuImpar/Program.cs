//Fazer um programa para ler um número inteiro e dizer se este número é par ou ímpar.

namespace ParOuImpar {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Número: ");
            int numero = int.Parse(Console.ReadLine()!);

            if (numero % 2 == 0)
                Console.WriteLine("Par");
            else
                Console.WriteLine("Impar");
        }
    }
}
