using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace funcionarios
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Professor professor = new Professor();
            professor.Trabalhar();
            Engenheiro engenheiro = new Engenheiro();
            engenheiro.Trabalhar();
        }
        public class Funcionario
        {
            public virtual void Trabalhar()
            {
                Console.WriteLine("Trabalhando...");
            }
        }
        public class Professor : Funcionario
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O professor está dando aula.");
            }
        }
        public class Engenheiro : Funcionario
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O engenheiro está construindo.");
            }
        }
    }
}
