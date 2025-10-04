using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio3_TDVD3D
{
    abstract class Figura
    {
        protected string nombre;

        public Figura(string nombre)
        {
            this.nombre = nombre;
        }

        public string Nombre
        {
            get { return nombre; }
        }

        public abstract double CalcularArea();

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"Figura: {nombre}");
            Console.WriteLine($"Área: {CalcularArea():F2}");
        }
    }
}
