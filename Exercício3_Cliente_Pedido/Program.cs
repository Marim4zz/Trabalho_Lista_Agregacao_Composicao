using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício3_Cliente_Pedido
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente cliente = new Cliente();
            Pedido pedido = new Pedido();

            pedido.cliente = cliente;
            pedido.NumeroPedido = 762;


            cliente.Nome = "Patrícia";
            cliente.CPF = "1234567-8";

            pedido.Exibir();
        }
        public class Cliente
        {
            public string Nome;
            public string CPF;
        }
        public class Pedido
        {
            public int NumeroPedido;
            public Cliente cliente;

            public void Exibir()
            {
                Console.WriteLine($"Nome do(a) cliente: {cliente.Nome}\nCPF do(a) cliente: {cliente.CPF}\n" +
                    $"Numero do pedido: {NumeroPedido}");
            }
        }
    }
}
