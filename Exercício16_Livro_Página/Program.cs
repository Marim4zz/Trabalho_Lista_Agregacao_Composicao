using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício16_Livro_Página
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro livro = new Livro();
            livro.AbrirLivro();
        }
        public class Pagina 
        {
            public void Ler()
            {
                Console.WriteLine("Página sendo lida!");
            }
        }
        public class Livro
        {
            public Pagina pagina;
            public void AbrirLivro()
            {
                Pagina pagina = new Pagina();
                pagina.Ler();
            }
        }
    }
}
