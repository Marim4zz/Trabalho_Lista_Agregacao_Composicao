using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício20_Impressora_Cartucho
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Impressora impressora = new Impressora();
            impressora.ImprimirDocumento();
        }
        public class Cartucho
        {
            public void Usar()
            {
                Console.WriteLine("Cartucho em uso!");
            }
        }
        public class Impressora
        {
            public Cartucho cartucho;

            public void ImprimirDocumento()
            {
                Cartucho cartucho = new Cartucho();
                cartucho.Usar();
            }
        }
    }
}
