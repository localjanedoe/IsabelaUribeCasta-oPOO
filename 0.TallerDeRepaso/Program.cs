using System;

namespace _0.TallerDeRepaso
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Elabore un algoritmo que genere la serie de Fibonacci hasta llegar o sobrepasar el número 10000.

            int a = 1;
            int b = 0;
            int c;
            Console.WriteLine("Espiral de Fibonacci");
            while (a <= 10000)
            {
                Console.WriteLine($"{a} + {b}");

                c = a + b;
                a = b;
                b = c;
            }

           /*  2.  Dada la duración en minutos de una llamada calcular el costo, considerando 
                  • Hasta tres minutos el costo es 0.50.
                  • Por encima de tres minutos es 0.50 * cada minuto adicional a los tres primeros. 
                   Elabore el algoritmo por pseudocódigo y diagrama de flujo. */

            float V = 0.5f;
            float M;
            float costoadicional;
            Console.WriteLine();
            M = float.Parse(Console.ReadLine());

            if (M <= 3)
            {
                Console.WriteLine($"Su costo es {V}");
            }
            else if (M > 3)
            {
                costoadicional = V + V * (M - 3);
                Console.WriteLine($"Su costo es {costoadicional} ");
            }

            /*  3.   Diseñar e implementar un programa (interfaz por consola) que permita: 
                     • Permitir que el usuario ingrese datos a un vector. 
                     • Ordenar un vector por medio del método de “burbuja” en forma ascendente y descendente.  
                     • Buscar un número en el vector y retornar la posición del mismo. 
                     • Reemplazar un elemento del vector. 
                     Como condición se tiene que el vector debe contener siempre números enteros positivos. 

                     Utilizando ciclos anidados, elabore un algoritmo que genere las siguientes ternas de números:  
                      1 1 1  
                      2 1 2  
                      3 1 3  
                      4 2 1  
                      5 2 2  
                      6 2 3  
                      7 3 1  
                      8 3 2  
                      9 3 3  
                     Elabore un algoritmo que muestre y cuente todos los números terminados en 6 comprendidos entre 25 y 205.
            */




            //    4.  Diseñar e implementar un programa(interfaz por consola) que permita Sumar dos matrices y multiplicar dos matrices.

            
            char mensaje;
            int[,] matriz1 = new int[2,2];
            int[,] matriz2 = new int[2,2];

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine($"Ingrese los datos de la primera matriz en el índice: {i}, {j}");
                    matriz1[i, j] = Int32.Parse(Console.ReadLine());
                }
            }
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.WriteLine($"Ingrese los datos de la segunda matriz en el índice: {i}, {j}");
                    matriz2[i, j] = Int32.Parse(Console.ReadLine());
                }
            }

            int F = matriz1.GetLength(0);
            int C = matriz1.GetLength(1);
            
            int [,] sumaMatrices = new int[F,C];
            int [,] multiplicacionMatrices = new int[F,C];
            
            Console.WriteLine("¿Qué operación desea ejecutar? s: suma m: multiplicación");
            mensaje = Convert.ToChar(Console.ReadLine());
            do
            {
                if (mensaje == 's')
                {
                    for (int i = 0; i < 2; i++)
                    {
                        for (int j = 0; j < 2; j++)
                        {
                            sumaMatrices[i, j] = matriz1[i, j] + matriz2[i, j];
                        }
                    }
                }
                if (mensaje == 'm')
                {
                    for (int i = 0; i < 2; i++)
                    {
                        for (int j = 0; j < 2; j++)
                        {
                            multiplicacionMatrices[i, j] = matriz1[i, j] * matriz2[i, j];
                        }
                    }
                }


                for (int i = 0; i < F; i++)
                {
                    for (int j = 0; j < C; j++)
                    {
                        Console.WriteLine($"La matriz resultante es: {sumaMatrices[F, C]}");
                    }
                }


                for (int i = 0; i < F; i++)
                {
                    for (int j = 0; j < C; j++)
                    {
                        Console.WriteLine($"La matriz resultante es: {multiplicacionMatrices[F, C]}");
                    }
                }
            } while (mensaje == 's' || mensaje == 'm');


            

            /*    5.  Se tiene una matriz de m filas y n columnas donde cada elemento de la matriz representa las ventas correspondientes 
                       a cada uno de los m vendedores de una empresa, para cada uno de los n años que ha tenido de operación. Elabore un programa 
                       que construya dos vectores así: 

                  Uno con el total de ventas de cada vendedor en los n años, y el otro con el total de ventas de cada año.
                  La construcción de los vectores la debe efectuar con funciones que usted debe elaborar e invocar desde el algoritmo principal. 
                  Luego con los vectores construidos, determine el vendedor que más ventas ha efectuado y el año en que menos se vendió. 
                  Haga estas últimas dos operaciones con funciones que usted elabore. 

            */

            /*    6.   Diseñar e implementar un programa(interfaz por consola) que permita manipular una lista de canciones. Específicamente que permita:
                       • Adicionar nuevas canciones
                       • No permita adicionar canciones repetidas 
                       • Mostrar la lista de canciones de forma ascendentemente. 
                       • Mostrar la lista de canciones de forma descendentemente. 
                       • Eliminar elementos de la lista. 
                       • Actualizar nombres de las canciones. 
                       • Escribir la lista de canciones en un archivo de texto plano. 
                       • Cargar una lista de canciones de un archivo de texto plano.
            */


        }
    }                                     
}
