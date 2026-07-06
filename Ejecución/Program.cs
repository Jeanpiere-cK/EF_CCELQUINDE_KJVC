using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejecución
{
    public class Program
    {
        static void Main(string[] args)
        {
            float distanciaTotal = 0;
            int miPosicion = 0;

            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("═══ BIENVENIDO AL C.C. EL QUINDE ══════");
            Console.WriteLine("═══════════════════════════════════════");

            Grafo g = new Grafo(8);
            g.GenerarMatriz();

            Console.WriteLine("\n═══ MATRIZ (1 = Conexión, 0 = Sin Conexión) ═══");
            g.MostrarMatriz();
            Console.WriteLine("═════════════════════════════════════════════════════════════");
            Console.WriteLine("Presione una tecla para armar los pasillos comerciales...");
            Console.ReadKey();

            g.CrearGrafo();

            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("  ╔════════════════════════════════════════╗");
                Console.WriteLine("  ║  MENÚ DE ASISTENCIA - C.C. EL QUINDE   ║");
                Console.WriteLine("  ╚════════════════════════════════════════╝");
                Console.WriteLine("╔════════════════════════════════════════════╗");
                Console.WriteLine("║ 1. Navegación Libre (Caminata interactiva) ║");
                Console.WriteLine("║ 2. Ver Plano Visual de Pasillos (Mapa)     ║");
                Console.WriteLine("║ 3. Recomendar Ruta Más Corta               ║");
                Console.WriteLine("║ 0. Salir del Sistema                       ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.Write("Seleccione una opción: ");

                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        distanciaTotal = 0;
                        g.Recorrer(ref miPosicion, ref distanciaTotal);
                        break;

                    case 2:
                        Console.Clear();
                        g.MostrarMapaGrafico();
                        Console.WriteLine("\nPresione una tecla para volver al menú...");
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine("╔════════════════════════════════════════════╗");
                        Console.WriteLine("      RUTA MAS CORTA A SEGUIR -> DESTINO      ");
                        Console.WriteLine("╚════════════════════════════════════════════╝");

                        for (int i = 0; i < 8; i++)
                        {
                            Console.WriteLine("- " + g.nombres[i]);
                        }

                        Console.WriteLine("═══════════════════════════════════════════════════");
                        Console.Write("Escriba el nombre del local de DESTINO(EN MAYUSCULAS): ");

                        string destinoNom = Console.ReadLine();

                        g.CalcularRutaCorta(destinoNom);

                        Console.WriteLine("\nPresione una tecla para volver...");
                        Console.ReadKey();
                        break;

                    case 0:
                        Console.WriteLine("\nGracias por usar el sistema guía de El Quinde. ¡Hasta luego!");
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("\nOpción no registrada. Intente de nuevo.");
                        Console.WriteLine("Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            } while (op != 0);
        }
    }

    
    
}
