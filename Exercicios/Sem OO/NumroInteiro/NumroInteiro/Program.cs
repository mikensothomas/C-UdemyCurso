//Fazer um programa para ler um número inteiro, e depois dizer se este número é negativo ou não. 

namespace NumroInteiro {
    internal class Program {
        static void Main(string[] args) {
            Console.Write("Escrever um número: ");
            int numero = int.Parse(Console.ReadLine()!);

            if (numero >= 0)
                Console.WriteLine("Positivo");
            else
                Console.WriteLine("Negativo");
        }
    }
}
