using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício13_Carro_Motor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro carro = new Carro();
            carro.Dirigir();
        }
        public class Motor
        {
            public void Ligar()
            {
                Console.WriteLine("Motor ligado!");
            }
        }
        public class Carro
        {
            public Motor motor;

            public void Dirigir()
            { 
                Motor motor = new Motor();
                motor.Ligar();
            }
        }
    }
}
