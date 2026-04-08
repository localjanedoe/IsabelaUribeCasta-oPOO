namespace EjemploExpo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("57 / 0");
            try
            {
                int n = 0;
                int resultado = 57 / n;
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error. No se puede realizar una división por cero.");
            }
            finally
            {
                Console.WriteLine("Operación finalizada");
            }
 

        }
    }
}
