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
    public partial class FrmElipse : Form
    {
        private FrmFigurasGeometricas formPrincipal;

        public FrmElipse(FrmFigurasGeometricas principal)
        {
            InitializeComponent();
            formPrincipal = principal;
        }

        private void btnElipse_Click(object sender, EventArgs e)
        {
            txtResultado.Text = "";
            if (double.TryParse(txtRadioMayor.Text, out double altura) && double.TryParse(txtRadioMenor.Text, out double ancho))
            {
                var elipseLocal = new ProyectoFinal.Herramientas.Elipse(altura, ancho);
                double area = elipseLocal.area(altura, ancho);
                txtResultado.Text = "El area es " + area.ToString("F2");
            }
            else
            {
                MessageBox.Show("Ingrese numeros validos para altura y base.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnAgregarPila_Click_1(object sender, EventArgs e)
        {
            formPrincipal.pilaFiguras.Push("Elipse");            
        }
    }
}

