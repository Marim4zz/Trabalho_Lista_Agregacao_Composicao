using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Exercício18_Restaurante_Cozinha.Program.Cozinha;

namespace Exercício18_Restaurante_Cozinha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Restaurante restaurante = new Restaurante();
            restaurante.ServirCliente();
        }
        public class Cozinha
        {
            public void PrepararComida()
            {
                Console.WriteLine("Comida sendo preparada!");
            }
            public class Restaurante
            {
                public Cozinha cozinha;

                public void ServirCliente()
                {
                    Cozinha cozinha = new Cozinha();
                    cozinha.PrepararComida();
                }
            }
        }
    }
}
