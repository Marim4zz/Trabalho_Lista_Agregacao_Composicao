using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício5_Médico_Paciente
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Medico medico = new Medico();
            Paciente paciente = new Paciente();

            medico.Nome = "Mariana Ribeiro";
            medico.Especialidade = "Cardiologista";
            paciente.Nome = "Diogo Hideki";

            paciente.medico = medico;
            paciente.Exibir();
        }
        public class Medico
        {
            public string Nome;
            public string Especialidade;
        }
        public class Paciente
        {
            public string Nome;
            public Medico medico;

            public void Exibir()
            {
                Console.WriteLine($"Nome do(a) médico: {medico.Nome}\nEspecialidade do(a) médico(a): {medico.Especialidade}\n" +
                   $"Nome do(a) paciente: {Nome}");
            }
        }
    }
}
