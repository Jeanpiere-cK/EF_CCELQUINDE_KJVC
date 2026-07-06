using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaSimple
    {
        public Vertice primero;
        public ListaSimple sig;

        public void Insertar(Vertice nuevo)
        {
            if (primero == null)
            {
                primero = nuevo;
            }
            else if (sig == null)
            {
                sig = new ListaSimple();
                sig.primero = nuevo;
            }
            else
            {
                ListaSimple temp = sig;
                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                temp.sig = new ListaSimple();
                temp.sig.primero = nuevo;
            }
        }

        
        public Vertice Buscar(int indice)
        {
            if (indice == 0)
            {
                return primero;
            }

            ListaSimple temp = sig;
            int contador = 0;
            while (temp != null && contador < (indice - 1))
            {
                temp = temp.sig;
                contador++;
            }

            if (temp != null)
            {
                return temp.primero;
            }
            return null;
        }
    }
}
