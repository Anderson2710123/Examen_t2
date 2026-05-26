using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_t2
{
    internal class NodoP
    {
        public Empleado Valor;
        public NodoP Izqu { get; set; }
        public NodoP Dere { get; set; }

        public NodoP(Empleado valor)
        {
            Valor = valor;
            Izqu = null;
            Dere = null;
        }
    }
}
