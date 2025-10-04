using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio3_TDVD3D
{
    class Rectangulo : Figura
    {
        protected double baseRect;
        protected double altura;

        public Rectangulo(double baseRect, double altura) : base("Rectángulo")
        {
            this.baseRect = baseRect;
            this.altura = altura;
        }

        public double Base
        {
            get { return baseRect; }
        }

        public double Altura
        {
            get { return altura; }
        }

        public override double CalcularArea()
        {
            return baseRect * altura;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Figura: {nombre}");
            Console.WriteLine($"Base: {baseRect}");
            Console.WriteLine($"Altura: {altura}");
            Console.WriteLine($"Área: {CalcularArea():F2}");
        }
    }
}
