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
    public partial class FrmRectangulo : Form
    {
        private FrmFigurasGeometricas formPrincipal;

        public FrmRectangulo(FrmFigurasGeometricas principal)
        {
            InitializeComponent();
            formPrincipal = principal;
        }

        private void btnRectangulo_Click(object sender, EventArgs e)
        {
            txtResultado.Text = "";
            if (double.TryParse(txtAltura.Text, out double altura) && double.TryParse(txtBase.Text, out double ancho))
            {
                var rect = new ProyectoFinal.Herramientas.Rectangulo(altura, ancho);
                double area = rect.area(altura, ancho);
                txtResultado.Text = "El area es " + area.ToString("F2"); 
            }
            else
            {
                MessageBox.Show("Ingrese numeros validos para altura y base.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarPila_Click(object sender, EventArgs e)
        {
            formPrincipal.pilaFiguras.Push("Rectangulo");            

        }
    }
}
