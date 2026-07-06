using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Vertice
    {
        public string dato;
        public ListaAristas ls;

        public Vertice(string Dato) 
        {
            dato = Dato;
            ls = null;
        }
    }
}
