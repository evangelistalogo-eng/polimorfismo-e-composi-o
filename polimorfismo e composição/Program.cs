using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo_e_composição
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operacoes calc = new Operacoes();
            calc.Somar(2, 3);
            calc.Somar(2, 3, 4);
            calc.Somar(2, 3, 4, 5);
        }
        public class Operacoes
        {
            public void Somar(int a, int b)
            {
                Console.WriteLine(a*b);
            }
            public void Somar(int a, int b, int c)
            {
                Console.WriteLine(a*b*c);
            }
            public void Somar(int a, int b, int c, int d)
            {
                Console.WriteLine(a*b*c*d);
            }
        }
       
        
    }
}
