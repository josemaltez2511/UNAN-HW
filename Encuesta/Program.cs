using System;

namespace Encuesta
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int contadorPersonas = 0;
            double sumaEdades = 0;

            int edadMayor = -1;
            string nombrePersonaMayor = "";

            int contadorMayores15 = 0;
            string continuar = "si";

            Console.WriteLine("Bienvenido a la encuesta de edades");

            while (continuar.ToLower() == "si")
            {
                Console.Write("Ingrese su nombre: ");
                string nombre = Console.ReadLine();

                int edad;

                while (true)
                {
                    Console.Write("Ingrese su edad: ");
                    if (int.TryParse(Console.ReadLine(), out edad) && edad >= 0)
                    {
                        break; 
                    }
                    Console.WriteLine("Edad no válida. Por favor, ingrese un número entero positivo.");
                }

                contadorPersonas++;
                sumaEdades += edad;

                if (edad > edadMayor)
                {
                    edadMayor = edad;
                    nombrePersonaMayor = nombre;
                }

                if (edad > 15)
                {
                    contadorMayores15++;
                }

                Console.Write("¿Desea ingresar otra persona? (si/no): ");
                continuar = Console.ReadLine();
            }

            if (contadorPersonas > 0)
            {
                int opcion = 0;
                while (opcion != 4)
                {
                    Console.WriteLine("\n--- MENÚ DE OPCIONES ---");
                    Console.WriteLine("1. Mostrar promedio de edades");
                    Console.WriteLine("2. Mostrar nombre y edad de la persona mayor");
                    Console.WriteLine("3. Mostrar cantidad de personas mayores de 15 años");
                    Console.WriteLine("4. Salir");
       
                    while (true)
                    {
                        Console.Write("Seleccione una opción: ");
                        if (int.TryParse(Console.ReadLine(), out opcion) && opcion >= 1 && opcion <= 4)
                        {
                            break; 
                        }
                        Console.WriteLine("Opción no válida. Por favor, ingrese un número entre 1 y 4.");
                    }

                    switch (opcion)
                    {
                        case 1:
                            double promedio = sumaEdades / contadorPersonas;
                            Console.WriteLine($"\nEl promedio de edades es: {promedio}");
                            break;
                        case 2:
                            Console.WriteLine($"\nLa persona mayor es: {nombrePersonaMayor} con {edadMayor} años.");
                            break;
                        case 3:
                            Console.WriteLine($"\nLa cantidad de personas mayores a 15 años es: {contadorMayores15}");
                            break;
                        case 4:
                            Console.WriteLine("\nSaliendo del programa...");
                            break;
                    }
                }
            }
            else
            {
                Console.WriteLine("\nNo se ingresaron datos. El programa ha terminado.");
            }
        }
    }
}
