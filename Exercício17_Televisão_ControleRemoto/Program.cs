using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício17_Televisão_ControleRemoto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Televisao TV = new Televisao();
            TV.Assistir();
        }
        public class ControleRemoto
        {
            public void LigarTV()
            {
                Console.WriteLine("A TV foi ligada pelo controle!");
            }
        }
        public class Televisao
        {
            public ControleRemoto controle;
            public void Assistir()
            {
                ControleRemoto controle = new ControleRemoto();
                controle.LigarTV();
            }
        }
    }
}
