using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Arista
    {
        public Vertice final;
        public int distancia;
        public Arista(Vertice Final, int Distancia)
        {
            final = Final;
            distancia = Distancia;
        }
    }
}
