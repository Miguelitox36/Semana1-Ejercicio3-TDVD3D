using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio3_TDVD3D
{
    class Cuadrado : Rectangulo
    {
        public Cuadrado(double lado) : base(lado, lado)
        {
            this.nombre = "Cuadrado";
        }

        public double Lado
        {
            get { return baseRect; }
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Figura: {nombre}");
            Console.WriteLine($"Lado: {Lado}");
            Console.WriteLine($"Área: {CalcularArea():F2}");
        }
    }
}
