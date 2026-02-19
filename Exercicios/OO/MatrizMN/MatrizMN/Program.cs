namespace MatrizMN {
    internal class Program {
        static void Main(string[] args) {

            Console.Write("Escrever a quantidade de linha M: ");
            int m = int.Parse(Console.ReadLine()!);
            Console.Write("Escrever quantidade de colunas N: ");
            int n = int.Parse(Console.ReadLine()!);

            int[,] mat = new int[m, n];

            for (int i = 0; i < m; i++) {
                string[] linha = Console.ReadLine()!.Split(' ');
                for (int j = 0; j < n; j++) {
                    mat[i, j] = int.Parse(linha[j]);
                }
            }

            Console.WriteLine();

            for (int i = 0; i < m; i++) {
                for (int j = 0; j < n; j++) {
                    Console.Write(mat[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.Write("Digite un valor");
            int x = int.Parse(Console.ReadLine()!);

            for (int i = 0; i < m; i++) {
                for (int j = 0; j < n; j++) {
                    if (mat[i, j] == x) {
                        Console.WriteLine("Posição:" + i + " " + j);
                        if (j > 0) {
                            Console.WriteLine("Esquerdo:" + mat[i, j - 1]);
                        }

                        if (i > 0) {
                            Console.WriteLine("Up:" + mat[i - 1, j]);
                        }

                        if (j < n - 1) {
                            Console.WriteLine("Direito:" + mat[i, j + 1]);
                        }

                        if (i < m + 1) {
                            Console.WriteLine("Direito:" + mat[i + 1, j]);
                        }
                    }
                }
            }
        }
    }
}
