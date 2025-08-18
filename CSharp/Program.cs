using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Exercício 1 - condicionais
            int n1 = 0;
            int n2 = 0;

            Console.WriteLine("Insira n1");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Insira n2");
            n2 = int.Parse(Console.ReadLine());

            int n3 = n1 + n2;

            Console.WriteLine("O número " + n3 + "é: ");
            

            if (n3 == 0)
            {
                Console.WriteLine("Zero");
            }
            else if (n3 > 0)
            {
                Console.WriteLine("Maior que zero");
            }
            else if (n3 < 0)
            {
                Console.WriteLine("Menor que zero");
            }
        }
    }
}
