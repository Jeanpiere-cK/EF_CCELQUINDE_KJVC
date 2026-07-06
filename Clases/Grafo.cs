using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Grafo
    {
        public ListaSimple l_vertices = new ListaSimple();
        public int[,] ma;
        public string UbicacionActual = "ENTRADA";
        public string[] nombres = { "ENTRADA", "METRO", "PATIO COMIDAS", "SAGA", "CINEMARAMA", "KFC", "PIONIER", "CURACAO"};

        public Grafo(int cant)
        {
            for (int i = 0; i < cant; i++)
            {
                l_vertices.Insertar(new Vertice(nombres[i]));
            }
            ma = new int[cant, cant];
        }

        public void GenerarMatriz()
        {
            ma[0, 1] = 1; ma[1, 0] = 1;
            ma[0, 2] = 1; ma[2, 0] = 1;
            ma[0, 3] = 1; ma[3, 0] = 1;
            ma[1, 7] = 1; ma[7, 1] = 1;
            ma[2, 4] = 1; ma[4, 2] = 1;
            ma[2, 5] = 1; ma[5, 2] = 1;
            ma[3, 6] = 1; ma[6, 3] = 1;
        }

        public void MostrarMatriz()
        {
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    Console.Write(ma[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        
        public void CrearGrafo()
        {
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    if (ma[i, j] == 1)
                    {
                        Vertice origen = l_vertices.Buscar(i);
                        Vertice destino = l_vertices.Buscar(j);

                        if (origen != null && destino != null)
                        {
                            if (origen.ls == null) origen.ls = new ListaAristas();

                            
                            int metros = 0;
                            if ((i == 0 && j == 1) || (i == 1 && j == 0)) metros = 15; 
                            if ((i == 0 && j == 2) || (i == 2 && j == 0)) metros = 40;
                            if ((i == 0 && j == 3) || (i == 3 && j == 0)) metros = 25;
                            if ((i == 1 && j == 7) || (i == 7 && j == 1)) metros = 35; 
                            if ((i == 2 && j == 4) || (i == 4 && j == 2)) metros = 20; 
                            if ((i == 2 && j == 5) || (i == 5 && j == 2)) metros = 50;
                            if ((i == 3 && j == 6) || (i == 6 && j == 3)) metros = 30;

                            origen.ls.Insertar(new Arista(destino, metros));
                        }
                    }
                }
            }
        }

        
        public void Recorrer(ref int indiceActual, ref float total)
        {
            Vertice v = l_vertices.Buscar(indiceActual);
            if (v == null) return;

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine(" TU UBICACIÓN ACTUAL: " + v.dato);
            Console.WriteLine("==============================================");

            if (v.ls != null)
            {
                v.ls.Mostrar();
            }
            else
            {
                Console.WriteLine("No hay pasillos de salida disponibles.");
            }

            Console.Write("\nEscriba el número del pasillo (0 para salir al menú): ");
            int opcion = int.Parse(Console.ReadLine());

            if (opcion == 0)
            { 
                return;
            }

            ListaAristas temp = v.ls;
            if (opcion > 1 && temp != null)
            {
                temp = temp.sig;
            }

            if (temp != null && temp.primero != null)
            {
                total = total + temp.primero.distancia;
                UbicacionActual = temp.primero.final.dato;

                for (int i = 0; i < nombres.Length; i++)
                {
                    if (nombres[i] == UbicacionActual) indiceActual = i;
                }

                Recorrer(ref indiceActual, ref total);
            }
            else
            {
                Console.WriteLine("Pasillo inválido, presione una tecla...");
                Console.ReadKey();
                Recorrer(ref indiceActual, ref total);
            }
        }

        public void CalcularRutaCorta(string nombreDestino)
        {
            Vertice origen = l_vertices.Buscar(0);
            if (origen == null || origen.dato == nombreDestino)
            {
                return;   
            }

            Console.WriteLine("\n[RUTA MÁS CORTA]");

            ListaAristas p1 = origen.ls;
            while (p1 != null && p1.primero != null)
            {
                if (p1.primero.final.dato == nombreDestino)
                {
                    Console.WriteLine(origen.dato + " -> " + p1.primero.final.dato);
                    Console.WriteLine("Distancia Total: " + p1.primero.distancia + " metros.");
                    return;
                }
                p1 = p1.sig;
            }

            p1 = origen.ls;
            while (p1 != null && p1.primero != null)
            {
                ListaAristas p2 = p1.primero.final.ls;
                while (p2 != null && p2.primero != null)
                {
                    if (p2.primero.final.dato == nombreDestino)
                    {
                        int total = p1.primero.distancia + p2.primero.distancia;
                        Console.WriteLine(origen.dato + " -> " + p1.primero.final.dato + " -> " + p2.primero.final.dato);
                        Console.WriteLine("Distancia Total: " + total + " metros.");
                        return;
                    }
                    p2 = p2.sig;
                }
                p1 = p1.sig;
            }
            Console.WriteLine("No se encontraron pasillos hacia " + nombreDestino);
        }

        public void MostrarMapaGrafico()
        {
            Console.WriteLine("════════════════════════════════════════════════════════════════════════════════");
            Console.WriteLine("                       PLANO DE PASILLOS - EL QUINDE                            ");
            Console.WriteLine("════════════════════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("               ┌───[15m]──> CURACAO ───[35m]──> METRO");
            Console.WriteLine("               │");
            Console.WriteLine("    ENTRADA ───┼───[40m]──> PATIO DE COMIDAS ───┬───[20m]──> CINERAMA");
            Console.WriteLine("               │                              └───[50m]──> KFC");
            Console.WriteLine("               │");
            Console.WriteLine("               └───[25m]──> SAGA ───[30m]──> PIONIER\n");

            Console.WriteLine("════════════════════════════════════════════════════════════════════════════════");
        }
    }
}
