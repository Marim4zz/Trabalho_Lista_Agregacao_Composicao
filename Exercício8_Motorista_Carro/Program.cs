using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício8_Motorista_Carro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Motorista motorista = new Motorista();
            Carro carro = new Carro();
            
            motorista.Nome = "Seu José";
            motorista.CNH = "123456789";
            carro.Modelo = "F1000";
            
            carro.motorista = motorista;
            carro.Exibir();
        }
        public class Motorista
        {
            public string Nome;
            public string CNH;
        }
        public class Carro
        {
            public string Modelo;
            public Motorista motorista;
            public void Exibir()
            {
                Console.WriteLine($"Modelo do carro: {Modelo}\nNome do(a) motorista: {motorista.Nome}\n" +
                    $"CNH do(a) motorista: {motorista.CNH}");
            }
        }
    }
}
