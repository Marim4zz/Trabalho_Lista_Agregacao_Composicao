using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Exercício9_Diretor_Filme
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Diretor diretor = new Diretor();
            Filme filme = new Filme();

            diretor.Nome = "Robert Stromberg";
            diretor.Nacionalidade = "Americana ";
            filme.Titulo = "Malévola";
            
            filme.diretor = diretor;
            filme.Exibir();
        }
        public class Diretor
        {
            public string Nome;
            public string Nacionalidade;
        }
        public class Filme
        {
            public string Titulo;
            public Diretor diretor;

            public void Exibir()
            {
                Console.WriteLine($"Nome do filme: {Titulo}\nNome do(a) diretor(a): {diretor.Nome}\n" +
                    $"Nacionalidade do(a) diretor(a): {diretor.Nacionalidade}");
            }
        }
    }
}
