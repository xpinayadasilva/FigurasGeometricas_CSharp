
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoFinal.Herramientas;


namespace ProyectoFinal.Herramientas
{
    public class Rectangulo : FiguraGeometrica, IPoligono
    {
        private double Largo;
        private double Ancho;

        public Rectangulo(double largo, double ancho)  : base("Rectangulo")
        {
            Largo = largo;
            Ancho = ancho;
        }
        public double area(double valor1, double valor2)
        {
            return (valor1 * valor2) ;
        }

        public override string ToString()
        {
            return $"Area de {Nombre}: {area(Ancho, Largo)}";
        }
    }
}

