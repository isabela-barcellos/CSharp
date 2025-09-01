using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime UtcNow = DateTime.Now;
            double micro = UtcNow.Microsecond;
            WhileFunction();
            double microAfter = UtcNow.Microsecond;

            Console.WriteLine("Tempo decorrido com for " + (microAfter-micro));
            
           
        }
        static void WhileFunction()
        {
            //while - enquanto
            int i = 0;
            while (i < 100000)//O laço vai continuar enquanto i for menor que 100.000
            {
                i = i + i;
                if (i % 100 == 0)//Verifica se i é múltiplo de 100. .

                {
                    Console.WriteLine("Hello World!");//Se sim, imprime "Hello World!"
                }

                Console.WriteLine("index" + i);
                //Sempre imprime "index" + i.
            }
        }
        static void ForFunction()
        {
            //for -> para i, de 0 até 9, i + 1
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("index: " + i);
            }
        }

    }
}