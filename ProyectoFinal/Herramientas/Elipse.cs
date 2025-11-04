using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal.Herramientas
{
    public class Elipse : FiguraGeometrica, IPoligono
    {
        private double RadioMayor;
        private double RadioMenor;

        public Elipse(double ancho, double alto)
            : base("Elipse")
        {
            RadioMayor = ancho/2;
            RadioMenor = alto/2;
        }

        public double area(double valor1, double valor2)
        {
            return Math.PI * valor1 * valor2;
        }

        public override string ToString()
        {
            return $"Area de {Nombre}: {area(RadioMayor, RadioMenor):F2}";
        }
    }

}
