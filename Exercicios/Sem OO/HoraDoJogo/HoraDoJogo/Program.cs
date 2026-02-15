// Leia a hora inicial e a hora final de um jogo.
// O jogo pode começar em um dia e terminar em outro.
// Duração mínima: 1 hora
// Duração máxima: 24 horas

namespace HoraDoJogo {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Hora do começo:");
            int horaC = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Hora do fim:");
            int horaF = int.Parse(Console.ReadLine()!);

            int duracao;

            if (horaC == horaF) {
                duracao = 24;
            } else if (horaF > horaC) {
                duracao = horaF - horaC;
            } else {
                duracao = (24 - horaC) + horaF;
            }

            Console.WriteLine($"O jogo dura: {duracao} horas");
        }
    }
}