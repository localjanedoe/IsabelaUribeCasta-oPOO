using System;
using System.Collections.Generic;
using System.Text;

namespace TrabajoenParejasPOO
{
    internal class Clientes
    {
        string nombre;
        int cedula;
        int telefono;
        int joyasCliente;
        public string mes;
        int cantidad;
        int cliente;

        public void AgregarCliente()    // Acá se ingresan los datos personales del cliente.
        {
            Console.WriteLine("-- Ingrese sus datos personales --");

            Console.WriteLine("Nombre completo");
            nombre = Console.ReadLine();

            Console.WriteLine("Cédula (con esta se identificará su orden)");
            cedula = Int32.Parse(Console.ReadLine());

            Console.WriteLine("Número de teléfono");
            telefono = Int32.Parse(Console.ReadLine());

            Console.WriteLine("Mes de compra");
            mes = Console.ReadLine().ToUpper();
           

        }       
        
        public void AgregarJoyaDelCliente(int cantidad)  // Se determina la cantidad de joyas que desea llevar el cliente.
        {
            joyasCliente+= cantidad;
        }
        
        public void EncontrarCliente()
        {
            Console.WriteLine("Ingrese cédula del cliente");
            cliente = Int32.Parse(Console.ReadLine());

            if (cliente == cedula)
            {
                Console.WriteLine("$Usuario encontrado: {nombre} \nJoyas compradas : {joyasCliente}");

            }
            else
            {
                Console.WriteLine("Usuario no encontrado.");
            }
        }
       
    }
}
