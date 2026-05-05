using Portfolio_4;
using System;
using System.Linq;

namespace Portfolio_4
{
    class Program
    {
        static void Main()
        {
            using (var context = new EscolaContext())
            {
                context.Database.EnsureCreated();

                var aprovados = context.Alunos
                    .Where(a => a.Nota > 7)
                    .OrderByDescending(a => a.Nota)
                    .ToList();

                Console.WriteLine("Alunos aprovados:\n");

                foreach (var aluno in aprovados)
                {
                    Console.WriteLine($"{aluno.Nome} - Nota: {aluno.Nota}");
                }
            }
        }
    }
}