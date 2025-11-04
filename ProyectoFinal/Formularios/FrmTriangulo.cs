using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoFinal.Formularios
{
    public partial class FrmTriangulo : Form
    {
        private FrmFigurasGeometricas formPrincipal;

        public FrmTriangulo(FrmFigurasGeometricas principal)
        {
            InitializeComponent();
            formPrincipal = principal;
        }

        private void btnTriangulo_Click(object sender, EventArgs e)
        {
            txtResultado.Text = "";
            if (double.TryParse(txtAltura.Text, out double altura) && double.TryParse(txtBase.Text, out double ancho))
            {
                var TrianguloLocal = new ProyectoFinal.Herramientas.Triangulo(altura, ancho);
                double area = TrianguloLocal.area(altura, ancho);
                txtResultado.Text = "El area es " + area.ToString("F2");
            }
            else
            {
                MessageBox.Show("Ingrese numeros validos para altura y base del triangulo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarPila_Click_1(object sender, EventArgs e)
        {
            formPrincipal.pilaFiguras.Push("Triangulo");           
            
        }
    }


}

