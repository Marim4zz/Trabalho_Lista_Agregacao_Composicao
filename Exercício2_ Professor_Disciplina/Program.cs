using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício2__Professor_Disciplina
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Professor professor = new Professor();
            Disciplina disciplina = new Disciplina();

            disciplina.NomeDisciplina = "Desenvolvimento de sistemas";
            disciplina.professor = professor;

            professor.Nome = "André";
            professor.Especialidade = "Banco de dados";

            disciplina.Exibir();
        }
        public class Professor
        {
            public string Nome;
            public string Especialidade;
        }
        public class Disciplina
        {
            public string NomeDisciplina;
            public Professor professor;

            public void Exibir()
            {
                Console.WriteLine($"Nome da disciplina: {NomeDisciplina}\nProfessor(a) responsável: {professor.Nome}\n" +
                    $"Especialidade do professor(a): {professor.Especialidade}");
            }
        }
    }
}
