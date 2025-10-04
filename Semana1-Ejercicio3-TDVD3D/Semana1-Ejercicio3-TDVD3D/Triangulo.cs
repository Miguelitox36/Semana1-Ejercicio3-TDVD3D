using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio3_TDVD3D
{
    class Triangulo : Figura
    {
        private double baseTriangulo;
        private double altura;

        public Triangulo(double baseTriangulo, double altura) : base("Triángulo")
        {
            this.baseTriangulo = baseTriangulo;
            this.altura = altura;
        }

        public double Base
        {
            get { return baseTriangulo; }
        }

        public double Altura
        {
            get { return altura; }
        }

        public override double CalcularArea()
        {
            return (baseTriangulo * altura) / 2;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Figura: {nombre}");
            Console.WriteLine($"Base: {baseTriangulo}");
            Console.WriteLine($"Altura: {altura}");
            Console.WriteLine($"Área: {CalcularArea():F2}");
        }
    }
}
