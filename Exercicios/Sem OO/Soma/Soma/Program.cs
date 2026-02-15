//Faça um programa para ler dois valores inteiros, e depois mostrar na tela a soma desses números com uma 
//mensagem explicativa, conforme exemplos.

using System;

namespace SomaValores {
    internal class SomaValores {
        static void Main(string[] args) {
            Console.Write("Digite o primeiro valor: ");
            int n1 = int.Parse(Console.ReadLine()!);

            Console.Write("Digite o segundo valor: ");
            int n2 = int.Parse(Console.ReadLine()!);

            double soma = n1 + n2;
            Console.WriteLine($"A soma dos dois valores é: {soma}");
        }
    }
}