using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício12_Casa_Porta
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Casa home = new Casa();
            home.EntrarNaCasa();
        }
    }
    public class Porta
    {
        public void Abrir()
        {
            Console.WriteLine("A porta foi aberta!");
        }
    }
    public class Casa
    {
        public Porta door;
        public void EntrarNaCasa()
        {
            Porta door = new Porta();
            door.Abrir();
        }
    }
}
