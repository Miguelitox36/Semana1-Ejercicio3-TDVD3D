using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio3_TDVD3D
{
    class Circulo : Figura
    {
        private double radio;

        public Circulo(double radio) : base("Círculo")
        {
            this.radio = radio;
        }

        public double Radio
        {
            get { return radio; }
        }

        public override double CalcularArea()
        {
            return Math.PI * radio * radio;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Figura: {nombre}");
            Console.WriteLine($"Radio: {radio}");
            Console.WriteLine($"Área: {CalcularArea():F2}");
        }
    }
}
