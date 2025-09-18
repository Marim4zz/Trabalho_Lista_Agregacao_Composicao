using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício1_Livro_Autor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Autor autor = new Autor();
            Livro livro = new Livro();

            livro.autor = autor;

            autor.Nome = "Maurício Araújo de Sousa";
            autor.Nacionalidade = "Brasileiro";

            livro.Titulo = "Turma da Mônica";

            livro.Exibir();
        }
        public class Autor
        {
            public string Nome;
            public string Nacionalidade;
        }
        public class Livro
        {
            public string Titulo;
            public Autor autor;

            public void Exibir()
            {
                Console.WriteLine($"Título do livro é: {Titulo}\n Nome do Autor(a): {autor.Nome}\n " +
                    $"Nacionalidade do Autor(a): {autor.Nacionalidade}");
            }
        }
    }
}
