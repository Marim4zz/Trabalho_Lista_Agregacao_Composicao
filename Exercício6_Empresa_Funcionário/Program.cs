using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício6_Empresa_Funcionário
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Empresa empresa = new Empresa();
            Funcionario funcionario = new Funcionario();
            
            empresa.NomeEmpresa = "Senai";
            funcionario.Nome = "Gabriel";
            funcionario.Cargo = "Professor de Desenvolvimento de Sistemas";
            
            empresa.funcionario = funcionario;
            empresa.Exibir();
        }
        public class Funcionario
        {
            public string Nome;
            public string Cargo;
        }
        public class Empresa
        {
            public string NomeEmpresa;
            public Funcionario funcionario;
            public void Exibir()
            {
                Console.WriteLine($"Nome da empresa: {NomeEmpresa}\nNome do(a) funcionário(a): {funcionario.Nome}\n" +
                    $"Cargo do(a) funcionário(a): {funcionario.Cargo}");
            }
        }
    }
}
