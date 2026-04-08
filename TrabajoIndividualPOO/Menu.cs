using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace TrabajoIndividualPOO
{
    internal class Menu
    {
        // Organizamos diferentes diccionarios para los productos

        public static Dictionary<string, int> BebidasCalientes()
        {
            return new Dictionary<string, int>()
            {
               {"Espresso", 5000},
               {"Americano", 6000},
               {"Latte", 7500},
               {"Cappuccino clásico", 8500},
               {"Cappuccino vainilla", 9000},
               {"Machiatto", 7000},
               {"Mocha", 8500},
               {"Aromática de frutas", 7500},
               {"mocaccino", 7000},
               {"Té chai", 8500}
        }; 
        }

        public static Dictionary<string, int> BebidasFrias()
        {
            return new Dictionary<string, int>()
            {
               {"Granizado de café", 10000},
               {"Milo frío", 7500},
               {"Latte frío", 8500},
               {"Cappuccino frío", 8500},
               {"Affogatto", 10000},
               {"Soda de mango", 8500}
              
        };
        }

        public static Dictionary<string, int> PasteleriaSal()
        {
            return new Dictionary<string, int>()
            {
               {"Palito de queso", 5000},
               {"Croissant", 5500},
               {"Pandeyuca", 3000},
               {"Pandequeso", 4000},
               {"Pandebono", 2300},
               {"Quiche Loraine", 6500},
               {"Papitas", 4000},
               {"Galletas de avena", 4500}
          
        };
        }

        public static Dictionary<string, int> PasteleriaDulce()
        {
            return new Dictionary<string, int>()
            {
               {"Bombones de chocolate", 3500},
               {"Galletas chips de chocolate", 4000},
               {"Brownies", 3500},
               {"Merengues", 5000},
               {"Corazones de dulce", 3000},
               {"Alfajores de chocolate", 3000},
               {"Alfajores de arequipe", 3000}

        };
        }

        static public void VerMenu()   // Está diseñado para que el usuario solo vea los productos y sus precios
        {
            
            int opcionMenu;
            do
            {
                Console.Clear();
                Console.WriteLine("Bienvenido al menú de Ritus Café");
                Console.WriteLine("¿Qué desea consumir? \n1. Bebidas Calientes \n2. Bebidas Frías \n3. Pastelería de sal \n4. Pastelería dulce \n5. Salir");
                if (!int.TryParse(Console.ReadLine(), out opcionMenu))
                {
                    Console.WriteLine("Error. Presione cualquier tecla para salir . . .");
                    Console.ReadKey();
                    continue;
                }
                Dictionary<string, int> menu = null;

                switch (opcionMenu)
                {
                    case 1:
                        Console.Clear();
                        menu = BebidasFrias();
                        break;

                    case 2:
                        Console.Clear();
                        menu = BebidasCalientes();
                        break;

                    case 3:
                        Console.Clear();
                        menu = PasteleriaSal();
                        break;

                    case 4:
                        Console.Clear();
                        menu = PasteleriaDulce();
                        break;

                    case 5:
                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine("Error. Ingrese un valor coherente.");
                        break;
                }

                if (menu != null)
                {
                    foreach (var comida in menu)
                    {
                        Console.WriteLine(" * "+  comida.Key + " $ " + comida.Value);
                    }
                }

                Console.WriteLine("Presione cualquier tecla para cerrar el menú . . . "); 
                Console.ReadKey();

            } while (opcionMenu != 5);  // Con esto garantizamos que no se salga del rango
            
        }

        static public void HacerPedido(Dictionary<string, int> menu, Cliente cliente)   // Está diseñado para cuando el usuario desee registrar productos
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Ingrese el nombre del producto que desee consumir \nO presione 'salir' para volver al menú principal.");
                string producto = Console.ReadLine();

                if (producto == null)
                    continue;

                if (producto.ToLower() == "salir")
                    return;

                if (menu.ContainsKey(producto))
                {
                    cliente.AgregarProducto(producto, menu[producto]);
                    Console.WriteLine("Producto agregado :)");
                }
                else
                {
                    Console.WriteLine("El producto no existe.");
                }

                Console.WriteLine("Presione cualquier tecla para continuar . . .");
                Console.ReadKey();
            }
        }
    }
}

