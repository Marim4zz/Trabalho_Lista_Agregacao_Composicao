using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício4_Jogador_Time
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Jogador jogador = new Jogador();
            Time time = new Time();

            time.jogador = jogador;

            jogador.Nome = ("Emerson Sheik");
            jogador.Posicao = ("Atacante");
            time.NomeTime = ("Corinthians");

            time.Exibir();
        }
        public class Jogador
        {
            public string Nome;
            public string Posicao;
        }
        public class Time
        {
            public string NomeTime;
            public Jogador jogador;

            public void Exibir()
            {
                Console.WriteLine($"Nome do(a) Jogador(a): {jogador.Nome}\nPosicao do(a) Jogador(a): {jogador.Posicao}\n" +
                    $"Nome do time: {NomeTime}");
            }
        }
    }
}
