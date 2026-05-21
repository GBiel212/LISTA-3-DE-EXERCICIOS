using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_SEXO_F_OU_M
{
    internal class Program
    {
        static void Main(string[] args)

        {

            Console.WriteLine ("Digite o sexo (F ou M):");
            string sexo = Console.ReadLine();

            do
            {
                if (sexo == "F" || sexo == "f")
                {
                    Console.WriteLine("Sexo feminino");
                }
                else if (sexo == "M" || sexo == "m")
                {
                    Console.WriteLine("Sexo masculino");
                }
                else
                {
                    Console.WriteLine("Sexo inválido, digite novamente:");
                    sexo = Console.ReadLine();
                }
            } while (sexo != "F" && sexo != "f" && sexo != "M" && sexo != "m");










        }
    }
}
