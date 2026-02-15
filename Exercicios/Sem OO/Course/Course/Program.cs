using System;

namespace Course {
    class Types {

        static void Main(string[] args) {

            //SByte x = 100;
            //sbyte x = 100;

            //Console.WriteLine(x);

            byte n1 = 126; //Não aceita número negativo, receber até 255
            n1++;
            Console.WriteLine(n1);

            int n2 = 100;
            Console.WriteLine(n2);

            int n3 = 200;
            Console.WriteLine(n3);

            long n4 = 100066565L;
            Console.WriteLine(n4);

            bool completo = true;
            Console.WriteLine(completo);

            char genero = 'F';
            Console.WriteLine(genero);

            char letra = '\u0041';
            Console.WriteLine(letra);

            float n5 = 1.0f;
            Console.WriteLine(n5);

            double n6 = 4.5;
            Console.WriteLine(n6);

            string nome = "Maria Dos Santos";
            Console.WriteLine(nome);

            object obj1 = "Alex Joseph";
            Console.WriteLine(obj1);
            object obj2 = 4.9;
            Console.WriteLine(obj2);

            int n8 = int.MaxValue;
            Console.WriteLine(n8);

            int n9 = int.MinValue;
            Console.WriteLine(n9);

            decimal n10 = decimal.MaxValue;
            Console.WriteLine(n10);

            Console.Write("Bom dia");
            Console.WriteLine("Boa tarde");
        }
    }
}