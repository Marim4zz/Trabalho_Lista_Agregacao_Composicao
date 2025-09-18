using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Exercício14_Escola_SalaDeAula.Program;

namespace Exercício14_Escola_SalaDeAula
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Escola escola = new Escola();
            escola.IniciarAula();
        }
        public class SalaDeAula
        {
            public void AbrirSala()
            {
                Console.WriteLine("Sala de aula aberta!");
            }
        }
        public class Escola
        {
            public SalaDeAula sala;
            public void IniciarAula()
            {
                SalaDeAula sala = new SalaDeAula();
                sala.AbrirSala();
            }
        }
    }
}
