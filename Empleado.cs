using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_t2
{
    internal class Empleado
    {
        public int Codigo, Antiguedad;
        public string Nombre;
        public Empleado(int codigo, string nombre, int antiguedad)
        {
            Codigo = codigo;
            Nombre = nombre;
            Antiguedad = antiguedad;
        }

    }
}
