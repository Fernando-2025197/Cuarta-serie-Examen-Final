using System;

class Program
{
    // Función recursiva para calcular factorial
    static long Factorial(int n)
    {
        if (n == 0 || n == 1)
            return 1;
        return n * Factorial(n - 1);
    }

    static void Main()
    {
        string nombre = "Fernando José González Pineda";
        string carnet = "1790-25-22382";
        string dpi = "2474-71178-2214";
        string fechaNacimiento = "25/04/2001";

        string continuar = "n";
        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("Examen Final - 008 Algoritmos");
            Console.WriteLine("UMG 2025\n");

            Console.WriteLine("Bienvenido al sistema. Seleccione una opción:\n");

            Console.WriteLine("1. Mostrar Nombre Completo");
            Console.WriteLine("2. Mostrar Carné");
            Console.WriteLine("3. Mostrar DPI");
            Console.WriteLine("4. Mostrar Fecha de Nacimiento");
            Console.WriteLine("5. Calcular Factorial de un Número");
            Console.WriteLine("6. Salir\n");

            Console.Write("Opción: ");
            while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 6)
            {
                Console.Write("Opción inválida. Ingrese un número del 1 al 6: ");
            }

            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Nombre Completo: " + nombre);
                    break;

                case 2:
                    Console.WriteLine("Carné: " + carnet);
                    break;

                case 3:
                    Console.WriteLine("DPI: " + dpi);
                    break;

                case 4:
                    Console.WriteLine("Fecha de Nacimiento: " + fechaNacimiento);
                    break;

                case 5:
                    int numero;

                    Console.Write("Ingrese un número entero positivo: ");
                    while (!int.TryParse(Console.ReadLine(), out numero) || numero < 0)
                    {
                        Console.Write("Entrada inválida. Ingrese un entero positivo: ");
                    }

                    long resultado = Factorial(numero);
                    Console.WriteLine($"\nEl factorial del número {numero} es: {resultado}");
                    break;

                case 6:
                    Console.WriteLine("Saliendo del sistema...");
                    return;
            }

            Console.WriteLine();
            Console.Write("¿Desea realizar otra operación? (n/s): ");
            continuar = Console.ReadLine().ToLower();

        } while (continuar == "s");

        Console.WriteLine("\nGracias por usar el sistema.");
    }
}




























