using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_Valor__positivo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int valor;

            do
            {
                Console.WriteLine(" Digite um Valor positivo: ");

                valor = int.Parse(Console.ReadLine());


                if (valor <= 0)
                {
                    Console.WriteLine("Valor inválido, digite um valor positivo.\n ");
                }


            }
            while (valor <= 0);

            Console.WriteLine("Valor digitado: " + valor);

            Console.ReadKey();





        }
    }
}
