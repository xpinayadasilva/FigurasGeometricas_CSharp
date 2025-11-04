using ProyectoFinal.Formularios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoFinal
{
    public partial class FrmFigurasGeometricas : Form
    {
        public Stack<string> pilaFiguras = new Stack<string>();

        public FrmFigurasGeometricas()
        {
            InitializeComponent();
        }   
        private void btnTriangulo_Click(object sender, EventArgs e)
        {
            VaciarLista();
            FrmTriangulo frm = new FrmTriangulo(this);
            frm.ShowDialog();
        }
        private void btnRectangulo_Click(object sender, EventArgs e)
        {
            VaciarLista();
            FrmRectangulo frm = new FrmRectangulo(this);
            frm.ShowDialog();
        }
        private void btnElipse_Click(object sender, EventArgs e)
        {
            VaciarLista();
            FrmElipse frm = new FrmElipse(this);
            frm.ShowDialog();
        }
        private void btnVaciarPila_Click(object sender, EventArgs e)
        {
            pilaFiguras.Clear();
            VaciarLista();            
        }
        private void btnMostrarPila_Click(object sender, EventArgs e)
        {
            VaciarLista();
            ActualizarLista();

        }
        public void ActualizarLista()
        {
            VaciarLista();
            foreach (var figura in pilaFiguras)
            {
                ListaFiguras.Items.Add(figura);
            }
        }

        public void VaciarLista()
        {
            ListaFiguras.Items.Clear();            
        }
        public void VaciarPila()
        {
            pilaFiguras.Clear();
            VaciarLista();
        }
    }
}
