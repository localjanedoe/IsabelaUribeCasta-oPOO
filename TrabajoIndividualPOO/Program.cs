using System.ComponentModel.Design;

namespace TrabajoIndividualPOO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lobby();    // Con esto garantizamos que el programa se pueda reiniciar en caso de ingresar una opción inválida.
        }

        static public void Lobby()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("-- Bienvenido al programa de Ritus Café --");
                Console.WriteLine("Seleccione la acción que desea realizar según el número de presentación. \n1. Ver Menú \n2. Hacer Pedido \n3.Ver Factura  \n4. Salir");
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Error. Presione cualquier tecla para salir . . .");
                    Console.ReadKey();
                    continue;
                }
                Console.Clear();
                switch (opcion)
                {
                    case 1:
                        // El usuario va al menú - Funciona :)
                        Menu.VerMenu();
                        break;

                    case 2:
                        // El usuario registra su pedido 
                        Menu.HacerPedido(null, null);
                        break;

                    case 3:
                        // El usuario mira su pedido - Funciona :)
                        Console.Clear();
                        Console.WriteLine(" -- Ingrese su nombre --");
                        string nombre = Console.ReadLine();
                        Cliente cliente = new Cliente(nombre);
                        cliente.VerPedido();
                        Console.ReadKey();
                        break;

                    case 4:
                        // El usuario sale del programa - Funciona :)
                        Console.WriteLine("Gracias por visitar Ritus Café <3 \nEsperamos hayas tenido una experiencia maravillosa . . .");
                        Console.ReadKey();
                        break;

                    default:
                        // Hay valores fuera del rango pero que son int - Funciona :)
                        Console.WriteLine("Error. Ingrese un valor dentro del rango. \nPresione cualquier tecla para salir . . .");
                        Console.ReadKey();
                        Console.Clear();
                        continue;
                }

            } while (opcion != 4);
        }
    }
}
