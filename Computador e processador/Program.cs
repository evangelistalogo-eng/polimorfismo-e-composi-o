using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computador_e_processador
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador computador = new Computador();
            computador.IniciarProcessador();

        }
        public class Processador
        {
            public void Iniciar()
            {
                Console.WriteLine("Processador Iniciado!");
            }
        }
        public class Computador
        {
            public Processador processador;

            public Computador()
            {
                processador = new Processador();
            }
            public void IniciarProcessador()
            {
                processador.Iniciar();
            }
        }

    }
}
