using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal.Herramientas
{
    public class FiguraGeometrica
    {
        public string Nombre { get; set; }

        public FiguraGeometrica(string nombre)
        {
            Nombre = nombre;
        }

    }

    public interface IPoligono
    {
        double area(double valor1, double valor2);
    }

}
