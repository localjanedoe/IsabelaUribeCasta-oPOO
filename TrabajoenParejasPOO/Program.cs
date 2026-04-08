namespace TrabajoenParejasPOO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            Console.WriteLine(" °. Bienvenido/a al sistema de la joyería .°");
            Console.WriteLine("1. Agregar Pedido");
            Console.WriteLine("2. Buscar Cliente");
            Console.WriteLine("3. Ver Stock");
            Console.WriteLine("4. Joyas Compradas");
            Console.WriteLine("5. Salir");
            opcion = Int32.Parse(Console.ReadLine());

            do
            {
                switch (opcion)
                {
                    case 1:
                        {
                            Clientes nuevo = new Clientes();
                            nuevo.AgregarCliente();
                            break;
                        }


                    case 2:
                        {
                            Clientes nuevo = new Clientes();
                            nuevo.EncontrarCliente();
                            break;
                        }


                    case 3:
                        {

                            break;
                        }


                    case 4:
                        {
                            break;
                        }


                    case 5:
                        {
                            Console.Clear();
                            break;
                        }
                }


            } while (opcion != 0); // Con esta condición nos aseguramos de que el algoritmo no se salga del rango
        }



        
    }
}
