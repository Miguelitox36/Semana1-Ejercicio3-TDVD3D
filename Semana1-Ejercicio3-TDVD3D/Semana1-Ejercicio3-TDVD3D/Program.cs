using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio3_TDVD3D
{
    internal class Program
    {
        static List<Figura> listaFiguras = new List<Figura>();

        static void Main(string[] args)
        {
            bool continuar = true;

            Console.WriteLine("=== GESTOR DE FIGURAS GEOMÉTRICAS ===\n");

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        AgregarRectangulo();
                        break;
                    case "2":
                        AgregarCuadrado();
                        break;
                    case "3":
                        AgregarCirculo();
                        break;
                    case "4":
                        AgregarTriangulo();
                        break;
                    case "5":
                        MostrarTodasLasFiguras();
                        break;
                    case "6":
                        Console.WriteLine("\n¡Gracias por usar el gestor de figuras!");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("\n¡Opción no válida! Intente nuevamente.\n");
                        break;
                }

                if (continuar && opcion != "5")
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static void MostrarMenu()
        {
            Console.WriteLine("--- MENÚ PRINCIPAL ---");
            Console.WriteLine("1. Agregar Rectángulo");
            Console.WriteLine("2. Agregar Cuadrado");
            Console.WriteLine("3. Agregar Círculo");
            Console.WriteLine("4. Agregar Triángulo");
            Console.WriteLine("5. Ver todas las figuras");
            Console.WriteLine("6. Salir");
            Console.WriteLine($"\nTotal de figuras almacenadas: {listaFiguras.Count}");
            Console.Write("\nSeleccione una opción: ");
        }

        static void AgregarRectangulo()
        {
            Console.WriteLine("\n=== AGREGAR RECTÁNGULO ===");
            double baseRect = LeerNumeroPositivo("Ingrese la base: ");
            double altura = LeerNumeroPositivo("Ingrese la altura: ");

            Rectangulo rectangulo = new Rectangulo(baseRect, altura);
            listaFiguras.Add(rectangulo);

            Console.WriteLine("\n✓ Rectángulo agregado exitosamente!");
            Console.WriteLine($"Área calculada: {rectangulo.CalcularArea():F2}");
        }

        static void AgregarCuadrado()
        {
            Console.WriteLine("\n=== AGREGAR CUADRADO ===");
            double lado = LeerNumeroPositivo("Ingrese el lado: ");

            Cuadrado cuadrado = new Cuadrado(lado);
            listaFiguras.Add(cuadrado);

            Console.WriteLine("\n✓ Cuadrado agregado exitosamente!");
            Console.WriteLine($"Área calculada: {cuadrado.CalcularArea():F2}");
        }

        static void AgregarCirculo()
        {
            Console.WriteLine("\n=== AGREGAR CÍRCULO ===");
            double radio = LeerNumeroPositivo("Ingrese el radio: ");

            Circulo circulo = new Circulo(radio);
            listaFiguras.Add(circulo);

            Console.WriteLine("\n✓ Círculo agregado exitosamente!");
            Console.WriteLine($"Área calculada: {circulo.CalcularArea():F2}");
        }

        static void AgregarTriangulo()
        {
            Console.WriteLine("\n=== AGREGAR TRIÁNGULO ===");
            double baseTriangulo = LeerNumeroPositivo("Ingrese la base: ");
            double altura = LeerNumeroPositivo("Ingrese la altura: ");

            Triangulo triangulo = new Triangulo(baseTriangulo, altura);
            listaFiguras.Add(triangulo);

            Console.WriteLine("\n✓ Triángulo agregado exitosamente!");
            Console.WriteLine($"Área calculada: {triangulo.CalcularArea():F2}");
        }

        static void MostrarTodasLasFiguras()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE FIGURAS ALMACENADAS ===\n");

            if (listaFiguras.Count == 0)
            {
                Console.WriteLine("No hay figuras almacenadas todavía.");
                Console.WriteLine("Agregue figuras usando las opciones del menú.\n");
            }
            else
            {
                double areaTotal = 0;

                for (int i = 0; i < listaFiguras.Count; i++)
                {
                    Console.WriteLine($"--- Figura #{i + 1} ---");
                    listaFiguras[i].MostrarInformacion();
                    Console.WriteLine();

                    areaTotal += listaFiguras[i].CalcularArea();
                }

                Console.WriteLine("===================");
                Console.WriteLine($"Total de figuras: {listaFiguras.Count}");
                Console.WriteLine($"Área total: {areaTotal:F2}");
                Console.WriteLine("===================\n");
            }

            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }

        static double LeerNumeroPositivo(string mensaje)
        {
            double numero;

            do
            {
                Console.Write(mensaje);
                while (!double.TryParse(Console.ReadLine(), out numero))
                {
                    Console.Write("Por favor, ingrese un número válido: ");
                }

                if (numero <= 0)
                {
                    Console.WriteLine("¡Error! El número debe ser positivo y mayor que cero.");
                }

            } while (numero <= 0);

            return numero;
        }
    }
}
