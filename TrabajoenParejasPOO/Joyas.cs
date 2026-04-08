using System;
using System.Collections.Generic;
using System.Text;

namespace TrabajoenParejasPOO
{
    internal class Joyas
    {
        bool fuevendida;
        int tipodeJoya;
        public int precioMaterial;
        public int joya;
        int precioJoya;

        public void AgregarJoyaCliente()
        {
            Console.WriteLine("Ingrese el tipo de joya que desee según su número");
            Console.WriteLine("1. Anillo \n2. Pulsera \n3. Collar \n4. Tobillera");
            tipodeJoya = Int32.Parse(Console.ReadLine());

            switch (tipodeJoya)
            {
                case 1:
                    {
                        precioJoya = 45000;
                    } break;

                case 2:
                    {
                        precioJoya = 20000;
                    } break;

                case 3:
                    {
                        precioJoya = 30000;
                    } break;

                case 4: 
                    {
                        precioJoya = 15000;
                    } break;
            }

            Console.WriteLine("Ingrese la joya que desea ser fabricada (Debe ser seleccionado el número enlistado). Tenemos:" +
                "\n1. Diamante \n2. Zafiro \n3.Rubí \n4. Cuarzo Rozado \n5. Lapis Lazuli \n6. Perla");
            joya = Int32.Parse(Console.ReadLine());

            switch (joya)
            {
                case 1:
                    {
                        precioMaterial = 65000;
                        break;
                    }


                case 2:
                    {
                        precioMaterial = 60000;
                        break;
                    }


                case 3:
                    {
                        precioMaterial = 45000;
                        break;
                    }


                case 4:
                    {
                        precioMaterial = 55000;
                        break;
                    }


                case 5:
                    {
                        precioMaterial = 40000;
                        break;
                    }

                case 6:
                    {
                        precioMaterial = 35000;
                        break;
                    }
            }

             int precioTotal = precioJoya + precioMaterial;
            Console.WriteLine($"El precio total es de: {precioTotal}");
        }

        public void Stock()
        {
            if (fuevendida == false)
            {
                Console.WriteLine("La joya se encuentra en stock.");
            }
            else
            {
                Console.WriteLine("La joya fue vendida.");
            }
        }
    }
}
