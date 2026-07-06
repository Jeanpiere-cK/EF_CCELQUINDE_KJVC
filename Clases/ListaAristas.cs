using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaAristas
    {
        public Arista primero;
        public ListaAristas sig;

        public void Insertar(Arista nuevo)
        {
            if (primero == null)
            {
                primero = nuevo;
            }
            else if(sig ==null)
            {
                sig = new ListaAristas();
                sig.primero = nuevo;
            }
            else
            {
                ListaAristas temp = sig;
                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                temp.sig = new ListaAristas();
                temp.sig.primero = nuevo;
            }
            
        }
        public void Mostrar()
        {
            if (primero == null)
            {
                Console.WriteLine("No hay pasillos de salida disponibles.");
                return;
            }

            int contador = 1;
            Console.WriteLine(contador + ". " + primero.final.dato + " [A " + primero.distancia + " metros]");

            ListaAristas temp = sig;
            while (temp != null && temp.primero != null)
            {
                contador++;
                Console.WriteLine(contador + ". " + temp.primero.final.dato + " [A " + temp.primero.distancia + " metros]");
                temp = temp.sig;
            }
        }

    }
}
