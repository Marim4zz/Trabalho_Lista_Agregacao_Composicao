using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Exercício7_Aluno_Curso.Program;

namespace Exercício7_Aluno_Curso
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aluno aluno = new Aluno();
            Curso curso = new Curso();
            
            aluno.Nome = "Mariana";
            aluno.Matricula = 135793490;
            curso.NomeCurso = "Desenvolvimento de sistemas";  
            
            curso.aluno = aluno;
            curso.Exibir();
        }
        public class Aluno
        {
            public string Nome;
            public int Matricula;
        }
        public class Curso
        {
            public string NomeCurso;
            public Aluno aluno;

            public void Exibir()
            {
                Console.WriteLine($"Nome do curso: {NomeCurso}\nNome do(a) aluno(a): {aluno.Nome}\n" +
                   $"Matrícula do(a) aluno(a): {aluno.Matricula}");
            }
        }

    }
}
