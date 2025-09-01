using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Desenhar um quadrado 
            //for (int i = 0; i < 10; i++)
            //{
            //    for (int j = 0; j < 10; j++)
            //    {
            //        Console.Write(".");
            //    }
            //    Console.WriteLine();
            //}

            //Desenhar um triangulo

            triangulo();
            losango();
            cubo();


        }
        static void triangulo()
        {
            //5 - será linha e altura
            for (int i = 1; i <= 5; i++)//linhas da pirâmide

            {
                for (int j = 5; j > i; j--)//Espaços, o j vai diminuir, ou seja quanto menor a linnha, mais espaço
                {
                    Console.Write(" ");

                }
                for (int k = 1; k <= (2 * i - 1); k++)//Quantidade de ateriscos cresce a cada linha
                {
                    Console.Write("*");

                }


                Console.WriteLine();
            }
        }

        static void cubo()
        {
            int altura = 4; // altura do cubo

            // Face superior
            for (int i = 0; i < altura; i++)
            {
                // espaços à esquerda
                for (int j = altura - i; j > 0; j--)
                    Console.Write(" ");

                // asteriscos da face superior
                for (int j = 0; j < altura; j++)
                    Console.Write("*");

                Console.WriteLine();
            }

            // Faces laterais
            for (int i = 0; i < altura; i++)
            {
                // lado esquerdo
                Console.Write("*");

                // espaço interno entre faces
                for (int j = 0; j < altura - 2; j++)
                    Console.Write("*");

                // lado direito
                Console.WriteLine("*");
            }

            // Base frontal
            for (int i = 0; i < altura; i++)
                Console.Write("*");

            Console.WriteLine();
        }
        
        static void losango()
        {
            //5 - será linha e altura
            for (int i = 1; i <= 5; i++)//linhas da pirâmide

            {
                for (int j = 5; j > i; j--)//Espaços, o j vai diminuir, ou seja quanto menor a linnha, mais espaço
                {
                    Console.Write(" ");

                }
                for (int k = 1; k <= (2 * i - 1); k++)//Quantidade de ateriscos cresce a cada linha
                {
                    Console.Write("*");

                }


                Console.WriteLine();
            }

            for (int i = 5 - 1; i >= 1; i--)

            {
                for (int j = 5; j > i; j--)
                {
                    Console.Write(" ");

                }
                for (int k = 1; k <= (2 * i - 1); k++)
                {
                    Console.Write("*");

                }


                Console.WriteLine();
            }
        }
    }
}
