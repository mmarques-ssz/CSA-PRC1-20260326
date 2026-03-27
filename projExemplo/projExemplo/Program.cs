using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projExemplo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             Este é o nosso primeiro código em C#
            Foi realizado no dia 26/03/26
            No laboratório 213
             */

            /*
            Console.WriteLine(74);
            Console.WriteLine(7.4);
            Console.WriteLine("IFSP");
            Console.WriteLine('*');
            */

            int n1; // serve para guardar o 1º numero da soma
            int n2;
            int m;

            Console.Write("Digite o primeiro numero: ");
            n1 = int.Parse(Console.ReadLine());

            Console.Write("Digite o segundo numero: ");
            n2 = int.Parse(Console.ReadLine());

            m = n1 + n2;

            Console.Write("Resultado da soma: ");
            Console.WriteLine(m);

            Console.Write("Resultado da soma de {0} com {1} é {2}", n1, n2, m);
        }
    }
}
