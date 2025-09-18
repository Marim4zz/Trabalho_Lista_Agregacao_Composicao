using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício19_Avião_PilotoAutomático
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aviao aviao = new Aviao();
            aviao.Decolar();
        }
        public class PilotoAutomatico
        {
            public void Ativar()
            {
                Console.WriteLine("Piloto automático ativado!");
            }
        }
        public class Aviao
        {
            public PilotoAutomatico PAutomatico;
            public void Decolar()
            {
                PilotoAutomatico PAutomatico = new PilotoAutomatico();
                PAutomatico.Ativar();
            }
        }
    }
}
