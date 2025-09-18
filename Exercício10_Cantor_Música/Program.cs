using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Exercício10_Cantor_Música.Program;

namespace Exercício10_Cantor_Música
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cantor cantor = new Cantor();
            Musica musica = new Musica();

            cantor.Nome = "Baco Exu do Blues";
            cantor.EstiloMusical = "Hiphop/rap";
            musica.Titulo = "Tardes Que Nunca Acabam";

            musica.cantor = cantor;
            musica.Exibir();
        }
        public class Cantor
        {
            public string Nome;
            public string EstiloMusical;
        }
        public class Musica
        {
            public string Titulo;
            public Cantor cantor;

            public void Exibir()
            {
                Console.WriteLine($"Título da musica: {Titulo}\n Nome do cantor(a): {cantor.Nome}\n " +
                   $"Estilo musical do cantor(a): {cantor.EstiloMusical}");
            }
        }
    }
}
