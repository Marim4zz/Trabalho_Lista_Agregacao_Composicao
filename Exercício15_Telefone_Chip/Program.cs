using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício15_Telefone_Chip
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Telefone telefone = new Telefone();
            telefone.Ligar();
        }
        public class Chip
        {
            public void Ativar()
            {
                Console.WriteLine("Chip ativado!");
            }
        }
        public class Telefone
        {
            public Chip chip;
            public void Ligar()
            {
                Chip chip = new Chip();
                chip.Ativar();
            }
        }
    }
}
