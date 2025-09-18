using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício11_Computador_Processador
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador pc = new Computador();
            pc.LigarComputador();
        }
        public class Processador
        {
            public void Iniciar()
            {
                Console.WriteLine("Processador iniciado!.");
            }
        }
        public class Computador
        {
            private Processador proc;

            public void LigarComputador()
            {
                proc = new Processador();
                proc.Iniciar();
            }
        }
    }
}
