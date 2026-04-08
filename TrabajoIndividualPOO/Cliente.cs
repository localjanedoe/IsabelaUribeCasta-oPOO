using System;
using System.Collections.Generic;
using System.Text;

namespace TrabajoIndividualPOO
{
    internal class Cliente
    {
        public string Nombre;
        public Dictionary<string, int> productos;  
        public int total = 0;

        public Cliente (string nombre)
        {
            Nombre = nombre;
            productos = new Dictionary<string, int>();
        }

        public void AgregarProducto(string alimento, int precio)  // Con esto el cliente puede agregar productos
        {
            if (productos.ContainsKey(alimento))
            {
                productos[alimento]++;
            }
            else
            {
                productos.Add(alimento, 1);
            }

            total += precio;
        }

        public void VerPedido()
        {
            Console.Clear();
            Console.WriteLine($"Cuenta de {Nombre} \n-----------------");

            if (productos.Count == 0)
            {
                Console.WriteLine("No se ha registrado ningún producto");
            }
            else
            {
                foreach (var item in productos)
                {
                    Console.WriteLine(item.Key + " x " + item.Value);
                }
            }
            Console.WriteLine("-----------------\nTOTAL : $" + total);

        }
      

    }
}
