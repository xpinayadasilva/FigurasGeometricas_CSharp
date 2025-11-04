using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal.Herramientas
{
    public class Triangulo : FiguraGeometrica, IPoligono
    {
        private double Base;
        private double Altura;

        public Triangulo(double baseT, double altura)
            : base("Triángulo")
        {
            Base = baseT;
            Altura = altura;
        }

        public double area(double valor1, double valor2)
        {
            return (valor1 * valor2) / 2;
        }

        //public override string ToString()
        //{
        //    return $"Area de {Nombre}: {area(Base, Altura)}";
        //}
    }

}
