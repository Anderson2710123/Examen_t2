using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_t2
{
    internal class Arbol1BBP
    {
        private NodoP Primero { get; set; }
        public Arbol1BBP()
        {
            Primero = null;
        }
        public void Agrega(Empleado valor)
        {
            Primero = AgregaRecursivo(Primero, valor);
        }
        private NodoP AgregaRecursivo(NodoP primero, Empleado valor)
        {
            if (primero == null)
            {
                return new NodoP(valor);
            }
            else if (valor.Codigo < primero.Valor.Codigo) {
                primero.Izqu = AgregaRecursivo(primero.Izqu, valor);
            }
            else if (valor.Codigo > primero.Valor.Codigo) {
                primero.Dere = AgregaRecursivo(primero.Dere, valor);
            }
                return primero;
        }
        public void MuestraInCodigo()
        {
            MuestraInCodigoRecursivo(Primero);
        }
        private void MuestraInCodigoRecursivo(NodoP primero)
        {
            if (primero != null)
            {
                MuestraInCodigoRecursivo(primero.Izqu);
                Console.WriteLine(primero.Valor.Codigo);
                MuestraInCodigoRecursivo(primero.Dere);
            }
        }
        private void MuestraPostAntiguedadRecursivo(NodoP primero)
        {
            if (primero != null)
            {
                MuestraPostAntiguedadRecursivo(primero.Izqu);
                MuestraPostAntiguedadRecursivo(primero.Dere);
                Console.WriteLine(primero.Valor.Antiguedad);
            }
        }
        public void MuestraPostAntiguedad()
        {
            MuestraPostAntiguedadRecursivo(Primero);
        }
        public int MayoresA(int Antiguedad)
        {
           if (Antiguedad>Primero.Valor.Antiguedad)
            {
                return 1 + MayoresARecursivo(Primero.Izqu, Antiguedad) + MayoresARecursivo(Primero.Dere, Antiguedad);
            }
            else
            {
                return MayoresARecursivo(Primero.Izqu, Antiguedad) + MayoresARecursivo(Primero.Dere, Antiguedad);
            }
           
        }
        public int MayoresARecursivo(NodoP primero, int Antiguedad)
        {
            if (primero == null)
            {
                return 0;
            }
            else if (Antiguedad > primero.Valor.Antiguedad)
            {
                return MayoresARecursivo(primero.Izqu, Antiguedad) + MayoresARecursivo(primero.Dere, Antiguedad);
            }
            else
            {
                return 1 + MayoresARecursivo(primero.Izqu, Antiguedad) + MayoresARecursivo(primero.Dere, Antiguedad);
            }
        }
        public string Penultimo()
        {
            NodoP actual = Primero;
            NodoP anterior = null;
            while (actual.Dere != null)
            {
                anterior = actual;
                actual = actual.Dere;
            }
            if (anterior != null)
            {
                return anterior.Valor.Nombre;
            }
            else
            {
                return "No hay penúltimo elemento.";
            }
        }
    }
}
