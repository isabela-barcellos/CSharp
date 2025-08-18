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

            //Exercício 2 
            int idade1 = 0;
            int idade2 = 0;

            Console.WriteLine("Diga a idade do primeiro aluno: ");
            idade1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Diga a idade do segundo aluno: ");
            idade2 = int.Parse(Console.ReadLine());

            if (idade1 > idade2)
            {
                Console.WriteLine("o primeiro aluno que tem " + idade1 + " é mais velho que o segundo aluno de idade " + idade2);
            }
            else if (idade2 > idade1)
            {
                Console.WriteLine("o segundo aluno que tem " + idade2 + " é mais velho que o primeiro aluno de idade " + idade1);
            }
            else if (idade1 == idade2)
            {
                Console.WriteLine("Eles tem a mesma idade");
            }

        }
    }
}
